using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace My.Breakout
{
    public class BlockInstaller : MonoInstaller
    {
        [SerializeField]
        private List<Transform> spawnRoots;

        [SerializeField]
        private List<GameObject> blockObjects;

        public override void InstallBindings()
        {
            //Debug.Log("BlockInstaller run");

            Container.Bind<List<Transform>>().WithId("SpawnRoots").FromInstance(spawnRoots).AsSingle();

            ////Factory
            var prefabDict = new Dictionary<BlockType, GameObject>
            {
                { BlockType.Cube, blockObjects[0] },
                { BlockType.Sphere, blockObjects[1] },
                { BlockType.Capsule, blockObjects[2] },
            };

            Container.Bind<BlockFactory>().AsSingle().WithArguments(prefabDict);
        }
    }
}