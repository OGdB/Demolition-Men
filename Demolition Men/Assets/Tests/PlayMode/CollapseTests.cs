using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Demolition.Tests
{
    /// <summary>
    /// How a building comes down: with nothing left under it it falls at once, never hanging in the
    /// air; on a badly damaged last support it creaks first, still standing, and then the support
    /// gives way by itself. A few seconds.
    /// </summary>
    public class CollapseTests
    {
        private GameObject _root;
        private int _creaks;

        [SetUp]
        public void SetUp()
        {
            _creaks = 0;
            DestructionEvents.Creaked += OnCreaked;
        }

        [TearDown]
        public void TearDown()
        {
            DestructionEvents.Creaked -= OnCreaked;
            Object.Destroy(_root);
        }

        private void OnCreaked(Vector3 position) => _creaks++;

        [UnityTest]
        public IEnumerator NothingLeftUnderIt_FallsAtOnce()
        {
            BuildingBlock[] blocks = Column(1 + StructureDefaults.GroanCells);
            yield return null; // the building's Start

            blocks[0].Shatter();
            Assert.AreEqual(0, _creaks);
            for (int i = 1; i < blocks.Length; i++)
                Assert.IsTrue(blocks[i].IsFalling, "nothing holds it, nothing hovers");
        }

        [UnityTest]
        public IEnumerator BadlyDamagedSupport_CreaksStanding_ThenGivesWay()
        {
            BuildingBlock[] blocks = Column(1 + StructureDefaults.GroanCells);
            yield return null;

            var building = _root.GetComponent<DestructibleBuilding>();
            float health = BlockMaterialInfo.DefaultHealth(BlockMaterial.Brick);
            blocks[0].TakeDamage(health * 0.3f);
            Assert.AreEqual(0, _creaks, "it still holds well enough");
            blocks[0].TakeDamage(health * 0.3f);
            Assert.AreEqual(1, _creaks);
            Assert.Greater(blocks[1].Stress, 0.9f, "what it holds shakes");

            yield return new WaitForSeconds(StructureDefaults.GroanSeconds * 0.7f);
            Assert.AreEqual(blocks.Length, building.StandingBlockCount, "still standing while it creaks");
            Assert.IsFalse(blocks[1].IsFalling);

            yield return new WaitForSeconds(StructureDefaults.GroanSeconds * 0.8f);
            Assert.AreEqual(0, building.StandingBlockCount);
            Assert.IsTrue(blocks[1].IsFalling || blocks[1].IsRubble);
            Assert.AreEqual(1, _creaks);
        }

        [UnityTest]
        public IEnumerator DamagedSupportUnderLittle_Holds()
        {
            BuildingBlock[] blocks = Column(StructureDefaults.GroanCells);
            yield return null;
            blocks[0].TakeDamage(BlockMaterialInfo.DefaultHealth(BlockMaterial.Brick) * 0.9f);
            yield return new WaitForSeconds(StructureDefaults.GroanSeconds * 1.5f);
            Assert.AreEqual(0, _creaks);
            Assert.AreEqual(blocks.Length, _root.GetComponent<DestructibleBuilding>().StandingBlockCount);
        }

        // Bricks on top of each other, the bottom one on the ground. No colliders: they fall freely.
        private BuildingBlock[] Column(int height)
        {
            _root = new GameObject("Column");
            var building = _root.AddComponent<DestructibleBuilding>();
            var blocks = new BuildingBlock[height];
            for (int i = 0; i < height; i++)
            {
                var go = new GameObject("Brick " + i);
                go.transform.SetParent(_root.transform, false);
                go.transform.localPosition = new Vector3(0f, i, 0f);
                blocks[i] = go.AddComponent<BuildingBlock>();
                var cell = new Vector2Int(0, i);
                blocks[i].Initialise(building, cell, BlockMaterial.Brick);
                building.RegisterBlock(blocks[i], cell, i == 0);
            }
            return blocks;
        }
    }
}
