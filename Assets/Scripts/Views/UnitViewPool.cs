using System.Collections.Generic;
using UnityEngine;

namespace ArmyClash.Views
{
    public sealed class UnitViewPool
    {
        private readonly UnitView _prefab;
        private readonly Transform _inactiveRoot;
        private readonly Stack<UnitView> _available = new Stack<UnitView>();
        private readonly HashSet<UnitView> _rented = new HashSet<UnitView>();

        public UnitViewPool(UnitView prefab, Transform inactiveRoot)
        {
            _prefab = prefab;
            _inactiveRoot = inactiveRoot;
        }

        public void Prewarm(int count)
        {
            for (var i = _available.Count + _rented.Count; i < count; i++)
            {
                var created = Object.Instantiate(_prefab, _inactiveRoot);
                created.gameObject.SetActive(false);
                _available.Push(created);
            }
        }

        public UnitView Rent(Transform parent)
        {
            UnitView view;
            if (_available.Count > 0)
            {
                view = _available.Pop();
            }
            else
            {
                view = Object.Instantiate(_prefab, _inactiveRoot);
                view.gameObject.SetActive(false);
            }

            view.transform.SetParent(parent, true);
            _rented.Add(view);
            return view;
        }

        public void Release(UnitView view)
        {
            if (view == null || !_rented.Remove(view))
            {
                return;
            }

            view.gameObject.SetActive(false);
            view.transform.SetParent(_inactiveRoot, true);
            _available.Push(view);
        }

        public void ReleaseAll()
        {
            if (_rented.Count == 0)
            {
                return;
            }

            var rentedSnapshot = new List<UnitView>(_rented);
            for (var i = 0; i < rentedSnapshot.Count; i++)
            {
                Release(rentedSnapshot[i]);
            }
        }
    }
}
