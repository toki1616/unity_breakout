using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace My.Breakout
{
    public class BlockFactory
    {
        private readonly Dictionary<BlockType, GameObject> _blockPrefabs;
        private readonly List<Transform> _spawnRoots;
        private readonly DiContainer _container;

        public BlockFactory
        (
            Dictionary<BlockType, GameObject> blockPrefabs,
            List<Transform> spawnRoots,
            DiContainer container
        )
        {
            _blockPrefabs = blockPrefabs;
            _spawnRoots = spawnRoots;
            _container = container;
        }

        public GameObject Create(BlockType type, Vector3 position)
        {
            if (!_blockPrefabs.ContainsKey(type))
            {
                Debug.LogError($"BlockType {type} ‚É‘Î‰ž‚·‚éƒvƒŒƒnƒu‚ª‚ ‚è‚Ü‚¹‚ñ");
                return null;
            }

            var prefab = _blockPrefabs[type];
            return _container.InstantiatePrefab(prefab, position, Quaternion.identity, _spawnRoots[0]);
        }
    }
}