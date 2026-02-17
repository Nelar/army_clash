using ArmyClash.Core.Units;
using ArmyClash.Configs;
using UnityEngine;
using UnityEngine.AI;

namespace ArmyClash.Views
{
    public sealed class UnitView : MonoBehaviour
    {
        private static RectTransform _hpOverlayRoot;
        private static Camera _hpOverlayCamera;
        [SerializeField] private UnitVisualConfig visualConfig;
        [SerializeField] private GameObject cubeVisual;
        [SerializeField] private GameObject sphereVisual;
        [SerializeField] private Renderer cubeRenderer;
        [SerializeField] private Renderer sphereRenderer;
        [SerializeField] private HpBarView hpBarPrefab;

        private HpBarView _hpBarView;
        private NavMeshAgent _navMeshAgent;
        private bool _hasDestination;
        private Vector3 _lastDestination;
        private float _nextPathUpdateTime;
        private const float PathUpdateInterval = 0.2f;
        private Vector3 _baseScale = Vector3.one;
        private bool _mergeEffectActive;
        private float _mergeEffectDuration;
        private float _mergeEffectTimer;
        private float _mergeEffectScale;

        public static void ConfigureHpOverlay(RectTransform hpOverlayRoot, Camera camera)
        {
            _hpOverlayRoot = hpOverlayRoot;
            _hpOverlayCamera = camera != null ? camera : Camera.main;
        }

        public void Initialize(UnitArchetype archetype, ArmySide side, float maxHp)
        {
            var showCube = archetype.Shape == UnitShape.Cube;
            if (cubeVisual != null) cubeVisual.SetActive(showCube);
            if (sphereVisual != null) sphereVisual.SetActive(!showCube);

            var bigScale = visualConfig != null ? visualConfig.BigScale : 1.4f;
            var smallScale = visualConfig != null ? visualConfig.SmallScale : 0.8f;
            var scale = archetype.Size == UnitSize.Big ? bigScale : smallScale;
            _baseScale = Vector3.one * scale;
            transform.localScale = _baseScale;

            var color = ResolveColor(archetype.Color);
            if (cubeRenderer != null) cubeRenderer.material.color = color;
            if (sphereRenderer != null) sphereRenderer.material.color = color;

            if (_hpBarView == null)
            {
                EnsureHpBarInstance();
            }

            ApplyHpBarColors(side);
            if (_hpBarView != null)
            {
                _hpBarView.SetLevel(archetype.Level);
            }
            UpdateHp(maxHp, maxHp);
            SetHpBarVisible(true);
            gameObject.SetActive(true);
        }

        public void ConfigureForBattle(UnitStats stats, float attackRange, int avoidancePriority)
        {
            if (_navMeshAgent == null)
            {
                _navMeshAgent = GetComponent<NavMeshAgent>();
            }

            if (_navMeshAgent == null)
            {
                _navMeshAgent = gameObject.AddComponent<NavMeshAgent>();
            }

            _navMeshAgent.enabled = true;
            _navMeshAgent.speed = Mathf.Max(0.1f, stats.Speed);
            _navMeshAgent.acceleration = Mathf.Max(8f, stats.Speed * 4f);
            _navMeshAgent.angularSpeed = 720f;
            _navMeshAgent.stoppingDistance = Mathf.Max(0.05f, attackRange);
            _navMeshAgent.radius = Mathf.Max(0.2f, transform.localScale.x * 0.2f);
            _navMeshAgent.autoBraking = true;
            _navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            _navMeshAgent.avoidancePriority = Mathf.Clamp(avoidancePriority, 0, 99);
            _navMeshAgent.isStopped = false;
            _navMeshAgent.autoRepath = false;
            _hasDestination = false;
            _nextPathUpdateTime = 0f;
        }

        public bool CanUseNavMesh()
        {
            return _navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh;
        }

        public void MoveTo(Vector3 targetPosition)
        {
            if (!CanUseNavMesh())
            {
                return;
            }

            if (Time.time < _nextPathUpdateTime)
            {
                return;
            }

            if (_hasDestination && (_lastDestination - targetPosition).sqrMagnitude < 0.09f)
            {
                return;
            }

            if (_navMeshAgent.pathPending)
            {
                return;
            }

            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(targetPosition);
            _lastDestination = targetPosition;
            _hasDestination = true;
            _nextPathUpdateTime = Time.time + PathUpdateInterval;
        }

        public void StopMoving()
        {
            if (!CanUseNavMesh())
            {
                return;
            }

            _navMeshAgent.isStopped = true;
            _navMeshAgent.ResetPath();
            _hasDestination = false;
        }

        public void BeginDrag()
        {
            StopMoving();
        }

        public void EndDrag()
        {
            if (_navMeshAgent == null)
            {
                return;
            }

            if (_navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.Warp(transform.position);
                return;
            }

            if (NavMesh.SamplePosition(transform.position, out var hit, 2f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                if (_navMeshAgent.isOnNavMesh)
                {
                    _navMeshAgent.Warp(hit.position);
                }
            }
        }

        public void FaceTarget(Vector3 targetPosition)
        {
            var direction = targetPosition - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        public void PlayDeath()
        {
            StopMoving();
            SetHpBarVisible(false);
            gameObject.SetActive(false);
        }

        public void SetWorldPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void PlayMergeEffect(float scaleMultiplier, float duration)
        {
            _mergeEffectScale = Mathf.Max(1f, scaleMultiplier);
            _mergeEffectDuration = Mathf.Max(0.05f, duration);
            _mergeEffectTimer = 0f;
            _mergeEffectActive = true;
        }

        public void UpdateHp(float currentHp, float maxHp)
        {
            if (_hpBarView == null)
            {
                return;
            }

            var ratio = maxHp > 0f ? Mathf.Clamp01(currentHp / maxHp) : 0f;
            _hpBarView.SetValue(ratio);
        }

        private Color ResolveColor(UnitColor color)
        {
            if (visualConfig != null && visualConfig.TryGetColor(color, out var configuredColor))
            {
                return configuredColor;
            }

            return Color.white;
        }

        private void ApplyHpBarColors(ArmySide side)
        {
            if (visualConfig == null)
            {
                return;
            }

            if (_hpBarView != null && visualConfig.TryGetArmyHpBarColor(side, out var fillColor))
            {
                _hpBarView.SetColors(fillColor, visualConfig.HpBarBackgroundColor);
            }
        }

        private void LateUpdate()
        {
            if (_hpBarView == null || !_hpBarView.gameObject.activeInHierarchy)
            {
                return;
            }

            var camera = _hpOverlayCamera != null ? _hpOverlayCamera : Camera.main;
            if (camera == null)
            {
                return;
            }

            var worldPos = transform.position + Vector3.up * (1.1f + transform.localScale.y * 0.35f);
            var screenPos = camera.WorldToScreenPoint(worldPos);
            var visible = screenPos.z > 0f;
            _hpBarView.SetScreenPosition(screenPos, visible);

            if (_mergeEffectActive)
            {
                _mergeEffectTimer += Time.deltaTime;
                var t = Mathf.Clamp01(_mergeEffectTimer / _mergeEffectDuration);
                var pulse = Mathf.Sin(t * Mathf.PI);
                var factor = Mathf.Lerp(1f, _mergeEffectScale, pulse);
                transform.localScale = _baseScale * factor;
                if (t >= 1f)
                {
                    _mergeEffectActive = false;
                    transform.localScale = _baseScale;
                }
            }
        }

        private void OnDisable()
        {
            StopMoving();
            SetHpBarVisible(false);
        }

        private void OnDestroy()
        {
            if (_hpBarView != null)
            {
                Destroy(_hpBarView.gameObject);
            }
        }

        private void EnsureHpBarInstance()
        {
            if (_hpBarView != null)
            {
                return;
            }

            if (hpBarPrefab == null)
            {
                return;
            }

            var overlayRoot = _hpOverlayRoot;
            if (overlayRoot == null)
            {
                return;
            }

            _hpBarView = Instantiate(hpBarPrefab, overlayRoot);
            _hpBarView.gameObject.SetActive(false);
        }

        private void SetHpBarVisible(bool visible)
        {
            if (_hpBarView != null)
            {
                _hpBarView.gameObject.SetActive(visible);
            }
        }
    }
}
