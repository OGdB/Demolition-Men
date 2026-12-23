using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Demolition.Tests
{
    /// <summary>
    /// What a collapse does with the blocks it cuts loose: a big part counts as gone at once but
    /// creaks in place first (time to get out from under it), a few bricks drop at once. A few seconds.
    /// </summary>
    public class CollapseTests
    {
        private GameObject _root;
        private int _collapsed, _fell;

        [SetUp]
        public void SetUp()
        {
            _collapsed = _fell = 0;
            DestructionEvents.Collapsed += OnCollapsed;
            DestructionEvents.Fell += OnFell;
        }

        [TearDown]
        public void TearDown()
        {
            DestructionEvents.Collapsed -= OnCollapsed;
            DestructionEvents.Fell -= OnFell;
            Object.Destroy(_root);
        }

        private void OnCollapsed(CollapseInfo info) => _collapsed += info.Cells.Count;

        private void OnFell(CollapseInfo info) => _fell += info.Cells.Count;

        [UnityTest]
        public IEnumerator BigCollapse_CountsAtOnce_CreaksThenFalls()
        {
            BuildingBlock[] blocks = Column(1 + StructureDefaults.GroanCells);
            yield return null; // the building's Start

            var building = _root.GetComponent<DestructibleBuilding>();
            blocks[0].Shatter();
            Assert.AreEqual(0, building.StandingBlockCount, "the rules count it as down");
            Assert.AreEqual(StructureDefaults.GroanCells, _collapsed);
            Assert.AreEqual(0, _fell);

            float y = blocks[1].transform.position.y;
            yield return new WaitForSeconds(StructureDefaults.GroanSeconds * 0.7f);
            Assert.IsTrue(blocks[1].IsGroaning && blocks[1].IsFalling);
            Assert.AreEqual(y, blocks[1].transform.position.y, 1e-3f, "it hangs on while it creaks");

            blocks[2].Shove(Vector2.right);
            Assert.IsFalse(blocks[2].IsGroaning, "a blast knocks a block loose early");

            yield return new WaitForSeconds(StructureDefaults.GroanSeconds * 0.8f);
            Assert.AreEqual(StructureDefaults.GroanCells, _fell);
            Assert.IsFalse(blocks[1].IsGroaning);
            Assert.Less(blocks[1].transform.position.y, y - 0.3f, "then it comes down");
        }

        [UnityTest]
        public IEnumerator FewBricks_FallAtOnce()
        {
            BuildingBlock[] blocks = Column(StructureDefaults.GroanCells);
            yield return null;
            blocks[0].Shatter();
            Assert.IsTrue(blocks[1].IsFalling);
            Assert.IsFalse(blocks[1].IsGroaning);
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
