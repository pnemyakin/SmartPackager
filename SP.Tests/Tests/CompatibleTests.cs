using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SmartPackager.Compatible;
using SP.Tests.DataClasses;

namespace SP.Tests.Tests
{
    [TestClass]
    public class CompatibleTests
    {
        // ── RoundTrip (полная совместимость) ──────────────────────────────────

        [TestMethod]
        public void RoundTrip_SameVersion_Class()
        {
            var packer = Packager.Create<PlayerV1>();
            var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 100.0f };
            byte[] bytes = packer.PackUP_Compatible(original);

            var report = packer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);
            Assert.IsTrue(report.CanUnpack);
            Assert.AreEqual(0, report.Warnings.Count);

            packer.UnPack_Compatible(bytes, 0, out PlayerV1 result);
            Assert.AreEqual("Alex", result.Name);
            Assert.AreEqual(5, result.Level);
            Assert.AreEqual(100.0f, result.HP);
        }

        [TestMethod]
        public void RoundTrip_SameVersion_Struct()
        {
            var packer = Packager.Create<Vec2>();
            var original = new Vec2 { X = 1.5f, Y = 2.5f };
            byte[] bytes = packer.PackUP_Compatible(original);

            var report = packer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

            packer.UnPack_Compatible(bytes, 0, out Vec2 result);
            Assert.AreEqual(1.5f, result.X);
            Assert.AreEqual(2.5f, result.Y);
        }

        // ── Миграция: добавлено поле ──────────────────────────────────────────

        [TestMethod]
        public void FieldAdded_NewField_GetsDefault()
        {
            var packerV1 = Packager.Create<PlayerV1>();
            var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 80.0f };
            byte[] bytes = packerV1.PackUP_Compatible(original);

            var packerV2 = Packager.Create<PlayerV2>();
            var report = packerV2.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
            Assert.IsTrue(report.CanUnpack);
            Assert.IsTrue(report.Warnings.Any(w => w.Reason == WarningReason.FieldAdded));

            packerV2.UnPack_Compatible(bytes, 0, out PlayerV2 result);
            Assert.AreEqual("Alex", result.Name);
            Assert.AreEqual(5, result.Level);
            Assert.AreEqual(80.0f, result.Health);
            // Mana — новое поле, должно получить default = 100 из [DefaultWhenMissing]
            Assert.AreEqual(100.0f, result.Mana);
        }

        // ── Миграция: переименовано поле ──────────────────────────────────────

        [TestMethod]
        public void FieldRenamed_FindsViaFormerlyNamed()
        {
            var packerV1 = Packager.Create<PlayerV1>();
            var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 75.0f };
            byte[] bytes = packerV1.PackUP_Compatible(original);

            var packerV2 = Packager.Create<PlayerV2>();
            packerV2.UnPack_Compatible(bytes, 0, out PlayerV2 result);
            Assert.AreEqual(75.0f, result.Health);
        }

        // ── Миграция: изменён тип поля (автоконвертация) ──────────────────────

        [TestMethod]
        public void TypeChanged_AutoConvert_IntToLong()
        {
            var packerV2 = Packager.Create<PlayerV2>();
            var original = new PlayerV2 { Name = "Alex", Level = 5, Health = 80.0f };
            byte[] bytes = packerV2.PackUP_Compatible(original);

            var packerV3 = Packager.Create<PlayerV3>();
            var report = packerV3.CheckCompatibility(bytes);
            // Level→Experience (int→long) через [FormerlyNamed]
            Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
        }

        // ── Критическое поле → несовместимость ────────────────────────────────

        [TestMethod]
        public void CriticalField_Missing_BecomesIncompatible()
        {
            var packerV1 = Packager.Create<PlayerV1>();
            var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 80.0f };
            byte[] bytes = packerV1.PackUP_Compatible(original);

            var packerV4 = Packager.Create<PlayerV4>();
            var report = packerV4.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Incompatible, report.Status);
            Assert.IsFalse(report.CanUnpack);
            Assert.IsTrue(report.Errors.Any(e => e.Reason == WarningReason.CriticalFieldUnavailable));

            Assert.ThrowsException<IncompatibleDataException>(() =>
                packerV4.UnPack_Compatible(bytes, 0, out _));
        }

        // ── Битые данные ──────────────────────────────────────────────────────

        [TestMethod]
        public void InvalidData_WrongSignature_Throws()
        {
            byte[] garbage = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 };
            var packer = Packager.Create<PlayerV1>();
            Assert.ThrowsException<FormatException>(() => packer.CheckCompatibility(garbage));
        }

        // ── Примитивные типы ──────────────────────────────────────────────────

        [TestMethod]
        public void RoundTrip_String_Compatible()
        {
            var packer = Packager.Create<string>();
            var original = "Hello, SmartPackager!";
            byte[] bytes = packer.PackUP_Compatible(original);

            var report = packer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

            packer.UnPack_Compatible(bytes, 0, out string result);
            Assert.AreEqual(original, result);
        }

        [TestMethod]
        public void RoundTrip_Int_Compatible()
        {
            var packer = Packager.Create<int>();
            byte[] bytes = packer.PackUP_Compatible(42);

            var report = packer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

            packer.UnPack_Compatible(bytes, 0, out int result);
            Assert.AreEqual(42, result);
        }

        [TestMethod]
        public void RoundTrip_NullString_Compatible()
        {
            var packer = Packager.Create<string>();
            byte[] bytes = packer.PackUP_Compatible(null!);
            packer.UnPack_Compatible(bytes, 0, out string result);
            Assert.IsNull(result);
        }

        // ── Вложенные типы (рекурсивная схема) ────────────────────────────────

        [TestMethod]
        public void NestedType_RoundTrip_Works()
        {
            var packer = Packager.Create<OuterClassV1>();
            var original = new OuterClassV1
            {
                Id = 1,
                Inner = new SimpleClass { Id = 10, Name = "Inner", Value = 3.14f }
            };
            byte[] bytes = packer.PackUP_Compatible(original);

            var report = packer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);
            // Схема должна содержать 2 типа: OuterClassV1 + SimpleClass
            Assert.AreEqual(2, report.Schema.Length);

            packer.UnPack_Compatible(bytes, 0, out OuterClassV1 result);
            Assert.AreEqual(1, result.Id);
            Assert.IsNotNull(result.Inner);
            Assert.AreEqual(10, result.Inner.Id);
            Assert.AreEqual("Inner", result.Inner.Name);
            Assert.AreEqual(3.14f, result.Inner.Value);
        }

        [TestMethod]
        public void NestedType_NewFieldAdded_GetsDefault()
        {
            // V1 → V2: добавляется поле Extra в OuterClass
            var packerV1 = Packager.Create<OuterClassV1>();
            var original = new OuterClassV1
            {
                Id = 5,
                Inner = new SimpleClass { Id = 99, Name = "Test", Value = 1.0f }
            };
            byte[] bytes = packerV1.PackUP_Compatible(original);

            var packerV2 = Packager.Create<OuterClassV2>();
            var report = packerV2.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
            Assert.IsTrue(report.Warnings.Any(w => w.Reason == WarningReason.FieldAdded));

            packerV2.UnPack_Compatible(bytes, 0, out OuterClassV2 result);
            Assert.AreEqual(5, result.Id);
            Assert.IsNotNull(result.Inner);
            Assert.AreEqual(99, result.Inner.Id);
            Assert.AreEqual("Test", result.Inner.Name);
            Assert.AreEqual(42.0f, result.Extra); // default из [DefaultWhenMissing]
        }

        [TestMethod]
        public void NestedType_NullInner_Works()
        {
            var packer = Packager.Create<OuterClassV1>();
            var original = new OuterClassV1 { Id = 7, Inner = null };
            byte[] bytes = packer.PackUP_Compatible(original);
            packer.UnPack_Compatible(bytes, 0, out OuterClassV1 result);
            Assert.AreEqual(7, result.Id);
            Assert.IsNull(result.Inner);
        }

        // ── Самоссылающиеся типы ──────────────────────────────────────────────

        [TestMethod]
        public void SelfRef_RoundTrip_Works()
        {
            var packer = Packager.Create<SelfRefNode>();
            var original = new SelfRefNode { Value = 1, Next = new SelfRefNode { Value = 2, Next = null } };
            byte[] bytes = packer.PackUP_Compatible(original);

            var report = packer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

            packer.UnPack_Compatible(bytes, 0, out SelfRefNode result);
            Assert.AreEqual(1, result.Value);
            Assert.IsNotNull(result.Next);
            Assert.AreEqual(2, result.Next.Value);
            Assert.IsNull(result.Next.Next);
        }

        [TestMethod]
        public void SelfRef_Cycle_Works()
        {
            var packer = Packager.Create<SelfRefNode>();
            var node = new SelfRefNode { Value = 1 };
            node.Next = node; // цикл на себя

            byte[] bytes = packer.PackUP_Compatible(node);
            packer.UnPack_Compatible(bytes, 0, out SelfRefNode result);
            Assert.AreEqual(1, result.Value);
            Assert.AreSame(result, result.Next); // ссылка сохранилась
        }

        // ── Критическое вложенное поле ───────────────────────────────────────

        [TestMethod]
        public void CriticalNestedField_Missing_BecomesIncompatible()
        {
            // Пакуем без критического поля
            var packerStr = Packager.Create<string>();
            byte[] bytes = packerStr.PackUP_Compatible("test");

            // Пытаемся читать как ContainerWithCritical, где Data — критическое
            // (не будет найдено в метаданных, т.к. тип другой)
            var packerContainer = Packager.Create<ContainerWithCritical>();
            var report = packerContainer.CheckCompatibility(bytes);
            Assert.AreEqual(CompatibilityStatus.Incompatible, report.Status);
        }
    }
}
