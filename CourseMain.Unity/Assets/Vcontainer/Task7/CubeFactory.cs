using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Demos.RuntimeScope
{
    internal sealed class CubeFactory
    {
        const string CUBE_PREFAB_PATH = "CubeColor";

        private IObjectResolver _resolver;

        public CubeFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public CubeColor Create(float v)
        {
            CubeColor result = _resolver.Instantiate(Resources.Load<CubeColor>(CUBE_PREFAB_PATH), Vector3.zero, Quaternion.identity);
            result.Setup(v);
            return result;
        }
    }
}
