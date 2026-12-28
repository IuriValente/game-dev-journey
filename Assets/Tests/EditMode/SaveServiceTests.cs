using System;
using System.Collections.Generic;
using NUnit.Framework;
using Aviao.Save;

namespace Aviao.Tests
{
    /// <summary>Disco falso, em memoria, para testar o salvamento sem tocar em arquivos.</summary>
    class MemoryFileStore : IFileStore
    {
        public readonly Dictionary<string, string> Files = new Dictionary<string, string>();
        public bool FailOnWrite;
        public bool Exists(string path) { return Files.ContainsKey(path); }
        public string ReadAllText(string path)
        {
            string t;
            if (!Files.TryGetValue(path, out t)) throw new System.IO.FileNotFoundException(path);
            return t;
        }
        public void WriteAllText(string path, string text)
        {
            if (FailOnWrite) throw new System.IO.IOException("disco cheio");
            Files[path] = text;
        }
        public void Copy(string src, string dst) { Files[dst] = Files[src]; }
        public void Replace(string src, string dst) { Files[dst] = Files[src]; Files.Remove(src); }
        public void Delete(string path) { Files.Remove(path); }
    }

    public class SaveServiceTests
    {
        const string Path = "save.json";
        MemoryFileStore _disk;

        [SetUp] public void SetUp() { _disk = new MemoryFileStore(); }

        SaveService New() { return new SaveService(_disk, Path); }

        [Test] public void LoadWithoutFileGivesNewData()
        {
            var s = New();
            var d = s.Load();
            Assert.AreEqual(LoadSource.NewData, s.LastLoadSource);
            Assert.AreEqual(SaveData.CurrentVersion, d.version);
            Assert.AreEqual(0, d.missions.Count);
            Assert.AreEqual(1f, d.settings.masterVolume);
        }

        [Test] public void SaveThenLoadRoundTrips()
        {
            var a = New();
            a.Load();
            a.Data.RecordResult("fase1", 8700, 2);
            a.Data.settings.masterVolume = 0.4f;
            a.Data.settings.qualityLevel = 1;
            a.Data.settings.fullscreen = false;
            a.Data.settings.gamepadDeadZone = 0.2f;
            a.Data.settings.sensitivity = 1.5f;
            Assert.IsTrue(a.Save());
            Assert.IsFalse(_disk.Exists(Path + ".tmp"), "temporario deve sumir");

            var b = New();
            b.Load();
            Assert.AreEqual(LoadSource.Main, b.LastLoadSource);
            Assert.AreEqual(8700, b.Data.Find("fase1").bestScore);
            Assert.AreEqual(2, b.Data.Find("fase1").bestStars);
            Assert.AreEqual(0.4f, b.Data.settings.masterVolume, 1e-5f);
            Assert.AreEqual(1, b.Data.settings.qualityLevel);
            Assert.IsFalse(b.Data.settings.fullscreen);
            Assert.AreEqual(0.2f, b.Data.settings.gamepadDeadZone, 1e-5f);
            Assert.AreEqual(1.5f, b.Data.settings.sensitivity, 1e-5f);
        }

        [Test] public void SecondSaveCreatesBackupOfPreviousValidFile()
        {
            var s = New(); s.Load();
            s.RecordResult("f", 5000, 1);
            Assert.IsFalse(_disk.Exists(Path + ".bak"));
            s.RecordResult("f", 9000, 3);
            Assert.IsTrue(_disk.Exists(Path + ".bak"));
        }

        [Test] public void OnlyBetterResultsAreSaved()
        {
            var s = New(); s.Load();
            Assert.IsTrue(s.RecordResult("f", 7000, 2));
            Assert.IsFalse(s.RecordResult("f", 6000, 1));
            Assert.AreEqual(7000, s.Data.Find("f").bestScore);
            Assert.IsTrue(s.RecordResult("f", 9100, 3));
            Assert.AreEqual(9100, s.Data.Find("f").bestScore);
            Assert.AreEqual(3, s.Data.Find("f").bestStars);
            Assert.AreEqual(1, s.Data.missions.Count);
        }

        [Test] public void CorruptMainRecoversFromBackup()
        {
            var s = New(); s.Load();
            s.RecordResult("f", 5000, 1);
            s.RecordResult("f", 9000, 3);              // main = 9000, bak = 5000
            _disk.Files[Path] = "{ lixo corrompido";
            var r = New();
            r.Load();
            Assert.AreEqual(LoadSource.Backup, r.LastLoadSource);
            Assert.AreEqual(5000, r.Data.Find("f").bestScore);
        }

        [Test] public void TamperedChecksumIsDetected()
        {
            var s = New(); s.Load();
            s.RecordResult("f", 5000, 1);
            s.RecordResult("f", 9000, 3);
            _disk.Files[Path] = _disk.Files[Path].Replace("9000", "9999");
            var r = New();
            r.Load();
            Assert.AreEqual(LoadSource.Backup, r.LastLoadSource);
        }

        [Test] public void BothCorruptGivesNewDataWithoutException()
        {
            _disk.Files[Path] = "xxx";
            _disk.Files[Path + ".bak"] = "{}";
            var s = New();
            SaveData d = null;
            Assert.DoesNotThrow(() => d = s.Load());
            Assert.AreEqual(LoadSource.NewData, s.LastLoadSource);
            Assert.AreEqual(0, d.missions.Count);
        }

        [Test] public void EmptyFileIsTreatedAsCorrupt()
        {
            _disk.Files[Path] = "";
            var s = New();
            Assert.DoesNotThrow(() => s.Load());
            Assert.AreEqual(LoadSource.NewData, s.LastLoadSource);
        }

        [Test] public void CorruptMainDoesNotOverwriteGoodBackupOnSave()
        {
            var s = New(); s.Load();
            s.RecordResult("f", 5000, 1);
            s.RecordResult("f", 9000, 3);
            string goodBackup = _disk.Files[Path + ".bak"];
            _disk.Files[Path] = "corrompido";
            var r = New(); r.Load();                     // vem do .bak
            Assert.IsTrue(r.Save());
            Assert.AreEqual(goodBackup, _disk.Files[Path + ".bak"]);
            var again = New(); again.Load();
            Assert.AreEqual(LoadSource.Main, again.LastLoadSource);
        }

        [Test] public void FailedWriteKeepsPreviousFileAndReturnsFalse()
        {
            var s = New(); s.Load();
            s.RecordResult("f", 5000, 1);
            string before = _disk.Files[Path];
            Assert.AreEqual("", s.LastSaveError);
            _disk.FailOnWrite = true;
            Assert.IsFalse(s.Save());
            Assert.AreEqual(before, _disk.Files[Path]);
            Assert.AreEqual("IOException", s.LastSaveError);
            Assert.IsTrue(s.RecordResult("f", 9999, 3), "recorde continua valendo em memoria");
            Assert.AreEqual("IOException", s.LastSaveError, "falha no disco fica visivel para quem chama");
            _disk.FailOnWrite = false;
            Assert.IsTrue(s.Save());
            Assert.AreEqual("", s.LastSaveError);
        }

        [Test] public void UnversionedFileIsMigratedToCurrentVersion()
        {
            // Monta um arquivo valido com version = 0 (sem versao).
            var payload = "{\"version\":0,\"missions\":[{\"missionId\":\"f\",\"bestScore\":100,\"bestStars\":0}],\"settings\":{}}";
            var env = "{\"envelopeVersion\":1,\"checksum\":\"" + SaveService.Sha256Hex(payload)
                + "\",\"payload\":\"" + payload.Replace("\"", "\\\"") + "\"}";
            _disk.Files[Path] = env;
            var s = New(); s.Load();
            Assert.AreEqual(LoadSource.Main, s.LastLoadSource);
            Assert.AreEqual(SaveData.CurrentVersion, s.Data.version);
            Assert.AreEqual(100, s.Data.Find("f").bestScore);
        }

        [Test] public void OutOfRangeValuesAreSanitized()
        {
            var d = new SaveData();
            d.settings.masterVolume = 7f; d.settings.qualityLevel = 9; d.settings.sensitivity = -1f;
            d.missions.Add(new MissionRecord { missionId = "a", bestScore = -5, bestStars = 9 });
            d.missions.Add(new MissionRecord { missionId = "" });
            d.Sanitize();
            Assert.AreEqual(1f, d.settings.masterVolume);
            Assert.AreEqual(2, d.settings.qualityLevel);
            Assert.AreEqual(0.25f, d.settings.sensitivity);
            Assert.AreEqual(1, d.missions.Count);
            Assert.AreEqual(0, d.missions[0].bestScore);
            Assert.AreEqual(3, d.missions[0].bestStars);
        }

        [Test] public void Sha256OfKnownText()
        {
            Assert.AreEqual("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad",
                SaveService.Sha256Hex("abc"));
        }

        [Test] public void ConstructorRejectsBadArguments()
        {
            Assert.Throws<ArgumentNullException>(() => new SaveService(null, Path));
            Assert.Throws<ArgumentException>(() => new SaveService(_disk, ""));
        }
    }
}
