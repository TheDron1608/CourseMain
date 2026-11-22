using VContainer.Unity;

namespace Demos.RuntimeScope
{
    internal class CubeSpawner : IInitializable
    {
        const float TARGET_V = 0.5f;

        private CubeFactory _factory;

        public CubeSpawner(CubeFactory factory)
        {
            _factory = factory;
        }

        public void Initialize()
        {
            _factory.Create(TARGET_V);
        }
    }
}
