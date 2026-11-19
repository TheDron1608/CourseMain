using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Demos.SceneScoping
{
    public sealed class NewMonoBehaviourScript : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            Debug.Log("conf");
        }
    }
}
