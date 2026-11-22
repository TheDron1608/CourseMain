using UnityEngine;
using VContainer.Unity;

namespace Demos.ScopeStacking
{
    public class ScopeObject
    {
        private static int _objectsCount = 0;

        public int Index { get; private set; }

        public ScopeObject()
        {
            _objectsCount++;
            Index = _objectsCount;
        }
    }
}