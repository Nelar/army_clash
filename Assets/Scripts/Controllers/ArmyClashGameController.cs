using System.Collections.Generic;
using ArmyClash.Configs;
using ArmyClash.Core.Battle;
using ArmyClash.Core.Units;
using ArmyClash.Views;
using UnityEngine;

namespace ArmyClash.Controller
{
    public sealed class ArmyClashGameController : MonoBehaviour
    {
        [SerializeField] private BattleConfig battleConfig;
        [SerializeField] private UnitBalanceConfig unitBalanceConfig;
        [SerializeField] private Transform leftArmyRoot;
        [SerializeField] private Transform rightArmyRoot;
        [SerializeField] private UnitView unitViewPrefab;
        [SerializeField] private BattleUiView ui;

        private readonly System.Random _random = new System.Random();
        private readonly ArmyGeneratorService _armyGenerator = new ArmyGeneratorService();
        private BattleSimulationService _battleSimulation;
        private ArmySpawnerService _armySpawner;
        private UnitViewPool _unitViewPool;
        private UnitStatsCalculator _unitStatsCalculator;
        private ArmyTemplate _leftArmyTemplate;
        private ArmyTemplate _rightArmyTemplate;
        private readonly List<CombatUnit> _leftUnits = new List<CombatUnit>(40);
        private readonly List<CombatUnit> _rightUnits = new List<CombatUnit>(40);
        private bool _canMergeUnits;
        private ArmyMergeController _armyMergeController;

        private void Awake()
        {
            Application.targetFrameRate = 60;

            _battleSimulation = new BattleSimulationService(battleConfig.AttackRange);
            UnitView.ConfigureHpOverlay(ui.GetHpBarsRoot(), Camera.main);
            _unitViewPool = new UnitViewPool(unitViewPrefab, transform);
            _unitViewPool.Prewarm(battleConfig.PrewarmPoolCount);
            _unitStatsCalculator = new UnitStatsCalculator(unitBalanceConfig);
            _armySpawner = new ArmySpawnerService(leftArmyRoot, rightArmyRoot, _unitViewPool, _unitStatsCalculator, battleConfig.AttackRange);
            _armyMergeController = new ArmyMergeController(battleConfig, _unitStatsCalculator, _armySpawner, Camera.main);
            ui.RandomizeClicked += OnRandomizeArmiesClicked;
            ui.StartBattleClicked += OnStartBattleClicked;
            ui.ReturnToMenuClicked += OnReturnToMenuClicked;
            PrepareMenu();
        }

        private void Update()
        {
            if (_battleSimulation == null || !_battleSimulation.IsRunning)
            {
                if (_canMergeUnits)
                {
                    _armyMergeController.HandleInput();
                }
                return;
            }

            _battleSimulation.Tick(Time.deltaTime);

            if (_battleSimulation.IsRunning)
            {
                return;
            }

            _canMergeUnits = false;
            ui.SetFinishState();
        }

        private void OnDestroy()
        {
            if (ui == null) return;

            ui.RandomizeClicked -= OnRandomizeArmiesClicked;
            ui.StartBattleClicked -= OnStartBattleClicked;
            ui.ReturnToMenuClicked -= OnReturnToMenuClicked;            
        }

        private void OnRandomizeArmiesClicked()
        {
            if (_battleSimulation.IsRunning)
            {
                return;
            }

            GenerateArmies();
            SpawnArmies();
            UpdateMergeContext();
        }

        private void OnStartBattleClicked()
        {
            if (_battleSimulation.IsRunning)
            {
                return;
            }

            if (_leftArmyTemplate == null || _rightArmyTemplate == null)
            {
                GenerateArmies();
                SpawnArmies();
            }

            _battleSimulation.Initialize(_leftUnits, _rightUnits);
            _canMergeUnits = false;
            ui.SetBattleState();
        }

        private void OnReturnToMenuClicked()
        {
            PrepareMenu();
        }

        private void PrepareMenu()
        {
            _battleSimulation.Stop();
            GenerateArmies();
            SpawnArmies();
            UpdateMergeContext();
            _canMergeUnits = true;
            ui.SetMenuState();
        }

        private void GenerateArmies()
        {
            _leftArmyTemplate = _armyGenerator.Generate(ArmySide.Left, battleConfig.ArmySize, _random);
            _rightArmyTemplate = _armyGenerator.Generate(ArmySide.Right, battleConfig.ArmySize, _random);
        }

        private void SpawnArmies()
        {
            _armySpawner.ResetAll();
            _leftUnits.Clear();
            _rightUnits.Clear();
            _leftUnits.AddRange(_armySpawner.SpawnArmy(_leftArmyTemplate, leftArmyRoot.position, battleConfig.UnitSpacingX, battleConfig.UnitSpacingZ));
            _rightUnits.AddRange(_armySpawner.SpawnArmy(_rightArmyTemplate, rightArmyRoot.position, battleConfig.UnitSpacingX, battleConfig.UnitSpacingZ));
        }

        private void UpdateMergeContext()
        {
            _armyMergeController.SetContext(_leftUnits, _rightUnits, _leftArmyTemplate, _rightArmyTemplate);
        }
    }
}
