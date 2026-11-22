using VContainer.Unity;

namespace Demos.RuntimeScope
{
    internal sealed class CubeIndex : IInitializable
    {
        public int Index = -1;

        public void Initialize()
        {
            Index = UnityEngine.Random.Range(0, 256);
        }
    }
}
