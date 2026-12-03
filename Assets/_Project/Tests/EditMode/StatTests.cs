using Game.Core.Stats;
using NUnit.Framework;

namespace Game.Tests
{
    public class StatTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void Value_WithoutModifiers_EqualsBase()
        {
            var stat = new Stat(10f);
            Assert.AreEqual(10f, stat.Value, Tolerance);
        }

        [Test]
        public void AddModifiers_AreSummed()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(5f, StatModifierType.Add, null));
            stat.AddModifier(new StatModifier(-2f, StatModifierType.Add, null));

            Assert.AreEqual(13f, stat.Value, Tolerance);
        }

        [Test]
        public void MultiplyModifiers_AreMultiplied()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(2f, StatModifierType.Multiply, null));
            stat.AddModifier(new StatModifier(1.5f, StatModifierType.Multiply, null));

            Assert.AreEqual(30f, stat.Value, Tolerance);
        }

        [Test]
        public void AddsApplyBeforeMultipliers_RegardlessOfInsertionOrder()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(2f, StatModifierType.Multiply, null));
            stat.AddModifier(new StatModifier(5f, StatModifierType.Add, null));

            Assert.AreEqual(30f, stat.Value, Tolerance);
        }

        [Test]
        public void RemoveModifier_RemovesThatExactModifier()
        {
            var stat = new Stat(10f);
            var bonus = new StatModifier(5f, StatModifierType.Add, null);
            var sameValueOtherBonus = new StatModifier(5f, StatModifierType.Add, null);
            stat.AddModifier(bonus);
            stat.AddModifier(sameValueOtherBonus);

            Assert.IsTrue(stat.RemoveModifier(bonus));
            Assert.AreEqual(1, stat.ModifierCount);
            Assert.AreEqual(15f, stat.Value, Tolerance);
        }

        [Test]
        public void RemoveModifier_NotPresent_ReturnsFalse()
        {
            var stat = new Stat(10f);
            Assert.IsFalse(stat.RemoveModifier(new StatModifier(5f, StatModifierType.Add, null)));
        }

        [Test]
        public void RemoveAllFromSource_RemovesOnlyThatSource()
        {
            var stat = new Stat(10f);
            var upgradeA = new object();
            var upgradeB = new object();
            stat.AddModifier(new StatModifier(5f, StatModifierType.Add, upgradeA));
            stat.AddModifier(new StatModifier(2f, StatModifierType.Multiply, upgradeA));
            stat.AddModifier(new StatModifier(1f, StatModifierType.Add, upgradeB));

            int removed = stat.RemoveAllFromSource(upgradeA);

            Assert.AreEqual(2, removed);
            Assert.AreEqual(11f, stat.Value, Tolerance);
        }

        [Test]
        public void Value_RecalculatesAfterBaseChanges()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(2f, StatModifierType.Multiply, null));
            Assert.AreEqual(20f, stat.Value, Tolerance);

            stat.BaseValue = 4f;

            Assert.AreEqual(8f, stat.Value, Tolerance);
        }

        [Test]
        public void Value_RecalculatesAfterModifierChanges()
        {
            var stat = new Stat(10f);
            Assert.AreEqual(10f, stat.Value, Tolerance);

            var bonus = new StatModifier(5f, StatModifierType.Add, null);
            stat.AddModifier(bonus);
            Assert.AreEqual(15f, stat.Value, Tolerance);

            stat.RemoveModifier(bonus);
            Assert.AreEqual(10f, stat.Value, Tolerance);
        }
    }
}
