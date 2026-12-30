// GARbro <-> KrkrXP3 文件管理器的小型桥接程序。
//
// 只调用 GARbro 的 GameRes / ArcFormats 引擎，不启动它的 WPF 界面。
// 输出为 UTF-8 的制表符分隔文本，路径用 Base64 编码，方便 Python 侧无歧义解析。
//
// 用法：
//   garbro_bridge.exe schemes
//   garbro_bridge.exe suggest <archive.xp3>
//   garbro_bridge.exe list <archive.xp3> <scheme>
//   garbro_bridge.exe extract <archive.xp3> <outdir> <scheme> [entries-file]
//
// <scheme> 是 GARbro 的“游戏标题”（如 Koi ga Saku Koro Sakura Doki）。
// 找不到 GARbro 时，用 --engine <GARbro 目录> 或环境变量 GARBRO_DIR 指定。

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace GarbroBridge
{
    internal static class Program
    {
        private static string EngineDir = "";
        private static string RequestedScheme = "";
        private static string HandlerScheme = "";

        private static int Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = new UTF8Encoding(false);
                List<string> a = args.ToList();
                int ei = a.IndexOf("--engine");
                if (ei >= 0)
                {
                    if (ei + 1 >= a.Count) { Fail("--engine 后缺少目录"); return 2; }
                    EngineDir = a[ei + 1];
                    a.RemoveRange(ei, 2);
                }
                if (a.Count == 0) { Usage(); return 2; }
                EngineDir = ResolveEngineDir(EngineDir);
                if (EngineDir.Length == 0)
                {
                    Console.WriteLine("ERROR\t找不到 GARbro 引擎目录（GameRes.dll / ArcFormats.dll / GameData\\Formats.dat）");
                    return 2;
                }
                Directory.SetCurrentDirectory(EngineDir);
                AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
                return Run(a);
            }
            catch (Exception ex)
            {
                Fail(ex);
                return 2;
            }
        }

        private static void Usage()
        {
            Console.WriteLine("garbro_bridge.exe schemes");
            Console.WriteLine("garbro_bridge.exe suggest <archive>");
            Console.WriteLine("garbro_bridge.exe list <archive> <scheme>");
            Console.WriteLine("garbro_bridge.exe extract <archive> <outdir> <scheme> [entries-file]");
            Console.WriteLine("可选：--engine <GARbro 目录>，或环境变量 GARBRO_DIR");
        }

        private static void Fail(string message)
        {
            Console.WriteLine("ERROR\t" + Clean(message));
        }

        private static void Fail(Exception ex)
        {
            Exception e = ex;
            while (e.InnerException != null) e = e.InnerException;
            Fail(e.GetType().Name + ": " + e.Message);
        }

        private static string ResolveEngineDir(string explicitDir)
        {
            string env = Environment.GetEnvironmentVariable("GARBRO_DIR");
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new[] {
                explicitDir,
                env,
                Path.Combine(baseDir, "GARbro"),
                Path.GetFullPath(Path.Combine(baseDir, "..", "GARbro")),
                Path.Combine(Directory.GetCurrentDirectory(), "GARbro"),
            };
            foreach (string c in candidates)
            {
                if (string.IsNullOrWhiteSpace(c)) continue;
                string d;
                try { d = Path.GetFullPath(c); } catch { continue; }
                if (File.Exists(Path.Combine(d, "GameRes.dll"))
                    && File.Exists(Path.Combine(d, "ArcFormats.dll"))
                    && File.Exists(Path.Combine(d, "GameData", "Formats.dat")))
                    return d;
            }
            return "";
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            try
            {
                AssemblyName an = new AssemblyName(args.Name);
                string p = Path.Combine(EngineDir, an.Name + ".dll");
                if (File.Exists(p)) return Assembly.LoadFrom(p);
                p = Path.Combine(EngineDir, an.Name + ".exe");
                if (File.Exists(p)) return Assembly.LoadFrom(p);
            }
            catch { }
            return null;
        }

        private static string Clean(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
        }

        private static string B64(string s)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
        }

        private static string NormPath(string name)
        {
            return (name ?? "").Replace('\\', '/').TrimStart('/');
        }

        // ---- everything below uses GameRes types; keep it in a separate method
        // ---- so the AssemblyResolve hook is installed before the JIT resolves them.
        private static int Run(List<string> a)
        {
            string cmd = a[0].ToLowerInvariant();
            if (cmd == "schemes") return ListSchemes();
            if (cmd == "suggest")
            {
                if (a.Count < 2) { Usage(); return 2; }
                return Suggest(a[1]);
            }
            if (cmd == "list")
            {
                if (a.Count < 3) { Usage(); return 2; }
                return List(a[1], a[2]);
            }
            if (cmd == "extract")
            {
                if (a.Count < 4) { Usage(); return 2; }
                return Extract(a[1], a[2], a[3], a.Count > 4 ? a[4] : null);
            }
            Usage();
            return 2;
        }

        private static void LoadGameData()
        {
            using (var s = File.OpenRead(Path.Combine(EngineDir, "GameData", "Formats.dat")))
            {
                GameRes.FormatCatalog.Instance.DeserializeScheme(s);
            }
        }

        private static int ListSchemes()
        {
            using (var s = File.OpenRead(Path.Combine(EngineDir, "GameData", "Formats.dat")))
                GameRes.FormatCatalog.Instance.DeserializeScheme(s);
            var known = GameRes.Formats.KiriKiri.Xp3Opener.KnownSchemes;
            var noCrypt = GameRes.Formats.KiriKiri.Xp3Opener.NoCryptTitles;
            var rows = new List<KeyValuePair<string, string>>();
            foreach (var kv in known)
                rows.Add(new KeyValuePair<string, string>(kv.Key, kv.Value == null ? "null" : kv.Value.GetType().Name));
            int nNoCrypt = 0;
            foreach (var t in noCrypt)
            {
                if (!known.ContainsKey(t))
                {
                    rows.Add(new KeyValuePair<string, string>(t, "NoCryptAlgorithm"));
                    nNoCrypt++;
                }
            }
            rows.Sort((x, y) => string.Compare(x.Key, y.Key, StringComparison.OrdinalIgnoreCase));
            var types = new HashSet<string>();
            foreach (var r in rows) types.Add(r.Value);
            foreach (var r in rows)
                Console.WriteLine("SCHEME\t" + Clean(r.Key) + "\t" + Clean(r.Value));
            Console.WriteLine("COUNT\t" + known.Count + "\t" + nNoCrypt + "\t" + types.Count);
            return 0;
        }

        private static int Suggest(string archive)
        {
            using (var s = File.OpenRead(Path.Combine(EngineDir, "GameData", "Formats.dat")))
                GameRes.FormatCatalog.Instance.DeserializeScheme(s);
            string full = Path.GetFullPath(archive);
            string title = GameRes.FormatCatalog.Instance.LookupGame(full);
            if (string.IsNullOrEmpty(title))
                title = GameRes.FormatCatalog.Instance.LookupGame(full, @"..\*.exe");
            if (string.IsNullOrEmpty(title))
            {
                Console.WriteLine("NONE");
                return 0;
            }
            var known = GameRes.Formats.KiriKiri.Xp3Opener.KnownSchemes;
            var noCrypt = GameRes.Formats.KiriKiri.Xp3Opener.NoCryptTitles;
            string type = "";
            if (known.ContainsKey(title)) type = known[title] == null ? "null" : known[title].GetType().Name;
            else if (noCrypt.Contains(title)) type = "NoCryptAlgorithm";
            Console.WriteLine("SUGGEST\t" + Clean(title) + "\t" + Clean(type));
            return 0;
        }

        private static void OnParametersRequest(object sender, GameRes.ParametersRequestEventArgs e)
        {
            e.InputResult = true;
            var opt = new GameRes.Formats.KiriKiri.Xp3Options();
            opt.Scheme = GameRes.Formats.KiriKiri.Xp3Opener.GetScheme(RequestedScheme);
            e.Options = opt;
            HandlerScheme = RequestedScheme;
        }

        private static GameRes.ArcFile OpenArchive(string archive, string scheme)
        {
            LoadGameData();
            RequestedScheme = scheme ?? "";
            HandlerScheme = "";
            var known = GameRes.Formats.KiriKiri.Xp3Opener.KnownSchemes;
            var noCrypt = GameRes.Formats.KiriKiri.Xp3Opener.NoCryptTitles;
            if (RequestedScheme.Length > 0 && !known.ContainsKey(RequestedScheme) && !noCrypt.Contains(RequestedScheme))
                throw new ArgumentException("未知的 GARbro 加密方案: " + RequestedScheme);
            GameRes.FormatCatalog.Instance.ParametersRequest += OnParametersRequest;
            if (!File.Exists(archive)) throw new FileNotFoundException("找不到归档", archive);
            GameRes.VFS.ChDir(archive);
            var fs = GameRes.VFS.Top as GameRes.ArchiveFileSystem;
            if (fs == null || fs.Source == null) throw new InvalidDataException("GARbro 未能识别这个归档");
            return fs.Source;
        }

        private static int List(string archive, string scheme)
        {
            var arc = OpenArchive(archive, scheme);
            var entries = arc.Dir.OrderBy(e => e.Offset).ToList();
            long totalU = 0, totalC = 0;
            int nEnc = 0;
            foreach (var e in entries)
            {
                var pe = e as GameRes.PackedEntry;
                long u = pe != null ? pe.UnpackedSize : e.Size;
                long c = e.Size;
                bool enc = (e is GameRes.Formats.KiriKiri.Xp3Entry) && ((GameRes.Formats.KiriKiri.Xp3Entry)e).IsEncrypted;
                totalU += u; totalC += c; if (enc) nEnc++;
            }
            Console.WriteLine("INFO\t" + Clean(HandlerScheme.Length > 0 ? HandlerScheme : "auto") + "\t" + entries.Count + "\t" + totalU + "\t" + totalC + "\t" + nEnc);
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                var pe = e as GameRes.PackedEntry;
                long u = pe != null ? pe.UnpackedSize : e.Size;
                long c = e.Size;
                bool enc = (e is GameRes.Formats.KiriKiri.Xp3Entry) && ((GameRes.Formats.KiriKiri.Xp3Entry)e).IsEncrypted;
                Console.WriteLine("ENTRY\t" + i + "\t" + u + "\t" + c + "\t" + (enc ? "1" : "0") + "\t" + B64(NormPath(e.Name)));
            }
            Console.WriteLine("RESULT\t" + entries.Count);
            return 0;
        }

        // Returns a safe relative path using '/' separators, or null if the entry name is unsafe.
        private static string SafeRelative(string name)
        {
            string p = NormPath(name);
            if (p.Length == 0) return null;
            if (p.StartsWith("/") || Path.IsPathRooted(p) || p.Contains(":")) return null;
            var parts = p.Split('/');
            foreach (string part in parts)
            {
                if (part.Length == 0 || part == "." || part == "..") return null;
                if (part.Length > 240) return null;
                if (part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
            }
            return string.Join("/", parts);
        }

        private static int Extract(string archive, string outDir, string scheme, string entriesFile)
        {
            var arc = OpenArchive(archive, scheme);
            var entries = arc.Dir.OrderBy(e => e.Offset).ToList();
            HashSet<string> wanted = null;
            if (!string.IsNullOrEmpty(entriesFile))
            {
                wanted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string line in File.ReadAllLines(entriesFile, Encoding.UTF8))
                {
                    string t = line.TrimEnd('\r', '\n');
                    if (t.Length > 0) wanted.Add(NormPath(t));
                }
            }
            Directory.CreateDirectory(outDir);
            string outRoot = Path.GetFullPath(outDir);
            int ok = 0, failed = 0, skipped = 0;
            long bytes = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                string name = NormPath(e.Name);
                if (wanted != null && !wanted.Contains(name)) continue;
                string rel = SafeRelative(name);
                if (rel == null)
                {
                    skipped++;
                    Console.WriteLine("SKIP\t" + i + "\t" + B64(name) + "\t不安全的归档路径");
                    continue;
                }
                string dest = Path.Combine(outRoot, rel.Replace('/', Path.DirectorySeparatorChar));
                try
                {
                    string parent = Path.GetDirectoryName(dest);
                    if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
                    using (Stream input = arc.OpenEntry(e))
                    using (var output = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        byte[] buf = new byte[131072];
                        int n;
                        while ((n = input.Read(buf, 0, buf.Length)) > 0)
                        {
                            output.Write(buf, 0, n);
                            bytes += n;
                        }
                    }
                    ok++;
                    Console.WriteLine("EXTRACT\t" + i + "\t" + B64(rel) + "\t" + new FileInfo(dest).Length);
                }
                catch (Exception ex)
                {
                    failed++;
                    Exception inn = ex;
                    while (inn.InnerException != null) inn = inn.InnerException;
                    Console.WriteLine("ERROR\t" + i + "\t" + B64(name) + "\t" + Clean(inn.GetType().Name + ": " + inn.Message));
                }
            }
            if (wanted != null)
            {
                HashSet<string> got = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var e in entries) got.Add(NormPath(e.Name));
                foreach (string w in wanted) if (!got.Contains(w)) Console.WriteLine("MISSING\t" + B64(w));
            }
            Console.WriteLine("RESULT\t" + ok + "\t" + failed + "\t" + skipped + "\t" + bytes);
            return failed > 0 ? 1 : 0;
        }
    }
}
