// CleanMaster 原生版 —— 不依赖 PowerShell
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyVersion("8.2.17")]
[assembly: System.Reflection.AssemblyFileVersion("8.2.17")]
[assembly: System.Reflection.AssemblyProduct("流萤PC清理优化助手")]
[assembly: System.Reflection.AssemblyInformationalVersion("8.2.17")]
[assembly: System.Reflection.AssemblyTitle("流萤PC清理优化助手")]
[assembly: System.Reflection.AssemblyDescription("流萤PC清理优化助手 - 免费、独立、无广告的 Windows 清理优化工具")]
[assembly: System.Reflection.AssemblyCompany("流萤PC清理优化助手")]
[assembly: System.Reflection.AssemblyCopyright("Copyright © 2026 流萤PC清理优化助手")]
[assembly: System.Reflection.AssemblyTrademark("流萤PC清理优化助手")]
[assembly: System.Reflection.AssemblyCulture("")]

namespace CleanMasterNative
{
    static class Program
    {
        public static int TestDelay = 5000;
        public static int TestPage = 0;
        public static string TestSize = "";
        public static bool CpuDebug = false;
        public static bool PerfApply = false;
        public static bool ClickBiosTest = false;
        public static bool NoVendor = false;
        public static string UpdCheckOut = null;
        public static string MemProbe = null;
        public static bool TestScroll = false;
        public static bool TestVirus = false;
        public static bool TestChibi = false;
        public static bool TestProc = false;
        public static bool Demo = false;
        public static bool CleanProgress = false;
        public static bool TestRestore = false;
        public static bool TestCg = false;
        public static bool TestMb = false;

        [STAThread]
        static void Main(string[] args)
        {
            // 强制启用 TLS 1.2/1.3，否则 .NET 4.0 默认走 TLS1.0，检查更新会失败
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)12288; } catch { }
            }
            catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool selftest = false;
            bool testMain = false;
            string outPath = null;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "-selftest") { selftest = true; if (i + 1 < args.Length) outPath = args[i + 1]; }
                if (args[i] == "-testmain") { testMain = true; }
                if (args[i] == "-cpudebug") { testMain = true; CpuDebug = true; }
                if (args[i] == "-tools") { testMain = true; TestPage = 1; }
                if (args[i] == "-update") { testMain = true; TestPage = 4; }
                if (args[i] == "-perf") { testMain = true; TestPage = 2; }
                if (args[i] == "-bios") { testMain = true; TestPage = 3; }
                if (args[i] == "-novendor") { testMain = true; TestPage = 2; NoVendor = true; }
                if (args[i] == "-clickbios") { testMain = true; TestPage = 0; ClickBiosTest = true; }
                if (args[i] == "-perfapply") { testMain = true; TestPage = 2; PerfApply = true; }
                if (args[i] == "-updcheckout" && i + 1 < args.Length) { UpdCheckOut = args[i + 1]; testMain = true; }
                if (args[i] == "-memprobe" && i + 1 < args.Length) { MemProbe = args[i + 1]; testMain = true; }
                if (args[i] == "-scrolldown") { TestScroll = true; testMain = true; }
                if (args[i] == "-virustest") { TestVirus = true; testMain = true; TestPage = 1; }
                if (args[i] == "-chibitest") { TestChibi = true; testMain = true; }
                if (args[i] == "-proctest") { TestProc = true; testMain = true; TestPage = 1; }
            if (args[i] == "-demo") { Demo = true; testMain = true; TestPage = 0; }
            if (args[i] == "-cleanprogress") { CleanProgress = true; testMain = true; TestPage = 0; }
                if (args[i] == "-rptest") { TestRestore = true; testMain = true; TestPage = 1; }
                if (args[i] == "-cgtest") { TestCg = true; testMain = true; TestPage = 2; }
                if (args[i] == "-mbtest") { TestMb = true; testMain = true; TestPage = 3; }
                if (args[i] == "-deeptest" && i + 2 < args.Length)
                {
                    string testDir = args[i + 1], outFile = args[i + 2];
                    try
                    {
                        Directory.CreateDirectory(testDir);
                        File.WriteAllText(Path.Combine(testDir, "a.txt"), "test");
                        using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\TestAppDeep"))
                            k.SetValue("v", 1);
                        var app = new InstalledApp();
                        app.Name = "TestAppDeep";
                        app.Publisher = "TestPublisher";
                        app.Location = testDir;
                        app.Hive = "HKCU";
                        app.KeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\TestAppDeep";
                        var rep = DeepCleaner.Clean(app, true);
                        bool dirGone = !Directory.Exists(testDir);
                        bool regGone = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\TestAppDeep") == null;
                        File.WriteAllText(outFile, DeepCleaner.Summarize(app, rep) + "\r\nDIR_GONE=" + dirGone + "\r\nREG_GONE=" + regGone, Encoding.UTF8);
                    }
                    catch (Exception ex) { try { File.WriteAllText(outFile, "ERR " + ex); } catch { } }
                    return;
                }
                if (args[i] == "-size" && i + 1 < args.Length)
                {
                    TestSize = args[i + 1];
                }
                if (args[i] == "-delay" && i + 1 < args.Length) { int.TryParse(args[i + 1], out TestDelay); }
                if (args[i] == "-diskfixui" && i + 1 < args.Length)
                {
                    string png6 = args[i + 1];
                    var df2 = new DiskFixForm();
                    var tA = new System.Windows.Forms.Timer();
                    tA.Interval = 10000;
                    tA.Tick += delegate
                    {
                        tA.Stop();
                        try
                        {
                            var mi = typeof(DiskFixForm).GetMethod("DoFix", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, new[] { typeof(bool) }, null);
                            if (mi != null) mi.Invoke(df2, new object[] { true });
                        }
                        catch { }
                        var tB = new System.Windows.Forms.Timer();
                        tB.Interval = 6000;
                        tB.Tick += delegate
                        {
                            tB.Stop();
                            try
                            {
                                var b6 = new Bitmap(df2.Width, df2.Height);
                                df2.DrawToBitmap(b6, new Rectangle(0, 0, df2.Width, df2.Height));
                                b6.Save(png6, ImageFormat.Png);
                                b6.Dispose();
                            }
                            catch { }
                            df2.Close();
                        };
                        tB.Start();
                    };
                    tA.Start();
                    Application.Run(df2);
                    return;
                }
                if (args[i] == "-diskui" && i + 1 < args.Length)
                {
                    string png5 = args[i + 1];
                    var df = new DiskFixForm();
                    var t9 = new System.Windows.Forms.Timer();
                    t9.Interval = 12000;
                    t9.Tick += delegate
                    {
                        t9.Stop();
                        try
                        {
                            var b5 = new Bitmap(df.Width, df.Height);
                            df.DrawToBitmap(b5, new Rectangle(0, 0, df.Width, df.Height));
                            b5.Save(png5, ImageFormat.Png);
                            b5.Dispose();
                        }
                        catch { }
                        df.Close();
                    };
                    t9.Start();
                    Application.Run(df);
                    return;
                }
                if (args[i] == "-updui" && i + 1 < args.Length)
                {
                    string png4 = args[i + 1];
                    var uf2 = new UpdateForm();
                    var t8 = new System.Windows.Forms.Timer();
                    t8.Interval = 3000;
                    t8.Tick += delegate
                    {
                        t8.Stop();
                        try
                        {
                            var b4 = new Bitmap(uf2.Width, uf2.Height);
                            uf2.DrawToBitmap(b4, new Rectangle(0, 0, uf2.Width, uf2.Height));
                            b4.Save(png4, ImageFormat.Png);
                            b4.Dispose();
                        }
                        catch { }
                        uf2.Close();
                    };
                    t8.Start();
                    Application.Run(uf2);
                    return;
                }
                if (args[i] == "-fbui" && i + 1 < args.Length)
                {
                    string png3 = args[i + 1];
                    var ff = new FeedbackForm();
                    var t7 = new System.Windows.Forms.Timer();
                    t7.Interval = 3000;
                    t7.Tick += delegate
                    {
                        t7.Stop();
                        try
                        {
                            var b3 = new Bitmap(ff.Width, ff.Height);
                            ff.DrawToBitmap(b3, new Rectangle(0, 0, ff.Width, ff.Height));
                            b3.Save(png3, ImageFormat.Png);
                            b3.Dispose();
                        }
                        catch { }
                        ff.Close();
                    };
                    t7.Start();
                    Application.Run(ff);
                    return;
                }
                if (args[i] == "-perfui" && i + 2 < args.Length)
                {
                    string pngA = args[i + 1], pngB = args[i + 2];
                    var pf = new PerfForm(null);
                    var t5 = new System.Windows.Forms.Timer();
                    t5.Interval = 4000;
                    t5.Tick += delegate
                    {
                        t5.Stop();
                        try
                        {
                            var ba = new Bitmap(pf.Width, pf.Height);
                            pf.DrawToBitmap(ba, new Rectangle(0, 0, pf.Width, pf.Height));
                            ba.Save(pngA, ImageFormat.Png);
                            ba.Dispose();
                            pf.StartTab(1);
                            var t6 = new System.Windows.Forms.Timer();
                            t6.Interval = 1500;
                            t6.Tick += delegate
                            {
                                t6.Stop();
                                try
                                {
                                    var bb = new Bitmap(pf.Width, pf.Height);
                                    pf.DrawToBitmap(bb, new Rectangle(0, 0, pf.Width, pf.Height));
                                    bb.Save(pngB, ImageFormat.Png);
                                    bb.Dispose();
                                }
                                catch { }
                                pf.Close();
                            };
                            t6.Start();
                        }
                        catch { pf.Close(); }
                    };
                    t5.Start();
                    Application.Run(pf);
                    return;
                }
                if (args[i] == "-uninstallui" && i + 1 < args.Length)
                {
                    string png2 = args[i + 1];
                    var uf = new UninstallForm();
                    var t4 = new System.Windows.Forms.Timer();
                    t4.Interval = 6000;
                    t4.Tick += delegate
                    {
                        t4.Stop();
                        try
                        {
                            var bmp = new Bitmap(uf.Width, uf.Height);
                            uf.DrawToBitmap(bmp, new Rectangle(0, 0, uf.Width, uf.Height));
                            bmp.Save(png2, ImageFormat.Png);
                            bmp.Dispose();
                        }
                        catch { }
                        uf.Close();
                    };
                    t4.Start();
                    Application.Run(uf);
                    return;
                }
                if (args[i] == "-scanui" && i + 1 < args.Length)
                {
                    string png = args[i + 1];
                    var f = new ScanForm();
                    var t3 = new System.Windows.Forms.Timer();
                    t3.Interval = 7000;
                    t3.Tick += delegate
                    {
                        t3.Stop();
                        try
                        {
                            var bmp = new Bitmap(f.Width, f.Height);
                            f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                            bmp.Save(png, ImageFormat.Png);
                            bmp.Dispose();
                        }
                        catch { }
                        f.Close();
                    };
                    t3.Start();
                    Application.Run(f);
                    return;
                }
                if (args[i] == "-scanreport" && i + 1 < args.Length)
                {
                    try
                    {
                        File.WriteAllText(args[i + 1], ScanForm.ScanAll(), Encoding.UTF8);
                    }
                    catch { }
                    return;
                }
            }
            try
            {
                Application.Run(new MainForm(selftest, outPath, testMain));
            }
            catch (Exception ex)
            {
                try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "cm_native_crash.txt"), ex.ToString(), Encoding.UTF8); } catch { }
            }
        }
    }

    public class Particle
    {
        public float X, Y, R, Speed, Phase, Alpha;
    }

    public class CleanItem
    {
        public string Name;
        public string Risk;
        public string Key;
        public long Size;
        public bool Checked;
        public string Tag;
        public string Desc = "";
        public string Advice = "";
    }

    public struct V3
    {
        public float X, Y, Z;
        public V3(float x, float y, float z) { X = x; Y = y; Z = z; }
    }

    public class MbFace
    {
        public PointF[] Pts;
        public Color Fill;
        public float Depth;
    }

    public class MalProc
    {
        public int Pid;
        public string Name = "";
        public string Path = "";
        public string Reason = "";
    }

    public class VirusRisk
    {
        public string Kind = "";
        public string Name = "";
        public string Detail = "";
        public int FixType; // 0=开机启动项 1=启动文件夹快捷方式 2=已安装风险软件（需手动卸载）
        public string KeyPath = "";
        public string ValueName = "";
        public string FilePath = "";
    }

    public class DriveCard
    {
        public char Letter;
        public long Total, Free;
        public long RecycleSize;
        public DateTime LastCleaned;
        public string Format = "";
    }

    public class MachineInfo
    {
        public string Brand = "未知", Model = "", Cpu = "", Gpu = "", OS = "", Board = "", Bios = "", BiosDate = "";
        public int Cores, Threads;
        public string CpuVendor = "";
        public int CpuMaxMHz;
        public double MemTotal;
        public bool IsLaptop;
        public string DeviceType = "台式机";
        public string VendorCode = "Other";     // HP / Lenovo / ASUS / Dell / MSI / Acer / HUAWEI / SAMSUNG / DIY / Other
        public string FormFactor = "台式机";     // 游戏本 / 轻薄本 / 台式机
        public bool HasDiscreteGpu;
        public string BoardVendor = "";
    }

    public class MainForm : Form
    {
        // ---------- 布局 ----------
        const int W = 1000, H = 720, SideW = 260, TitleH = 46;
        int sideW = 260;
        int Cx0 = SideW + 22;
        int Cw0 = W - SideW - 44;
        int LCardY = 58, LCardH = 132;
        int LListY = 204, LListH = 344;
        int LBtnY = 560, LBtnH = 42;
        int LStatusY = 610, LLogY = 630, LLogH = 74;
        int LGridY = 296, LGridRowH = 38, LGridColW = 210;
        bool pendingMaxDrag;
        Point pendingDragOrigin;
        bool isMaximized;
        Rectangle restoreBounds;

        // ---------- 资源 ----------
        Image bgImage, chibiImage;
        Bitmap buffer;
        Bitmap bgCache;
        int bgCacheW, bgCacheH;
        readonly Dictionary<string, Font> fontCache = new Dictionary<string, Font>();
        readonly Dictionary<int, SolidBrush> brushCache = new Dictionary<int, SolidBrush>();
        readonly Dictionary<string, Pen> penCache = new Dictionary<string, Pen>();
        static readonly StringFormat SfNear = new StringFormat();
        static readonly StringFormat SfCenter = new StringFormat { Alignment = StringAlignment.Center };
        static readonly StringFormat SfRight = new StringFormat { Alignment = StringAlignment.Far };
        static readonly StringFormat SfCenterLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        Image iconImage;
        SoundPlayerSimple player = new SoundPlayerSimple();

        // ---------- 状态 ----------
        readonly bool selfTest;
        readonly string selfTestOut;
        readonly System.Windows.Forms.Timer timer;
        List<Particle> particles = new List<Particle>();
        List<CleanItem> items = new List<CleanItem>();
        List<string> logs = new List<string>();
        MachineInfo mach;
        readonly Dictionary<string, Rectangle> rects = new Dictionary<string, Rectangle>();

        long diskTotal, diskFree, memTotal, memFree;
        readonly List<DriveCard> cleanDrives = new List<DriveCard>();
        long memCommitted, memCommitLimit, memCacheBytes, memStandbyBytes;
        volatile bool memDetailBusy;
        int memDetailTick;
        int memStatTick;
        int memProbeN;
        int cleanScroll, cleanRowsFit;
        bool driveRegionVisible;
        int cleanRowH = 28, cleanCardsTop, cleanCardsH = 180, cleanContentH;
        volatile bool virusScanning;
        volatile string virusStatus = "尚未扫描";
        volatile int virusRiskCount;
        DateTime virusLastScan = DateTime.MinValue;
        readonly List<VirusRisk> virusRisks = new List<VirusRisk>();
        volatile bool procScanning;
        volatile string procStatus = "尚未扫描";
        readonly List<MalProc> procRisks = new List<MalProc>();
        volatile bool restoreScanning;
        volatile string restoreStatus = "尚未扫描";
        DateTime restoreLastScan = DateTime.MinValue;
        int restorePointCount = -1;
        bool sbDragging;
        float chibiOffX, chibiOffY;
        bool chibiDragging;
        PointF chibiDragStart;
        float chibiDragStartOffX, chibiDragStartOffY;
        Rectangle chibiHitRect;
        const int CgContentH = 272;
        int cgScroll;
        bool cgDragging;
        int cgDragStartY, cgDragStartScroll;
        Rectangle cgCardRect, cgTrackRect, cgThumbRect;
        bool biosWideMode;
        float mbYaw = 0.35f, mbPitch = -0.95f, mbZoom = 1f;
        bool mbAutoRotate = true;
        float mbExplodeCur, mbExplodeTarget;
        bool mbViewDragging;
        Point mbDragStartPoint;
        float mbDragStartYaw, mbDragStartPitch;
        Rectangle mbViewRect;
        DateTime mbLastInteract = DateTime.MinValue;
        static System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, float[]>> mbAnchors;
        bool fakeHwApplied;
        const int MbFrameCount = 12;
        Image[] mbAsmFrames, mbExpFrames;
        bool mbFramesTried;
        int sbDragPage, sbDragStartY, sbDragStartScroll;
        readonly int[] pageScrolls = new int[5];
        int cpuPct, gpuPct;
        volatile int cpuMHz;
        long gpuVramBytes;
        string gpuDriverVer = "";
        volatile int gpuPctWmi;
        volatile int diskActPct;
        volatile bool diskActAvailable;
        volatile int cpuWmiPct;
        volatile bool cpuWmiAvailable;
        volatile int gpuDedicatedPct;
        volatile int gpuNvPct;
        volatile int netPct;
        volatile int cpuTemp = -1, gpuTemp = -1;
        readonly int[] cpuTempHist = new int[5];
        int cpuTempHistN;
        int cpuHotStreak;
        DateTime lastTempWarn = DateTime.MinValue;
        bool hasDedicatedGpu;
        volatile bool wmiPerfStop;
        bool hasNvSmi;
        DateTime lastRescan = DateTime.MinValue;
        readonly object rescanLock = new object();
        bool rescanBusy;
        string status = "正在分析…";
        volatile bool progressActive;
        volatile int progressPct;
        volatile string progressStage = "";
        DateTime progressDoneAt = DateTime.MinValue;
        DateTime lastDlScan = DateTime.MinValue;
        string dlPendingPath = "";
        long dlPendingSize = -1;
        float T = 0;
        string hover = "";

        // splash
        enum Phase { FadeIn, Speak, Scan, FadeOut, Done }
        Phase phase = Phase.FadeIn;
        float fadeT = 0;
        double audioDur = 0;
        DateTime speakStart;
        int chars;
        string line = "";
        int splashLine;
        float springP, springV;
        int lastChars;
        bool splashDone;
        bool sfxPlayed;
        int phaseLineCount = 2;
        string[] splashLines = new string[4];
        string[] splashWavs = new string[4];
        int splashMode;

        string statusPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster");
        string logPath;

        // native
        [DllImport("psapi.dll")] static extern int EmptyWorkingSet(IntPtr h);
        [DllImport("ntdll.dll")] static extern int NtSetSystemInformation(int infoClass, ref int info, int length);
        [DllImport("shell32.dll")] static extern int SHEmptyRecycleBin(IntPtr hwnd, string root, uint flags);
        [DllImport("user32.dll")] static extern void ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);

        public MainForm(bool selfTest, string outPath, bool testMain)
        {
            this.selfTest = selfTest;
            this.selfTestOut = outPath;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(W, H);
            Text = "流萤PC清理优化助手";
            BackColor = Color.FromArgb(18, 24, 40);
            DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
            Directory.CreateDirectory(statusPath);
            logPath = Path.Combine(statusPath, "native_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".log");

            LoadAssets();
            InitParticles();
            if (testMain) { phase = Phase.Done; splashDone = true; page = Program.TestPage; }
            if (testMain && Program.TestChibi)
            {
                var tc = new System.Windows.Forms.Timer();
                tc.Interval = 2500;
                tc.Tick += delegate { tc.Stop(); try { chibiOffX = 420; chibiOffY = 160; Invalidate(); } catch { } };
                tc.Start();
            }

            if (testMain && Program.TestMb)
            {
                var tmb = new System.Windows.Forms.Timer();
                tmb.Interval = 2500;
                tmb.Tick += delegate { tmb.Stop(); try { mbExplodeTarget = 1f; Invalidate(); } catch { } };
                tmb.Start();
            }

            if (Program.CleanProgress)
            {
                var tcp = new System.Windows.Forms.Timer();
                tcp.Interval = 1500;
                tcp.Tick += delegate
                {
                    tcp.Stop();
                    try { ProgressStart("正在清理：系统临时文件"); ProgressSet(62, "正在清理：系统临时文件"); } catch { }
                };
                tcp.Start();
            }

            if (Program.Demo)
            {
                var td = new System.Windows.Forms.Timer();
                td.Interval = 1000;
                int step = 0;
                td.Tick += delegate
                {
                    try
                    {
                        step++;
                        if (step == 1) { try { if (!isMaximized) ToggleMaximize(); } catch { } }
                        else if (step == 13) { SetPage(0); Log("演示：清理页"); }
                        else if (step == 17) { SetPage(1); try { StartProcScan(); } catch { } Log("演示：工具页 · 恶意进程扫描"); }
                        else if (step == 20) { try { ScanRestorePoints(false); } catch { } }
                        else if (step == 24) { SetPage(2); Log("演示：性能页"); }
                        else if (step == 29) { SetPage(3); mbExplodeTarget = 0f; Log("演示：BIOS 3D 主板"); }
                        else if (step == 34) { mbExplodeTarget = 1f; Log("演示：分解主板"); }
                        else if (step == 39) { mbExplodeTarget = 0f; SetPage(4); Log("演示：关于页 / 检查更新"); }
                        else if (step == 44) { try { StartUpdateCheck(); } catch { } }
                        else if (step == 50) { td.Stop(); }
                    }
                    catch { }
                };
                td.Start();
            }

            if (testMain && Program.TestCg)
            {
                var tcg = new System.Windows.Forms.Timer();
                tcg.Interval = 2500;
                tcg.Tick += delegate { tcg.Stop(); try { cgScroll = 40; Invalidate(); } catch { } };
                tcg.Start();
            }

            if (testMain && Program.TestProc)
            {
                var tp = new System.Windows.Forms.Timer();
                tp.Interval = 2000;
                tp.Tick += delegate { tp.Stop(); try { StartProcScan(); } catch { } };
                tp.Start();
            }
            if (testMain && Program.TestRestore)
            {
                var tr = new System.Windows.Forms.Timer();
                tr.Interval = 2200;
                tr.Tick += delegate { tr.Stop(); try { ScanRestorePoints(false); } catch { } };
                tr.Start();
            }

            if (testMain && Program.TestVirus)
            {
                var tv = new System.Windows.Forms.Timer();
                tv.Interval = 2000;
                tv.Tick += delegate { tv.Stop(); try { StartVirusScan(); } catch { } };
                tv.Start();
            }

            if (testMain && Program.TestScroll)
            {
                var ts = new System.Windows.Forms.Timer();
                ts.Interval = 2500;
                ts.Tick += delegate
                {
                    ts.Stop();
                    try
                    {
                        {
                            int ch = PageContentHeight(page);
                            pageScrolls[page] = Math.Max(0, ch - Height + 40);
                            Invalidate();
                        }
                    }
                    catch { }
                };
                ts.Start();
            }

            if (testMain && Program.PerfApply)
            {
                var t1 = new System.Windows.Forms.Timer();
                t1.Interval = 3000;
                t1.Tick += delegate
                {
                    t1.Stop();
                    ApplyPerfMode(1);
                    var t2 = new System.Windows.Forms.Timer();
                    t2.Interval = 4000;
                    t2.Tick += delegate
                    {
                        t2.Stop();
                        try
                        {
                            using (var b = new Bitmap(Width, Height))
                            {
                                DrawToBitmap(b, new Rectangle(0, 0, Width, Height));
                                b.Save(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "perf_applied.png"), ImageFormat.Png);
                            }
                        }
                        catch { }
                        ApplyPerfMode(0);
                        Close();
                    };
                    t2.Start();
                };
                t1.Start();
            }


            if (testMain && Program.ClickBiosTest)
            {
                var t1 = new System.Windows.Forms.Timer();
                t1.Interval = 4000;
                t1.Tick += delegate
                {
                    t1.Stop();
                    try
                    {
                        var mi = typeof(MainForm).GetMethod("HandleClick", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (mi != null && rects.ContainsKey("tab_bios"))
                        {
                            var r = rects["tab_bios"];
                            mi.Invoke(this, new object[] { new Point(r.X + r.Width / 2, r.Y + r.Height / 2) });
                        }
                        Log("点击测试: 当前页=" + page);
                    }
                    catch (Exception ex) { Log("点击测试失败: " + ex.Message); }
                    var t2 = new System.Windows.Forms.Timer();
                    t2.Interval = 1500;
                    t2.Tick += delegate
                    {
                        t2.Stop();
                        try
                        {
                            using (var b = new Bitmap(Width, Height))
                            {
                                DrawToBitmap(b, new Rectangle(0, 0, Width, Height));
                                b.Save(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "click_bios.png"), ImageFormat.Png);
                            }
                        }
                        catch { }
                        Close();
                    };
                    t2.Start();
                };
                t1.Start();
            }
            if (testMain && Program.CpuDebug)
            {
                var td = new System.Windows.Forms.Timer();
                td.Interval = 14000;
                td.Tick += delegate { td.Stop(); Close(); };
                td.Start();
            }
            if (testMain && Program.TestSize.Length > 0)
            {
                var parts = Program.TestSize.Split('x');
                int sw2, sh2;
                if (parts.Length == 2 && int.TryParse(parts[0], out sw2) && int.TryParse(parts[1], out sh2))
                {
                    StartPosition = FormStartPosition.Manual;
                    Location = new Point(0, 0);
                    ClientSize = new Size(sw2, sh2);
                }
            }
            InitItems();
            RefreshStats();
            updSrc = ReadUpdateSource();
            hasNvSmi = NvSmiPath() != null;
            hasDedicatedGpu = hasNvSmi;   // 显卡数量交给后台线程探测，避免启动卡顿
            lastRescan = DateTime.UtcNow; // 启动时不立刻重扫，10 分钟后再扫
            Log("流萤PC清理优化助手 v" + Application.ProductVersion + " 启动");

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 50;
            timer.Tick += TimerTick;
            timer.Start();

            MouseMove += OnMouseMove;
            MouseDown += OnMouseDown;

            MouseUp += (s, e) => { if (e.Button == MouseButtons.Left) { dragging = false; pendingMaxDrag = false; sbDragging = false; chibiDragging = false; cgDragging = false; mbViewDragging = false; ReleaseCapture(); } };
            Paint += OnPaint;

            if (selfTest)
            {
                var t2 = new System.Windows.Forms.Timer();
                t2.Interval = Math.Max(500, Program.TestDelay);
                t2.Tick += (s, e) =>
                {
                    t2.Stop();
                    try
                    {
                        var bmp = new Bitmap(Width, Height);
                        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                        bmp.Save(selfTestOut, ImageFormat.Png);
                        bmp.Dispose();
                    }
                    catch { }
                    Close();
                };
                t2.Start();
            }
        }

        // ================= 资源 =================
        void LoadAssets()
        {
            bgImage = LoadResImage("bg.jpg");
            chibiImage = LoadResImage("chibi.png");
            player.Load(LoadResBytes("sfx.wav"), LoadResBytes("line1.wav"), LoadResBytes("line2.wav"), LoadResBytes("line3.wav"), LoadResBytes("line4.wav"));
            try { string leg = SelfBackupPath(); if (File.Exists(leg)) File.Delete(leg); } catch { }
        }

        static string SelfBackupPath()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LiuyingCleanMaster", "backup");
            return Path.Combine(dir, "app_backup.dat");
        }

        static void EnsureSelfBackup()
        {
            try
            {
                string src = Application.ExecutablePath;
                if (string.IsNullOrEmpty(src) || !File.Exists(src)) return;
                string dst = SelfBackupPath();
                string dir = Path.GetDirectoryName(dst);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                bool need = true;
                try
                {
                    if (File.Exists(dst))
                    {
                        var fi = new FileInfo(dst);
                        need = fi.Length != new FileInfo(src).Length || fi.LastWriteTimeUtc < File.GetLastWriteTimeUtc(src);
                    }
                }
                catch { need = true; }
                if (need) File.Copy(src, dst, true);
            }
            catch { }
        }

        static List<string> protectedAppDirs = new List<string>();
        static bool protectedAppLoaded;

        static void LoadProtectedAppDirs()
        {
            if (protectedAppLoaded) return;
            protectedAppLoaded = true;
            try
            {
                var roots = new List<Microsoft.Win32.RegistryKey>();
                foreach (var v in new[] { Microsoft.Win32.RegistryView.Registry64, Microsoft.Win32.RegistryView.Registry32 })
                {
                    try { roots.Add(Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, v)); } catch { }
                }
                try { roots.Add(Microsoft.Win32.Registry.CurrentUser); } catch { }
                string[] uninstallPaths = {
                    @"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall",
                    @"SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall"
                };
                foreach (var root in roots)
                {
                    foreach (var up in uninstallPaths)
                    {
                        try
                        {
                            using (var un = root.OpenSubKey(up))
                            {
                                if (un == null) continue;
                                foreach (var sub in un.GetSubKeyNames())
                                {
                                    try
                                    {
                                        using (var k = un.OpenSubKey(sub))
                                        {
                                            if (k == null) continue;
                                            string loc = Convert.ToString(k.GetValue("InstallLocation", ""));
                                            string icon = Convert.ToString(k.GetValue("DisplayIcon", ""));
                                            AddProtectedDir(loc);
                                            if (icon.Length > 0)
                                            {
                                                string ic = icon.Trim('"');
                                                int comma = ic.LastIndexOf(',');
                                                if (comma > 2) ic = ic.Substring(0, comma);
                                                if (ic.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                                                {
                                                    try { AddProtectedDir(Path.GetDirectoryName(ic)); } catch { }
                                                }
                                            }
                                        }
                                    }
                                    catch { }
                                }
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        static void AddProtectedDir(string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(dir)) return;
                string full = Path.GetFullPath(dir).TrimEnd('\\');
                if (full.Length < 5) return;
                string lower = full.ToLowerInvariant();
                if (lower.StartsWith("c:\\windows") || lower == "c:\\" || lower.StartsWith("c:\\program files") || lower.StartsWith("c:\\program files (x86)"))
                {
                    // 程序目录本身不删，但其内部的临时缓存仍可由白名单规则放行前先跳过
                    if (lower.StartsWith("c:\\program files")) { protectedAppDirs.Add(full); }
                    return;
                }
                if (protectedAppDirs.Contains(full)) return;
                protectedAppDirs.Add(full);
              } catch { }
        }

        static bool IsProtectedAppPath(string full)
        {
            try
            {
                if (!protectedAppLoaded) LoadProtectedAppDirs();
                foreach (var d in protectedAppDirs)
                {
                    if (d.Length < 5) continue;
                    if (full.StartsWith(d + "\\", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(full, d, StringComparison.OrdinalIgnoreCase)) return true;
                }
            }
            catch { }
            return false;
        }

        static Image LoadResImage(string name)
        {
            var bytes = LoadResBytes(name);
            if (bytes == null) return null;
            var ms = new MemoryStream(bytes);
            return Image.FromStream(ms);
        }

        static byte[] LoadResBytes(string name)
        {
            var asm = typeof(Program).Assembly;
            foreach (var n in asm.GetManifestResourceNames())
            {
                if (n.EndsWith(name, StringComparison.OrdinalIgnoreCase))
                {
                    using (var s = asm.GetManifestResourceStream(n))
                    {
                        var ms = new MemoryStream();
                        s.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
            return null;
        }

        void InitParticles()
        {
            particles.Clear();
            var rnd = new Random(20261205);
            for (int i = 0; i < 26; i++)
            {
                particles.Add(new Particle
                {
                    X = rnd.Next(0, W),
                    Y = rnd.Next(0, H),
                    R = (float)(0.6 + rnd.NextDouble() * 1.0),
                    Speed = (float)(0.2 + rnd.NextDouble() * 0.5),
                    Phase = (float)(rnd.NextDouble() * 6.28),
                    Alpha = 90 + rnd.Next(100)
                });
            }
        }

        // ================= 清理项 =================
        void InitItems()
        {
            items.Clear();
            items.Add(new CleanItem { Name = "用户临时文件", Risk = "安全", Key = "user_temp", Checked = true, Desc = "程序和系统运行产生的临时文件，删除不影响使用", Advice = "建议清理" });
            items.Add(new CleanItem { Name = "系统临时文件", Risk = "安全", Key = "sys_temp", Checked = true, Desc = "Windows 与软件安装过程留下的临时文件", Advice = "建议清理" });
            items.Add(new CleanItem { Name = "IE / 网络临时缓存", Risk = "安全", Key = "win_temp", Checked = false, Desc = "浏览器与系统联网产生的临时缓存，不涉及软件安装目录与用户数据", Advice = "可以清理" });
            items.Add(new CleanItem { Name = "Windows 更新缓存", Risk = "安全", Key = "wu_cache", Checked = true, Desc = "已下载的更新安装包，删除不影响已装的更新，之后还能重新下载", Advice = "建议清理" });
            items.Add(new CleanItem { Name = "传递优化缓存", Risk = "安全", Key = "do_cache", Checked = false, Desc = "Windows 更新共享缓存，删除后下次更新可能重新下载部分内容", Advice = "可以清理" });
            items.Add(new CleanItem { Name = "错误报告缓存", Risk = "安全", Key = "wer", Checked = false, Desc = "程序崩溃报告缓存，只用于诊断，可安全删除", Advice = "建议清理" });
            items.Add(new CleanItem { Name = "缩略图与图标缓存", Risk = "安全", Key = "thumb", Checked = true, Desc = "文件夹缩略图和图标缓存，删除后首次浏览会稍慢，系统会自动重建", Advice = "建议清理" });
            items.Add(new CleanItem { Name = "Edge 浏览器缓存", Risk = "安全", Key = "edge", Checked = true, Desc = "只清网页缓存，不影响账号、密码、收藏和历史记录", Advice = "可以清理" });
            items.Add(new CleanItem { Name = "Chrome 浏览器缓存", Risk = "安全", Key = "chrome", Checked = false, Desc = "只清网页缓存，不影响账号、密码、收藏和历史记录", Advice = "可以清理" });
            items.Add(new CleanItem { Name = "CBS 日志", Risk = "安全", Key = "cbs", Checked = true, Desc = "Windows 组件安装日志，排错时才用，日常可以清理", Advice = "可以清理" });
            items.Add(new CleanItem { Name = "内存转储文件", Risk = "安全", Key = "dump", Checked = false, Desc = "系统蓝屏转储文件，排查蓝屏问题时有参考价值，平时可清", Advice = "谨慎清理" });
            items.Add(new CleanItem { Name = "预读取文件", Risk = "谨慎", Key = "prefetch", Checked = false, Desc = "Windows 预读取缓存，删除后程序首次启动会变慢，系统会自动重建", Advice = "谨慎清理" });
            items.Add(new CleanItem { Name = "C 盘回收站", Risk = "安全", Key = "recycle", Checked = true, Desc = "回收站里已删除的文件，清空后无法恢复", Advice = "确认后再清理" });
            RefreshItemSizes();
            RefreshDriveRecycleSizes();
        }

        static long DirSize(string path, bool includeRoot)
        {
            long total = 0;
            try
            {
                if (!Directory.Exists(path)) return 0;
                foreach (var f in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
                {
                    try { total += new FileInfo(f).Length; } catch { }
                }
            }
            catch { }
            return total;
        }

        public void RefreshItemSizes(Action<int, string> progress = null)
        {
            int total = 0, done = 0;
            foreach (var it in items) if (it.Tag != "drive") total++;
            foreach (var it in items)
            {
                try
                {
                    if (progress != null)
                    {
                        done++;
                        try { progress((int)(done * 100.0 / Math.Max(1, total)), it.Name); } catch { }
                    }
                    switch (it.Key)
                    {
                        case "user_temp": it.Size = DirSize(Path.GetTempPath(), true); break;
                        case "sys_temp": it.Size = DirSize(Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows", "Temp"), true); break;
                        case "win_temp": it.Size = DirSize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft\\Windows\\INetCache"), true); break;
                        case "wu_cache": it.Size = DirSize(Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows", "SoftwareDistribution\\Download"), true); break;
                        case "do_cache": it.Size = DirSize(Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows", "SoftwareDistribution\\DeliveryOptimization"), true); break;
                        case "wer": it.Size = DirSize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft\\Windows\\WER"), true); break;
                        case "thumb": it.Size = DirSize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft\\Windows\\Explorer"), false); break;
                        case "edge": it.Size = DirSize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft\\Edge\\User Data\\Default\\Cache"), true); break;
                        case "chrome": it.Size = DirSize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google\\Chrome\\User Data\\Default\\Cache"), true); break;
                        case "cbs": it.Size = DirSize(Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows", "Logs\\CBS"), true); break;
                        case "dump": it.Size = DirSize(Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows", "Minidump"), true); break;
                        case "prefetch": it.Size = DirSize(Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows", "Prefetch"), true); break;
                        case "recycle": it.Size = 0; break;
                        default:
                            if (it.Key != null && it.Key.StartsWith("recycle_"))
                            {
                                try { it.Size = DirSize(it.Key.Substring(8) + ":\\$RECYCLE.BIN", true); } catch { it.Size = 0; }
                            }
                            break;
                    }
                }
                catch { }
            }
        }

        static bool IsSafeCleanTarget(string path)
        {
            try
            {
                string full = Path.GetFullPath(path).TrimEnd('\\');
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).TrimEnd('\\');
                string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData).TrimEnd('\\');
                string common = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd('\\');
                string user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile).TrimEnd('\\');
                string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles).TrimEnd('\\');
                string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86).TrimEnd('\\');
                string win = (Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows").TrimEnd('\\');
                string drive = Path.GetPathRoot(full).TrimEnd('\\');

                // 关键目录本身、或关键目录的父级，一律拒绝
                string[] roots = { pf, pf86, local, roaming, common, user, win, drive };
                foreach (var r in roots)
                {
                    if (r.Length == 0) continue;
                    if (string.Equals(full, r, StringComparison.OrdinalIgnoreCase)) return false;
                    if (string.Equals(r, full, StringComparison.OrdinalIgnoreCase)) return false;
                    // full 是某个关键目录的父级（例如 AppData、LocalAppData 的上一级）
                    if (r.StartsWith(full + "\\", StringComparison.OrdinalIgnoreCase)) return false;
                    // full 落在关键目录里，但必须命中白名单子路径
                    if (full.StartsWith(r + "\\", StringComparison.OrdinalIgnoreCase))
                    {
                        if (r == pf || r == pf86 || r == user || r == drive) return false;
                        if (r == roaming) return false;
                        if (r == local) return IsLocalAppDataCache(full);
                        if (r == common) return full.IndexOf("\\Microsoft\\Windows\\WER", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (r == win) return IsWindowsTempArea(full);
                    }
                }
                return false;
            }
            catch { return false; }
        }

        static bool IsLocalAppDataCache(string full)
        {
            string[] allow = {
                "\\Temp\\", "\\Temp", "\\INetCache", "\\Explorer", "\\Microsoft\\Edge\\User Data\\Default\\Cache",
                "\\Google\\Chrome\\User Data\\Default\\Cache", "\\Packages\\"
            };
            // Packages 下只允许 Cache 子目录
            int pkg = full.IndexOf("\\Packages\\", StringComparison.OrdinalIgnoreCase);
            if (pkg >= 0) return full.IndexOf("\\Cache", StringComparison.OrdinalIgnoreCase) > pkg;
            foreach (var a in allow)
                if (full.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        static bool IsWindowsTempArea(string full)
        {
            string[] allow = {
                "\\Temp\\", "\\Temp", "\\SoftwareDistribution\\Download", "\\SoftwareDistribution\\DeliveryOptimization",
                "\\Logs\\CBS", "\\Minidump", "\\Prefetch"
            };
            foreach (var a in allow)
                if (full.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        static void DeleteDirContents(string path, ref long freed)
        {
            try
            {
                if (!IsSafeCleanTarget(path)) return;
                if (!Directory.Exists(path)) return;
                foreach (var f in Directory.GetFiles(path))
                {
                    try { long sz = new FileInfo(f).Length; if (TryDeleteFile(f)) freed += sz; } catch { }
                }
                foreach (var d in Directory.GetDirectories(path))
                {
                    try { DeleteDirContents(d, ref freed); Directory.Delete(d, true); } catch { }
                }
            }
            catch { }
        }

        void ProgressStart(string stage)
        {
            try { if (page == 0) pageScrolls[0] = 100000; } catch { }
            progressActive = true;
            progressPct = 0;
            progressStage = stage;
            progressDoneAt = DateTime.MinValue;
            Invalidate();
        }

        void ProgressSet(int pct, string stage)
        {
            if (pct < 0) pct = 0; if (pct > 100) pct = 100;
            progressPct = pct;
            if (!string.IsNullOrEmpty(stage)) { progressStage = stage; status = stage; }
            Invalidate();
        }

        void ProgressFinish(string stage)
        {
            progressPct = 100;
            if (!string.IsNullOrEmpty(stage)) progressStage = stage;
            progressDoneAt = DateTime.UtcNow;
            Invalidate();
        }

        void CleanItem(CleanItem it, ref long freed)
        {
            string root = Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows";
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string common = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            switch (it.Key)
            {
                case "user_temp": DeleteDirContents(Path.GetTempPath(), ref freed); break;
                case "sys_temp": DeleteDirContents(Path.Combine(root, "Temp"), ref freed); break;
                case "win_temp": DeleteDirContents(Path.Combine(local, "Microsoft\\Windows\\INetCache"), ref freed); break;
                case "wu_cache": DeleteDirContents(Path.Combine(root, "SoftwareDistribution\\Download"), ref freed); break;
                case "do_cache": DeleteDirContents(Path.Combine(root, "SoftwareDistribution\\DeliveryOptimization"), ref freed); break;
                case "wer": DeleteDirContents(Path.Combine(common, "Microsoft\\Windows\\WER"), ref freed); break;
                case "thumb":
                    try
                    {
                        foreach (var f in Directory.GetFiles(Path.Combine(local, "Microsoft\\Windows\\Explorer"), "thumbcache_*"))
                        { try { long sz = new FileInfo(f).Length; if (TryDeleteFile(f)) freed += sz; } catch { } }
                    }
                    catch { }
                    break;
                case "edge": DeleteDirContents(Path.Combine(local, "Microsoft\\Edge\\User Data\\Default\\Cache"), ref freed); break;
                case "chrome": DeleteDirContents(Path.Combine(local, "Google\\Chrome\\User Data\\Default\\Cache"), ref freed); break;
                case "cbs": DeleteDirContents(Path.Combine(root, "Logs\\CBS"), ref freed); break;
                case "dump": DeleteDirContents(Path.Combine(root, "Minidump"), ref freed); break;
                case "prefetch": DeleteDirContents(Path.Combine(root, "Prefetch"), ref freed); break;
                case "recycle":
                    // 只清 C 盘回收站，D/E 由各自卡片的独立按钮负责
                    try { SHEmptyRecycleBin(IntPtr.Zero, "C:\\", 7); } catch { }
                    break;
                default:
                    if (it.Key != null && it.Key.StartsWith("recycle_"))
                    {
                        try { SHEmptyRecycleBin(IntPtr.Zero, it.Key.Substring(8) + ":\\", 7); } catch { }
                    }
                    break;
            }
        }

        // ================= 统计 =================
        [StructLayout(LayoutKind.Sequential)]
        struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
        [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX m);

        public void RefreshStats()
        {
            try
            {
                var d = new DriveInfo("C");
                diskTotal = d.TotalSize;
                diskFree = d.AvailableFreeSpace;
            }
            catch { }
            try
            {
                cleanDrives.Clear();
                var all = new List<DriveCard>();
                foreach (var di in DriveInfo.GetDrives())
                {
                    try
                    {
                        if (!di.IsReady || di.DriveType != DriveType.Fixed) continue;
                        if (di.Name.Length < 2) continue;
                        char letter = char.ToUpperInvariant(di.Name[0]);
                        all.Add(new DriveCard { Letter = letter, Total = di.TotalSize, Free = di.TotalFreeSpace, Format = di.DriveFormat });
                    }
                    catch { }
                }
                all.Sort((a, b) => a.Letter.CompareTo(b.Letter));
                foreach (var dc in all) if (cleanDrives.Count < 4) cleanDrives.Add(dc);
            }
            catch { }
            try
            {
                var m = new MEMORYSTATUSEX();
                m.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
                if (GlobalMemoryStatusEx(ref m))
                {
                    memTotal = (long)m.ullTotalPhys;
                    memFree = (long)m.ullAvailPhys;
                    memCommitLimit = (long)m.ullTotalPageFile;
                    memCommitted = memCommitLimit - (long)m.ullAvailPageFile;
                }
            }
            catch { }
        }

        public void RefreshMemDetails()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher(
                    "SELECT AvailableBytes, CacheBytes, CommittedBytes, CommitLimit, StandbyCacheNormalPriorityBytes, StandbyCacheReserveBytes FROM Win32_PerfFormattedData_PerfOS_Memory"))
                {
                    foreach (ManagementObject o in searcher.Get())
                    {
                        try { memCacheBytes = Convert.ToInt64(o["CacheBytes"]); } catch { }
                        try
                        {
                            long standby = 0;
                            try { standby += Convert.ToInt64(o["StandbyCacheNormalPriorityBytes"]); } catch { }
                            try { standby += Convert.ToInt64(o["StandbyCacheReserveBytes"]); } catch { }
                            memStandbyBytes = standby;
                            if (standby > 0) memCacheBytes += standby;
                        }
                        catch { }
                        try { long cb = Convert.ToInt64(o["CommittedBytes"]); if (cb > 0) memCommitted = cb; } catch { }
                        try { long cl = Convert.ToInt64(o["CommitLimit"]); if (cl > 0) memCommitLimit = cl; } catch { }
                        break;
                    }
                }
            }
            catch { }
        }

        void StartMachineInfo()
        {
            var t = new Thread(() =>
            {
                try { mach = QueryMachine(); }
                catch { }
                if (!IsDisposed) BeginInvoke(new Action(() => { Invalidate(); }));
            });
            t.IsBackground = true;
            t.Start();
        }

        public static MachineInfo QueryMachine()
        {
            return QueryMachinePublic();
        }

        public static MachineInfo QueryMachinePublic()
        {
            var m = new MachineInfo();
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem"))
                    foreach (ManagementObject o in searcher.Get())
                    {
                        m.Model = Convert.ToString(o["Model"]);
                        m.MemTotal = Math.Round(Convert.ToDouble(o["TotalPhysicalMemory"]) / 1073741824.0, 1);
                        string mk = Convert.ToString(o["Manufacturer"]);
                        if (mk.IndexOf("HP", StringComparison.OrdinalIgnoreCase) >= 0 || mk.IndexOf("Hewlett", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "惠普 HP"; m.VendorCode = "HP"; }
                        else if (mk.IndexOf("LENOVO", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "联想 Lenovo"; m.VendorCode = "Lenovo"; }
                        else if (mk.IndexOf("ASUS", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "华硕 ASUS"; m.VendorCode = "ASUS"; }
                        else if (mk.IndexOf("Dell", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "戴尔 Dell"; m.VendorCode = "Dell"; }
                        else if (mk.IndexOf("Micro-Star", StringComparison.OrdinalIgnoreCase) >= 0 || mk.IndexOf("MSI", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "微星 MSI"; m.VendorCode = "MSI"; }
                        else if (mk.IndexOf("Acer", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "宏碁 Acer"; m.VendorCode = "Acer"; }
                        else if (mk.IndexOf("MECHREVO", StringComparison.OrdinalIgnoreCase) >= 0 || mk.IndexOf("机械革命", StringComparison.Ordinal) >= 0 || mk.IndexOf("TONGFANG", StringComparison.OrdinalIgnoreCase) >= 0 || mk.IndexOf("同方", StringComparison.Ordinal) >= 0) { m.Brand = "机械革命 MECHREVO"; m.VendorCode = "MECHREVO"; }
                else if (mk.IndexOf("HUAWEI", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "华为 HUAWEI"; m.VendorCode = "HUAWEI"; }
                        else if (mk.IndexOf("SAMSUNG", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "三星 SAMSUNG"; m.VendorCode = "SAMSUNG"; }
                        else if (mk.IndexOf("System manufacturer", StringComparison.OrdinalIgnoreCase) >= 0) { m.Brand = "组装机 DIY"; m.VendorCode = "DIY"; }
                        else m.Brand = mk;
                        if (m.Model.IndexOf("Laptop", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            m.Model.IndexOf("Notebook", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            m.Model.IndexOf("OMEN", StringComparison.OrdinalIgnoreCase) >= 0)
                        { m.IsLaptop = true; m.DeviceType = "笔记本"; }
                        break;
                    }
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Battery"))
                    if (searcher.Get().Count > 0) { m.IsLaptop = true; m.DeviceType = "笔记本"; }
                m.Cpu = "未知 CPU";
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_Processor").Get())
                {
                    m.Cpu = Convert.ToString(o["Name"]).Trim();
                    m.Cores = Convert.ToInt32(o["NumberOfCores"]);
                    m.Threads = Convert.ToInt32(o["NumberOfLogicalProcessors"]);
                    string mf = Convert.ToString(o["Manufacturer"]);
                    if (mf.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 || mf.IndexOf("AuthenticAMD", StringComparison.OrdinalIgnoreCase) >= 0)
                        m.CpuVendor = "AMD";
                    else if (mf.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0 || mf.IndexOf("GenuineIntel", StringComparison.OrdinalIgnoreCase) >= 0)
                        m.CpuVendor = "Intel";
                    else m.CpuVendor = mf;
                    try { m.CpuMaxMHz = Convert.ToInt32(o["MaxClockSpeed"]); } catch { }
                    if (m.CpuVendor == "AMD" && !m.Cpu.StartsWith("AMD", StringComparison.OrdinalIgnoreCase))
                        m.Cpu = "AMD " + m.Cpu;
                    break;
                }
                string firstGpu = null, discreteGpu = null;
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_VideoController").Get())
                {
                    string n = Convert.ToString(o["Name"]).Trim();
                    if (n.Length == 0) continue;
                    if (n.IndexOf("Basic", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (n.IndexOf("Remote", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    if (firstGpu == null) firstGpu = n;
                    bool discrete = n.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    (n.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 &&
                                     (n.IndexOf("RX", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Pro", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Vega", StringComparison.OrdinalIgnoreCase) >= 0)) ||
                                    n.IndexOf("Arc", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (discrete && discreteGpu == null) discreteGpu = n;
                }
                m.HasDiscreteGpu = discreteGpu != null;
                m.Gpu = discreteGpu ?? firstGpu ?? "未知显卡";

                // 设备形态判定：游戏本 / 轻薄本 / 品牌台式机 / 组装台式机
                if (m.IsLaptop)
                {
                    m.FormFactor = m.HasDiscreteGpu ? "游戏本" : "轻薄本";
                }
                else
                {
                    bool knownBrand = m.VendorCode != "DIY" && m.VendorCode != "Other" && m.Brand != "未知";
                    m.FormFactor = knownBrand ? "台式机（品牌机）" : "台式机（组装机）";
                }
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem").Get())
                {
                    m.OS = Convert.ToString(o["Caption"]).Replace("Microsoft ", "");
                    break;
                }
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard").Get())
                {
                    m.BoardVendor = Convert.ToString(o["Manufacturer"]).Trim();
                    m.Board = (m.BoardVendor + " " + Convert.ToString(o["Product"])).Trim();
                    break;
                }
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_BIOS").Get())
                {
                    m.Bios = Convert.ToString(o["SMBIOSBIOSVersion"]);
                    try
                    {
                        var dt = ManagementDateTimeConverter.ToDateTime(Convert.ToString(o["ReleaseDate"]));
                        m.BiosDate = dt.ToString("yyyy-MM-dd");
                    }
                    catch { m.BiosDate = ""; }
                    break;
                }
            }
            catch { }
            return m;
        }

        // CPU / GPU
        Process cpuCounterProc;
        DateTime lastCpuSample = DateTime.MinValue;
        TimeSpan lastCpuTotal;
        Process gpuProc;
        string gpuFile = Path.Combine(Path.GetTempPath(), "cm_native_gpu.txt");
        DateTime lastGpuStart = DateTime.MinValue;

        void SampleCpu()
        {
            try
            {
                if (cpuWmiAvailable) return;
                if (lastCpuSample == DateTime.MinValue)
                {
                    lastCpuSample = DateTime.UtcNow;
                    lastCpuTotal = Process.GetCurrentProcess().TotalProcessorTime;
                    return;
                }
                // 用系统空闲时间更准：这里用总进程时间近似
                var now = DateTime.UtcNow;
                double elapsed = (now - lastCpuSample).TotalSeconds;
                if (elapsed < 1.0) return;
                // 用系统空闲时间计算 CPU 占用
                uint idle, kern, user;
                if (GetSystemTimes(out idle, out kern, out user))
                {
                    ulong i = ((ulong)idle), k = ((ulong)kern), u = ((ulong)user);
                    ulong total = k + u;
                    if (lastSysTotal != 0 && total > lastSysTotal)
                    {
                        double dTotal = total - lastSysTotal;
                        double dIdle = i - lastSysIdle;
                        cpuPct = (int)Math.Round((1.0 - dIdle / dTotal) * 100.0);
                        if (cpuPct < 0) cpuPct = 0;
                        if (cpuPct > 100) cpuPct = 100;
                    }
                    lastSysTotal = total;
                    lastSysIdle = i;
                }
                lastCpuSample = now;
            }
            catch { }
        }
        ulong lastSysTotal, lastSysIdle;
        [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out uint idle, out uint kern, out uint user);
        [DllImport("kernel32.dll", EntryPoint = "GetSystemTimes")] static extern bool GetSystemTimes64(out ulong idle, out ulong kern, out ulong user);

        void SampleGpu()
        {
            try
            {
                if (gpuProc != null)
                {
                    if (gpuProc.HasExited)
                    {
                        try
                        {
                            if (File.Exists(gpuFile))
                            {
                                var txt = File.ReadAllText(gpuFile).Trim();
                                var parts = txt.Split(',');
                                if (parts.Length >= 1)
                                {
                                    int v;
                                    if (int.TryParse(parts[0].Trim(), out v)) gpuNvPct = v;
                                    if (parts.Length >= 2)
                                    {
                                        double tv;
                                        if (double.TryParse(parts[1].Trim(), out tv) && tv > 0 && tv < 130) gpuTemp = (int)Math.Round(tv);
                                    }
                                }
                            }
                        }
                        catch { }
                        try { gpuProc.Dispose(); } catch { }
                        gpuProc = null;
                    }
                }
                else if ((DateTime.UtcNow - lastGpuStart).TotalMilliseconds > 5000)
                {
                    string smi = null;
                    string[] cands = {
                        Path.Combine(Environment.SystemDirectory, "nvidia-smi.exe"),
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative\\nvidia-smi.exe"),
                        "C:\\Program Files\\NVIDIA Corporation\\NVSMI\\nvidia-smi.exe"
                    };
                    foreach (var c in cands) { if (File.Exists(c)) { smi = c; break; } }
                    if (smi == null) return;
                    lastGpuStart = DateTime.UtcNow;
                    var psi = new ProcessStartInfo(smi, "--query-gpu=utilization.gpu,temperature.gpu --format=csv,noheader,nounits");
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    psi.RedirectStandardOutput = true;
                    gpuProc = Process.Start(psi);
                    try
                    {
                        var t = new Thread(() =>
                        {
                            try { var text = gpuProc.StandardOutput.ReadToEnd(); File.WriteAllText(gpuFile, text); } catch { }
                        });
                        t.IsBackground = true;
                        t.Start();
                    }
                    catch { }
                }
            }
            catch { }
        }

        // ---------- 通用性能数据（AMD / Intel 通用） ----------
        static string NvSmiPath()
        {
            string[] cands = {
                Path.Combine(Environment.SystemDirectory, "nvidia-smi.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative\\nvidia-smi.exe"),
                "C:\\Program Files\\NVIDIA Corporation\\NVSMI\\nvidia-smi.exe"
            };
            foreach (var c in cands) if (File.Exists(c)) return c;
            return null;
        }

        void StartWmiPerfThread()
        {
            var th = new Thread(delegate ()
            {
                int tick = 0;
                var pdhCpu = new PdhCpu();
                var pdhFreq = new PdhCounter();
                pdhFreq.Init(@"\Processor Information(_Total)\% Processor Performance");
                var pdhDisk = new PdhCounter();
                pdhDisk.Init(@"\PhysicalDisk(_Total)\% Idle Time");
                bool usePdh = false;
                DateTime lastPdh = DateTime.MinValue;
                ulong lastIdle = 0, lastKern = 0, lastUser = 0;
                DateTime lastCpuTime = DateTime.MinValue;
                var recent = new Queue<double>();
                while (!wmiPerfStop)
                {
                    tick++;

                    // ---------- CPU：内核时间窗口 ----------
                    bool cpuDone = false;
                    if (usePdh && (DateTime.UtcNow - lastPdh).TotalSeconds >= 0.9)
                    {
                        int pv = pdhCpu.Sample();
                        if (pv >= 0) { cpuWmiPct = pv; cpuWmiAvailable = true; cpuDone = true; lastPdh = DateTime.UtcNow; }
                    }
                    if (!cpuDone) try
                    {
                        ulong idle, kern, user;
                        if (GetSystemTimes64(out idle, out kern, out user))
                        {
                            if (lastCpuTime == DateTime.MinValue)
                            {
                                lastIdle = idle; lastKern = kern; lastUser = user;
                                lastCpuTime = DateTime.UtcNow;
                            }
                            else if ((DateTime.UtcNow - lastCpuTime).TotalSeconds >= 0.45)
                            {
                                ulong dIdle = idle - lastIdle;
                                ulong dTotal = (kern - lastKern) + (user - lastUser);
                                if (dTotal > 0)
                                {
                                    double pct = (1.0 - (double)dIdle / dTotal) * 100.0;
                                    if (pct < 0) pct = 0;
                                    if (pct > 100) pct = 100;
                                    recent.Enqueue(pct);
                                    while (recent.Count > 2) recent.Dequeue();
                                    double sum = 0;
                                    foreach (var q in recent) sum += q;
                                    cpuWmiPct = (int)Math.Round(sum / recent.Count);
                                    cpuWmiAvailable = true;
                                }
                                lastIdle = idle; lastKern = kern; lastUser = user;
                                lastCpuTime = DateTime.UtcNow;
                            }
                        }
                    }
                    catch { }

                    // ---------- CPU 频率：PDH，每 2 秒 ----------
                    if (tick % 8 == 0)
                    {
                        try
                        {
                            double perf = pdhFreq.Sample();
                            if (!double.IsNaN(perf) && perf > 0)
                            {
                                int baseMhz = (mach != null && mach.CpuMaxMHz > 0) ? mach.CpuMaxMHz : 2000;
                                int f = (int)Math.Round(baseMhz * perf / 100.0);
                                if (f > 0 && f < 8000) cpuMHz = f;
                            }
                        }
                        catch { }
                    }

                    // ---------- 磁盘活动：PDH 空闲时间，每秒 ----------
                    if (tick % 4 == 0)
                    {
                        try
                        {
                            double idle = pdhDisk.Sample();
                            if (!double.IsNaN(idle))
                            {
                                double busy = 100.0 - idle;
                                int v = (int)Math.Round(busy);
                                if (v < 0) v = 0;
                                if (v > 100) v = 100;
                                diskActPct = v;
                                diskActAvailable = true;
                            }
                        }
                        catch { }
                    }

                    // ---------- CPU 温度：每 2 秒 ----------
                    if (tick % 8 == 0)
                    {
                        try
                        {
                            double maxT = -1;
                            using (var searcher = new ManagementObjectSearcher(
                                "SELECT HighPrecisionTemperature FROM Win32_PerfFormattedData_Counters_ThermalZoneInformation"))
                            {
                                foreach (ManagementObject o in searcher.Get())
                                {
                                    try
                                    {
                                        double t = Convert.ToDouble(o["HighPrecisionTemperature"]) / 10.0 - 273.15;
                                        if (t > maxT) maxT = t;
                                    }
                                    catch { }
                                }
                            }
                            if (maxT > 15 && maxT < 120)
                            {
                                int raw = (int)Math.Round(maxT);
                                // 环形缓冲 + 中位数：过滤单次异常跳变（热区偶发尖峰/其它热区干扰）
                                for (int hi = cpuTempHist.Length - 1; hi > 0; hi--) cpuTempHist[hi] = cpuTempHist[hi - 1];
                                cpuTempHist[0] = raw;
                                if (cpuTempHistN < cpuTempHist.Length) cpuTempHistN++;
                                int smooth = raw;
                                if (cpuTempHistN >= 3)
                                {
                                    var arr = new int[cpuTempHistN];
                                    for (int hi = 0; hi < cpuTempHistN; hi++) arr[hi] = cpuTempHist[hi];
                                    Array.Sort(arr);
                                    smooth = arr[arr.Length / 2];
                                }
                                cpuTemp = smooth;
                            }
                        }
                        catch { }
                    }

                    // ---------- 网络利用率：吞吐 / 链路带宽，取最忙网卡 ----------
                    if (tick % 8 == 0)
                    {
                        try
                        {
                            double maxNet = 0;
                            bool anyNet = false;
                            using (var searcher = new ManagementObjectSearcher(
                                "SELECT Name, BytesTotalPersec, CurrentBandwidth FROM Win32_PerfFormattedData_Tcpip_NetworkInterface"))
                            {
                                foreach (ManagementObject o in searcher.Get())
                                {
                                    try
                                    {
                                        double bytes = Convert.ToDouble(o["BytesTotalPersec"]);
                                        double bw = Convert.ToDouble(o["CurrentBandwidth"]);
                                        string nm = Convert.ToString(o["Name"]);
                                        if (nm.IndexOf("Loopback", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                                        if (bw <= 0) continue;
                                        double util = bytes * 8.0 * 100.0 / bw;
                                        if (util > maxNet) maxNet = util;
                                        anyNet = true;
                                    }
                                    catch { }
                                }
                            }
                            if (anyNet)
                            {
                                int v = (int)Math.Round(maxNet);
                                if (v < 0) v = 0;
                                if (v > 100) v = 100;
                                netPct = v;
                            }
                        }
                        catch { }
                    }

                    // ---------- GPU 引擎：每 10 秒 ----------
                    if (tick % 40 == 0)
                    {
                        try
                        {
                            double maxGpu = 0;
                            bool any = false;
                            using (var searcher = new ManagementObjectSearcher(
                                "SELECT UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine WHERE Name LIKE '%engtype_3D%'"))
                            {
                                foreach (ManagementObject o in searcher.Get())
                                {
                                    try
                                    {
                                        double v = Convert.ToDouble(o["UtilizationPercentage"]);
                                        if (v > maxGpu) maxGpu = v;
                                        any = true;
                                    }
                                    catch { }
                                }
                            }
                            if (any)
                            {
                                int v = (int)Math.Round(maxGpu);
                                if (v < 0) v = 0;
                                if (v > 100) v = 100;
                                gpuPctWmi = v;
                            }
                        }
                        catch { }
                    }

                    Thread.Sleep(250);
                }
            });
            th.IsBackground = true;
            th.Start();
        }

        void MaybeRescanHardware()
        {
            if (rescanBusy) return;
            if ((DateTime.UtcNow - lastRescan).TotalSeconds < 600) return;
            lock (rescanLock)
            {
                if (rescanBusy) return;
                rescanBusy = true;
            }
            lastRescan = DateTime.UtcNow;
            var th = new Thread(delegate ()
            {
                try
                {
                    HardwareScan.Rescan();
                    if (!IsDisposed)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            try
                            {
                                if (HardwareScan.Data != null && HardwareScan.Data.Machine != null) mach = HardwareScan.Data.Machine;
                                RefreshStats();
                                RefreshItemSizes();
                                Log("定时重扫：硬件信息已更新");
                            }
                            catch { }
                            rescanBusy = false;
                        }));
                    }
                    else rescanBusy = false;
                }
                catch { rescanBusy = false; }
            });
            th.IsBackground = true;
            th.Start();
        }

        // ================= 动画 / 逻辑 =================
        void TimerTick(object sender, EventArgs e)
        {
            try {
            T += 0.05f;
            try { timer.Interval = 50; } catch { }
            // 萤火
            foreach (var p in particles)
            {
                p.Y -= p.Speed;
                p.X += (float)Math.Sin(T * 1.3 + p.Phase) * 0.5f;
                if (p.Y < -10) { p.Y = Height + 10; p.X = (float)(new Random().NextDouble() * Math.Max(1, Width)); }
                if (p.X < -10) p.X = Width + 10;
                if (p.X > Width + 10) p.X = -10;
            }

            // 弹簧
            float dt = 0.033f;
            float acc = -95f * springP - 12f * springV;
            springV += acc * dt;
            springP += springV * dt;
            if (springP < -0.55f) { springP = -0.55f; springV = 0; }
            if (springP > 1.8f) { springP = 1.8f; springV = 0; }

            // 3D 主板：只保留分解/组装缓动，不再自动旋转
            if (biosWideMode && page == 3 && Math.Abs(mbExplodeCur - mbExplodeTarget) > 0.002f)
            {
                mbExplodeCur += (mbExplodeTarget - mbExplodeCur) * 0.18f;
                if (Math.Abs(mbExplodeCur - mbExplodeTarget) < 0.012f) mbExplodeCur = mbExplodeTarget;
            }

            // 统计刷新（内存/磁盘）：每 0.5 秒更新一次，保证动态
            memStatTick++;
            if (memStatTick >= 10) { memStatTick = 0; RefreshStats(); }
            SampleCpu();
            SampleGpu();
            if (pageAnim < 1f)
            {
                double dtAnim = (DateTime.UtcNow - pageAnimLast).TotalSeconds;
                pageAnimLast = DateTime.UtcNow;
                if (dtAnim < 0 || dtAnim > 0.2) dtAnim = 0.016;
                pageAnim += (float)(dtAnim / 0.26);   // 过渡总时长 260ms
                if (pageAnim >= 1f)
                {
                    pageAnim = 1f;
                    try { timer.Interval = 50; } catch { }
                }
            }
            if (phase == Phase.Done) ApplyFakeHwForTest();
            if (phase == Phase.Done && !scanUiApplied && HardwareScan.Done)
            {
                scanUiApplied = true;
                ApplyScanToUi();
            }
            if (cpuWmiAvailable) cpuPct = cpuWmiPct; // 与任务管理器同源，实时跟随
            // 高温提醒：CPU/GPU ≥ 85°C，10 分钟最多提醒一次
            if (cpuTemp >= 85) cpuHotStreak++; else cpuHotStreak = 0;
            if (((cpuTemp >= 85 && cpuHotStreak >= 2) || gpuTemp >= 85) && (DateTime.UtcNow - lastTempWarn).TotalMinutes >= 10)
            {
                lastTempWarn = DateTime.UtcNow;
                Log("⚠ 温度偏高：CPU " + cpuTemp + "°C / GPU " + gpuTemp + "°C（CPU 连续≥85 或 GPU≥85 触发），建议立即散热");
                try
                {
                    string head = "检测到温度偏高：\r\n\r\nCPU  " + (cpuTemp > 0 ? cpuTemp + "°C" : "—") +
                        "\r\nGPU  " + (gpuTemp > 0 ? gpuTemp + "°C" : "—") + "\r\n\r\n";
                    if (!vendorToolScanned && !vendorRescanBusy) { try { ScanVendorTool(); } catch { } }
                    string vn2 = (vendorToolName ?? "").Trim();
                    DialogResult r;
                    if (vendorToolFound && vn2.Length > 0)
                    {
                        r = MessageBox.Show(this,
                            head + "建议：\r\n· 打开 " + vn2 + " 把风扇调到性能/最大\r\n· 关闭占用高的程序\r\n· 检查通风口是否被挡住\r\n\r\n是否现在打开 " + vn2 + "？",
                            "温度偏高提醒", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (r == DialogResult.Yes) OpenVendorTool();
                    }
                    else
                    {
                        r = MessageBox.Show(this,
                            head + "未检测到厂商性能控制软件（可能已卸载），请先物理散热：\r\n" +
                            "· 把笔记本垫高，保证底部/侧面通风口不被挡住\r\n" +
                            "· 清理风扇和散热鳍片灰尘\r\n" +
                            "· 关闭占用高的程序，可使用散热底座/抽风散热器\r\n" +
                            "· 温度持续 ≥85°C 建议联系售后检查硅脂和风扇\r\n\r\n" +
                            "是否现在打开任务管理器，查看高占用进程？",
                            "温度偏高提醒", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (r == DialogResult.Yes) { try { Process.Start("taskmgr.exe"); } catch { } }
                    }
                }
                catch { }
            }
            if (Program.CpuDebug)
            {
                try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "cm_cpu_dbg.txt"), DateTime.Now.ToString("HH:mm:ss.fff") + " " + cpuPct + Environment.NewLine); } catch { }
            }
            if (hasNvSmi) gpuDedicatedPct = gpuNvPct;  // 独显 = nvidia-smi 原始值
            gpuPct = Math.Max(gpuNvPct, gpuPctWmi);    // 显卡 = 所有引擎最大
            MaybeRescanHardware();

            // -memprobe 测试：每秒记录一次内存数据
            if (Program.MemProbe != null)
            {
                memProbeN++;
                if (memProbeN % 20 == 0)
                {
                    try
                    {
                        File.AppendAllText(Program.MemProbe,
                            DateTime.Now.ToString("HH:mm:ss.fff") + " free=" + (memFree / 1048576) + "MB used=" + ((memTotal - memFree) / 1048576) + "MB committed=" + (memCommitted / 1048576) + "MB cache=" + (memCacheBytes / 1048576) + "MB" + Environment.NewLine, Encoding.UTF8);
                    }
                    catch { }
                }
            }

            // 内存详情（已提交/缓存）：约每秒刷新，和任务管理器一致
            memDetailTick++;
            if (memDetailTick >= 20 && !memDetailBusy)
            {
                memDetailBusy = true;
                var mt = new Thread(delegate () { try { RefreshMemDetails(); } catch { } finally { memDetailBusy = false; } });
                mt.IsBackground = true;
                mt.Start();
            }

            // 厂商性能工具实时检测：装了自动出现、卸载后自动切换为系统电源设置
            vendorRescanTick++;
            bool needFirstVendorScan = page == 2 && !vendorToolScanned && vendorRescanTick >= 10;
            bool needMachRescan = page == 2 && vendorToolScanned && !vendorScannedWithMach && mach != null;
            if ((needFirstVendorScan || needMachRescan || (page == 2 && vendorRescanTick >= 400)) && !vendorRescanBusy)
            {
                vendorRescanTick = 0;
                vendorRescanBusy = true;
                var vt = new Thread(delegate () { try { ScanVendorTool(); } catch { } finally { vendorRescanBusy = false; } });
                vt.IsBackground = true;
                vt.Start();
            }

            if (progressActive && progressPct >= 100 && progressDoneAt != DateTime.MinValue && (DateTime.UtcNow - progressDoneAt).TotalSeconds > 4)
            {
                progressActive = false;
            }
            UpdateSplash();

            // -updcheckout：自动执行一次检查更新并把结果写入文件（测试用）
            if (Program.UpdCheckOut != null)
            {
                try
                {
                    if (!updTestStarted && phase == Phase.Done)
                    {
                        updTestStarted = true;
                        updTestStart = DateTime.UtcNow;
                        StartUpdateCheck();
                    }
                    if (updTestStarted && ((!updChecking && updLastCheck != DateTime.MinValue) || (DateTime.UtcNow - updTestStart).TotalSeconds > 25))
                    {
                        string outFile = Program.UpdCheckOut;
                        File.WriteAllText(outFile,
                            "status=" + updStatus + "\r\nver=" + updLatestVer + "\r\nurl=" + updLatestUrl +
                            "\r\nchecking=" + updChecking + "\r\nsrc=" + updSrc, Encoding.UTF8);
                        try
                        {
                            var bmpT = new Bitmap(Width, Height);
                            DrawToBitmap(bmpT, new Rectangle(0, 0, Width, Height));
                            bmpT.Save(outFile + ".png", ImageFormat.Png);
                            bmpT.Dispose();
                        }
                        catch { }
                        Program.UpdCheckOut = null;
                        try { Close(); } catch { }
                        return;
                    }
                }
                catch { }
            }

            Invalidate();
            } catch { }
        }

        bool scanStarted;
        bool scanApplied;

        void StartStartupScan()
        {
            if (scanStarted) return;
            scanStarted = true;
            var th = new Thread(delegate ()
            {
                try { HardwareScan.Run(null); } catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void ApplyScanToUi()
        {
            if (scanApplied) return;
            scanApplied = true;
            try
            {
                if (HardwareScan.Data != null && HardwareScan.Data.Machine != null)
                {
                    mach = HardwareScan.Data.Machine;
                }
                RefreshStats();
                RefreshItemSizes();
                try
                {
                    if (mach != null && !string.IsNullOrEmpty(mach.Gpu))
                    {
                        string g2 = mach.Gpu.Replace("NVIDIA", "").Replace("GeForce", "").Replace("Laptop GPU", "").Replace("Laptop", "").Trim();
                        if (g2.Length > 22) g2 = g2.Substring(0, 22);
                        if (ocGpuShort == null || ocGpuShort.Contains("读取中")) ocGpuShort = g2;
                    }
                    RefreshOcInfo();
                }
                catch { }
                Log("温度来源：Windows 热区估算，已过滤单次跳变（±5°C 波动属正常）");
                Log("硬件扫描完成 · 已自动配置界面数据");
                status = "扫描完成，已应用本机配置";
            }
            catch { }
        }

        void UpdateSplash()
        {
            if (phase == Phase.Done) return;
            switch (phase)
            {
                case Phase.FadeIn:
                    if (!sfxPlayed) { sfxPlayed = true; try { player.PlaySfx(); } catch { } }
                    fadeT += 0.033f;
                    if (fadeT >= 1.2f)
                    {
                        fadeT = 0f;
                        phase = Phase.Speak;
                        splashLine = 0;
                        PlayLine(0);
                    }
                    break;
                case Phase.Speak:
                    if (line.Length > 0)
                    {
                        double elapsed = (DateTime.UtcNow - speakStart).TotalSeconds;
                        double dur = audioDur > 0.4 ? audioDur : Math.Max(1.2, line.Length * 0.14);
                        int want = (int)Math.Min(line.Length, Math.Max(0, elapsed / (dur * 0.97) * line.Length));
                        if (want > chars)
                        {
                            springV += 3.2f + (float)(new Random().NextDouble() * 1.4);
                            lastChars = want;
                        }
                        chars = want;

                                if (chars >= line.Length && elapsed > dur + 0.25)
                        {
                            if (splashLine + 1 < phaseLineCount) { splashLine++; PlayLine(splashLine); }
                            else { phase = Phase.Scan; }
                        }
                    }
                    else if ((DateTime.UtcNow - speakStart).TotalSeconds > 0.3)
                    {
                        fadeT = 1.2f;
                        phase = Phase.FadeOut;
                    }
                    break;
                case Phase.Scan:
                    // 扫描进行中：等待完成
                        if (HardwareScan.Done)
                    {
                        ApplyScanToUi();
                        fadeT = 1.2f;
                        phase = Phase.FadeOut;
                    }
                    break;
                case Phase.FadeOut:
                    fadeT -= 0.09f;
                    if (fadeT <= 0)
                    {
                        phase = Phase.Done;
                        splashDone = true;
                        Log("界面已启动");
                    }
                    break;
            }
        }

        void PlayLine(int idx)
        {
            try
            {
                line = splashLines[idx];
                chars = 0;
                lastChars = 0;
                speakStart = DateTime.UtcNow;
                audioDur = player.PlayRes(idx + 1);
                if (audioDur <= 0.2) audioDur = Math.Max(1.4, line.Length * 0.14);
            }
            catch { }
        }

        void BuildSplashLines()
        {
            phaseLineCount = 4;
            splashLines[0] = "亲爱的开拓者欢迎您使用此软件";
            splashLines[1] = "流萤全程维护并清理您的电脑";
            splashLines[2] = "您的电脑就交给流萤好了";
            splashLines[3] = "流萤正在扫描你的电脑的各项信息中请耐心等待";
        }

        // ================= 绘制 =================
        void OnPaint(object sender, PaintEventArgs e)
        {
            try
            {
                if (buffer == null) buffer = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
                if (buffer.Width != Width || buffer.Height != Height)
                {
                    buffer.Dispose();
                    buffer = new Bitmap(Width, Height);
                }
                using (var g = Graphics.FromImage(buffer))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                    // 背景与粒子铺满整个窗口
                    DrawBg(g, phase != Phase.Done ? 0.90f : 0.80f);
                    DrawParticles(g, particles);

                    // 内容按 1000x720 设计稿等比缩放并居中
                    if (phase != Phase.Done)
                    {
                        float sc = Math.Min((float)Width / 1000f, (float)Height / 720f);
                        if (sc <= 0) sc = 1f;
                        float inEase = phase == Phase.FadeIn ? (float)Math.Min(1f, fadeT / 1.2f) : 1f;
                        float inEase3 = 1f - (float)Math.Pow(1 - inEase, 3);
                        sc *= 1f + 0.025f * (1f - inEase3);
                        viewScale = sc;
                        viewOffX = (Width - 1000f * sc) / 2f;
                        viewOffY = (Height - 720f * sc) / 2f;
                        var state = g.Save();
                        g.TranslateTransform(viewOffX, viewOffY);
                        g.ScaleTransform(sc, sc);
                        DrawSplash(g);
                        g.Restore(state);
                    }
                    else
                    {
                        viewScale = 1f; viewOffX = 0f; viewOffY = 0f;
                        if (pageAnim < 1f)
                        {
                            float t = Math.Min(1f, pageAnim);
                            float ease = 1f - (float)Math.Pow(1 - t, 3);
                            int off = (int)((1 - ease) * 46 * pageDir);
                            DrawMain(g, off);
                        }
                        else
                        {
                            DrawMain(g, 0);
                        }
                    }

                    // 窗口按钮始终贴在真实窗口右上角
                    if (phase == Phase.Done) DrawWindowButtonsReal(g, 1f);
                }
                e.Graphics.DrawImageUnscaled(buffer, 0, 0);
            }
            catch { }
        }

        void DrawBg(Graphics g, float alpha)
        {
            if (bgImage != null)
            {
                if (bgCache == null || bgCacheW != Width || bgCacheH != Height)
                {
                    try { if (bgCache != null) bgCache.Dispose(); } catch { }
                    bgCache = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
                    using (var gg = Graphics.FromImage(bgCache))
                    {
                        using (var b = new SolidBrush(Color.FromArgb(18, 24, 42))) gg.FillRectangle(b, 0, 0, bgCache.Width, bgCache.Height);
                        float sc = Math.Max((float)Width / bgImage.Width, (float)Height / bgImage.Height);
                        int dw = (int)(bgImage.Width * sc), dh = (int)(bgImage.Height * sc);
                        int dx = (Width - dw) / 2, dy = (Height - dh) / 2;
                        gg.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        gg.DrawImage(bgImage, new Rectangle(dx, dy, dw, dh));
                    }
                    bgCacheW = Width; bgCacheH = Height;
                }
                g.DrawImageUnscaled(bgCache, 0, 0);
            }
            else
            {
                using (var b = new SolidBrush(Color.FromArgb(24, 32, 54))) g.FillRectangle(b, 0, 0, Width, Height);
            }
        }

        void DrawParticles(Graphics g, List<Particle> list)
        {
            foreach (var p in list)
            {
                float pulse = (float)Math.Sin(T * 1.7 + p.Phase);
                int a = (int)(p.Alpha * (0.45 + 0.55 * (pulse + 1) / 2));
                if (a < 8) continue;
                a = (a / 16) * 16;                      // 量化，缓存有限
                int ga = ((int)(a * 0.35) / 16) * 16;
                float r = p.R * (1 + 0.3f * pulse);
                float gr = r * 2.6f;
                g.FillEllipse(GetBrush(Color.FromArgb(ga, 190, 255, 160)), p.X - gr, p.Y - gr, gr * 2, gr * 2);
                g.FillEllipse(GetBrush(Color.FromArgb(a, 235, 255, 200)), p.X - r, p.Y - r, r * 2, r * 2);
            }
        }

        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            if (w <= 0 || h <= 0) return p;
            int d = Math.Min(r * 2, Math.Min(w, h));
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        static string uiFontFamily;
        static string UiFontFamily()
        {
            if (uiFontFamily != null) return uiFontFamily;
            try
            {
                using (var col = new System.Drawing.Text.InstalledFontCollection())
                {
                    foreach (var f in col.Families)
                    {
                        if (f.Name == "Microsoft YaHei UI") { uiFontFamily = "Microsoft YaHei UI"; return uiFontFamily; }
                    }
                    foreach (var f in col.Families)
                    {
                        if (f.Name == "Microsoft YaHei") { uiFontFamily = "Microsoft YaHei"; return uiFontFamily; }
                    }
                    foreach (var f in col.Families)
                    {
                        if (f.Name == "Segoe UI") { uiFontFamily = "Segoe UI"; return uiFontFamily; }
                    }
                }
            }
            catch { }
            uiFontFamily = "Microsoft YaHei UI";
            return uiFontFamily;
        }

        float fontScale = 1f;
        bool fontScaleLoaded;
        static string FontSettingsPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LiuyingCleanMaster", "settings.ini");
        }
        void EnsureFontScaleLoaded()
        {
            if (fontScaleLoaded) return;
            fontScaleLoaded = true;
            try
            {
                string f = FontSettingsPath();
                if (File.Exists(f))
                {
                    foreach (var line in File.ReadAllLines(f))
                    {
                        if (line.Trim().StartsWith("fontScale=", StringComparison.OrdinalIgnoreCase))
                        {
                            float v;
                            if (float.TryParse(line.Substring(10).Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v))
                                fontScale = Math.Max(0.85f, Math.Min(1.30f, v));
                        }
                    }
                }
            }
            catch { }
        }
        void SaveFontScale()
        {
            try
            {
                string f = FontSettingsPath();
                string dir = Path.GetDirectoryName(f);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(f, "fontScale=" + fontScale.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            }
            catch { }
        }
        float ScreenFontFactor()
        {
            try
            {
                var wa = Screen.PrimaryScreen.WorkingArea;
                float f = Math.Min(wa.Width / 1920f, wa.Height / 1080f);
                return Math.Max(0.85f, Math.Min(1.15f, f));
            }
            catch { return 1f; }
        }
        Font GetFont(int size, bool bold)
        {
            EnsureFontScaleLoaded();
            // 统一放大并提高最小字号，减少小字发虚；再按屏幕分辨率 + 用户字号设置缩放
            int px = (int)Math.Round(size * 1.30f * ScreenFontFactor() * fontScale);
            if (px < 10) px = 10;
            if (px > 48) px = 48;
            string key = px.ToString() + (bold ? "b" : "r");
            Font f;
            if (fontCache.TryGetValue(key, out f)) return f;
            f = new Font(UiFontFamily(), px, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
            fontCache[key] = f;
            return f;
        }

        SolidBrush GetBrush(Color c)
        {
            int key = c.ToArgb();
            SolidBrush b;
            if (brushCache.TryGetValue(key, out b)) return b;
            b = new SolidBrush(c);
            brushCache[key] = b;
            return b;
        }

        Pen GetPen(Color c, float w)
        {
            string key = c.ToArgb().ToString() + "_" + w.ToString("0.0");
            Pen p;
            if (penCache.TryGetValue(key, out p)) return p;
            p = new Pen(c, w);
            penCache[key] = p;
            return p;
        }

        Color ReadableColor(Color c)
        {
            // 偏灰偏亮的文字统一加深，提升对比度，减少费眼
            if (c.ToArgb() == Color.FromArgb(84, 104, 130).ToArgb()) return Color.FromArgb(45, 60, 82);
            if (c.ToArgb() == Color.FromArgb(67, 90, 120).ToArgb()) return Color.FromArgb(38, 52, 74);
            if (c.ToArgb() == Color.FromArgb(100, 116, 139).ToArgb()) return Color.FromArgb(55, 68, 88);
            if (c.ToArgb() == Color.FromArgb(107, 114, 128).ToArgb()) return Color.FromArgb(55, 65, 81);
            if (c.ToArgb() == Color.FromArgb(148, 163, 184).ToArgb()) return Color.FromArgb(71, 85, 105);
            if (c.ToArgb() == Color.FromArgb(190, 210, 230).ToArgb()) return Color.FromArgb(60, 80, 105);
            return c;
        }

        void Txt(Graphics g, string text, int x, int y, int size, Color color, bool bold, StringAlignment align = StringAlignment.Near, int width = 200)
        {
            Font font = GetFont(size, bold);
            color = ReadableColor(color);
            SolidBrush brush = GetBrush(color);
            // 浅色字用深色描边、深色字用淡白描边：既清楚又不发虚
            int luma = (int)(0.299 * color.R + 0.587 * color.G + 0.114 * color.B);
            SolidBrush halo = GetBrush(luma > 165 ? Color.FromArgb(110, 0, 0, 0) : Color.FromArgb(30, 255, 255, 255));
            StringFormat sf = align == StringAlignment.Center ? SfCenter : (align == StringAlignment.Far ? SfRight : SfNear);
            var rect = new RectangleF(x, y, width, size * 2);
            g.DrawString(text, font, halo, new RectangleF(x - 1, y, width, size * 2), sf);
            g.DrawString(text, font, halo, new RectangleF(x + 1, y, width, size * 2), sf);
            g.DrawString(text, font, brush, rect, sf);
        }
        void DrawChibi(Graphics g, int x, int y, int h, float squashX, float squashY)
        {
            if (chibiImage == null) return;
            int w = (int)(chibiImage.Width * (double)h / chibiImage.Height);
            int nw = (int)(w * squashX);
            int nh = (int)(h * squashY);
            int nx = x + (w - nw) / 2;
            int ny = y + (h - nh);
            g.DrawImage(chibiImage, nx, ny, nw, nh);
        }

        void DrawSplash(Graphics g)
        {
            // 上下暗色渐变，突出人物
            using (var lg = new LinearGradientBrush(new Rectangle(0, 0, Width, Math.Max(1, Height)), Color.FromArgb(20, 0, 0, 0), Color.FromArgb(150, 0, 0, 0), LinearGradientMode.Vertical))
                g.FillRectangle(lg, 0, 0, Width, Height);

            float alpha = 1f;
            if (phase == Phase.FadeIn) alpha = (float)(1 - Math.Pow(1 - Math.Min(1, fadeT / 1.2f), 3));
            if (phase == Phase.FadeOut) alpha = Math.Max(0, fadeT / 1.2f);

            float talkPos = Math.Max(0, springP);
            float talkUp = Math.Max(0, -springP);
            float sqX = 1f + 0.30f * talkPos - 0.12f * talkUp;
            float sqY = 1f - 0.34f * talkPos + 0.18f * talkUp;
            float bob = (float)Math.Sin(T * 1.8) * 4 + (float)Math.Sin(T * 1.15) * 2.2f - 26 * talkPos - 18 * talkUp;

            int ch = (int)(H * 0.40f);
            int cw = chibiImage != null ? (int)(chibiImage.Width * (double)ch / chibiImage.Height) : 120;
            int cx = (int)(Width * 0.04);
            int cbottom = H - 78;
            int cy = (int)(cbottom - ch + bob);
            DrawChibi(g, cx, cy, ch, sqX, sqY);

            // 对话框
            if (line.Length > 0 && phase == Phase.Speak)
            {
                int pad = 20;
                int bodySize = Math.Max(13, Width / 62);
                var fs = new Font("Microsoft YaHei UI", bodySize, FontStyle.Regular, GraphicsUnit.Pixel);
                var full = line;
                var size = g.MeasureString(full, fs);
                int minBW = (int)(Width * 0.22), maxBW = (int)(Width * 0.36);
                int bw = (int)(size.Width + pad * 2);
                if (bw < minBW) bw = minBW;
                if (bw > maxBW) bw = maxBW;
                var sz = g.MeasureString(full, fs, bw - pad * 2);
                int bh = (int)sz.Height + 26 + 26 + pad;
                int bx = cx + cw + 26;
                int by = (int)(cbottom - bh + bob * 0.8);
                if (bx + bw > Width - 24) bx = Width - 24 - bw;
                if (by < 60) by = 60;
                if (by + bh > H - 70) by = H - 70 - bh;

                using (var b = new SolidBrush(Color.FromArgb(238, 255, 255, 255)))
                using (var p = RoundRect(bx, by, bw, bh, 16))
                    g.FillPath(b, p);
                using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1.5f))
                using (var p = RoundRect(bx, by, bw, bh, 16))
                    g.DrawPath(pen, p);

                Txt(g, "流萤", bx + pad, by + 10, Math.Max(11, Width / 76), Color.FromArgb(37, 99, 235), true, StringAlignment.Near, 120);
                var shown = chars >= full.Length ? full : full.Substring(0, Math.Max(0, chars));
                using (var b2 = new SolidBrush(Color.FromArgb(31, 41, 55)))
                    g.DrawString(shown, fs, b2, new RectangleF(bx + pad, by + 34, bw - pad * 2, bh - 60));
                Txt(g, "剩余 C 盘 " + GB(diskFree) + "   可用内存 " + GB(memFree), bx + pad, by + bh - 24, 10, Color.FromArgb(120, 31, 41, 55), false, StringAlignment.Near, bw - 40);
                fs.Dispose();
            }

            // 进度条
            int barW = 260, barX = (Width - barW) / 2, barY = H - 46;
            int total = Math.Max(1, phaseLineCount);
            float ratio = ((float)splashLine + (line.Length > 0 ? (float)chars / Math.Max(1, line.Length) : 0)) / total;
            using (var b = new SolidBrush(Color.FromArgb(60, 255, 255, 255)))
            using (var p = RoundRect(barX, barY, barW, 6, 3))
                g.FillPath(b, p);
            using (var b = new SolidBrush(Color.White))
            using (var p = RoundRect(barX, barY, Math.Max(0, (int)(barW * ratio)), 6, 3))
                g.FillPath(b, p);

            // 扫描进度文字
            if (phase == Phase.Scan || (phase == Phase.Speak && splashLine >= 3))
            {
                string scanTxt;
                if (!HardwareScan.Done && scanStarted)
                    scanTxt = "硬件扫描  " + HardwareScan.Percent + "%   " + HardwareScan.Stage;
                else if (HardwareScan.Done)
                    scanTxt = "硬件扫描完成 · 正在应用本机配置";
                else
                    scanTxt = "准备开始硬件扫描…";
                Txt(g, scanTxt, (Width - 460) / 2, H - 76, 13, Color.FromArgb(235, 225, 245, 255), false, StringAlignment.Center, 460);
                if (phase == Phase.Scan && !HardwareScan.Done)
                {
                    using (var b = new SolidBrush(Color.FromArgb(70, 255, 255, 255)))
                    using (var p = RoundRect(barX, barY - 8, barW, 4, 2)) g.FillPath(b, p);
                    int sp = (int)(barW * Math.Max(0, Math.Min(100, HardwareScan.Percent)) / 100.0);
                    using (var b = new SolidBrush(Color.FromArgb(220, 147, 197, 253)))
                    using (var p = RoundRect(barX, barY - 8, Math.Max(3, sp), 4, 2)) g.FillPath(b, p);
                }
            }
            Txt(g, "点击任意位置跳过", 20, H - 34, 11, Color.FromArgb(200, 255, 255, 255), false, StringAlignment.Near, 200);
            Txt(g, "流萤PC清理优化助手", Width - 220, H - 34, 11, Color.FromArgb(200, 225, 235, 255), false, StringAlignment.Near, 160);

            // 窗口按钮
            DrawWindowButtons(g, alpha);
            if (alpha < 1) using (var b = new SolidBrush(Color.FromArgb((int)((1 - alpha) * 255), 8, 12, 24))) g.FillRectangle(b, 0, 0, Width, Height);
        }

        void DrawWindowButtons(Graphics g, float alpha)
        {
            int sy = 13;
            rects["close"] = new Rectangle(W - 38, sy - 2, 26, 22);
            rects["min"] = new Rectangle(W - 66, sy - 2, 26, 22);
            rects["max"] = new Rectangle(W - 94, sy - 2, 26, 22);
            using (var b = new SolidBrush(Color.FromArgb((int)(255 * alpha), 255, 99, 99))) g.FillEllipse(b, W - 34, sy, 18, 18);
            using (var pen = new Pen(Color.White, 1.6f))
            {
                g.DrawLine(pen, W - 28, sy + 6, W - 22, sy + 12);
                g.DrawLine(pen, W - 22, sy + 6, W - 28, sy + 12);
            }
            using (var b = new SolidBrush(Color.FromArgb((int)(255 * alpha), 90, 110, 140))) g.FillEllipse(b, W - 62, sy, 18, 18);
            using (var pen = new Pen(Color.White, 1.8f)) g.DrawLine(pen, W - 57, sy + 9, W - 49, sy + 9);
            using (var b = new SolidBrush(Color.FromArgb((int)(255 * alpha), 96, 165, 250))) g.FillEllipse(b, W - 90, sy, 18, 18);
            using (var pen = new Pen(Color.White, 1.5f))
            {
                if (isMaximized)
                {
                    g.DrawRectangle(pen, W - 86, sy + 4, 7, 7);
                    g.DrawRectangle(pen, W - 83, sy + 7, 7, 7);
                }
                else g.DrawRectangle(pen, W - 86, sy + 4, 10, 10);
            }
        }

        void DrawWindowButtonsReal(Graphics g, float alpha)
        {
            int sy = 13;
            wbtnClose = new Rectangle(Width - 38, sy - 2, 26, 22);
            wbtnMin = new Rectangle(Width - 66, sy - 2, 26, 22);
            wbtnMax = new Rectangle(Width - 94, sy - 2, 26, 22);
            using (var b = new SolidBrush(Color.FromArgb((int)(255 * alpha), 255, 99, 99))) g.FillEllipse(b, Width - 34, sy, 18, 18);
            using (var pen = new Pen(Color.White, 1.6f))
            {
                g.DrawLine(pen, Width - 28, sy + 6, Width - 22, sy + 12);
                g.DrawLine(pen, Width - 22, sy + 6, Width - 28, sy + 12);
            }
            using (var b = new SolidBrush(Color.FromArgb((int)(255 * alpha), 90, 110, 140))) g.FillEllipse(b, Width - 62, sy, 18, 18);
            using (var pen = new Pen(Color.White, 1.8f)) g.DrawLine(pen, Width - 57, sy + 9, Width - 49, sy + 9);
            using (var b = new SolidBrush(Color.FromArgb((int)(255 * alpha), 96, 165, 250))) g.FillEllipse(b, Width - 90, sy, 18, 18);
            using (var pen = new Pen(Color.White, 1.5f))
            {
                if (isMaximized)
                {
                    g.DrawRectangle(pen, Width - 86, sy + 4, 7, 7);
                    g.DrawRectangle(pen, Width - 83, sy + 7, 7, 7);
                }
                else g.DrawRectangle(pen, Width - 86, sy + 4, 10, 10);
            }
        }

        Point ToDesign(Point pt)
        {
            if (viewScale <= 0.01f) return pt;
            return new Point((int)Math.Round((pt.X - viewOffX) / viewScale),
                             (int)Math.Round((pt.Y - viewOffY) / viewScale));
        }

        static string GB(long bytes)
        {
            return (bytes / 1073741824.0).ToString("0.0") + " GB";
        }

        static string SizeStr(long bytes)
        {
            if (bytes >= 1073741824L) return (bytes / 1073741824.0).ToString("0.0") + " GB";
            if (bytes >= 1048576L) return (bytes / 1048576.0).ToString("0.0") + " MB";
            if (bytes >= 1024L) return (bytes / 1024.0).ToString("0") + " KB";
            return bytes + " B";
        }

        void DrawRing(Graphics g, int cx, int cy, int radius, double pct, Color color, string label, string value)
        {
            int thick = Math.Max(6, (int)(radius * 0.24));
            float ringX = cx - radius + thick / 2f;
            float rY = cy - radius + thick / 2f;
            float rD = (radius - thick / 2f) * 2;

            g.DrawEllipse(GetPen(Color.FromArgb(58, 255, 255, 255), thick), ringX, rY, rD, rD);

            if (pct < 0) pct = 0;
            if (pct > 100) pct = 100;
            float sweep = (float)(360.0 * pct / 100.0);
            if (sweep > 359.5f) sweep = 359.5f;
            float startAng = -90f + (float)Math.Sin(T * 0.8) * 3f;
            if (sweep > 0.5f)
            {
                int glowA = 40 + ((int)(18 * (Math.Sin(T * 2.0) + 1) / 2) / 8) * 8;
                var glowPen = GetPen(Color.FromArgb(glowA, color.R, color.G, color.B), thick + 6f);
                glowPen.StartCap = LineCap.Round;
                glowPen.EndCap = LineCap.Round;
                g.DrawArc(glowPen, ringX, rY, rD, rD, startAng, sweep);

                var arcPen = GetPen(color, thick);
                arcPen.StartCap = LineCap.Round;
                arcPen.EndCap = LineCap.Round;
                g.DrawArc(arcPen, ringX, rY, rD, rD, startAng, sweep);
            }

            int fs = Math.Max(10, (int)(radius * 0.52));
            var f = GetFont(fs, true);
            var r1 = new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2);
            g.DrawString(value, f, GetBrush(Color.FromArgb(120, 0, 0, 0)), new RectangleF(r1.X + 1, r1.Y + 1, r1.Width, r1.Height), SfCenterLine);
            g.DrawString(value, f, GetBrush(Color.White), r1, SfCenterLine);
            Txt(g, label, cx - 40, cy + radius + 4, 10, Color.White, false, StringAlignment.Center, 80);
        }

        public int page; // 0=清理 1=工具 2=更新
        const int TBW = 112, TBH = 36, TBGAP = 12;

        void DrawLogPanel(Graphics g, int x, int y, int w, int h)
        {
            int maxShow = Math.Max(1, (h - 40) / 18);
            int show = Math.Min(logs.Count, maxShow);
            int drawH = Math.Min(h, 30 + show * 18 + 10);
            if (drawH < 54) drawH = 54;
            using (var b = new SolidBrush(Color.FromArgb(130, 252, 253, 255)))
            using (var p2 = RoundRect(x, y, w, drawH, 12)) g.FillPath(b, p2);
            Txt(g, "● " + status, x + 14, y + 7, 12, Color.FromArgb(31, 41, 55), true, StringAlignment.Near, w - 28);
            int ly = y + 28;
            for (int i = logs.Count - show; i < logs.Count; i++)
            {
                if (i < 0) continue;
                Txt(g, logs[i], x + 14, ly, 11, Color.FromArgb(235, 20, 28, 44), false, StringAlignment.Near, w - 28);
                ly += 18;
            }
        }

        void DrawBarPanel(Graphics g, int x, int y, int w, int h)
        {
            using (var b = new SolidBrush(Color.FromArgb(72, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 14)) g.FillPath(b, p2);
            using (var pen = new Pen(Color.FromArgb(120, 255, 255, 255), 1))
            using (var p2 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p2);
        }

        static int ToolbarX(int cx0, int cw0, int count)
        {
            int block = count * TBW + (count - 1) * TBGAP;
            return cx0 + Math.Max(0, (cw0 - block) / 2);
        }
        float viewScale = 1f, viewOffX, viewOffY;
        Rectangle wbtnClose, wbtnMin, wbtnMax;
        string updSrc = "";
        // 页面过渡动画
        float pageAnim = 1f;
        int pageDir = 1;
        DateTime pageAnimLast = DateTime.UtcNow;
        volatile bool scanUiApplied;

        // 厂商性能管理工具检测
        string vendorToolName = "", vendorToolKind = "", vendorToolTarget = "";
        volatile bool vendorToolScanned;
        volatile bool vendorScannedWithMach;
        DateTime vendorFoundAt = DateTime.MinValue;
        volatile bool vendorRescanBusy;
        int vendorRescanTick;
        bool vendorToolFound { get { return vendorToolKind.Length > 0; } }
        string updStatus = "尚未检查";
        Color updStatusColor = Color.FromArgb(190, 210, 230);
        string updLatestVer = "", updLatestUrl = "", updNotes = "";
        long updLatestSize = 0;
        string updLatestSha = "";
        const string OfficialPage = "https://liuying-cleanmaster.surge.sh";
        const string OfficialDownload = "https://gitee.com/numericcode/liuying-cleanmaster/releases/download/v8.2.3/LiuyingCleanMaster-v8.2.3.exe";
        const string DefaultUpdateSource = "https://liuying-cleanmaster.surge.sh/version.json";
        const string FallbackUpdateSource = "https://gitee.com/numericcode/liuying-cleanmaster/raw/master/version.txt";
        const string FallbackDownload = "https://liuying-cleanmaster.surge.sh/download.exe";
        volatile bool updDownloading;
        volatile int updDlPct;
        bool updChecking;
        DateTime updLastCheck = DateTime.MinValue;
        bool updTestStarted;
        DateTime updTestStart;

        void SetPage(int p)
        {
            if (p == page) return;
            pageDir = p > page ? 1 : -1;
            page = p;
            pageAnim = 0f;
            pageAnimLast = DateTime.UtcNow;
            try { timer.Interval = 16; } catch { }   // 过渡期间提升到 ~60fps
            try { EnsurePageServices(p); } catch { }
            Invalidate();
        }

        bool wmiPerfStarted;
        void EnsurePageServices(int p)
        {
            // 低误报：启动时不主动扫描系统；只有用户打开相关页面才启动 WMI 采集/硬件识别
            if (p >= 1 && !scanStarted) StartStartupScan();
            if (p >= 1 && p <= 3 && !wmiPerfStarted)
            {
                wmiPerfStarted = true;
                StartWmiPerfThread();
            }
            if (p == 2 && !vendorToolScanned && !vendorRescanBusy)
            {
                vendorRescanBusy = true;
                var vt2 = new Thread(delegate () { try { ScanVendorTool(); } catch { } finally { vendorRescanBusy = false; } });
                vt2.IsBackground = true;
                vt2.Start();
            }
        }

        void ToggleMaximize()
        {
            pendingMaxDrag = false;
            dragging = false;
            if (!isMaximized)
            {
                restoreBounds = Bounds;
                var wa = Screen.FromControl(this).WorkingArea;
                isMaximized = true;
                Bounds = wa;
            }
            else
            {
                isMaximized = false;
                Bounds = restoreBounds;
            }
            Invalidate();
        }

        public void RefreshAfterDiskFix(long freed, int count)
        {
            try
            {
                RefreshStats();
                RefreshItemSizes();
                status = "磁盘修复完成：处理 " + count + " 项，释放 " + SizeStr(freed);
                Log("磁盘修复完成：处理 " + count + " 项，释放 " + SizeStr(freed) + "，已同步刷新磁盘/内存/清理项占用");
                Invalidate();
            }
            catch { }
        }

        void Layout()
        {
            bool compact = Height < 700 || Width < 1080;
            int margin = compact ? 18 : 26;
            sideW = Math.Max(compact ? 190 : 220, Math.Min(340, (int)(Width * 0.22f)));
            Cx0 = sideW + margin;
            Cw0 = Math.Max(380, Width - Cx0 - margin);
            biosWideMode = page == 3 && Cw0 >= 940;
            LCardY = 58;
            LCardH = Math.Max(104, Math.Min(144, Height / 6));
            // 窗口高度不足时隐藏日志面板，把空间让给清理列表
            LLogH = Height >= 740 ? 74 : (Height >= 660 ? 56 : 0);
            if (LLogH > 0)
            {
                LLogY = Height - 16 - LLogH;
                LStatusY = LLogY - 24;
            }
            else
            {
                LLogY = Height + 10;
                LStatusY = Height - 30;
            }
            LBtnH = compact ? 38 : 42;
            LBtnY = LStatusY - LBtnH - 8;
            LListY = LCardY + LCardH + 10;
            LListH = Math.Max(96, LBtnY - 12 - LListY);
            if (Height > 980)
            {
                int cCount = items != null ? Math.Max(1, items.Count) : 13;
                int listNeeded = 46 + cCount * 34 + 30 + 172;
                if (listNeeded < 300) listNeeded = 300;
                if (LListH > listNeeded)
                {
                    LListH = listNeeded;
                    LBtnY = LListY + LListH + 18;
                    LStatusY = LBtnY + LBtnH + 10;
                    LLogY = LStatusY + 26;
                    LLogH = Math.Max(64, Height - 16 - LLogY);
                }
            }
            if (page == 0)
            {
                // 清理页：内容整体可滚动（C 盘列表 + D/E 卡片 + 按钮 + 日志都在同一画布上）
                int rowsN = items != null ? Math.Max(1, items.Count) : 13;
                cleanRowH = Height < 760 ? 26 : (Height < 1000 ? 30 : 34);
                int listContentH = 50 + rowsN * cleanRowH + 34;
                LListY = LCardY + LCardH + 12;
                LListH = Math.Min(Math.Max(140, listContentH), 780);
                cleanCardsTop = LListY + LListH + 40;
                cleanCardsH = 170;
                LBtnH = 44;
                LBtnY = cleanCardsTop + cleanCardsH + 20;
                LStatusY = LBtnY + LBtnH + 12;
                LLogY = LStatusY + 30;
                LLogH = Math.Max(100, Height - 16 - LLogY);
                cleanContentH = LLogY + LLogH + 10;
            }
            LGridY = LCardY + LCardH + 40;
            LGridRowH = 42;
            LGridColW = Math.Max(150, (Cw0 - 16) / 2);
        }

        int PageContentHeight(int pg)
        {
            if (pg == 0) return Math.Max(cleanContentH, Height + 60);
            int baseH = 720;
            if (pg == 1) baseH = 860;   // 工具页
            else if (pg == 2) baseH = 1100;  // 性能页
            else if (pg == 3) baseH = 1000;  // BIOS
            else if (pg == 4) baseH = 920;  // 关于
            // 保证每页都有可滚动余量，滚轮/点击滚动条都能看到效果
            return Math.Max(baseH, Height + 60);
        }

        Point ApplyPageScroll(Point dp)
        {
            if (dp.X >= sideW + 8 && dp.Y > 44)
                return new Point(dp.X, dp.Y + pageScrolls[page]);
            return dp;
        }

        int ScrollMax(int pg)
        {
            int ch = PageContentHeight(pg);
            return Math.Max(0, ch - Height + 40);
        }

        int ScrollCur(int pg) { return pageScrolls[pg]; }

        void SetScrollCur(int pg, int v) { pageScrolls[pg] = Math.Max(0, v); }

        void GetScrollGeometry(int pg, out Rectangle track, out Rectangle thumb, out int maxSc, out int cur)
        {
            int trackX = Width - 13, trackY = 50, trackH = Math.Max(40, Height - 66);
            track = new Rectangle(trackX, trackY, 9, trackH);
            maxSc = ScrollMax(pg);
            cur = ScrollCur(pg);
            int visible, total;
            if (pg == 0) { visible = Math.Max(1, cleanRowsFit); total = Math.Max(visible, items != null ? items.Count : visible); }
            else { visible = Math.Max(1, Height); total = Height + maxSc; }
            int thumbH = (int)((long)trackH * visible / Math.Max(1, total));
            thumbH = Math.Max(28, Math.Min(trackH, thumbH));
            int travel = Math.Max(1, trackH - thumbH);
            int thumbY = trackY + (maxSc <= 0 ? 0 : (int)((long)travel * Math.Min(maxSc, cur) / Math.Max(1, maxSc)));
            thumb = new Rectangle(trackX, thumbY, 9, thumbH);
        }

        void DrawPageScrollbar(Graphics g, int pg)
        {
            Rectangle track, thumb;
            int maxSc, cur;
            GetScrollGeometry(pg, out track, out thumb, out maxSc, out cur);
            if (track.Height <= 0) return;
            using (var tb = new SolidBrush(Color.FromArgb(165, 110, 128, 150)))
            using (var tp = RoundRect(track.X, track.Y, track.Width, track.Height, 4)) g.FillPath(tb, tp);
            using (var bb = new SolidBrush(maxSc > 0 ? Color.FromArgb(245, 55, 70, 92) : Color.FromArgb(175, 90, 105, 125)))
            using (var bp = RoundRect(thumb.X, thumb.Y, thumb.Width, thumb.Height, 4)) g.FillPath(bb, bp);
        }

        void DrawMain(Graphics g, int pageOffX)
        {
            Layout();
            rects.Clear();
            rects["close"] = new Rectangle(W - 38, 11, 26, 22);
            rects["min"] = new Rectangle(W - 66, 11, 26, 22);
            rects["max"] = new Rectangle(W - 94, 11, 26, 22);

            int titleAvail = Math.Max(90, Cx0 - 34);
            string baseTitle = "流萤PC清理优化助手";
            int titleSize = 14;
            string titleText = baseTitle;
            try
            {
                bool fit = false;
                for (int si = 0; si < 4 && !fit; si++)
                {
                    int sz = 14 - si;
                    if (g.MeasureString(baseTitle, GetFont(sz, true)).Width <= titleAvail)
                    { titleText = baseTitle; titleSize = sz; fit = true; }
                }
                if (!fit)
                {
                    titleSize = 11;
                    string t = baseTitle;
                    while (t.Length > 4 && g.MeasureString(t + "…", GetFont(titleSize, true)).Width > titleAvail)
                        t = t.Substring(0, t.Length - 1);
                    titleText = t + "…";
                }
            }
            catch { }
            Txt(g, titleText, 20, titleSize >= 14 ? 13 : 15, titleSize, Color.White, true, StringAlignment.Near, titleAvail + 4);
            DrawTabs(g);
            DrawSidebar(g);

            int pageSc = 0;
            if (true)
            {
                int ch = PageContentHeight(page);
                int maxSc = Math.Max(0, ch - Height + 40);
                if (pageScrolls[page] > maxSc) pageScrolls[page] = maxSc;
                if (pageScrolls[page] < 0) pageScrolls[page] = 0;
                pageSc = pageScrolls[page];
            }
            var stPage = g.Save();
            g.SetClip(new Rectangle(0, 44, Math.Max(1, Width), Math.Max(1, Height - 44)));
            if (pageOffX != 0) g.TranslateTransform(pageOffX, 0);
            if (pageSc != 0) g.TranslateTransform(0, -pageSc);
            if (page == 1) DrawToolsPage(g);
            else if (page == 2) DrawPerfPage(g);
            else if (page == 3) DrawBiosPage(g);
            else if (page == 4) DrawUpdatePage(g);
            else DrawCleanPage(g);
            g.Restore(stPage);
            DrawPageScrollbar(g, page);

            // 版本号固定在左下角
            string verText = "版本 v" + Application.ProductVersion;
            using (var vb = new SolidBrush(Color.FromArgb(225, 235, 245, 255)))
            using (var vp = RoundRect(16, Height - 34, 108, 22, 8)) g.FillPath(vb, vp);
            Txt(g, verText, 20, Height - 30, 10, Color.FromArgb(30, 42, 60), false, StringAlignment.Near, 120);
        }

        void DrawTabs(Graphics g)
        {
            int y = 13, h = 26, w = 76;
            int x0 = Cx0 + 8;
            string[] names = { "清 理", "工 具", "性 能", "BIOS", "关 于" };
            string[] keys = { "tab_clean", "tab_tools", "tab_perf", "tab_bios", "tab_update" };
            for (int i = 0; i < 5; i++)
            {
                int bx = x0 + i * (w + 8);
                rects[keys[i]] = new Rectangle(bx, y, w, h);
                bool active = (i == page);
                Color back = active ? Color.FromArgb(225, 59, 130, 246) : Color.FromArgb(120, 255, 255, 255);
                if (hover == keys[i] && !active) back = Color.FromArgb(175, 255, 255, 255);
                using (var b = new SolidBrush(back))
                using (var p = RoundRect(bx, y, w, h, 9)) g.FillPath(b, p);
                if (!active)
                {
                    using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1))
                    using (var p = RoundRect(bx, y, w, h, 9)) g.DrawPath(pen, p);
                }
                Txt(g, names[i], bx, y + 5, 12, Color.White, true, StringAlignment.Center, w);
            }
            if (page != 0)
            {
                int bx2 = x0 + 5 * (w + 8) + 8;
                rects["back_clean"] = new Rectangle(bx2, y, 108, h);
                using (var b = new SolidBrush(hover == "back_clean" ? Color.FromArgb(210, 16, 185, 129) : Color.FromArgb(165, 16, 185, 129)))
                using (var p = RoundRect(bx2, y, 108, h, 9)) g.FillPath(b, p);
                Txt(g, "← 返回清理", bx2, y + 5, 12, Color.White, true, StringAlignment.Center, 108);
            }
        }

        void DrawSidebar(Graphics g)
        {
            float talkPos = Math.Max(0, springP), talkUp = Math.Max(0, -springP);
            int ch2 = (int)(H * 0.30);
            int cw2 = chibiImage != null ? (int)(chibiImage.Width * (double)ch2 / chibiImage.Height) : 100;
            int cX = (SideW - cw2) / 2 + (int)chibiOffX;
            int cY = (int)(H * 0.27 + Math.Sin(T * 1.6) * 5 - 8 * talkPos) + (int)chibiOffY;
            // 允许拖到窗口内任意位置（保留 4px 边距不跑出画面）
            if (cX < 4) cX = 4;
            if (cX > W - cw2 - 4) cX = W - cw2 - 4;
            if (cY < 4) cY = 4;
            if (cY > H - ch2 - 4) cY = H - ch2 - 4;
            chibiHitRect = new Rectangle(cX, cY, cw2, ch2);
            DrawChibi(g, cX, cY, ch2, 1f + 0.06f * talkPos, 1f - 0.07f * talkPos);
            Txt(g, "流萤", 0, 424, 15, Color.White, true, StringAlignment.Center, sideW);
            Txt(g, "流萤PC清理优化助手", 0, 446, 11, Color.FromArgb(200, 235, 245, 255), false, StringAlignment.Center, SideW);
            Txt(g, "为你整理这片星空", 0, 464, 11, Color.FromArgb(200, 235, 245, 255), false, StringAlignment.Center, SideW);

            // 性能页：左侧空余区域显示「处理器 / 显卡 自动识别」卡片（随窗口大小自适应）
            if (page == 2)
            {
                int padS = sideW < 240 ? 12 : 18;
                int cw3 = sideW - padS * 2;
                int cy3 = 496;
                int ch3 = Height - 36 - cy3;
                if (ch3 >= 120 && cw3 >= 120)
                    DrawCpuGpuCard(g, padS, cy3, cw3, Math.Min(ch3, CgContentH));
            }
            // BIOS 页：左侧空余区域绘制 3D 主板示意图（窗口模式；全屏用大卡片）
            if (page == 3 && !biosWideMode)
            {
                int padS = sideW < 240 ? 12 : 18;
                int cw3 = sideW - padS * 2;
                int cy3 = 496;
                int ch3 = Height - 36 - cy3;
                if (ch3 >= 200 && cw3 >= 140)
                {
                    int mh = Math.Min(ch3, 48 + (int)((cw3 - 20) * 0.58f) + 66);
                    if (mh >= 200) DrawMiniMainboard(g, padS, cy3, cw3, mh);
                }
            }
        }

        // ================= 页面 1：清理 =================
        void DrawCleanPage(Graphics g)
        {
            int gap = 18;
            long cTotal = diskTotal, cFree = diskFree;
            if (cleanDrives.Count > 0) { cTotal = cleanDrives[0].Total; cFree = cleanDrives[0].Free; }
            int diskW = (int)((Cw0 - gap) * 0.56);
            int memW = Cw0 - gap - diskW;
            int memX = Cx0 + diskW + gap;
            DrawDriveCard(g, Cx0, LCardY, diskW, LCardH, 'C', cTotal, cFree, false, cleanDrives.Count > 0 ? cleanDrives[0].Format : "");
            DrawMemCard(g, memX, LCardY, memW, LCardH);

            int ly = LListY;
            int listW = Cw0;
            using (var lb = new SolidBrush(Color.FromArgb(105, 255, 255, 255)))
            using (var lp = RoundRect(Cx0 - 8, ly - 8, Cw0 + 16, LListH + 30, 14)) g.FillPath(lb, lp);
            Txt(g, "可清理项目", Cx0 + 22, ly + 8, 14, Color.FromArgb(31, 41, 55), true, StringAlignment.Near, 200);
            long sum = 0;
            foreach (var it in items) if (it.Checked) sum += it.Size;
            Txt(g, "已选 " + SizeStr(sum), Cx0 + listW - 320, ly + 8, 13, Color.FromArgb(38, 52, 74), false, StringAlignment.Far, 300);

            // ===== C 盘可清理列表（全部显示，页面整体滚动） =====
            var cItems = new List<CleanItem>();
            foreach (var it in items) if (it.Tag != "drive") cItems.Add(it);

            int rowY = LListY + 50;
            for (int ci = 0; ci < cItems.Count; ci++)
            {
                var it = cItems[ci];
                int itemIdx = items.IndexOf(it);
                int y = rowY + ci * cleanRowH;
                string key = "row" + itemIdx;
                rects[key] = new Rectangle(Cx0 + 12, y - 2, listW - 24, cleanRowH - 2);
                if (hover == key)
                {
                    using (var b = new SolidBrush(Color.FromArgb(45, 255, 255, 255)))
                    using (var p = RoundRect(Cx0 + 12, y - 2, listW - 24, cleanRowH - 2, 6)) g.FillPath(b, p);
                }
                DrawCleanCheck(g, it, Cx0, y);
                Color nameColor = it.Checked ? Color.FromArgb(31, 41, 55) : Color.FromArgb(84, 104, 130);
                int tagX = Cx0 + Math.Min(420, listW - 210);
                int nameW = Math.Max(120, tagX - (Cx0 + 46) - 8);
                Txt(g, it.Name, Cx0 + 46, y, 13, nameColor, false, StringAlignment.Near, nameW);
                DrawCleanRisk(g, it, tagX, y);
                Txt(g, SizeStr(it.Size), Cx0 + listW - 100, y, 13, it.Size > 1073741824L ? Color.FromArgb(239, 68, 68) : Color.FromArgb(67, 90, 120), true, StringAlignment.Near, 90);
            }

            // 备注（悬停项）
            int noteIdx = -1;
            for (int ni = 0; ni < cItems.Count; ni++)
            {
                int itemIdx2 = items.IndexOf(cItems[ni]);
                if (hover == "row" + itemIdx2) { noteIdx = ni; break; }
            }
            if (noteIdx < 0) noteIdx = 0;
            int noteY = rowY + cItems.Count * cleanRowH + 6;
            if (noteIdx < cItems.Count)
            {
                var ni2 = cItems[noteIdx];
                string advice = ni2.Advice ?? "";
                Color adviceColor = advice.Contains("建议") ? Color.FromArgb(22, 163, 74)
                    : (advice.Contains("谨慎") || advice.Contains("确认") ? Color.FromArgb(180, 83, 9) : Color.FromArgb(37, 99, 235));
                Txt(g, "备注：" + (ni2.Desc ?? ""), Cx0 + 14, noteY, 10, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, listW - 210);
                Txt(g, "｜ " + advice, Cx0 + listW - 180, noteY, 10, adviceColor, true, StringAlignment.Near, 170);
            }

            // ===== D / E 独立清理卡片（随页面一起滚动） =====
            var dcs = new List<DriveCard>();
            foreach (var dc in cleanDrives) if (dc.Letter != 'C') dcs.Add(dc);
            driveRegionVisible = dcs.Count > 0;
            if (dcs.Count > 0)
            {
                int gap3 = 22;
                int cw = (listW - gap3 * (dcs.Count - 1)) / dcs.Count;
                for (int di = 0; di < dcs.Count; di++)
                    DrawDriveCleanCard(g, Cx0 + di * (cw + gap3), cleanCardsTop, cw, cleanCardsH, dcs[di]);
            }

            // 清理进度条（按钮上方，始终可见）
            if (progressActive)
            {
                int pbX = Cx0, pbY = LBtnY - 36, pbW = Cw0, pbH = 24;
                using (var bgB = new SolidBrush(Color.FromArgb(235, 226, 232, 240)))
                using (var bgP = RoundRect(pbX, pbY, pbW, pbH, 12)) g.FillPath(bgB, bgP);
                int fillW = Math.Max(0, (int)(pbW * progressPct / 100.0));
                if (fillW > 0)
                {
                    using (var fgB = new SolidBrush(progressPct >= 100 ? Color.FromArgb(52, 211, 153) : Color.FromArgb(59, 130, 246)))
                    using (var fgP = RoundRect(pbX, pbY, fillW, pbH, 12)) g.FillPath(fgB, fgP);
                }
                Txt(g, progressStage + "  " + progressPct + "%", pbX + 12, pbY + 4, 12, Color.FromArgb(15, 23, 42), true, StringAlignment.Near, pbW - 24);
            }

            // 底部按钮
            int by2 = LBtnY, bh2 = 42;
            int bw2 = 116, gap2 = 16;
            int barX = Cx0 + Math.Max(0, (Cw0 - (bw2 * 5 + gap2 * 4)) / 2);
            string[] names = { "重新分析", "清理选中", "一键清理", "系统优化", "生成报告" };
            string[] keys = { "btn_analyze", "btn_clean_sel", "btn_clean_all", "btn_opt", "btn_report" };
            Color[] cols = {
                Color.FromArgb(59, 130, 246), Color.FromArgb(16, 185, 129), Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246), Color.FromArgb(100, 116, 139)
            };
            for (int i = 0; i < names.Length; i++)
            {
                int bx = barX + i * (bw2 + gap2);
                rects[keys[i]] = new Rectangle(bx, by2, bw2, bh2);
                bool hv = hover == keys[i];
                Color c = cols[i];
                if (hv) c = Color.FromArgb(Math.Min(255, c.R + 25), Math.Min(255, c.G + 25), Math.Min(255, c.B + 25));
                using (var b = new SolidBrush(c))
                using (var p = RoundRect(bx, by2, bw2, bh2, 10)) g.FillPath(b, p);
                Txt(g, names[i], bx, by2 + 9, 12, Color.White, true, StringAlignment.Center, bw2);
            }

            using (var sb = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
            using (var sp = RoundRect(Cx0 - 6, LStatusY - 3, 240, 22, 11)) g.FillPath(sb, sp);
            Txt(g, "● " + status, Cx0 + 2, LStatusY, 13, Color.FromArgb(31, 41, 55), false, StringAlignment.Near, 640);
            if (LLogH > 0)
            {
                int cleanMaxShow = Math.Max(1, (LLogH - 40) / 18);
                int cleanShow = Math.Min(logs.Count, cleanMaxShow);
                int cleanDrawH = Math.Max(54, Math.Min(LLogH, 30 + cleanShow * 18 + 10));
                using (var b = new SolidBrush(Color.FromArgb(185, 250, 251, 254)))
                using (var p = RoundRect(Cx0, LLogY, Cw0, cleanDrawH, 12)) g.FillPath(b, p);
                int logY = LLogY + 8;
                int show = cleanShow;
                for (int i = logs.Count - show; i < logs.Count; i++)
                {
                    if (i < 0) continue;
                    Txt(g, logs[i], Cx0 + 14, logY, 12, Color.FromArgb(245, 20, 28, 44), false, StringAlignment.Near, Cw0 - 28);
                    logY += 18;
                }
            }
        }

        // ================= 页面 3：版本更新 =================
        static string UpdateSourcePath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster", "update_source.txt");
        }

        static string ReadUpdateSource()
        {
            try
            {
                string f = UpdateSourcePath();
                if (File.Exists(f))
                {
                    string t = File.ReadAllText(f, Encoding.UTF8).Trim();
                    if (t.Length > 0 && !t.StartsWith("#")) return t;
                }
            }
            catch { }
            return DefaultUpdateSource;
        }

        void SaveUpdateSource(string src)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(UpdateSourcePath()));
                File.WriteAllText(UpdateSourcePath(), src, Encoding.UTF8);
                updSrc = src;
                Log("更新源已保存");
            }
            catch (Exception ex) { MessageBox.Show("保存失败: " + ex.Message, "提示"); }
        }

        void DrawOcSection(Graphics g, int x, int y, int w, int h)
        {
            using (var b = new SolidBrush(Color.FromArgb(178, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.FillPath(b, p2);
            using (var pen = new Pen(Color.FromArgb(140, 255, 255, 255), 1))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.DrawPath(pen, p2);

            Txt(g, "超频自定义（显卡）", x + 18, y + 12, 14, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 240);
            if (!hasNvSmi)
            {
                string gpuName = mach != null && !string.IsNullOrEmpty(mach.Gpu) ? mach.Gpu : "未知显卡";
                if (gpuName.Length > 26) gpuName = gpuName.Substring(0, 26) + "…";
                Txt(g, "当前显卡：" + gpuName, x + 18, y + 46, 11, Color.FromArgb(40, 55, 80), false, StringAlignment.Near, w - 36);
                Txt(g, "该显卡不支持软件超频（仅 NVIDIA 显卡可调）", x + 18, y + 68, 11, Color.FromArgb(180, 90, 40), false, StringAlignment.Near, w - 36);
                Txt(g, "AMD / Intel 显卡请使用厂商工具：AMD Adrenalin / Intel Arc Control", x + 18, y + 88, 10, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 36);
                return;
            }
            string ocTitleTxt = ocGpuShort ?? "";
            if ((ocTitleTxt.Length == 0 || ocTitleTxt.Contains("读取中")) && mach != null && !string.IsNullOrEmpty(mach.Gpu))
                ocTitleTxt = mach.Gpu;
            Txt(g, ocTitleTxt, x + 190, y + 15, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, w - 208);
            if (!ocInfoLoaded) RefreshOcInfo();



            int stepX = x + w - 176;
            int rowY = y + 40;
            int rowStep = Math.Max(24, Math.Min(32, (h - 92) / 3));
            string[] labels = { "功率上限 (W)", "核心锁频 (MHz)", "显存锁频 (MHz)" };
            int[] vals = { ocPower, ocCore, ocMem };
            string[] keysM = { "oc_pw_m", "oc_core_m", "oc_mem_m" };
            string[] keysP = { "oc_pw_p", "oc_core_p", "oc_mem_p" };
            for (int i = 0; i < 3; i++)
            {
                Txt(g, labels[i], x + 18, rowY + 5, 11, Color.FromArgb(30, 40, 60), false, StringAlignment.Near, 160);
                string valTxt = vals[i] <= 0 ? "自动" : (vals[i] + (i == 0 ? " W" : " MHz"));
                Txt(g, valTxt, x + w - 300, rowY + 5, 12, Color.FromArgb(16, 24, 46), true, StringAlignment.Far, 120);

                foreach (var item in new[] { Tuple.Create(keysM[i], "-"), Tuple.Create(keysP[i], "+") })
                {
                    int bx = item.Item1 == keysM[i] ? stepX : stepX + 34;
                    rects[item.Item1] = new Rectangle(bx, rowY, 28, 26);
                    bool hv = hover == item.Item1;
                    using (var b = new SolidBrush(hv ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(200, 255, 255, 255)))
                    using (var p2 = RoundRect(bx, rowY, 28, 26, 8)) g.FillPath(b, p2);
                    Txt(g, item.Item2, bx, rowY + 4, 13, hv ? Color.White : Color.FromArgb(30, 40, 60), true, StringAlignment.Center, 28);
                }
                rowY += rowStep;
            }

            int btnW = (w - 36 - 2 * 12) / 3;
            int btnY = y + h - 46;
            string[] btnKeys = { "oc_apply", "oc_reset", "oc_refresh" };
            string[] btnNames = { "应用超频", "恢复默认", "刷新读取" };
            Color[] btnColors = { Color.FromArgb(200, 59, 130, 246), Color.FromArgb(200, 245, 158, 11), Color.FromArgb(190, 100, 116, 139) };
            for (int i = 0; i < 3; i++)
            {
                int bx = x + 18 + i * (btnW + 12);
                rects[btnKeys[i]] = new Rectangle(bx, btnY, btnW, TBH);
                bool hv = hover == btnKeys[i];
                Color c = btnColors[i];
                if (hv) c = Color.FromArgb(Math.Min(255, c.R + 20), Math.Min(255, c.G + 20), Math.Min(255, c.B + 20));
                using (var b = new SolidBrush(c))
                using (var p2 = RoundRect(bx, btnY, btnW, TBH, 9)) g.FillPath(b, p2);
                Txt(g, btnNames[i], bx, btnY + 9, 11, Color.White, true, StringAlignment.Center, btnW);
            }
        }

        void DrawGuardSection(Graphics g, int x, int y, int w, int h)
        {
            using (var b = new SolidBrush(Color.FromArgb(178, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.FillPath(b, p2);
            using (var pen = new Pen(Color.FromArgb(140, 255, 255, 255), 1))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.DrawPath(pen, p2);
            if (guardCount == 0) RefreshGuardCount();
            Txt(g, "后台进程清理（手动）", x + 18, y + 12, 14, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 260);
            Txt(g, "○ 后台监控已停用（避免常驻被杀软误报）　名单 " + guardCount + " 个进程",
                x + 18, y + 42, 11, Color.FromArgb(100, 110, 130), false, StringAlignment.Near, w - 36);

            int btnW = (w - 36 - 12) / 2;
            int btnY = y + 70;
            rects["guard_toggle"] = new Rectangle(x + 18, btnY, btnW, TBH);
            bool hv1 = hover == "guard_toggle";
            Color c1 = Color.FromArgb(200, 59, 130, 246);
            if (hv1) c1 = Color.FromArgb(Math.Min(255, c1.R + 20), Math.Min(255, c1.G + 20), Math.Min(255, c1.B + 20));
            using (var b = new SolidBrush(c1))
            using (var p2 = RoundRect(x + 18, btnY, btnW, TBH, 9)) g.FillPath(b, p2);
            Txt(g, "立即清理后台一次", x + 18, btnY + 9, 11, Color.White, true, StringAlignment.Center, btnW);

            rects["guard_list"] = new Rectangle(x + 18 + btnW + 12, btnY, btnW, TBH);
            bool hv2 = hover == "guard_list";
            using (var b = new SolidBrush(hv2 ? Color.FromArgb(235, 245, 158, 11) : Color.FromArgb(200, 245, 158, 11)))
            using (var p2 = RoundRect(x + 18 + btnW + 12, btnY, btnW, TBH, 9)) g.FillPath(b, p2);
            Txt(g, "编辑守护名单", x + 18 + btnW + 12, btnY + 9, 11, Color.White, true, StringAlignment.Center, btnW);

            Txt(g, "点击后：按名单立即执行一次极限清理（不常驻）", x + 18, y + 120, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, w - 36);
            Txt(g, "名单文件：guard.txt（每行一个进程名）；只在你点击时清理一次，不后台常驻", x + 18, y + 138, 9, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, w - 36);
            Txt(g, "开启后游戏帧数更稳定，跑分前建议开启", x + 18, y + 156, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, w - 36);
        }

        string ProfileText()
        {
            if (mach == null) return "设备识别中";
            return mach.Brand + " · " + mach.FormFactor;
        }

        string[] ModeBullets(bool esports)
        {
            string form = mach == null ? "台式机（独显）" : mach.FormFactor;
            if (form.StartsWith("轻薄本"))
            {
                return esports
                    ? new[] { "电源计划：高性能", "Windows 游戏模式：开启", "GameDVR 后台录制：关闭", "游戏守护：开启（自动清后台）" }
                    : new[] { "电源计划：平衡", "Windows 游戏模式：关闭", "GameDVR 后台录制：开启", "游戏守护：关闭" };
            }
            if (form.Contains("组装机"))
            {
                return esports
                    ? new[] { "电源计划：高性能", "Windows 游戏模式：开启", "GameDVR 后台录制：关闭", "游戏守护：开启（自动清后台）" }
                    : new[] { "电源计划：平衡", "Windows 游戏模式：关闭", "GameDVR 后台录制：开启", "游戏守护：关闭" };
            }
            if (form.StartsWith("台式机"))
            {
                return esports
                    ? new[] { "电源计划：高性能", "Windows 游戏模式：开启", "GameDVR 后台录制：关闭", "游戏守护：开启（自动清后台）", "适合：游戏 / 直播 / 渲染" }
                    : new[] { "电源计划：平衡", "Windows 游戏模式：关闭", "GameDVR 后台录制：开启", "游戏守护：关闭", "适合：日常办公 / 影音" };
            }
            return esports
                ? new[] { "电源计划：高性能", "Windows 游戏模式：开启", "GameDVR 后台录制：关闭", "游戏守护：开启（自动清后台）", "适合：游戏 / 高负载任务" }
                : new[] { "电源计划：平衡", "Windows 游戏模式：关闭", "GameDVR 后台录制：开启", "游戏守护：关闭", "适合：办公 / 影音 / 省电" };
        }

        void DrawStepper(Graphics g, int x, int y, string keyM, string keyP, string value)
        {
            int bw = 26, bh = 24, gap = 4;
            int vW = 52;
            rects[keyM] = new Rectangle(x, y, bw, bh);
            bool hvM = hover == keyM;
            using (var b = new SolidBrush(hvM ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, bw, bh, 7)) g.FillPath(b, p2);
            Txt(g, "-", x, y + 2, 12, hvM ? Color.White : Color.FromArgb(30, 40, 60), true, StringAlignment.Center, bw);

            Txt(g, value, x + bw + gap, y + 3, 11, Color.FromArgb(20, 30, 50), true, StringAlignment.Center, vW);

            int xp = x + bw + gap + vW + gap;
            rects[keyP] = new Rectangle(xp, y, bw, bh);
            bool hvP = hover == keyP;
            using (var b = new SolidBrush(hvP ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 255, 255, 255)))
            using (var p2 = RoundRect(xp, y, bw, bh, 7)) g.FillPath(b, p2);
            Txt(g, "+", xp, y + 2, 12, hvP ? Color.White : Color.FromArgb(30, 40, 60), true, StringAlignment.Center, bw);
        }

        void DrawCpuTuneSection(Graphics g, int x, int y, int w, int h)
        {
            using (var b = new SolidBrush(Color.FromArgb(180, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.FillPath(b, p2);

            Txt(g, "CPU 性能调节", x + 14, y + 8, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 180);
            string plat = "";
            if (mach != null) plat = (mach.CpuVendor.Length > 0 ? mach.CpuVendor : "CPU") + " · " + mach.FormFactor;
            Txt(g, plat, x + w - 14 - 150, y + 10, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Far, 150);
            int rowY = y + 32;

            // 性能提升模式（分段按钮 / 不支持时提示）
            if (perfBoostSupported)
            {
                Txt(g, "加速模式", x + 14, rowY + 4, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 80);
                int segW = 52, segH = 24, segGap = 4;
                int sx = x + w - 14 - (segW * 3 + segGap * 2);
                string[] segNames = { "关", "标准", "激进" };
                for (int i = 0; i < 3; i++)
                {
                    int bx = sx + i * (segW + segGap);
                    string key = "cpu_b" + i;
                    rects[key] = new Rectangle(bx, rowY, segW, segH);
                    bool active = cpuBoost == i;
                    bool hv = hover == key;
                    Color c = active ? Color.FromArgb(215, 59, 130, 246) : Color.FromArgb(hv ? 230 : 200, 255, 255, 255);
                    using (var b = new SolidBrush(c))
                    using (var p2 = RoundRect(bx, rowY, segW, segH, 7)) g.FillPath(b, p2);
                    Txt(g, segNames[i], bx, rowY + 4, 10, active ? Color.White : Color.FromArgb(30, 40, 60), true, StringAlignment.Center, segW);
                }
            }
            else
            {
                Txt(g, "加速模式：当前系统不支持（已自动隐藏）", x + 14, rowY + 5, 9, Color.FromArgb(150, 90, 40), false, StringAlignment.Near, w - 28);
            }
            rowY += 30;

            // 频率上限
            Txt(g, "频率上限", x + 14, rowY + 4, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 80);
            DrawStepper(g, x + w - 14 - (26 * 2 + 4 * 3 + 52) + 0, rowY, "cpu_max_m", "cpu_max_p", cpuMax + "%");
            rowY += 30;

            // 频率下限
            Txt(g, "频率下限", x + 14, rowY + 4, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 80);
            DrawStepper(g, x + w - 14 - (26 * 2 + 4 * 3 + 52), rowY, "cpu_min_m", "cpu_min_p", cpuMin + "%");
            rowY += 30;

            if (h >= 190)
            {
                string tip = perfBoostSupported
                    ? "提示：上限决定最高性能，下限决定最低频率（越高越稳、越费电）"
                    : "该平台未提供睿频策略项，可用频率上限 / 下限调节性能";
                Txt(g, tip, x + 14, rowY + 6, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 28);
            }

            // 底部按钮
            int by = y + h - 36;
            int bw2 = (w - 28 - 8) / 2;
            rects["cpu_apply"] = new Rectangle(x + 14, by, bw2, 28);
            using (var b = new SolidBrush(hover == "cpu_apply" ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 59, 130, 246)))
            using (var p2 = RoundRect(x + 14, by, bw2, 28, 8)) g.FillPath(b, p2);
            Txt(g, "应用", x + 14, by + 4, 11, Color.White, true, StringAlignment.Center, bw2);

            rects["cpu_reset"] = new Rectangle(x + 14 + bw2 + 8, by, bw2, 28);
            using (var b = new SolidBrush(hover == "cpu_reset" ? Color.FromArgb(230, 100, 116, 139) : Color.FromArgb(195, 100, 116, 139)))
            using (var p2 = RoundRect(x + 14 + bw2 + 8, by, bw2, 28, 8)) g.FillPath(b, p2);
            Txt(g, "恢复默认", x + 14 + bw2 + 8, by + 4, 11, Color.White, true, StringAlignment.Center, bw2);
        }

        void DrawMemSection(Graphics g, int x, int y, int w, int h)
        {
            LoadMemInfo();
            using (var b = new SolidBrush(Color.FromArgb(180, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.FillPath(b, p2);

            Txt(g, "内存调节", x + 14, y + 8, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 200);
            string info = memInfoText;
            int maxChars = Math.Max(24, (w - 28) / 7);
            if (info.Length > maxChars) info = info.Substring(0, maxChars) + "…";
            Txt(g, info, x + 14, y + 32, 10, Color.FromArgb(48, 66, 96), false, StringAlignment.Near, w - 28);
            double memUsedPct = memTotal > 0 ? (memTotal - memFree) * 100.0 / memTotal : 0;
            Txt(g, "占用 " + memUsedPct.ToString("0.0") + "%　可用 " + (memFree / 1073741824.0).ToString("0.0") + " / " + (memTotal / 1073741824.0).ToString("0.0") + " GB", x + 14, y + 50, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 28);

            int btnY = y + 68;
            int bw2 = (w - 28 - 12) / 3;
            string[] keys = { "mem_mcomp", "mem_purge", "mem_vmem" };
            string[] names = { "关内存压缩", "释放待机", "虚拟内存" };
            Color[] colors = { Color.FromArgb(200, 59, 130, 246), Color.FromArgb(200, 16, 185, 129), Color.FromArgb(200, 245, 158, 11) };
            for (int i = 0; i < 3; i++)
            {
                int bx = x + 14 + i * (bw2 + 6);
                rects[keys[i]] = new Rectangle(bx, btnY, bw2, 26);
                bool hv = hover == keys[i];
                Color c = colors[i];
                if (hv) c = Color.FromArgb(Math.Min(255, c.R + 20), Math.Min(255, c.G + 20), Math.Min(255, c.B + 20));
                using (var b = new SolidBrush(c))
                using (var p2 = RoundRect(bx, btnY, bw2, 26, 7)) g.FillPath(b, p2);
                Txt(g, names[i], bx, btnY + 4, 9, Color.White, true, StringAlignment.Center, bw2);
            }

            if (memCommitLimit > 0)
                Txt(g, "已提交 " + (memCommitted / 1073741824.0).ToString("0.0") + " / " + (memCommitLimit / 1073741824.0).ToString("0.0") + " GB", x + 14, y + 104, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 28);
            if (memCacheBytes > 0)
                Txt(g, "缓存 " + (memCacheBytes / 1073741824.0).ToString("0.0") + " GB　物理内存 " + (memTotal / 1073741824.0).ToString("0.0") + " GB", x + 14, y + 122, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 28);
            Txt(g, memHintText, x + 14, y + h - 44, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 28);
            Txt(g, "软件侧只能优化占用与待机内存", x + 14, y + h - 28, 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, w - 28);
        }

        void DrawModeCard(Graphics g, int x, int y, int w, int h, bool esports)
        {
            bool active = perfMode == (esports ? 1 : 0);
            string key = esports ? "perf_esports" : "perf_normal";
            rects[key] = new Rectangle(x, y, w, h);
            bool hv = hover == key;

            int alpha = active ? 225 : (hv ? 190 : 160);
            using (var b = new SolidBrush(Color.FromArgb(alpha, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.FillPath(b, p2);
            Color accent = esports ? Color.FromArgb(251, 146, 60) : Color.FromArgb(96, 165, 250);
            using (var pen = new Pen(active ? accent : Color.FromArgb(150, 255, 255, 255), active ? 3f : 1f))
            using (var p2 = RoundRect(x, y, w, h, 16)) g.DrawPath(pen, p2);

            if (active)
            {
                using (var b = new SolidBrush(accent))
                using (var p2 = RoundRect(x + w - 92, y + 14, 76, 24, 12)) g.FillPath(b, p2);
                Txt(g, "当前使用", x + w - 92, y + 18, 10, Color.White, true, StringAlignment.Center, 76);
            }

            Txt(g, esports ? "电竞模式" : "普通模式", x + 20, y + 16, 20, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, w - 40);
            Txt(g, esports ? "释放性能，游戏优先" : "安静省电，日常优先", x + 20, y + 48, 11, Color.FromArgb(48, 66, 96), false, StringAlignment.Near, w - 40);

            string[] lines = ModeBullets(esports);
            int ly = y + 70;
            int maxBullets = Math.Min(4, lines.Length);
            for (int bi = 0; bi < maxBullets; bi++)
            {
                string line = lines[bi];
                int dotC = esports ? Color.FromArgb(251, 146, 60).ToArgb() : Color.FromArgb(96, 165, 250).ToArgb();
                using (var b = new SolidBrush(Color.FromArgb(dotC)))
                    g.FillEllipse(b, x + 22, ly + 6, 5, 5);
                Txt(g, line, x + 36, ly, 11, Color.FromArgb(30, 40, 60), false, StringAlignment.Near, w - 60);
                ly += 21;
            }

            Txt(g, active ? "已生效，点击可重新应用" : "点击立即切换到该模式", x + 20, y + h - 26, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, w - 40);
        }

        void DrawPerfResultCard(Graphics g, int x, int y, int w, int h)
        {
            using (var b = new SolidBrush(Color.FromArgb(178, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 14)) g.FillPath(b, p2);
            using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1))
            using (var p2 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p2);

            Txt(g, "性能扫描结果（实时）", x + 18, y + 10, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 260);
            bool ok = cpuTemp > 0 || gpuTemp > 0;
            Txt(g, ok ? (status.Length > 0 ? status : "扫描完成") : "正在采集…", x + 18, y + 30, 10,
                ok ? Color.FromArgb(22, 148, 92) : Color.FromArgb(180, 83, 9), false, StringAlignment.Near, w - 240);
            if (virusLastScan != DateTime.MinValue)
                Txt(g, "病毒扫描：" + virusStatus, x + w - 320, y + 12, 9, Color.FromArgb(90, 105, 128), false, StringAlignment.Far, 300);

            double memPct = memTotal > 0 ? (memTotal - memFree) * 100.0 / memTotal : 0;
            double diskPct = diskTotal > 0 ? (diskTotal - diskFree) * 100.0 / diskTotal : 0;
            string[] labels = { "CPU 占用", "GPU 占用", "内存", "C 盘" };
            string[] values = {
                cpuPct + "%",
                gpuPct + "%",
                ((int)memPct) + "%",
                diskPct.ToString("0.0") + "%"
            };
            string[] subs = {
                "温度 " + (cpuTemp > 0 ? cpuTemp + "°C" : "—"),
                "温度 " + (gpuTemp > 0 ? gpuTemp + "°C" : "—"),
                "可用 " + GB(memFree) + " / " + GB(memTotal),
                "可用 " + GB(diskFree) + " / " + GB(diskTotal)
            };
            Color[] valueColors = {
                cpuPct >= 90 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(37, 99, 235),
                gpuPct >= 95 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(234, 88, 12),
                memPct >= 90 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(139, 92, 246),
                diskPct >= 90 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(16, 130, 90)
            };
            int colW = (w - 36) / 4;
            for (int i = 0; i < 4; i++)
            {
                int bx = x + 18 + i * colW;
                Txt(g, labels[i], bx, y + 44, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, colW - 10);
                Txt(g, values[i], bx, y + 58, 14, valueColors[i], true, StringAlignment.Near, colW - 10);
                Txt(g, subs[i], bx, y + 78, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, colW - 10);
                if (i < 3)
                {
                    using (var sep = new Pen(Color.FromArgb(70, 120, 140, 165), 1))
                        g.DrawLine(sep, x + 18 + (i + 1) * colW - 8, y + 42, x + 18 + (i + 1) * colW - 8, y + h - 10);
                }
            }
        }

        void LoadGpuInfoIfNeeded()
        {
            if (gpuVramBytes > 0 || gpuDriverVer.Length > 0) return;
            try
            {
                using (var cls = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                {
                    if (cls == null) return;
                    foreach (var sub in cls.GetSubKeyNames())
                    {
                        try
                        {
                            using (var k = cls.OpenSubKey(sub))
                            {
                                if (k == null) continue;
                                string desc = Convert.ToString(k.GetValue("DriverDesc", ""));
                                if (desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    desc.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    desc.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    desc.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) < 0) continue;
                                object q = k.GetValue("HardwareInformation.qwMemorySize");
                                if (q != null && gpuVramBytes == 0) gpuVramBytes = Convert.ToInt64(q);
                                string v = Convert.ToString(k.GetValue("DriverVersion", ""));
                                if (v.Length > 0 && gpuDriverVer.Length == 0) gpuDriverVer = v;
                                if (gpuVramBytes > 0 && gpuDriverVer.Length > 0) return;
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        void DrawMainboard3D(Graphics g, int x, int y, int w, int h)
        {
            using (var bg2 = new SolidBrush(Color.FromArgb(172, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg2, p0);
            using (var pen0 = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen0, p0);

            Txt(g, "主板 3D 示意", x + 14, y + 10, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, w - 28);
            string boardName = (mach != null && mach.Board.Length > 0) ? mach.Board : "本机主板";
            Txt(g, boardName, x + 14, y + 30, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 28);

            int legendH = 46;
            int areaX = x + 10, areaY = y + 48;
            int areaW = w - 20, areaH = h - 48 - legendH - 6;
            if (areaW < 80 || areaH < 80) return;

            float bw = 1.0f, bh = 0.72f, c30 = 0.866f, s30f = 0.5f;
            float needW = (bw + bh) * c30, needH = (bw + bh) * s30f;
            float sc = Math.Min(areaW / needW, (areaH - 8) / needH) * 0.96f;
            if (sc < 1) return;
            float ox = areaX + bh * c30 * sc + (areaW - needW * sc) / 2f;
            float oy = areaY + 4 + (areaH - needH * sc) / 2f;

            Func<float, float, float, PointF> P = (u, v, z) =>
                new PointF(ox + (u - v) * c30 * sc, oy + (u + v) * s30f * sc - z * sc);

            // 板体（含厚度）
            float dep = 0.05f;
            PointF[] top = { P(0, 0, 0), P(bw, 0, 0), P(bw, bh, 0), P(0, bh, 0) };
            PointF[] bot = { P(0, 0, -dep), P(bw, 0, -dep), P(bw, bh, -dep), P(0, bh, -dep) };
            using (var sideB = new SolidBrush(Color.FromArgb(255, 20, 38, 60)))
            {
                for (int i = 0; i < 4; i++)
                {
                    int j = (i + 1) % 4;
                    g.FillPolygon(sideB, new[] { top[i], top[j], bot[j], bot[i] });
                }
            }
            using (var boardB = new SolidBrush(Color.FromArgb(255, 28, 52, 82)))
            using (var boardPen = new Pen(Color.FromArgb(200, 96, 165, 250), 1.2f))
            {
                g.FillPolygon(boardB, top);
                g.DrawPolygon(boardPen, top);
            }

            // 板面走线
            using (var tracePen = new Pen(Color.FromArgb(70, 120, 190, 240), 1f))
            {
                for (int i = 1; i <= 5; i++)
                {
                    float u = 0.12f + i * 0.13f;
                    g.DrawLine(tracePen, P(u, 0.06f, 0.001f), P(u - 0.06f, 0.30f, 0.001f));
                    g.DrawLine(tracePen, P(u - 0.06f, 0.42f, 0.001f), P(u + 0.04f, 0.66f, 0.001f));
                }
            }

            // 立体元件绘制
            Action<float, float, float, float, float, Color, Color> box = (u, v, uw, vh, hz, cTop, cSide) =>
            {
                PointF[] t = { P(u, v, hz), P(u + uw, v, hz), P(u + uw, v + vh, hz), P(u, v + vh, hz) };
                PointF[] b = { P(u, v, 0), P(u + uw, v, 0), P(u + uw, v + vh, 0), P(u, v + vh, 0) };
                using (var sb = new SolidBrush(cSide))
                {
                    g.FillPolygon(sb, new[] { t[1], t[2], b[2], b[1] });
                    g.FillPolygon(sb, new[] { t[2], t[3], b[3], b[2] });
                }
                using (var tb = new SolidBrush(cTop)) g.FillPolygon(tb, t);
                using (var tp = new Pen(Color.FromArgb(120, 255, 255, 255), 1f)) g.DrawPolygon(tp, t);
            };

            // CPU 插槽 + 风扇
            box(0.36f, 0.20f, 0.22f, 0.22f, 0.05f, Color.FromArgb(255, 148, 163, 184), Color.FromArgb(255, 71, 85, 105));
            PointF fanC = P(0.47f, 0.31f, 0.085f);
            float fanR = 0.115f * sc;
            using (var fb = new SolidBrush(Color.FromArgb(235, 30, 41, 59)))
            using (var fp = new Pen(Color.FromArgb(210, 148, 163, 184), 1.4f))
            {
                g.FillEllipse(fb, fanC.X - fanR, fanC.Y - fanR * 0.92f, fanR * 2, fanR * 1.84f);
                g.DrawEllipse(fp, fanC.X - fanR, fanC.Y - fanR * 0.92f, fanR * 2, fanR * 1.84f);
                for (int i = 0; i < 7; i++)
                {
                    double ang = Math.PI * 2 * i / 7 + 0.35;
                    g.DrawLine(fp, fanC, new PointF(fanC.X + (float)Math.Cos(ang) * fanR * 0.82f, fanC.Y + (float)Math.Sin(ang) * fanR * 0.74f));
                }
                using (var hub = new SolidBrush(Color.FromArgb(230, 203, 213, 225)))
                    g.FillEllipse(hub, fanC.X - fanR * 0.26f, fanC.Y - fanR * 0.24f, fanR * 0.52f, fanR * 0.48f);
            }

            // 内存插槽 4 条
            for (int i = 0; i < 4; i++)
                box(0.70f + i * 0.052f, 0.12f, 0.020f, 0.48f, 0.035f,
                    Color.FromArgb(255, 45, 100, 160), Color.FromArgb(255, 25, 60, 100));

            // PCIe 插槽 3 条
            box(0.16f, 0.62f, 0.62f, 0.026f, 0.030f, Color.FromArgb(255, 80, 95, 120), Color.FromArgb(255, 45, 55, 75));
            box(0.16f, 0.68f, 0.50f, 0.022f, 0.026f, Color.FromArgb(255, 70, 85, 108), Color.FromArgb(255, 40, 50, 70));
            box(0.16f, 0.735f, 0.40f, 0.020f, 0.024f, Color.FromArgb(255, 62, 76, 98), Color.FromArgb(255, 36, 45, 62));

            // 芯片组
            box(0.17f, 0.42f, 0.15f, 0.12f, 0.040f, Color.FromArgb(255, 150, 160, 172), Color.FromArgb(255, 70, 78, 90));

            // 供电模块
            for (int i = 0; i < 5; i++)
                box(0.16f + i * 0.038f, 0.115f, 0.026f, 0.052f, 0.030f, Color.FromArgb(255, 120, 132, 148), Color.FromArgb(255, 60, 68, 82));

            // I/O 接口
            box(0.02f, 0.14f, 0.035f, 0.34f, 0.075f, Color.FromArgb(255, 100, 112, 130), Color.FromArgb(255, 52, 60, 74));

            // 电容（小圆柱）
            using (var capB = new SolidBrush(Color.FromArgb(255, 56, 76, 104)))
            using (var capT = new SolidBrush(Color.FromArgb(255, 148, 163, 184)))
            {
                foreach (var cp in new[] { new[] { 0.60f, 0.56f }, new[] { 0.66f, 0.56f }, new[] { 0.30f, 0.78f }, new[] { 0.37f, 0.78f } })
                {
                    PointF c = P(cp[0], cp[1], 0.03f);
                    float cr = 0.012f * sc;
                    g.FillEllipse(capB, c.X - cr, c.Y - cr * 0.8f, cr * 2, cr * 1.6f);
                    g.FillEllipse(capT, c.X - cr * 0.6f, c.Y - cr * 0.6f, cr * 1.2f, cr * 1.0f);
                }
            }

            // 图例
            int lx = x + 12, ly = y + h - legendH + 2;
            string[] names = { "CPU 插槽", "内存插槽", "PCIe 插槽", "芯片组" };
            Color[] cols = {
                Color.FromArgb(203, 213, 225), Color.FromArgb(45, 100, 160), Color.FromArgb(80, 95, 120), Color.FromArgb(150, 160, 172)
            };
            for (int i = 0; i < names.Length; i++)
            {
                int cx2 = lx + (i % 2) * ((w - 24) / 2);
                int cy2 = ly + (i / 2) * 20;
                using (var cb = new SolidBrush(cols[i]))
                using (var cp2 = RoundRect(cx2, cy2 + 2, 9, 9, 2)) g.FillPath(cb, cp2);
                Txt(g, names[i], cx2 + 14, cy2 - 1, 9, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, (w - 24) / 2 - 16);
            }
        }

        void DrawCpuGpuCard(Graphics g, int x, int y, int w, int h)
        {
            LoadGpuInfoIfNeeded();
            using (var bg = new SolidBrush(Color.FromArgb(172, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
            using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p0);

            string cpuName = mach != null && mach.Cpu.Length > 0 ? mach.Cpu : "正在识别…";
            string gpuName = mach != null && mach.Gpu.Length > 0 ? mach.Gpu : "正在识别…";
            string cpuSub = (mach != null ? (mach.Cores + " 核 " + mach.Threads + " 线程") : "")
                + (cpuMHz > 0 ? "　当前 " + (cpuMHz / 1000.0).ToString("0.00") + " GHz" : "")
                + (cpuTemp > 0 ? "　" + cpuTemp + "°C" : "");
            string gpuSub = (gpuVramBytes > 0 ? "显存 " + (gpuVramBytes / 1073741824.0).ToString("0.0") + " GB" : "")
                + (gpuDriverVer.Length > 0 ? "　驱动 " + gpuDriverVer : "")
                + "　温度 " + (gpuTemp > 0 ? gpuTemp + "°C" : "—")
                + "　占用 " + gpuPct + "%";

            if (w < 420)
            {
                // 侧边栏窄卡片：信息挨在一起，超高时用卡片内独立滚动条
                cgCardRect = new Rectangle(x, y, w, h);
                int maxSc = Math.Max(0, CgContentH - h);
                if (cgScroll > maxSc) cgScroll = maxSc;
                if (cgScroll < 0) cgScroll = 0;
                cgTrackRect = Rectangle.Empty; cgThumbRect = Rectangle.Empty;

                var st0 = g.Save();
                g.SetClip(new Rectangle(x + 1, y + 1, Math.Max(1, w - 2), Math.Max(1, h - 2)));
                g.TranslateTransform(0, -cgScroll);
                int by = y + 10;
                Txt(g, "自动识别", x + 12, by, 12, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, w - 24);
                by += 20;
                Txt(g, "处理器 / 显卡", x + 12, by, 10, Color.FromArgb(22, 148, 92), true, StringAlignment.Near, w - 24);
                by += 24;
                Txt(g, "CPU 处理器", x + 12, by, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 24);
                by += 14;
                Txt(g, cpuName, x + 12, by, 9, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, w - 24);
                by += 16;
                Txt(g, (mach != null ? (mach.Cores + "核" + mach.Threads + "线程") : ""), x + 12, by, 8, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, w - 24);
                by += 14;
                Txt(g, (cpuMHz > 0 ? (cpuMHz / 1000.0).ToString("0.00") + " GHz" : "") + (cpuTemp > 0 ? "　" + cpuTemp + "°C" : ""),
                    x + 12, by, 8, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, w - 24);
                by += 18;
                using (var sep = new Pen(Color.FromArgb(55, 120, 140, 165), 1))
                    g.DrawLine(sep, x + 12, by, x + w - 12, by);
                by += 10;
                Txt(g, "GPU 显卡", x + 12, by, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 24);
                by += 14;
                Txt(g, gpuName, x + 12, by, 9, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, w - 24);
                by += 16;
                Txt(g, (gpuVramBytes > 0 ? "显存 " + (gpuVramBytes / 1073741824.0).ToString("0.0") + " GB" : ""), x + 12, by, 8, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, w - 24);
                by += 14;
                Txt(g, (gpuDriverVer.Length > 0 ? "驱动 " + gpuDriverVer : "") + (gpuTemp > 0 ? "　" + gpuTemp + "°C" : "") + "　" + gpuPct + "%",
                    x + 12, by, 8, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, w - 24);
                by += 18;
                using (var sep = new Pen(Color.FromArgb(55, 120, 140, 165), 1))
                    g.DrawLine(sep, x + 12, by, x + w - 12, by);
                by += 10;
                Txt(g, "整机", x + 12, by, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 24);
                by += 14;
                Txt(g, ProfileText(), x + 12, by, 9, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, w - 24);
                by += 16;
                Txt(g, (mach != null ? mach.OS : "Windows"), x + 12, by, 8, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, w - 24);
                by += 20;
                Txt(g, "数据来自系统实时读取", x + 12, by, 8, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, w - 24);
                g.Restore(st0);

                // 卡片内独立滚动条（内容超高时出现）
                if (maxSc > 0)
                {
                    int tx = x + w - 9, ty = y + 8, th = Math.Max(20, h - 16);
                    cgTrackRect = new Rectangle(tx, ty, 5, th);
                    using (var b = new SolidBrush(Color.FromArgb(60, 100, 116, 139)))
                    using (var p2 = RoundRect(tx, ty, 5, th, 2)) g.FillPath(b, p2);
                    int thumbH = Math.Max(20, (int)((long)th * h / CgContentH));
                    if (thumbH > th) thumbH = th;
                    int thumbY = ty + (int)((long)(th - thumbH) * cgScroll / maxSc);
                    cgThumbRect = new Rectangle(tx, thumbY, 5, thumbH);
                    using (var b = new SolidBrush(Color.FromArgb(210, 59, 130, 246)))
                    using (var p2 = RoundRect(tx, thumbY, 5, thumbH, 2)) g.FillPath(b, p2);
                }
                return;
            }
            bool tall = h >= 170;
            if (tall)
            {
                Txt(g, "自动识别：处理器 / 显卡", x + 16, y + 10, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, w - 32);
                Txt(g, "识别完成 · 规格来自系统实时读取", x + 16, y + 32, 9, Color.FromArgb(22, 148, 92), true, StringAlignment.Near, w - 32);

                int by = y + 62;
                using (var b = new SolidBrush(Color.FromArgb(120, 59, 130, 246)))
                using (var p2 = RoundRect(x + 16, by, 34, 34, 9)) g.FillPath(b, p2);
                Txt(g, "CPU", x + 16, by + 9, 13, Color.White, true, StringAlignment.Center, 34);
                Txt(g, "处理器", x + 60, by, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 90);
                Txt(g, cpuName, x + 60, by + 14, 11, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, w - 90);
                Txt(g, cpuSub, x + 60, by + 32, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 90);

                by += 66;
                using (var sep = new Pen(Color.FromArgb(60, 120, 140, 165), 1))
                    g.DrawLine(sep, x + 16, by, x + w - 16, by);
                by += 16;

                using (var b = new SolidBrush(Color.FromArgb(120, 234, 88, 12)))
                using (var p2 = RoundRect(x + 16, by, 34, 34, 9)) g.FillPath(b, p2);
                Txt(g, "GPU", x + 16, by + 9, 12, Color.White, true, StringAlignment.Center, 34);
                Txt(g, "独立显卡", x + 60, by, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 90);
                Txt(g, gpuName, x + 60, by + 14, 11, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, w - 90);
                Txt(g, gpuSub, x + 60, by + 32, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, w - 90);

                int fy = y + h - 56;
                using (var b = new SolidBrush(Color.FromArgb(150, 240, 244, 250)))
                using (var p2 = RoundRect(x + 12, fy, w - 24, 44, 10)) g.FillPath(b, p2);
                Txt(g, "整机：" + ProfileText() + "　·　" + (mach != null ? mach.OS : "Windows"), x + 24, fy + 6, 9, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, w - 48);
                Txt(g, "识别结果用于上面的性能调节与超频建议", x + 24, fy + 23, 9, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, w - 48);
            }
            else
            {
                Txt(g, "自动识别：处理器 / 显卡", x + 16, y + 8, 12, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 240);
                Txt(g, "识别完成", x + 16, y + 27, 9, Color.FromArgb(22, 148, 92), true, StringAlignment.Near, 100);
                int half = (w - 40) / 2;
                Txt(g, "CPU · " + cpuName, x + 16, y + 44, 10, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, half);
                Txt(g, cpuSub, x + 16, y + 62, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, half);
                Txt(g, "GPU · " + gpuName, x + 24 + half, y + 44, 10, Color.FromArgb(20, 30, 50), true, StringAlignment.Near, half);
                Txt(g, gpuSub, x + 24 + half, y + 62, 9, Color.FromArgb(70, 88, 112), false, StringAlignment.Near, half);
            }
        }

        void DrawPerfPage(Graphics g)
        {
            Txt(g, "性能模式", Cx0, 58, 18, Color.White, true, StringAlignment.Near, 300);
            using (var pb = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
            using (var pp = RoundRect(Cx0 - 6, 88, Math.Min(Cw0 + 12, 780), 24, 12)) g.FillPath(pb, pp);
            string ctrlSrc = !vendorToolScanned ? "识别中…" : ((vendorToolFound && vendorToolName.Length > 0) ? vendorToolName : "Windows 电源模式");
            Txt(g, "当前生效：" + (perfMode == 1 ? "电竞模式" : "普通模式") + "　·　已识别：" + ProfileText() + "　·　性能控制：" + ctrlSrc,
                Cx0, 92, 12, Color.FromArgb(35, 50, 70), false, StringAlignment.Near, Cw0);

            int pairW = Math.Min(Cw0, 1160);
            int pairX = Cx0 + (Cw0 - pairW) / 2;

            // 顶部右侧小按钮：重新应用 + 厂商工具
            bool haveVendor = vendorToolScanned && vendorToolFound;
            int hbY = 56, hbH = 26;
            int rbW = 148, vbW = 200, hgap = 10;
            int bx = pairX + pairW - rbW - vbW - hgap;
            rects["perf_refresh"] = new Rectangle(bx, hbY, rbW, hbH);
            using (var b = new SolidBrush(hover == "perf_refresh" ? Color.FromArgb(225, 100, 116, 139) : Color.FromArgb(195, 100, 116, 139)))
            using (var p2 = RoundRect(bx, hbY, rbW, hbH, 8)) g.FillPath(b, p2);
            Txt(g, "重新应用模式", bx, hbY + 5, 11, Color.White, true, StringAlignment.Center, rbW);
            if (haveVendor)
            {
                int vx = bx + rbW + hgap;
                rects["open_vendor"] = new Rectangle(vx, hbY, vbW, hbH);
                using (var b = new SolidBrush(hover == "open_vendor" ? Color.FromArgb(235, 220, 38, 38) : Color.FromArgb(205, 190, 30, 30)))
                using (var p2 = RoundRect(vx, hbY, vbW, hbH, 8)) g.FillPath(b, p2);
                string lbl = "打开厂商性能软件";
                Txt(g, lbl, vx, hbY + 5, 10, Color.White, true, StringAlignment.Center, vbW);
            }
            else
            {
                int vx = bx + rbW + hgap;
                rects["open_fallback"] = new Rectangle(vx, hbY, vbW, hbH);
                using (var b = new SolidBrush(hover == "open_fallback" ? Color.FromArgb(235, 16, 185, 129) : Color.FromArgb(205, 5, 150, 105)))
                using (var p2 = RoundRect(vx, hbY, vbW, hbH, 8)) g.FillPath(b, p2);
                Txt(g, "电源模式", vx, hbY + 5, 10, Color.White, true, StringAlignment.Center, vbW);
            }

            // 模式卡片
            int cardY = 124;
            int cardH = 190;
            int gap = 16;
            int cardW = (pairW - gap) / 2;
            DrawModeCard(g, pairX, cardY, cardW, cardH, false);
            DrawModeCard(g, pairX + cardW + gap, cardY, cardW, cardH, true);

            // 调节区：第一行 CPU | 内存，第二行 GPU | 守护
            int extra = Math.Max(0, Height - 720);
            int colW = (pairW - gap) / 2;
            int r1Y = cardY + cardH + 16;
            int r1H = 190;
            DrawCpuTuneSection(g, pairX, r1Y, colW, r1H);
            DrawMemSection(g, pairX + colW + gap, r1Y, colW, r1H);

            int r2Y = r1Y + r1H + 16;
            int r2H = 180;
            DrawOcSection(g, pairX, r2Y, colW, r2H);
            DrawGuardSection(g, pairX + colW + gap, r2Y, colW, r2H);

            // 底部：性能扫描结果卡片 + 日志（日志卡片在最下面）
            int stY = r2Y + r2H + 16;
            int resH = 96;
            DrawPerfResultCard(g, pairX - 8, stY, pairW + 16, resH);
            int logTop = stY + resH + 12;
            int logH = Math.Max(60, Height - 10 - logTop);
            DrawLogPanel(g, pairX - 8, logTop, pairW + 16, logH);
        }

        bool EnsureMbFrames()
        {
            if (mbAsmFrames != null) return mbAsmFrames[0] != null;
            if (mbFramesTried) return false;
            mbFramesTried = true;
            try
            {
                var a = new Image[MbFrameCount];
                var e = new Image[MbFrameCount];
                for (int i = 0; i < MbFrameCount; i++)
                {
                    a[i] = LoadResImage("mb_asm_" + i.ToString("00") + ".jpg");
                    e[i] = LoadResImage("mb_exp_" + i.ToString("00") + ".jpg");
                }
                mbAsmFrames = a; mbExpFrames = e;
                return a[0] != null;
            }
            catch { return false; }
        }

        void DrawImageAlpha(Graphics g, Image img, Rectangle dest, float alpha)
        {
            if (img == null || alpha <= 0.004f) return;
            if (alpha >= 0.996f) { g.DrawImage(img, dest); return; }
            var ia = new System.Drawing.Imaging.ImageAttributes();
            var cm = new System.Drawing.Imaging.ColorMatrix();
            cm.Matrix33 = Math.Min(1f, alpha);
            ia.SetColorMatrix(cm);
            g.DrawImage(img, dest, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia);
        }

        bool DrawMbFrameImage(Graphics g, int vx, int vy, int vw, int vh)
        {
            if (!EnsureMbFrames()) return false;
            int n = MbFrameCount;
            float f = mbYaw * 57.29578f / 360f * n;
            bool interacting = (DateTime.UtcNow - mbLastInteract).TotalMilliseconds < 260;
            int i0;
            float frac;
            if (interacting) { i0 = (int)Math.Floor(f); frac = f - (float)Math.Floor(f); }
            else { i0 = (int)Math.Round(f); frac = 0f; }
            i0 = ((i0 % n) + n) % n;
            int i1 = (i0 + 1) % n;
            Image a0 = mbAsmFrames[i0], a1 = mbAsmFrames[i1];
            Image e0 = mbExpFrames[i0], e1 = mbExpFrames[i1];
            if (a0 == null) return false;
            float sc = Math.Min((float)vw / a0.Width, (float)vh / a0.Height) * mbZoom;
            int dw = (int)(a0.Width * sc), dh = (int)(a0.Height * sc);
            int dx = vx + (vw - dw) / 2, dy = vy + (vh - dh) / 2;
            var dest = new Rectangle(dx, dy, dw, dh);
            var st = g.Save();
            try
            {
                g.SetClip(new Rectangle(vx, vy, vw, vh));
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                // 旋转插值：两帧之间平滑过渡
                DrawImageAlpha(g, a0, dest, 1f);
                DrawImageAlpha(g, a1, dest, frac);
                // 分解插值：组装帧与分解帧之间平滑过渡
                float ex = Math.Min(1f, Math.Max(0f, mbExplodeCur));
                if (ex > 0.004f)
                {
                    DrawImageAlpha(g, e0, dest, ex * (1f - frac));
                    DrawImageAlpha(g, e1, dest, ex * frac);
                }
            }
            finally { g.Restore(st); }
            try { DrawMbOverlay(g, i0, dx, dy, dw, dh, vx, vy, vw, vh); } catch { }
            return true;
        }

        static void EnsureMbAnchors()
        {
            if (mbAnchors != null) return;
            mbAnchors = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, float[]>>();
            try
            {
                var bytes = LoadResBytes("mb_anchors.json");
                if (bytes == null) return;
                string txt = Encoding.UTF8.GetString(bytes);
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
                    txt, "\"(\\d+_\\d+)\"\\s*:\\s*\\{(.*?)\\}", System.Text.RegularExpressions.RegexOptions.Singleline))
                {
                    var d = new System.Collections.Generic.Dictionary<string, float[]>();
                    foreach (System.Text.RegularExpressions.Match mm in System.Text.RegularExpressions.Regex.Matches(
                        m.Groups[2].Value, "\"([a-z]+)\"\\s*:\\s*\\[([-0-9.]+),\\s*([-0-9.]+)\\]"))
                    {
                        d[mm.Groups[1].Value] = new float[] {
                            (float)double.Parse(mm.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture),
                            (float)double.Parse(mm.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture) };
                    }
                    mbAnchors[m.Groups[1].Value] = d;
                }
            }
            catch { }
        }

        void DrawMbOverlay(Graphics g, int frame, int dx, int dy, int dw, int dh, int vx, int vy, int vw, int vh)
        {
            if (mach == null) return;
            if (vw < 320 || vh < 220) return;
            EnsureMbAnchors();
            int state = mbExplodeTarget > 0.5f ? 1 : 0;
            System.Collections.Generic.Dictionary<string, float[]> ann = null;
            if (mbAnchors != null) mbAnchors.TryGetValue(state + "_" + frame, out ann);
            Func<float, float> ax = v => dx + v / 900f * dw;
            Func<float, float> ay = v => dy + v / 720f * dh;

            bool laptop = mach.IsLaptop || mach.FormFactor.Contains("本");
            string cpuSub = (mach.Cpu.Length > 0 ? mach.Cpu : "正在识别…");
            if (mach.Cores > 0) cpuSub += " · " + mach.Cores + "核" + mach.Threads + "线程";
            string memTxt = mach.MemTotal > 0 ? Math.Round(mach.MemTotal, 1) + " GB" : "正在识别…";
            string diskTxt = "系统盘 C:";
            try { var di = new DriveInfo("C"); diskTxt = "C: 可用 " + SizeStr(di.AvailableFreeSpace) + " / " + SizeStr(di.TotalSize); } catch { }
            string osTxt = mach.OS.Length > 0 ? mach.OS : "Windows";
            string boardTxt = mach.Board.Length > 0 ? mach.Board : "本机主板";
            string biosTxt = mach.Bios.Length > 0 ? "BIOS " + mach.Bios : "";
            string gpuTxt = mach.Gpu.Length > 0 ? mach.Gpu : "正在识别…";

            string[] keys = { "cpu", "ram", "cooling", "io", "gpu", "ssd", "wifi", "board" };
            string[] titles = {
                "CPU（" + (laptop ? "BGA 焊装" : "插座") + "）", "内存", "散热模组", "I/O 接口",
                mach.HasDiscreteGpu ? "独立显卡" : "显卡", "系统硬盘", "无线网卡", "主板编号"
            };
            string[] subs = {
                cpuSub,
                memTxt + (laptop ? " · SO-DIMM ×2" : " · DIMM"),
                laptop ? "双风扇 + 铜热管 + 鳍片" : "散热器 + 风扇",
                "HDMI / USB / 音频 等",
                gpuTxt,
                diskTxt,
                "Wi-Fi / 蓝牙 模块",
                boardTxt + (biosTxt.Length > 0 ? " · " + biosTxt : "")
            };

            var st = g.Save();
            try
            {
                g.SetClip(new Rectangle(vx, vy, vw, vh));
                int lw = Math.Max(150, Math.Min(190, vw / 4));
                int lh = 40, gap = 7;
                int top = vy + 52;
                using (var fTitle = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var fSub = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular, GraphicsUnit.Pixel))
                using (var fTag = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var bFill = new SolidBrush(Color.FromArgb(205, 8, 18, 32)))
                using (var bLine = new Pen(Color.FromArgb(120, 96, 165, 250), 1f))
                using (var bText = new SolidBrush(Color.FromArgb(230, 190, 214, 245)))
                using (var bTitle = new SolidBrush(Color.FromArgb(255, 150, 200, 255)))
                using (var bDot = new SolidBrush(Color.FromArgb(220, 96, 165, 250)))
                {
                    for (int i = 0; i < keys.Length; i++)
                    {
                        bool left = i < 4;
                        int bx = left ? vx + 12 : vx + vw - 12 - lw;
                        int by = top + (i % 4) * (lh + gap);
                        if (by + lh > vy + vh - 70) break;
                        float[] a;
                        if (ann == null || !ann.TryGetValue(keys[i], out a)) a = null;
                        int ex = left ? bx + lw : bx;
                        int ey = by + lh / 2;
                        if (a != null)
                        {
                            float px = ax(a[0]), py = ay(a[1]);
                            using (var bp = new Pen(Color.FromArgb(120, 96, 165, 250), 1f))
                                g.DrawLine(bp, ex, ey, px, py);
                            g.FillEllipse(bDot, px - 2.5f, py - 2.5f, 5, 5);
                        }
                        using (var pth = RoundRect(bx, by, lw, lh, 8)) g.FillPath(bFill, pth);
                        using (var pth = RoundRect(bx, by, lw, lh, 8)) g.DrawPath(bLine, pth);
                        g.DrawString(titles[i], fTitle, bTitle, bx + 8, by + 4);
                        string sub = subs[i];
                        if (sub.Length > 26) sub = sub.Substring(0, 25) + "…";
                        g.DrawString(sub, fSub, bText, bx + 8, by + 21);
                    }
                    g.DrawString(boardTxt + " · " + mach.FormFactor + "（3D 模型 · 标注按本机扫描）", fTag, bText, vx + 16, vy + 8);
                    string line1 = "本机：" + (mach.Cpu.Length > 0 ? mach.Cpu : "CPU 识别中") + "　|　" + gpuTxt + "　|　内存 " + memTxt;
                    string line2 = "主板 " + boardTxt + (biosTxt.Length > 0 ? "　|　" + biosTxt : "") + "　|　" + diskTxt + "　|　" + osTxt;
                    using (var bBar = new SolidBrush(Color.FromArgb(200, 8, 18, 32)))
                    {
                        var r1 = new Rectangle(vx + 12, vy + vh - 52, vw - 24, 44);
                        using (var pth = RoundRect(r1.X, r1.Y, r1.Width, r1.Height, 8)) g.FillPath(bBar, pth);
                    }
                    g.DrawString(line1, fSub, bText, vx + 22, vy + vh - 48);
                    g.DrawString(line2, fSub, bText, vx + 22, vy + vh - 28);
                }
            }
            finally { g.Restore(st); }
        }

        void ApplyFakeHwForTest()
        {
            if (fakeHwApplied || mach == null) return;
            fakeHwApplied = true;
            try
            {
                string v = Environment.GetEnvironmentVariable("CM_FAKE_HW");
                if (string.IsNullOrEmpty(v)) return;
                string[] a = v.Split('|');
                if (a.Length > 0 && a[0].Length > 0) mach.Board = a[0];
                if (a.Length > 1 && a[1].Length > 0) mach.Cpu = a[1];
                if (a.Length > 2 && a[2].Length > 0) mach.Gpu = a[2];
                if (a.Length > 3) { double mt; if (double.TryParse(a[3], out mt)) mach.MemTotal = mt; }
                if (a.Length > 4 && a[4].Length > 0) mach.Bios = a[4];
                if (a.Length > 5 && a[5].Length > 0) { mach.FormFactor = a[5]; mach.IsLaptop = a[5].Contains("本"); mach.HasDiscreteGpu = true; }
                if (a.Length > 6 && a[6].Length > 0) { mach.Brand = a[6]; mach.BoardVendor = a[6]; mach.VendorCode = a[6]; }
                vendorToolScanned = false; vendorScannedWithMach = false; vendorRescanTick = 0;
                Log("测试：已注入模拟硬件信息");
            }
            catch { }
        }

        void DrawMiniMainboard(Graphics g, int x, int y, int w, int h)
        {
            using (var bg2 = new SolidBrush(Color.FromArgb(190, 10, 20, 36)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg2, p0);
            using (var pen0 = new Pen(Color.FromArgb(170, 96, 165, 250), 1.1f))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen0, p0);
            Txt(g, "主板 3D 渲染", x + 12, y + 8, 12, Color.White, true, StringAlignment.Near, w - 24);
            string bn = (mach != null && mach.Board.Length > 0) ? mach.Board : "本机主板";
            Txt(g, bn, x + 12, y + 26, 9, Color.FromArgb(170, 200, 235), false, StringAlignment.Near, w - 24);
            int iy = y + 44, ih = h - 44 - 10;
            bool useDetailImg = mach != null && mach.IsLaptop && mach.FormFactor.Contains("游戏本");
            if (useDetailImg && EnsureMbFrames() && ih > 60)
            {
                Image a = mbAsmFrames[MbFrameCount / 2];
                if (a != null)
                {
                    var st = g.Save();
                    try
                    {
                        g.SetClip(new Rectangle(x + 6, iy, w - 12, ih));
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        float sc = Math.Min((float)(w - 12) / a.Width, (float)ih / a.Height);
                        int dw = (int)(a.Width * sc), dh = (int)(a.Height * sc);
                        g.DrawImage(a, new Rectangle(x + 6 + (w - 12 - dw) / 2, iy + (ih - dh) / 2, dw, dh));
                    }
                    finally { g.Restore(st); }
                }
            }
            else
            {
                DrawMainboard3D(g, x, y, w, h);
            }
        }

        void DrawMainboard3DInteractive(Graphics g, int x, int y, int w, int h)
        {
            using (var bg2 = new SolidBrush(Color.FromArgb(228, 10, 20, 36)))
            using (var p0 = RoundRect(x, y, w, h, 16)) g.FillPath(bg2, p0);
            using (var pen0 = new Pen(Color.FromArgb(190, 96, 165, 250), 1.2f))
            using (var p0 = RoundRect(x, y, w, h, 16)) g.DrawPath(pen0, p0);

            Txt(g, "本机主板 3D 渲染（" + (mach != null && mach.FormFactor.Length > 0 ? mach.FormFactor : "通用") + " · 可分解）", x + 16, y + 10, 14, Color.White, true, StringAlignment.Near, w - 250);
            Txt(g, "拖动旋转　滚轮缩放　点「分解演示」展开各部件", x + 16, y + 30, 9, Color.FromArgb(170, 200, 235), false, StringAlignment.Near, w - 210);

            int bw = 86, bh2 = 24, gap2 = 8;
            int bx = x + w - bw * 3 - gap2 * 2 - 14, byy = y + 12;
            string explodeLabel = mbExplodeTarget > 0.5f ? "组装复原" : "分解演示";
            rects["mb_explode"] = new Rectangle(bx, byy, bw, bh2);
            using (var b = new SolidBrush(hover == "mb_explode" ? Color.FromArgb(240, 37, 99, 235) : Color.FromArgb(215, 30, 64, 175)))
            using (var p2 = RoundRect(bx, byy, bw, bh2, 8)) g.FillPath(b, p2);
            Txt(g, explodeLabel, bx, byy + 5, 10, Color.White, true, StringAlignment.Center, bw);

            int bx2 = bx + bw + gap2;
            rects["mb_reset"] = new Rectangle(bx2, byy, bw, bh2);
            using (var b = new SolidBrush(hover == "mb_reset" ? Color.FromArgb(235, 100, 116, 139) : Color.FromArgb(195, 80, 96, 118)))
            using (var p2 = RoundRect(bx2, byy, bw, bh2, 8)) g.FillPath(b, p2);
            Txt(g, "复位视角", bx2, byy + 5, 10, Color.White, true, StringAlignment.Center, bw);

            int bx3 = bx2 + bw + gap2;
            rects["mb_autorot"] = new Rectangle(bx3, byy, bw, bh2);
            using (var b = new SolidBrush(Color.FromArgb(190, 100, 116, 139)))
            using (var p2 = RoundRect(bx3, byy, bw, bh2, 8)) g.FillPath(b, p2);
            Txt(g, "静态模式", bx3, byy + 5, 10, Color.White, true, StringAlignment.Center, bw);

            int vx = x + 10, vy = y + 50, vw = w - 20, vh = h - 50 - 10;
            if (vw < 80 || vh < 80) return;
            mbViewRect = new Rectangle(vx, vy, vw, vh);
            bool useHighDetail = mach != null && mach.IsLaptop && mach.FormFactor.Contains("游戏本");
            if (useHighDetail && DrawMbFrameImage(g, vx, vy, vw, vh)) return;
            using (var vbg = new LinearGradientBrush(new Rectangle(vx, vy, vw, vh), Color.FromArgb(255, 8, 16, 30), Color.FromArgb(255, 17, 33, 54), LinearGradientMode.Vertical))
                g.FillRectangle(vbg, vx, vy, vw, vh);
            using (var vpen = new Pen(Color.FromArgb(95, 96, 165, 250), 1f))
                g.DrawRectangle(vpen, vx, vy, vw, vh);

            var st0 = g.Save();
            g.SetClip(new Rectangle(vx + 1, vy + 1, vw - 2, vh - 2));

            float ccx = vx + vw / 2f, ccy = vy + vh * 0.54f;
            float scale = Math.Min(vw / 1.18f, vh / 1.02f) * mbZoom;
            float yaw = mbYaw, pitch = mbPitch;
            float cyw = (float)Math.Cos(yaw), syw = (float)Math.Sin(yaw);
            float cpt = (float)Math.Cos(pitch), spt = (float)Math.Sin(pitch);
            Func<V3, V3> rot = p3 =>
            {
                float x1 = p3.X * cyw - p3.Y * syw;
                float y1 = p3.X * syw + p3.Y * cyw;
                float y2 = y1 * cpt - p3.Z * spt;
                float z2 = y1 * spt + p3.Z * cpt;
                return new V3(x1, y2, z2);
            };
            Func<V3, PointF> prj = p3 =>
            {
                V3 r = rot(p3);
                float dd = 3.4f;
                float f = dd / (dd + r.Y * 1.12f);
                return new PointF(ccx + r.X * scale * f, ccy - r.Z * scale * f);
            };
            Func<Color, float, Color> mul = (c, f) => Color.FromArgb(255,
                Math.Max(0, Math.Min(255, (int)(c.R * f))),
                Math.Max(0, Math.Min(255, (int)(c.G * f))),
                Math.Max(0, Math.Min(255, (int)(c.B * f))));

            var faces = new List<MbFace>();
            Action<V3, V3, V3, V3, Color> quad = (a, b3, c3, d3, col) =>
            {
                V3 ra = rot(a), rb3 = rot(b3), rc3 = rot(c3), rd3 = rot(d3);
                float ux = rb3.X - ra.X, uy = rb3.Y - ra.Y, uz = rb3.Z - ra.Z;
                float wx = rc3.X - ra.X, wy = rc3.Y - ra.Y, wz = rc3.Z - ra.Z;
                float nx = uy * wz - uz * wy, ny = uz * wx - ux * wz, nz = ux * wy - uy * wx;
                float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                if (len < 0.0001f) len = 1f;
                float light = Math.Abs(nx / len * 0.30f + ny / len * (-0.35f) + nz / len * 0.89f);
                float br = 0.55f + 0.62f * light;
                if (br > 1.2f) br = 1.2f;
                faces.Add(new MbFace
                {
                    Pts = new[] { prj(a), prj(b3), prj(c3), prj(d3) },
                    Fill = mul(col, br),
                    Depth = (ra.Y + rb3.Y + rc3.Y + rd3.Y) / 4f
                });
            };
            Action<V3[], Color> poly = (pts, col) =>
            {
                float dep = 0;
                var pf = new List<PointF>();
                for (int i = 0; i < pts.Length; i++)
                {
                    V3 r = rot(pts[i]);
                    dep += r.Y;
                    pf.Add(prj(pts[i]));
                }
                dep /= pts.Length;
                faces.Add(new MbFace { Pts = pf.ToArray(), Fill = col, Depth = dep });
            };
            Action<float, float, float, float, float, float, float, Color> box = (cx0, cy0, w0, d0, h0, k, baseZ, col) =>
            {
                float ex = (cx0 - 0.5f) * 0.32f * mbExplodeCur * k;
                float ey = (cy0 - 0.36f) * 0.22f * mbExplodeCur * k;
                float ez = baseZ + mbExplodeCur * k * 0.26f;
                float x0 = cx0 - w0 / 2 + ex, x1 = cx0 + w0 / 2 + ex;
                float y0 = cy0 - d0 / 2 + ey, y1 = cy0 + d0 / 2 + ey;
                float z0 = ez, z1 = ez + h0;
                V3 p000 = new V3(x0, y0, z0), p100 = new V3(x1, y0, z0), p110 = new V3(x1, y1, z0), p010 = new V3(x0, y1, z0);
                V3 p001 = new V3(x0, y0, z1), p101 = new V3(x1, y0, z1), p111 = new V3(x1, y1, z1), p011 = new V3(x0, y1, z1);
                quad(p001, p101, p111, p011, col);
                quad(p000, p100, p110, p010, mul(col, 0.45f));
                quad(p000, p100, p101, p001, mul(col, 0.88f));
                quad(p110, p010, p011, p111, mul(col, 0.72f));
                quad(p100, p110, p111, p101, mul(col, 0.96f));
                quad(p010, p000, p001, p011, mul(col, 0.64f));
            };

            Action flush = () =>
            {
                faces.Sort((fa, fb) => fb.Depth.CompareTo(fa.Depth));
                using (var edgePen = new Pen(Color.FromArgb(170, 150, 210, 255), 1.1f))
                {
                    foreach (var fc in faces)
                    {
                        using (var br = new SolidBrush(fc.Fill)) g.FillPolygon(br, fc.Pts);
                        g.DrawPolygon(edgePen, fc.Pts);
                    }
                }
                faces.Clear();
            };

            // 地面阴影
            PointF shC = prj(new V3(0.5f, 0.36f, 0));
            using (var shb = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillEllipse(shb, shC.X - 0.62f * scale, shC.Y - 0.20f * scale, 1.24f * scale, 0.40f * scale);

            // ===== 按识别结果渲染主板外观（笔记本 / 台式机两种） =====
            bool laptop = mach != null && (mach.IsLaptop || mach.FormFactor.Contains("本"));

            Action<V3[], float, float, Color> prism = (outline, z0, z1, col) =>
            {
                for (int i = 0; i < outline.Length; i++)
                {
                    int j = (i + 1) % outline.Length;
                    quad(new V3(outline[i].X, outline[i].Y, z0), new V3(outline[j].X, outline[j].Y, z0),
                         new V3(outline[j].X, outline[j].Y, z1), new V3(outline[i].X, outline[i].Y, z1), mul(col, 0.55f));
                }
                var top = new List<V3>();
                var bot = new List<V3>();
                foreach (var o in outline) { top.Add(new V3(o.X, o.Y, z1)); bot.Add(new V3(o.X, o.Y, z0)); }
                poly(top.ToArray(), col);
                poly(bot.ToArray(), mul(col, 0.32f));
            };

            if (laptop)
            {
                // 笔记本主板外形（带切角）
                V3[] outline = {
                    new V3(0.05f, 0.05f, 0f), new V3(0.95f, 0.05f, 0f), new V3(0.95f, 0.52f, 0f),
                    new V3(0.88f, 0.66f, 0f), new V3(0.60f, 0.69f, 0f), new V3(0.16f, 0.66f, 0f),
                    new V3(0.05f, 0.50f, 0f)
                };
                prism(outline, 0f, 0.055f, Color.FromArgb(255, 26, 72, 58));
                flush();

                // 主板丝印（白字）
                Action<float, float, string, int> silk = (sx, sy, txt, fs) =>
                {
                    PointF sp = prj(new V3(sx, sy, 0.057f));
                    using (var sb = new SolidBrush(Color.FromArgb(150, 235, 245, 240)))
                        using (var f2 = new Font("Consolas", Math.Max(7, fs), FontStyle.Regular, GraphicsUnit.Pixel))
                            g.DrawString(txt, f2, sb, sp.X - 8, sp.Y - 5);
                };

                // CPU / GPU（BGA 焊在主板上）
                box(0.36f, 0.27f, 0.15f, 0.15f, 0.020f, 0.5f, 0.055f, Color.FromArgb(255, 150, 160, 175));
                box(0.36f, 0.27f, 0.095f, 0.095f, 0.008f, 0.5f, 0.075f, Color.FromArgb(255, 70, 78, 92));
                box(0.62f, 0.27f, 0.13f, 0.13f, 0.018f, 0.5f, 0.055f, Color.FromArgb(255, 150, 160, 175));
                box(0.62f, 0.27f, 0.080f, 0.080f, 0.008f, 0.5f, 0.073f, Color.FromArgb(255, 70, 78, 92));

                // 供电/电感
                for (int i = 0; i < 6; i++)
                {
                    box(0.10f + i * 0.033f, 0.15f, 0.026f, 0.035f, 0.018f, 0.4f, 0.055f, Color.FromArgb(255, 110, 120, 135));
                    box(0.70f + i * 0.033f, 0.15f, 0.026f, 0.035f, 0.018f, 0.4f, 0.055f, Color.FromArgb(255, 110, 120, 135));
                }

                // 内存 SO-DIMM 双插槽 + 内存条
                box(0.20f, 0.55f, 0.30f, 0.030f, 0.014f, 0.3f, 0.055f, Color.FromArgb(255, 30, 34, 40));
                box(0.20f, 0.615f, 0.30f, 0.030f, 0.014f, 0.3f, 0.055f, Color.FromArgb(255, 30, 34, 40));
                box(0.20f, 0.55f, 0.28f, 0.022f, 0.024f, 1.0f, 0.072f, Color.FromArgb(255, 40, 130, 95));
                box(0.20f, 0.615f, 0.28f, 0.022f, 0.024f, 1.0f, 0.072f, Color.FromArgb(255, 40, 130, 95));

                // M.2 固态 + 无线网卡
                box(0.55f, 0.585f, 0.26f, 0.028f, 0.012f, 0.3f, 0.055f, Color.FromArgb(255, 30, 34, 40));
                box(0.55f, 0.585f, 0.23f, 0.020f, 0.010f, 1.0f, 0.070f, Color.FromArgb(255, 40, 70, 130));
                box(0.85f, 0.585f, 0.07f, 0.045f, 0.010f, 1.0f, 0.055f, Color.FromArgb(255, 40, 120, 90));

                // 电池接口 / 接口（上边缘 + 左侧电源口）
                box(0.42f, 0.655f, 0.15f, 0.020f, 0.018f, 0.3f, 0.055f, Color.FromArgb(255, 225, 228, 232));
                box(0.10f, 0.052f, 0.09f, 0.028f, 0.030f, 0.5f, 0.055f, Color.FromArgb(255, 180, 188, 198));
                box(0.22f, 0.052f, 0.07f, 0.028f, 0.028f, 0.5f, 0.055f, Color.FromArgb(255, 180, 188, 198));
                box(0.32f, 0.052f, 0.05f, 0.028f, 0.026f, 0.5f, 0.055f, Color.FromArgb(255, 180, 188, 198));
                box(0.052f, 0.14f, 0.022f, 0.08f, 0.040f, 0.5f, 0.055f, Color.FromArgb(255, 40, 44, 50));

                // EC / BIOS / 声卡小芯片
                box(0.78f, 0.15f, 0.05f, 0.05f, 0.010f, 0.3f, 0.055f, Color.FromArgb(255, 40, 44, 50));
                box(0.87f, 0.15f, 0.035f, 0.028f, 0.008f, 0.3f, 0.055f, Color.FromArgb(255, 40, 44, 50));
                box(0.80f, 0.40f, 0.05f, 0.05f, 0.008f, 0.3f, 0.055f, Color.FromArgb(255, 40, 44, 50));

                // 散热模组：热管 + 鳍片 + 双风扇（分解时整体升起）
                float hx = 0.30f * 1.5f * mbExplodeCur;
                box(0.43f, 0.40f, 0.30f, 0.030f, 0.018f, 1.5f, 0.115f, Color.FromArgb(255, 195, 115, 55));
                box(0.62f, 0.40f, 0.26f, 0.030f, 0.018f, 1.5f, 0.115f, Color.FromArgb(255, 195, 115, 55));
                for (int i = 0; i < 7; i++)
                    box(0.40f + i * 0.032f, 0.355f, 0.011f, 0.100f, 0.048f, 1.5f, 0.135f, Color.FromArgb(255, 170, 178, 190));

                Action<float, float, Color> fan3d = (fcx, fcy, fcol) =>
                {
                    float exf = (fcx - 0.5f) * 0.32f * mbExplodeCur * 1.5f;
                    float eyf = (fcy - 0.36f) * 0.22f * mbExplodeCur * 1.5f;
                    float fz = 0.055f + mbExplodeCur * 1.5f * 0.26f + 0.095f;
                    var ring = new List<V3>();
                    for (int i = 0; i < 16; i++)
                    {
                        double ang = Math.PI * 2 * i / 16;
                        ring.Add(new V3(fcx + exf + (float)Math.Cos(ang) * 0.095f, fcy + eyf + (float)Math.Sin(ang) * 0.095f, fz));
                    }
                    poly(ring.ToArray(), fcol);
                    for (int i = 0; i < 9; i++)
                    {
                        double ang = Math.PI * 2 * i / 9;
                        V3 c3 = new V3(fcx + exf, fcy + eyf, fz + 0.002f);
                        V3 b3 = new V3(fcx + exf + (float)Math.Cos(ang) * 0.088f, fcy + eyf + (float)Math.Sin(ang) * 0.088f, fz + 0.002f);
                        double ang2 = ang + 0.42;
                        V3 d3 = new V3(fcx + exf + (float)Math.Cos(ang2) * 0.052f, fcy + eyf + (float)Math.Sin(ang2) * 0.052f, fz + 0.002f);
                        quad(c3, b3, d3, c3, Color.FromArgb(255, 120, 130, 145));
                    }
                    var hub = new List<V3>();
                    for (int i = 0; i < 12; i++)
                    {
                        double ang = Math.PI * 2 * i / 12;
                        hub.Add(new V3(fcx + exf + (float)Math.Cos(ang) * 0.028f, fcy + eyf + (float)Math.Sin(ang) * 0.028f, fz + 0.004f));
                    }
                    poly(hub.ToArray(), Color.FromArgb(255, 205, 214, 226));
                };
                fan3d(0.25f, 0.46f, Color.FromArgb(255, 34, 44, 40));
                fan3d(0.74f, 0.46f, Color.FromArgb(255, 34, 44, 40));

                // 丝印
                silk(0.78f, 0.045f, "HP 8D3F", 9);
                silk(0.84f, 0.10f, "REV:1.0", 7);
                silk(0.36f, 0.235f, "U1 CPU", 7);
                silk(0.62f, 0.235f, "U2 GPU", 7);
                silk(0.21f, 0.530f, "SO-DIMM1", 7);
                silk(0.56f, 0.565f, "M.2", 7);
                silk(0.845f, 0.565f, "WLAN", 7);
                silk(0.25f, 0.50f, "FAN1", 7);
                silk(0.70f, 0.50f, "FAN2", 7);
            }
            else
            {
                // 台式机主板（ATX 风格）
                box(0.50f, 0.36f, 1.04f, 0.74f, 0.055f, 0f, 0f, Color.FromArgb(255, 45, 85, 65));
                flush();
                box(0.46f, 0.28f, 0.20f, 0.20f, 0.045f, 0.6f, 0.055f, Color.FromArgb(255, 190, 200, 215));
                for (int i = 0; i < 4; i++)
                    box(0.70f + i * 0.058f, 0.36f, 0.024f, 0.50f, 0.05f, 0.8f, 0.055f, Color.FromArgb(255, 60, 130, 200));
                box(0.46f, 0.615f, 0.62f, 0.028f, 0.035f, 0.8f, 0.055f, Color.FromArgb(255, 130, 146, 170));
                box(0.40f, 0.675f, 0.50f, 0.024f, 0.030f, 0.8f, 0.055f, Color.FromArgb(255, 115, 130, 155));
                box(0.20f, 0.46f, 0.15f, 0.12f, 0.04f, 0.8f, 0.055f, Color.FromArgb(255, 185, 195, 210));
                for (int i = 0; i < 5; i++)
                    box(0.155f + i * 0.040f, 0.155f, 0.028f, 0.055f, 0.030f, 0.8f, 0.055f, Color.FromArgb(255, 150, 162, 180));
                box(0.055f, 0.30f, 0.038f, 0.30f, 0.075f, 0.8f, 0.055f, Color.FromArgb(255, 140, 152, 170));
            }

            // 元件统一绘制（主板已单独画好，元件不会被盖住）
            flush();

            // ===== 按扫描结果标注真实硬件 =====
            string cpuShort = mach != null && mach.Cpu.Length > 0 ? mach.Cpu : "CPU";
            cpuShort = cpuShort.Replace("(R)", "").Replace("(TM)", "").Replace("(C)", "").Replace("CPU ", "").Trim();
            string gpuShort = mach != null && mach.Gpu.Length > 0 ? mach.Gpu : "显卡";
            gpuShort = gpuShort.Replace("NVIDIA ", "").Replace("AMD ", "").Replace("Intel ", "").Trim();
            string memTxt = (memTotal > 0 ? (memTotal / 1073741824.0).ToString("0.0") + " GB" : (mach != null ? mach.MemTotal.ToString("0.0") + " GB" : ""));
            string memDetail = memTxt;
            if (memInfoText != null && memInfoText.Length > 0 && memInfoText.IndexOf("读取") < 0)
            {
                string mi = memInfoText.Replace("  ", " ");
                if (mi.Length > 40) mi = mi.Substring(0, 40) + "…";
                memDetail = memTxt + "　" + mi;
            }
            string gpuDetail = gpuShort + (gpuVramBytes > 0 ? "　" + (gpuVramBytes / 1073741824.0).ToString("0.0") + " GB" : "");
            string boardDetail = (mach != null ? mach.Board : "") + (mach != null && mach.Bios.Length > 0 ? "　BIOS " + mach.Bios : "");
            boardDetail = boardDetail.Trim();
            string cpuDetail = cpuShort + (mach != null ? " · " + mach.Cores + "核" + mach.Threads + "线程" : "");
            if (cpuMHz > 0) cpuDetail += " · " + (cpuMHz / 1000.0).ToString("0.00") + " GHz";
            string ioDetail = (Directory.Exists(@"C:\Windows\Boot\EFI") ? "UEFI 启动" : "传统 BIOS") + (mach != null ? "　" + mach.OS : "");
            string diskDetail = (diskTotal > 0 ? "C: " + ((diskTotal - diskFree) / 1073741824.0).ToString("0.0") + "/" + (diskTotal / 1073741824.0).ToString("0.0") + " GB" : "C 盘");
            string powerDetail = mach != null && mach.IsLaptop ? "笔记本供电" : "ATX 供电";

            bool lap = mach != null && (mach.IsLaptop || mach.FormFactor.Contains("本"));
            string[] partNames = lap
                ? new[] { "CPU（BGA）", "独立显卡", "内存插槽", "固态硬盘", "无线网卡", "散热模组", "主板编号" }
                : new[] { "CPU 插槽", "内存插槽", "显卡 / PCIe", "芯片组 / 主板", "供电模块", "I/O 接口", "存储 C 盘" };
            string[] partInfo = lap
                ? new[] { cpuDetail, gpuDetail, memDetail, diskDetail, (mach != null ? mach.Brand + " 无线网卡" : "无线网卡"), "双风扇 + 热管散热", boardDetail }
                : new[] { cpuDetail, memDetail, gpuDetail, boardDetail, powerDetail, ioDetail, diskDetail };
            float[] hwNX = lap ? new[] { 0.36f, 0.62f, 0.34f, 0.66f, 0.86f, 0.50f, 0.20f }
                               : new[] { 0.47f, 0.82f, 0.46f, 0.20f, 0.24f, 0.06f, 0.30f };
            float[] hwNY = lap ? new[] { 0.27f, 0.27f, 0.585f, 0.585f, 0.585f, 0.40f, 0.15f }
                               : new[] { 0.30f, 0.36f, 0.66f, 0.46f, 0.16f, 0.30f, 0.78f };
            float[] hwNZ = lap ? new[] { 0.08f, 0.08f, 0.10f, 0.09f, 0.07f, 0.22f, 0.06f }
                               : new[] { 0.10f, 0.10f, 0.09f, 0.09f, 0.08f, 0.13f, 0.03f };
            float[] hwLX = { vx + 14, vx + vw * 0.60f, vx + vw * 0.56f, vx + vw * 0.08f, vx + vw * 0.06f, vx + vw * 0.06f, vx + vw * 0.46f };
            float[] hwLY = { vy + vh * 0.10f, vy + vh * 0.14f, vy + vh * 0.34f, vy + vh * 0.66f, vy + vh * 0.47f, vy + vh * 0.26f, vy + vh * 0.84f };
            using (var lp = new Pen(Color.FromArgb(165, 96, 165, 250), 1f))
            using (var nb = new SolidBrush(Color.FromArgb(150, 8, 18, 32)))
            using (var dotb = new SolidBrush(Color.FromArgb(220, 96, 165, 250)))
            {
                for (int i = 0; i < partNames.Length; i++)
                {
                    float ex = (hwNX[i] - 0.5f) * 0.32f * mbExplodeCur;
                    float ey = (hwNY[i] - 0.36f) * 0.22f * mbExplodeCur;
                    float ez = 0.05f + mbExplodeCur * 0.26f + hwNZ[i];
                    PointF pp = prj(new V3(hwNX[i] + ex, hwNY[i] + ey, ez));
                    float labelW = Math.Min(vw * 0.48f, 252f);
                    float tx = hwLX[i], ty = hwLY[i];
                    if (tx + labelW > vx + vw - 8) tx = vx + vw - 8 - labelW;
                    if (ty < vy + 4) ty = vy + 4;
                    if (ty + 34 > vy + vh - 70) ty = vy + vh - 70 - 34;
                    g.DrawLine(lp, pp, new PointF(tx + (tx > pp.X ? 8 : 8), ty + 8));
                    g.FillEllipse(dotb, pp.X - 2.5f, pp.Y - 2.5f, 5, 5);
                    using (var bp = RoundRect((int)tx, (int)ty, (int)labelW, 32, 7)) g.FillPath(nb, bp);
                    Txt(g, partNames[i], (int)tx + 7, (int)ty + 2, 9, Color.FromArgb(255, 147, 197, 253), true, StringAlignment.Near, (int)labelW - 12);
                    string sub = partInfo[i];
                    if (sub.Length > 40) sub = sub.Substring(0, 40) + "…";
                    Txt(g, sub, (int)tx + 7, (int)ty + 15, 8, Color.FromArgb(245, 240, 246, 255), false, StringAlignment.Near, (int)labelW - 12);
                }
            }

            // 底部扫描结果条
            int sumY = vy + vh - 58;
            using (var sbb = new SolidBrush(Color.FromArgb(185, 8, 18, 32)))
            using (var sbp = RoundRect(vx + 8, sumY, vw - 16, 50, 10)) g.FillPath(sbb, sbp);
            Txt(g, "扫描结果渲染：" + cpuShort + "　|　" + gpuShort, vx + 18, sumY + 5, 9, Color.FromArgb(235, 245, 255), true, StringAlignment.Near, vw - 36);
            Txt(g, "内存 " + memTxt + "　|　主板 " + (mach != null ? mach.Board : "—") + "　|　" + diskDetail + "　|　" + ioDetail,
                vx + 18, sumY + 22, 8, Color.FromArgb(190, 215, 240), false, StringAlignment.Near, vw - 36);

            g.Restore(st0);
        }

        void DrawBiosPage(Graphics g)
        {
            Txt(g, "BIOS 设置", Cx0, 58, 18, Color.White, true, StringAlignment.Near, 300);
            Txt(g, "查看本机 BIOS 信息，或一键重启进入 BIOS 设置界面",
                Cx0, 92, 12, Color.FromArgb(147, 197, 253), false, StringAlignment.Near, Cw0);

            int pairW = Math.Min(Cw0, 1160);
            int pairX = Cx0 + (Cw0 - pairW) / 2;
            int gap = 16;
            int cardW = (pairW - gap) / 2;
            int cardY = 132;
            int cardH = 258;
            bool wide = biosWideMode;
            int leftW = 0;
            if (wide)
            {
                leftW = Math.Min(780, (int)(Cw0 * 0.52f));
                pairW = Cw0 - leftW - 18;
                pairX = Cx0 + leftW + 18;
                cardW = pairW;
                cardH = 232;
            }

            // ---------- 左卡：本机 BIOS 信息 ----------
            using (var b = new SolidBrush(Color.FromArgb(185, 255, 255, 255)))
            using (var p2 = RoundRect(pairX, cardY, cardW, cardH, 16)) g.FillPath(b, p2);
            Txt(g, "本机 BIOS 信息", pairX + 18, cardY + 14, 14, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 240);
            int ry = cardY + 54;
            string uefi = Directory.Exists(@"C:\Windows\Boot\EFI") ? "UEFI（现代模式）" : "传统 BIOS / 未知";
            if (mach != null)
            {
                Txt(g, "设备型号", pairX + 18, ry, 11, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 100);
                Txt(g, mach.Brand + " " + mach.Model, pairX + 110, ry, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, cardW - 130); ry += 30;
                Txt(g, "BIOS 版本", pairX + 18, ry, 11, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 100);
                Txt(g, string.IsNullOrEmpty(mach.Bios) ? "未知" : mach.Bios, pairX + 110, ry, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, cardW - 130); ry += 30;
                Txt(g, "BIOS 日期", pairX + 18, ry, 11, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 100);
                Txt(g, string.IsNullOrEmpty(mach.BiosDate) ? "未知" : mach.BiosDate, pairX + 110, ry, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, cardW - 130); ry += 30;
                Txt(g, "主板型号", pairX + 18, ry, 11, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 100);
                Txt(g, string.IsNullOrEmpty(mach.Board) ? "未知" : mach.Board, pairX + 110, ry, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, cardW - 130); ry += 30;
            }
            Txt(g, "设备形态", pairX + 18, ry, 11, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 100);
            Txt(g, mach == null ? "未知" : mach.FormFactor, pairX + 110, ry, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, cardW - 130); ry += 30;
            Txt(g, "启动模式", pairX + 18, ry, 11, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 100);
            Txt(g, uefi, pairX + 110, ry, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, cardW - 130);

            // ---------- 右卡：进入方式 ----------
            int rx = wide ? pairX : pairX + cardW + gap;
            int cardY2 = wide ? cardY + cardH + 16 : cardY;
            int cardH2 = wide ? 214 : cardH;
            using (var b = new SolidBrush(Color.FromArgb(185, 255, 255, 255)))
            using (var p2 = RoundRect(rx, cardY2, cardW, cardH2, 16)) g.FillPath(b, p2);
            Txt(g, "如何进入 BIOS 设置", rx + 18, cardY2 + 14, 14, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 240);
            string vendorKey;
            if (mach != null)
            {
                switch (mach.VendorCode)
                {
                    case "HP": vendorKey = "开机出现 HP Logo 时连续按 F10（部分机型先按 Esc 再选 F10）"; break;
                    case "Lenovo": vendorKey = "开机连续按 F2 或 Fn+F2，部分小新/拯救者可按 Novo 小孔键"; break;
                    case "ASUS": vendorKey = "开机连续按 F2 或 Del（ROG/天选系列用 F2）"; break;
                    case "Dell": vendorKey = "开机出现 Dell Logo 时连续按 F2（部分机型 F12 引导菜单）"; break;
                    case "Acer": vendorKey = "开机出现 Acer Logo 时连续按 F2"; break;
                    case "MSI": vendorKey = "开机连续按 Del 进入 BIOS"; break;
                    case "HUAWEI": vendorKey = "开机连续按 F2 进入 BIOS"; break;
                    case "SAMSUNG": vendorKey = "开机连续按 F2 进入 BIOS"; break;
                    case "DIY":
                        {
                            string bv = string.IsNullOrEmpty(mach.BoardVendor) ? "主板" : mach.BoardVendor;
                            vendorKey = "主板 " + bv + "：开机连续按 Del（部分主板 F2 / F12）";
                        }
                        break;
                    default:
                        {
                            string bv = string.IsNullOrEmpty(mach.BoardVendor) ? "" : mach.BoardVendor;
                            vendorKey = "开机按 Del 或 F2" + (bv.Length > 0 ? "（主板：" + bv + "）" : "（不同品牌按键不同）");
                        }
                        break;
                }
                vendorKey = "• 方法二：" + vendorKey;
            }
            else vendorKey = "• 方法二：开机按 Del 或 F2（不同品牌按键不同）";
            string[] tips = {
                "• 方法一：点下方「重启并进入 BIOS」，电脑会立即重启",
                "  并自动进入 BIOS 设置界面（需 UEFI 支持）",
                vendorKey,
                "• 方法三：部分机型按 Del / F2 / Esc 进入",
                "• 建议修改前拍照记录原设置，避免误改"
            };
            int ty = cardY2 + 50;
            foreach (var t in tips)
            {
                Txt(g, t, rx + 18, ty, 11, Color.FromArgb(30, 40, 60), false, StringAlignment.Near, cardW - 36);
                ty += 24;
            }
            Txt(g, "注：笔记本请插好电源再重启，避免进入 BIOS 时断电", rx + 18, cardY2 + cardH2 - 34, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, cardW - 36);

            // ---------- 按钮行 ----------
            int by = wide ? cardY2 + cardH2 + 20 : cardY + cardH + 22;
            DrawBarPanel(g, pairX - 8, by - 10, pairW + 16, TBH + 20);
            int btnGap = 12;
            int btnW = (pairW - 2 * btnGap) / 3;
            string[] bKeys = { "bios_enter", "bios_copy", "bios_sysinfo" };
            string[] bNames = { "重启并进入 BIOS", "复制 BIOS 信息", "打开系统信息" };
            Color[] bColors = { Color.FromArgb(210, 239, 68, 68), Color.FromArgb(200, 100, 116, 139), Color.FromArgb(200, 59, 130, 246) };
            for (int i = 0; i < 3; i++)
            {
                int bx = pairX + i * (btnW + btnGap);
                rects[bKeys[i]] = new Rectangle(bx, by, btnW, TBH);
                bool hv = hover == bKeys[i];
                Color c = bColors[i];
                if (hv) c = Color.FromArgb(Math.Min(255, c.R + 22), Math.Min(255, c.G + 22), Math.Min(255, c.B + 22));
                using (var b = new SolidBrush(c))
                using (var p2 = RoundRect(bx, by, btnW, TBH, 9)) g.FillPath(b, p2);
                Txt(g, bNames[i], bx, by + 9, 12, Color.White, true, StringAlignment.Center, btnW);
            }

            // ---------- 日志 ----------
            int logY = by + TBH + 20;
            int logH = Math.Max(70, Height - 18 - logY);
            if (wide)
            {
                int bigH = logY + logH - 132;
                if (bigH > 200)
                {
                    try { DrawMainboard3DInteractive(g, Cx0, 132, leftW, bigH); }
                    catch (Exception ex)
                    {
                        try { System.IO.File.AppendAllText(@"C:\Users\25676\tools\pcclean\mb_err.txt", ex.ToString() + "\r\n"); } catch { }
                    }
                }
            }
            DrawLogPanel(g, pairX - 8, logY, pairW + 16, logH);
        }

        void DrawUpdatePage(Graphics g)
        {
            Txt(g, "关于软件", Cx0, 58, 18, Color.White, true, StringAlignment.Near, 300);
            Txt(g, "当前版本  v" + Application.ProductVersion + "　·　流萤PC清理优化助手（独立原生版）",
                Cx0, 92, 13, Color.FromArgb(147, 197, 253), true, StringAlignment.Near, Cw0);
            string last = updLastCheck == DateTime.MinValue ? "尚未检查" : updLastCheck.ToString("yyyy-MM-dd HH:mm:ss");
            Txt(g, "上次检查：" + last, Cx0, 116, 10, Color.FromArgb(176, 200, 224), false, StringAlignment.Near, 380);

            Txt(g, "更新源：", Cx0, 140, 11, Color.FromArgb(176, 200, 224), false, StringAlignment.Near, 70);
            string srcShow = updSrc.Length == 0 ? "（未设置）" : (updSrc.Length > 58 ? updSrc.Substring(0, 58) + "…" : updSrc);
            Txt(g, srcShow, Cx0 + 62, 140, 11, Color.FromArgb(235, 245, 255), false, StringAlignment.Near, Cw0 - 80);

            // 第一行：版本更新操作
            int updGap = TBGAP;
            int updW = (Cw0 - 4 * updGap) / 5;
            int updBarY = 176;
            DrawBarPanel(g, Cx0 - 8, updBarY - 10, Cw0 + 16, TBH + 20);
            string[] updKeys = { "upd_check", "upd_open", "upd_dl", "upd_copy", "upd_src" };
            string[] updLabels = { updChecking ? "检查中…" : "检查更新", "打开下载页", updDownloading ? ("下载 " + updDlPct + "%") : "软件内更新", "复制版本信息", "修改更新源" };
            Color[] updColors = {
                Color.FromArgb(200, 59, 130, 246),
                Color.FromArgb(200, 16, 185, 129),
                updDownloading ? Color.FromArgb(200, 245, 158, 11) : Color.FromArgb(200, 139, 92, 246),
                Color.FromArgb(185, 100, 116, 139),
                Color.FromArgb(185, 100, 116, 139)
            };
            for (int i = 0; i < updKeys.Length; i++)
            {
                int bx = Cx0 + i * (updW + updGap);
                rects[updKeys[i]] = new Rectangle(bx, updBarY, updW, TBH);
                bool hv = hover == updKeys[i];
                Color c = updColors[i];
                if (hv) c = Color.FromArgb(Math.Min(255, c.R + 25), Math.Min(255, c.G + 25), Math.Min(255, c.B + 25));
                using (var b = new SolidBrush(c))
                using (var pp = RoundRect(bx, updBarY, updW, TBH, 9)) g.FillPath(b, pp);
                Txt(g, updLabels[i], bx, updBarY + 9, 11, Color.White, true, StringAlignment.Center, updW);
            }

            // 第二行：问题反馈 / 误报说明 / 关于软件
            int row2Y = updBarY + TBH + 20;
            int thirdW = (Cw0 - 24) / 3;
            rects["feedback"] = new Rectangle(Cx0, row2Y, thirdW, TBH);
            using (var b = new SolidBrush(hover == "feedback" ? Color.FromArgb(235, 16, 185, 129) : Color.FromArgb(205, 16, 185, 129)))
            using (var pp = RoundRect(Cx0, row2Y, thirdW, TBH, 9)) g.FillPath(b, pp);
            Txt(g, "问题反馈 / 联系方式", Cx0, row2Y + 9, 12, Color.White, true, StringAlignment.Center, thirdW);

            rects["av_help"] = new Rectangle(Cx0 + thirdW + 12, row2Y, thirdW, TBH);
            using (var b = new SolidBrush(hover == "av_help" ? Color.FromArgb(235, 234, 88, 12) : Color.FromArgb(205, 194, 65, 12)))
            using (var pp = RoundRect(Cx0 + thirdW + 12, row2Y, thirdW, TBH, 9)) g.FillPath(b, pp);
            Txt(g, "误报说明 / 添加信任", Cx0 + thirdW + 12, row2Y + 9, 12, Color.White, true, StringAlignment.Center, thirdW);

            rects["about"] = new Rectangle(Cx0 + 2 * (thirdW + 12), row2Y, thirdW, TBH);
            using (var b = new SolidBrush(hover == "about" ? Color.FromArgb(235, 100, 116, 139) : Color.FromArgb(205, 100, 116, 139)))
            using (var pp = RoundRect(Cx0 + 2 * (thirdW + 12), row2Y, thirdW, TBH, 9)) g.FillPath(b, pp);
            Txt(g, "教学视频 / 新手教程", Cx0 + 2 * (thirdW + 12), row2Y + 9, 12, Color.White, true, StringAlignment.Center, thirdW);

            // 第三行：显示字号调节
            int row3Y = row2Y + TBH + 12;
            int thirdW2 = (Cw0 - 24) / 3;
            EnsureFontScaleLoaded();
            int pct = (int)Math.Round(fontScale * 100);
            rects["font_minus"] = new Rectangle(Cx0, row3Y, thirdW2, 30);
            using (var b = new SolidBrush(hover == "font_minus" ? Color.FromArgb(235, 71, 85, 105) : Color.FromArgb(205, 51, 65, 85)))
            using (var pp = RoundRect(Cx0, row3Y, thirdW2, 30, 8)) g.FillPath(b, pp);
            Txt(g, "字体缩小 A-", Cx0, row3Y + 6, 11, Color.White, true, StringAlignment.Center, thirdW2);
            rects["font_reset"] = new Rectangle(Cx0 + thirdW2 + 12, row3Y, thirdW2, 30);
            using (var b = new SolidBrush(hover == "font_reset" ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 37, 99, 235)))
            using (var pp = RoundRect(Cx0 + thirdW2 + 12, row3Y, thirdW2, 30, 8)) g.FillPath(b, pp);
            Txt(g, "默认字号（" + pct + "%）", Cx0 + thirdW2 + 12, row3Y + 6, 11, Color.White, true, StringAlignment.Center, thirdW2);
            rects["font_plus"] = new Rectangle(Cx0 + 2 * (thirdW2 + 12), row3Y, thirdW2, 30);
            using (var b = new SolidBrush(hover == "font_plus" ? Color.FromArgb(235, 5, 150, 105) : Color.FromArgb(205, 4, 120, 87)))
            using (var pp = RoundRect(Cx0 + 2 * (thirdW2 + 12), row3Y, thirdW2, 30, 8)) g.FillPath(b, pp);
            Txt(g, "字体放大 A+", Cx0 + 2 * (thirdW2 + 12), row3Y + 6, 11, Color.White, true, StringAlignment.Center, thirdW2);

            // 下方两卡：关于软件信息 + 新版本说明（高度固定，窗口放大后位置不变）
            int cardsY = row3Y + 30 + 16;
            int cardsH = 36 + 9 * 30 + 18;
            int gap = 14;
            int leftW = (Cw0 - gap) * 55 / 100;
            int rightW = Cw0 - gap - leftW;

            using (var b = new SolidBrush(Color.FromArgb(140, 252, 253, 255)))
            using (var pp = RoundRect(Cx0, cardsY, leftW, cardsH, 12)) g.FillPath(b, pp);
            Txt(g, "软件信息", Cx0 + 14, cardsY + 10, 12, Color.FromArgb(31, 41, 55), true, StringAlignment.Near, 160);
            int iy = cardsY + 36;
            string[][] info =
            {
                new[] { "软件名称", "流萤PC清理优化助手" },
                new[] { "当前版本", "v" + Application.ProductVersion },
                new[] { "运行方式", "独立原生程序（C# / .NET）" },
                new[] { "依赖组件", "无（不依赖 PowerShell）" },
                new[] { "功能范围", "清理优化 / 工具集 / 性能 / BIOS / 更新" },
                new[] { "反馈邮箱", "256761972@qq.com" },
                new[] { "微信反馈", "问题反馈页内扫码" },
                new[] { "签名说明", "学生个人开发，未购买数字签名，杀软误报属正常" },
                new[] { "安全模式", "不自启动 · 不后台常驻 · 不自复制" }
            };
            foreach (var row in info)
            {
                Txt(g, row[0], Cx0 + 14, iy, 10, Color.FromArgb(52, 72, 104), false, StringAlignment.Near, 90);
                Txt(g, row[1], Cx0 + 104, iy, 11, Color.FromArgb(20, 30, 50), false, StringAlignment.Near, leftW - 118);
                iy += 30;
            }

            using (var b = new SolidBrush(Color.FromArgb(130, 252, 253, 255)))
            using (var pp = RoundRect(Cx0 + leftW + gap, cardsY, rightW, cardsH, 12)) g.FillPath(b, pp);
            Txt(g, "新版本说明", Cx0 + leftW + gap + 14, cardsY + 10, 12, Color.FromArgb(31, 41, 55), true, StringAlignment.Near, 160);
            string notes = updNotes.Length == 0 ? "（暂无新版本说明，可点「检查更新」获取）" : updNotes;
            var noteLines = notes.Replace("\r", "").Split('\n');
            int ny = cardsY + 36;
            for (int i = 0; i < noteLines.Length && i < Math.Max(4, (cardsH - 44) / 17); i++)
            {
                Txt(g, noteLines[i], Cx0 + leftW + gap + 14, ny, 10, Color.FromArgb(235, 20, 28, 44), false, StringAlignment.Near, rightW - 28);
                ny += 20;
            }

            // 底部日志（状态并入面板标题；紧跟卡片，不随窗口高度变化）
            string keepStatus = status;
            status = updStatus;
            DrawLogPanel(g, Cx0 - 8, cardsY + cardsH + 18, Cw0 + 16, 120);
            status = keepStatus;
        }

        void ShowAvHelp()
        {
            try
            {
                string msg =
                    "关于「误报病毒」的说明\r\n\r\n" +
                    "本软件由学生个人开发，因经济问题承担不起数字签名（代码签名证书）费用，属于未签名的免费软件。\r\n" +
                    "因此在 Windows 安全中心、火绒、360 等杀毒软件中，被拦截、提示「未知发布者 / 潜在威胁」或被误报成病毒，都是正常现象，并非软件真的包含病毒。\r\n\r\n" +
                    "处理方法：\r\n" +
                    "1. Windows Defender：安全中心 → 病毒和威胁防护 → 管理设置 → 排除项 → 添加排除项 → 文件，选择本程序。\r\n" +
                    "2. 火绒 / 360 / 电脑管家等：在「信任区」把本程序加入白名单，或右键「恢复并信任」。\r\n" +
                    "3. 浏览器下载提示「不常见的下载」：点「保留 / 仍要下载」。\r\n" +
                    "4. 校验文件：下载页公布 SHA-256，与本地文件比对一致即可放心。\r\n\r\n" +
                    "隐私说明：不会上传任何个人数据，联网仅用于「检查更新 / 下载更新」。\r\n\r\n" +
                    "当前版本：v" + Application.ProductVersion + "\r\n官网：https://liuying-cleanmaster.surge.sh" +
                    "\r\n\r\n【被误删/被拦截后的保底办法】\r\n" +
                    "1. 本软件不自启动、不后台常驻、不自动复制自身（降低被杀软误报的概率）。\r\n" +
                    "   如需备份，请手动复制本程序到其它文件夹。\r\n" +
                    "2. 清理系统前会自动创建系统还原点，可在「系统还原」中回滚。\r\n" +
                    "3. 建议把本程序加入杀软排除/信任区后再使用。\r\n\r\n" +
                    "详细教学视频：官网 → 教学视频\r\n\r\n" +
                    "若仍被误报，可向微软提交误报申诉：\r\nhttps://www.microsoft.com/en-us/wdsi/filesubmission\r\n\r\n" +
                    "【360 误报处理】\r\n" +
                    "1. 360 安全卫士/杀毒 → 木马查杀 → 恢复区 → 找到本程序 → 勾选「恢复」并「加入信任」\r\n" +
                    "2. 或在 360「设置 → 安全防护中心 → 信任区」添加本程序/所在文件夹\r\n" +
                    "3. 提交 360 官方误报：https://open.soft.360.cn/report.php\r\n" +
                    "   上传桌面「360误报申诉材料」里的 zip 和说明，一般 1-2 个工作日处理";
                MessageBox.Show(msg, "误报说明 / 添加信任", MessageBoxButtons.OK, MessageBoxIcon.Information);
                try
                {
                    if (MessageBox.Show("是否现在打开 Windows 安全中心，添加本程序的排除项？", "添加信任", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try { Process.Start("windowsdefender://threatsettings"); }
                        catch { try { Process.Start("ms-settings:windowsdefender"); } catch { } }
                    }
                }
                catch { }
                Log("已查看误报说明");
            }
            catch { }
        }

        void EditUpdateSource()
        {
            using (var f = new SimpleInputForm("修改更新源", "URL 或本地 json 文件路径：", updSrc))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    SaveUpdateSource(f.Value);
                    updStatus = "更新源已更新，点「检查更新」开始";
                    updStatusColor = Color.FromArgb(190, 210, 230);
                }
            }
        }

        void OpenUpdateUrl()
        {
            try
            {
                string url = updLatestUrl.Length > 0 ? updLatestUrl : OfficialPage;
                if (url.StartsWith("http", StringComparison.OrdinalIgnoreCase) || !File.Exists(url))
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                else Process.Start("explorer.exe", "\"" + url + "\"");
                Log("已打开下载页：" + url);
            }
            catch (Exception ex) { MessageBox.Show("打开下载页失败: " + ex.Message, "提示"); }
        }

        // 自动把「下载完成」的本软件安装包移动到桌面并改名
        void AutoMoveDownloadedApps()
        {
            if ((DateTime.UtcNow - lastDlScan).TotalSeconds < 4) return;
            lastDlScan = DateTime.UtcNow;
            try
            {
                string downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                if (!Directory.Exists(downloads)) return;
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                foreach (var f in Directory.GetFiles(downloads, "*.exe"))
                {
                    try
                    {
                        string name = Path.GetFileName(f);
                        string lower = name.ToLowerInvariant();
                        bool match = lower.Contains("liuyingcleanmaster") || name.Contains("流萤PC清理优化助手") ||
                                     lower.Contains("cleanmasternative") || lower.Contains("liuying") && lower.Contains("clean");
                        if (!match) continue;
                        long len = new FileInfo(f).Length;
                        if (len < 500 * 1024) continue; // 太小，可能还没下载完
                        if (dlPendingPath != f || dlPendingSize != len)
                        {
                            dlPendingPath = f;
                            dlPendingSize = len;
                            return; // 下次仍是同一大小再移动，避免移走半截文件
                        }
                        // 能独占打开才说明下载已结束
                        try { using (var fs = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.None)) { } }
                        catch { return; }
                        string ver = "";
                        try { ver = FileVersionInfo.GetVersionInfo(f).FileVersion; } catch { }
                        string baseName = "流萤PC清理优化助手" + (ver.Length > 0 ? "_v" + ver : "_下载版");
                        string dest = Path.Combine(desktop, baseName + ".exe");
                        int n = 1;
                        while (File.Exists(dest))
                        {
                            dest = Path.Combine(desktop, baseName + "_" + n + ".exe");
                            n++;
                        }
                        File.Move(f, dest);
                        dlPendingPath = "";
                        dlPendingSize = -1;
                        Log("已自动把下载的软件移动到桌面并改名：" + Path.GetFileName(dest));
                        status = "下载完成，已自动移动到桌面：" + Path.GetFileName(dest);
                        Invalidate();
                        return;
                    }
                    catch { }
                }
            }
            catch { }
        }

        void StartUpdateDownload()
        {
            if (updDownloading) { updStatus = "正在下载中，请稍候…"; return; }
            string url = updLatestUrl.Length > 0 ? updLatestUrl : OfficialDownload;
            if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("下载地址无效：" + url, "提示");
                return;
            }
            updDownloading = true; updDlPct = 0;
            updStatus = "正在通过软件下载更新…"; updStatusColor = Color.FromArgb(251, 191, 36);
            var th = new Thread(delegate ()
            {
                string tempFile = Path.Combine(Path.GetTempPath(), "LiuyingCleanMaster_update.tmp");
                string file = tempFile;
                try
                {
                    try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch { }
                    // 依次尝试：更新源给出的地址 → 官方站内下载文件 → 官方发行版直链
                    var dlList = new List<string>();
                    if (url.Length > 0) dlList.Add(url);
                    if (!dlList.Contains(FallbackDownload)) dlList.Add(FallbackDownload);
                    if (!dlList.Contains(OfficialDownload)) dlList.Add(OfficialDownload);
                    Exception lastDl = null;
                    bool downloaded = false;
                    foreach (var u2 in dlList)
                    {
                        try
                        {
                            using (var wc = new System.Net.WebClient())
                            {
                                wc.Headers.Add("User-Agent", "LiuyingUpdater/1.2");
                                wc.DownloadProgressChanged += delegate (object sender, System.Net.DownloadProgressChangedEventArgs e) { updDlPct = e.ProgressPercentage; };
                                wc.DownloadFile(new Uri(u2), file);
                            }
                            downloaded = true;
                            break;
                        }
                        catch (Exception de2) { lastDl = de2; }
                    }
                    if (!downloaded) throw (lastDl != null ? lastDl : new Exception("下载失败"));
                    // 校验下载到的文件是不是最新版/完整包（防止旧缓存/半截文件）
                    try
                    {
                        long gotLen = new FileInfo(tempFile).Length;
                        if (updLatestSize > 100000 && Math.Abs(gotLen - updLatestSize) > 4096)
                            throw new Exception("下载到的文件大小不对（" + (gotLen / 1024) + " KB，应为 " + (updLatestSize / 1024) + " KB），可能下载到了旧版缓存，请 Ctrl+F5 刷新官网后重新下载");
                        string gotVer = "";
                        try { gotVer = FileVersionInfo.GetVersionInfo(tempFile).FileVersion; } catch { }
                        string wantVer = (updLatestVer ?? "").Replace("v", "").Trim();
                        if (wantVer.Length > 0 && gotVer.Length > 0 && !gotVer.StartsWith(wantVer))
                            throw new Exception("下载到的版本是 v" + gotVer + "，不是最新版 v" + wantVer + "，可能下载到了旧缓存，请从官网重新下载");
                        if (updLatestSha.Length == 64)
                        {
                            string gotSha = "";
                            try
                            {
                                using (var fs2 = new FileStream(tempFile, FileMode.Open, FileAccess.Read))
                                using (var sha2 = new System.Security.Cryptography.SHA256Managed())
                                    gotSha = BitConverter.ToString(sha2.ComputeHash(fs2)).Replace("-", "");
                            }
                            catch { }
                            if (gotSha.Length > 0 && !string.Equals(gotSha, updLatestSha, StringComparison.OrdinalIgnoreCase))
                                throw new Exception("下载文件校验失败（SHA-256 不匹配），已取消，请从官网重新下载");
                        }
                    }
                    catch (Exception ve) { try { File.Delete(tempFile); } catch { } throw ve; }
                    // 下载完成后：自动移动到桌面并自动改名为「流萤PC清理优化助手_v版本号.exe」
                    try
                    {
                        File.SetAttributes(tempFile, FileAttributes.Normal);
                        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                        string ver = updLatestVer.Length > 0 ? updLatestVer : Application.ProductVersion;
                        string baseName = "流萤PC清理优化助手_v" + ver.Replace("v", "").Trim();
                        string dest = Path.Combine(desktop, baseName + ".exe");
                        int n = 1;
                        while (File.Exists(dest))
                        {
                            dest = Path.Combine(desktop, baseName + "_" + n + ".exe");
                            n++;
                        }
                        File.Move(tempFile, dest);
                        file = dest;
                    }
                    catch
                    {
                        // 移动失败时退化为复制到桌面，保证文件仍在桌面且为 .exe
                        try
                        {
                            string desktop2 = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                            string ver2 = updLatestVer.Length > 0 ? updLatestVer : Application.ProductVersion;
                            string dest2 = Path.Combine(desktop2, "流萤PC清理优化助手_v" + ver2.Replace("v", "").Trim() + ".exe");
                            int n2 = 1;
                            while (File.Exists(dest2)) { dest2 = Path.Combine(desktop2, "流萤PC清理优化助手_v" + ver2.Replace("v", "").Trim() + "_" + n2 + ".exe"); n2++; }
                            File.Copy(tempFile, dest2, true);
                            file = dest2;
                            try { File.Delete(tempFile); } catch { }
                        }
                        catch { try { file = tempFile; } catch { } }
                    }
                    BeginInvoke(new Action(delegate
                    {
                        updDownloading = false;
                        updStatus = "下载完成，已自动移动到桌面并改名：" + file;
                        updStatusColor = Color.FromArgb(52, 211, 153);
                        Log("软件内下载更新完成，已自动移动到桌面并改名：" + file);
                        try
                        {
                            MessageBox.Show("新版本已下载完成，并已自动移动到桌面、自动改名：\r\n\r\n" + file +
                                "\r\n\r\n直接双击桌面上的这个文件即可运行新版本。" +
                                "\r\n\r\n若被安全软件拦截，请把该文件加入信任名单，详见「关于」页的「误报说明」。",
                                "下载完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch { }
                    }));
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                    try
                    {
                        BeginInvoke(new Action(delegate
                        {
                            updDownloading = false;
                            updStatus = "下载失败：" + msg;
                            updStatusColor = Color.FromArgb(248, 113, 113);
                            Log("软件内下载更新失败：" + msg);
                        }));
                    }
                    catch { }
                }
            });
            th.IsBackground = true;
            th.Start();
        }

        void ChangeFontScale(float delta)
        {
            EnsureFontScaleLoaded();
            fontScale = (float)Math.Round(Math.Max(0.85f, Math.Min(1.30f, fontScale + delta)), 2);
            SaveFontScale();
            fontCache.Clear();
            try { brushCache.Clear(); } catch { }
            Log("显示字号已调整为 " + (int)Math.Round(fontScale * 100) + "%（自动适配屏幕分辨率）");
            Invalidate();
        }

        void CopyVersionInfo()
        {
            try
            {
                Clipboard.SetText("流萤PC清理优化助手 v" + Application.ProductVersion +
                    "\r\n更新源: " + (updSrc.Length == 0 ? "（未设置）" : updSrc) +
                    "\r\n状态: " + updStatus +
                    (updLatestVer.Length > 0 ? "\r\n最新版本: v" + updLatestVer : "") +
                    (updLatestUrl.Length > 0 ? "\r\n下载: " + updLatestUrl : ""));
                MessageBox.Show("已复制版本信息", "提示");
            }
            catch { }
        }

        static string FetchUpdateContent(string src)
        {
            if (src.Length == 0) throw new Exception("更新源为空，请先点「修改更新源」");
            if (File.Exists(src)) return File.ReadAllText(src, Encoding.UTF8);
            if (!src.StartsWith("http", StringComparison.OrdinalIgnoreCase)) throw new Exception("更新源既不是文件路径也不是网址");
            try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch { }
            var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(src);
            req.Timeout = 15000;
            req.ReadWriteTimeout = 15000;
            req.UserAgent = "LiuyingUpdateChecker/1.1";
            req.KeepAlive = false;
            req.Accept = "application/json,text/plain,*/*";
            using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return sr.ReadToEnd();
        }

        static string PickJson(string json, string key)
        {
            var m = System.Text.RegularExpressions.Regex.Match(json, "\"" + key + "\"\\s*:\\s*\"([^\"]*)\"");
            return m.Success ? m.Groups[1].Value : "";
        }

        static int CompareVer(string a, string b)
        {
            try
            {
                var va = new Version(a.Replace("v", "").Trim());
                var vb = new Version(b.Replace("v", "").Trim());
                return va.CompareTo(vb);
            }
            catch { return string.Compare(a, b, StringComparison.OrdinalIgnoreCase); }
        }

        void StartUpdateCheck()
        {
            if (updChecking) return;
            updChecking = true;
            updStatus = "正在检查…";
            updStatusColor = Color.FromArgb(190, 210, 230);
            var th = new Thread(delegate ()
            {
                string st; Color col; string ver = "", url = "", notes = "";
                try
                {
                    // 依次尝试：当前更新源 → 官方主源 → Gitee 备用源
                    string content = null;
                    Exception lastEx = null;
                    var srcList = new List<string>();
                    if (updSrc.Length > 0) srcList.Add(updSrc);
                    if (!srcList.Contains(DefaultUpdateSource)) srcList.Add(DefaultUpdateSource);
                    if (!srcList.Contains(FallbackUpdateSource)) srcList.Add(FallbackUpdateSource);
                    foreach (var srcTry in srcList)
                    {
                        try { content = FetchUpdateContent(srcTry); if (content.Length > 0) break; }
                        catch (Exception fex) { lastEx = fex; }
                    }
                    if (content == null || content.Length == 0)
                        throw lastEx != null ? lastEx : new Exception("所有更新源均不可用");
                    ver = PickJson(content, "version");
                    url = PickJson(content, "download");
                    notes = PickJson(content, "notes");
                    try { long szTmp; if (long.TryParse(PickJson(content, "size"), out szTmp)) updLatestSize = szTmp; } catch { }
                    updLatestSha = PickJson(content, "sha256");
                    notes = notes.Replace("\\n", "\r\n").Replace("\\r", "").Replace("\\\"", "\"");
                    if (ver.Length == 0)
                    {
                        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        if (lines.Length >= 1) ver = lines[0].Trim();
                        if (lines.Length >= 2) url = lines[1].Trim();
                    }
                    if (ver.Length == 0) { st = "更新源内容无法识别（缺少 version）"; col = Color.FromArgb(248, 113, 113); }
                    else
                    {
                        string cur = Application.ProductVersion;
                        int cmp = CompareVer(ver, cur);
                        if (cmp > 0) { st = "发现新版本：v" + ver + "（当前 v" + cur + "）"; col = Color.FromArgb(52, 211, 153); }
                        else if (cmp == 0) { st = "当前已是最新版本（v" + cur + "）"; col = Color.FromArgb(52, 211, 153); }
                        else { st = "本地版本（v" + cur + "）比更新源（v" + ver + "）更新，可能是测试版"; col = Color.FromArgb(251, 191, 36); }
                    }
                }
                catch (Exception ex)
                {
                    st = "检查失败：" + ex.Message + "（可点「打开下载页」到官网下载）";
                    col = Color.FromArgb(248, 113, 113);
                }
                if (IsDisposed) return;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        updChecking = false;
                        updStatus = st;
                        updStatusColor = col;
                        updLatestVer = ver;
                        updLatestUrl = url;
                        updNotes = notes;
                        updLastCheck = DateTime.Now;
                        Log("检查更新：" + st);
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        // ================= 页面 2：工具 =================
        void DrawToolsPage(Graphics g)
        {
            bool toolsCompact = Height < 700 || Width < 1080;
            int ly = 50;
            int infoW = toolsCompact ? 330 : 340;
            int infoH = toolsCompact ? 216 : 226;

            // 左侧本机信息卡片（固定尺寸）
            using (var ib = new SolidBrush(Color.FromArgb(196, 255, 255, 255)))
            using (var ip = RoundRect(Cx0 - 10, ly - 8, infoW + 20, infoH, 14)) g.FillPath(ib, ip);

            if (mach != null)
            {
                DrawDeviceIcon(g, Cx0, ly, 44, mach.IsLaptop);
                Txt(g, "本机信息", Cx0 + 56, ly + 2, 14, Color.FromArgb(22, 30, 50), true, StringAlignment.Near, 200);
                Txt(g, "[" + mach.DeviceType + "]  " + mach.Brand, Cx0 + 56, ly + 24, 11, Color.FromArgb(37, 99, 235), false, StringAlignment.Near, 260);
                int y = ly + 58;
                Txt(g, mach.Model, Cx0, y, 13, Color.FromArgb(22, 30, 50), true, StringAlignment.Near, infoW); y += 22;
                Txt(g, "CPU   " + mach.Cpu, Cx0, y, 11, Color.FromArgb(35, 45, 65), false, StringAlignment.Near, infoW); y += 18;
                string freqTxt = cpuMHz > 0 ? ("   " + (cpuMHz / 1000.0).ToString("0.00") + " GHz") : "";
                Txt(g, "       " + mach.Cores + " 核 " + mach.Threads + " 线程" + freqTxt, Cx0, y, 10, Color.FromArgb(70, 85, 105), false, StringAlignment.Near, infoW); y += 18;
                Txt(g, "GPU   " + mach.Gpu, Cx0, y, 11, Color.FromArgb(35, 45, 65), false, StringAlignment.Near, infoW); y += 18;
                string memLine = "内存  " + mach.MemTotal + " GB";
                if (memTotal > 0) memLine = "内存  " + ((memTotal - memFree) / 1073741824.0).ToString("0.0") + " / " + (memTotal / 1073741824.0).ToString("0.0") + " GB";
                Txt(g, memLine, Cx0, y, 11, Color.FromArgb(35, 45, 65), false, StringAlignment.Near, infoW); y += 18;
                Txt(g, "系统  " + mach.OS, Cx0, y, 11, Color.FromArgb(35, 45, 65), false, StringAlignment.Near, infoW); y += 18;
                if (HardwareScan.Data != null)
                {
                    var sd = HardwareScan.Data;
                    if (sd.DiskModel.Length > 0)
                        Txt(g, "硬盘  " + (sd.DiskModel.Length > 24 ? sd.DiskModel.Substring(0, 24) : sd.DiskModel) + " " + sd.DiskGB.ToString("0") + "G", Cx0, y, 11, Color.FromArgb(35, 45, 65), false, StringAlignment.Near, infoW);
                    y += 18;
                    string bat = sd.HasBattery ? ("电池  " + sd.BatteryPct + "%" + (sd.BatteryPct >= 90 ? "  充足" : "")) : "电源  交流供电";
                    Txt(g, bat, Cx0, y, 11, sd.HasBattery ? Color.FromArgb(120, 240, 190) : Color.FromArgb(70, 85, 105), false, StringAlignment.Near, infoW);
                }
            }

            // 右侧圆环 + BIOS
            int rightX = Cx0 + infoW + 30;
            int rightW = Math.Max(240, Cx0 + Cw0 - rightX);
            int ringY = ly + (toolsCompact ? 50 : 66);
            int ringCount = hasNvSmi ? 6 : 5;   // 有 NVIDIA 独显才显示「独显」环
            int ringR = toolsCompact ? 20 : (ringCount >= 6 ? 24 : (ringCount == 5 ? 28 : 32));
            int slot = rightW / ringCount;             // 平分整行
            double memPct = memTotal > 0 ? (memTotal - memFree) * 100.0 / memTotal : 0;
            double diskCapPct = diskTotal > 0 ? (diskTotal - diskFree) * 100.0 / diskTotal : 0;
            // 磁盘：与任务管理器一致，显示「活动时间」；没有计数器时退回容量占用
            int diskRingPct = diskActAvailable ? diskActPct : (int)diskCapPct;
            int idx = 0;
            int rCenter = rightX + slot / 2;
            DrawRing(g, rCenter + slot * idx++, ringY, ringR, cpuPct, Color.FromArgb(37, 99, 235), "CPU", cpuPct + "%");
            DrawRing(g, rCenter + slot * idx++, ringY, ringR, memPct, Color.FromArgb(167, 139, 250), "内存", (int)memPct + "%");
            DrawRing(g, rCenter + slot * idx++, ringY, ringR, diskRingPct, Color.FromArgb(52, 211, 153), "磁盘", diskRingPct + "%");
            DrawRing(g, rCenter + slot * idx++, ringY, ringR, gpuPct, Color.FromArgb(251, 146, 60), "显卡", gpuPct + "%");
            if (hasNvSmi)
                DrawRing(g, rCenter + slot * idx++, ringY, ringR, gpuDedicatedPct, Color.FromArgb(236, 72, 153), "独显", gpuDedicatedPct + "%");
            DrawRing(g, rCenter + slot * idx++, ringY, ringR, netPct, Color.FromArgb(45, 212, 191), "网络", netPct + "%");

            if (rightW > 240) DrawTempStrip(g, rightX, toolsCompact ? 148 : 178, rightW, toolsCompact ? 90 : 106);

            // 工具栏：固定 4 列 × 3 行，居中，任何窗口尺寸都一样
            string[] btns = {
                "scan|自动扫描硬件", "cpucheck|CPU 异常排查", "vmem|开启虚拟内存", "mcomp|关闭内存压缩",
                "uninstall|软件卸载", "extreme|极限清理",
                "diskfix|修复磁盘异常占用"
            };
            int tbCols = btns.Length > 6 ? 4 : 3;
            int tbRows = (btns.Length + tbCols - 1) / tbCols;
            int gapx = TBGAP, gapy = 15;
            int tbH = 46;
            int tbW = (Cw0 - (tbCols - 1) * gapx) / tbCols;
            int tbX = Cx0;
            int tbY = toolsCompact ? 302 : 346;
            DrawBarPanel(g, Cx0 - 8, tbY - 10, Cw0 + 16, tbRows * (tbH + gapy) + 10);
            for (int i = 0; i < btns.Length; i++)
            {
                string[] parts = btns[i].Split('|');
                if (parts.Length < 2) continue;
                string key = parts[0], label = parts[1];
                int col = i % tbCols, row = i / tbCols;
                int itemsInRow = Math.Min(tbCols, btns.Length - row * tbCols);
                int rowW = itemsInRow * tbW + (itemsInRow - 1) * gapx;
                int rowX = Cx0 + (Cw0 - rowW) / 2;   // 末行自动居中
                int bx = rowX + col * (tbW + gapx);
                int by = tbY + row * (tbH + gapy);
                rects[key] = new Rectangle(bx, by, tbW, tbH);
                bool hv = hover == key;
                Color c = Color.FromArgb(hv ? 250 : 225, 255, 255, 255);
                using (var b = new SolidBrush(c))
                using (var p = RoundRect(bx, by, tbW, tbH, 9)) g.FillPath(b, p);
                using (var pen = new Pen(Color.FromArgb(170, 120, 200, 255), 1))
                using (var p = RoundRect(bx, by, tbW, tbH, 9)) g.DrawPath(pen, p);
                Txt(g, label, bx, by + 14, 12, Color.FromArgb(16, 24, 46), true, StringAlignment.Center, tbW);
            }

            int virusCardY = tbY + tbRows * (tbH + gapy) + 18;
            int virusCardH = 104;
            DrawVirusCard(g, Cx0 - 8, virusCardY, Cw0 + 16, virusCardH);
            int subY = virusCardY + virusCardH + 14;
            int subH = 104;
            int subGap = 14;
            int subW = (Cw0 + 16 - subGap) / 2;
            DrawProcCard(g, Cx0 - 8, subY, subW, subH);
            DrawRestoreCard(g, Cx0 - 8 + subW + subGap, subY, subW, subH);
            int logCardY = subY + subH + 16;
            int logCardH = Math.Max(46, Height - 18 - logCardY);
            DrawLogPanel(g, Cx0 - 8, logCardY, Cw0 + 16, logCardH);
        }


        void DrawSideButton(Graphics g, string key, string text, int x, int y)
        {
            int bw = 104, bh = 26;
            rects[key] = new Rectangle(x, y, bw, bh);
            bool hv = hover == key;
            using (var b = new SolidBrush(hv ? Color.FromArgb(235, 255, 255, 255) : Color.FromArgb(165, 255, 255, 255)))
            using (var p = RoundRect(x, y, bw, bh, 8)) g.FillPath(b, p);
            using (var pen = new Pen(Color.FromArgb(170, 120, 200, 255), 1))
            using (var p = RoundRect(x, y, bw, bh, 8)) g.DrawPath(pen, p);
            Txt(g, text, x, y + 6, 11, Color.FromArgb(16, 24, 46), true, StringAlignment.Center, bw);
        }



        static bool VirusBadKeyword(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            string t = text.ToLowerInvariant();
            string[] bad = {
                "360安全卫士", "360杀毒", "360浏览器", "360极速浏览器", "360驱动大师", "360软件管家", "360压缩",
                "2345", "驱动精灵", "驱动人生", "快压", "hao123", "鲁大师", "游戏盒子", "浏览器助手",
                "全家桶", "捆绑", "推广", "广告插件", "装机助手", "软件管家", "网址导航"
            };
            foreach (var b in bad) if (t.Contains(b)) return true;
            return false;
        }

        void StartVirusScan()
        {
            if (virusScanning) return;
            virusScanning = true;
            virusStatus = "正在扫描…";
            Invalidate();
            var th = new Thread(delegate ()
            {
                var found = new List<VirusRisk>();
                try
                {
                    // 已安装的风险 / 捆绑软件（含 360 系列这类代表软件）
                    var views = new[] {
                        new object[] { Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64 },
                        new object[] { Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry32 },
                        new object[] { Microsoft.Win32.RegistryHive.CurrentUser, Microsoft.Win32.RegistryView.Default }
                    };
                    foreach (var v in views)
                    {
                        try
                        {
                            using (var baseKey = Microsoft.Win32.RegistryKey.OpenBaseKey((Microsoft.Win32.RegistryHive)v[0], (Microsoft.Win32.RegistryView)v[1]))
                            using (var un = baseKey.OpenSubKey(@"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall"))
                            {
                                if (un == null) continue;
                                foreach (var sub in un.GetSubKeyNames())
                                {
                                    try
                                    {
                                        using (var k = un.OpenSubKey(sub))
                                        {
                                            if (k == null) continue;
                                            string dn = Convert.ToString(k.GetValue("DisplayName", ""));
                                            if (!VirusBadKeyword(dn)) continue;
                                            found.Add(new VirusRisk { Kind = "风险/捆绑软件", Name = dn, Detail = "已安装，建议卸载", FixType = 2 });
                                        }
                                    }
                                    catch { }
                                }
                            }
                        }
                        catch { }
                    }
                    // 开机启动项
                    string[] runPaths = { @"Software\Microsoft\Windows\CurrentVersion\Run", @"Software\Microsoft\Windows\CurrentVersion\RunOnce" };
                    foreach (var rp in runPaths)
                    {
                        try
                        {
                            using (var hk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(rp, true))
                            {
                                if (hk != null)
                                {
                                    foreach (var vn in hk.GetValueNames())
                                    {
                                        string data = Convert.ToString(hk.GetValue(vn, ""));
                                        if (VirusBadKeyword(vn) || VirusBadKeyword(data))
                                            found.Add(new VirusRisk { Kind = "异常开机启动", Name = vn, Detail = data, FixType = 0, KeyPath = "HKCU\\" + rp, ValueName = vn });
                                    }
                                }
                            }
                        }
                        catch { }
                        try
                        {
                            using (var hk = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(rp, true))
                            {
                                if (hk != null)
                                {
                                    foreach (var vn in hk.GetValueNames())
                                    {
                                        string data = Convert.ToString(hk.GetValue(vn, ""));
                                        if (VirusBadKeyword(vn) || VirusBadKeyword(data))
                                            found.Add(new VirusRisk { Kind = "异常开机启动", Name = vn, Detail = data, FixType = 0, KeyPath = "HKLM\\" + rp, ValueName = vn });
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                    // 启动文件夹快捷方式
                    string[] startupDirs = {
                        Environment.GetFolderPath(Environment.SpecialFolder.Startup),
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Microsoft\Windows\Start Menu\Programs\Startup")
                    };
                    foreach (var dir in startupDirs)
                    {
                        try
                        {
                            if (!Directory.Exists(dir)) continue;
                            foreach (var f in Directory.GetFiles(dir))
                            {
                                string baseName = Path.GetFileNameWithoutExtension(f);
                                if (VirusBadKeyword(baseName) || VirusBadKeyword(f))
                                    found.Add(new VirusRisk { Kind = "异常启动快捷方式", Name = baseName, Detail = f, FixType = 1, FilePath = f });
                            }
                        }
                        catch { }
                    }
                }
                catch { }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        virusRisks.Clear();
                        virusRisks.AddRange(found);
                        virusRiskCount = found.Count;
                        virusScanning = false;
                        virusLastScan = DateTime.Now;
                        virusStatus = found.Count > 0 ? ("扫描完成：发现 " + found.Count + " 项风险") : "扫描完成：未发现风险";
                        Log("病毒扫描完成：" + virusStatus);
                        Invalidate();
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void FixVirusRisks()
        {
            if (virusScanning) return;
            if (virusLastScan == DateTime.MinValue)
            {
                MessageBox.Show("请先点「开始扫描」检测风险。", "病毒扫描");
                return;
            }
            if (virusRisks.Count == 0)
            {
                MessageBox.Show("未发现风险，无需修复。", "病毒扫描");
                return;
            }
            var ans = MessageBox.Show("将修复检测到的 " + virusRisks.Count + " 项风险：\n\n" +
                "· 删除异常开机启动项 / 启动文件夹快捷方式\n" +
                "· 已安装的风险软件会提示你到「软件卸载」手动卸载（不会自动强删）\n\n继续修复？", "一键修复", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans != DialogResult.Yes) return;
            int fixedCount = 0, manualCount = 0;
            foreach (var r in virusRisks.ToArray())
            {
                try
                {
                    if (r.FixType == 0)
                    {
                        if (r.KeyPath.StartsWith("HKCU"))
                        {
                            using (var hk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(r.KeyPath.Substring(5), true))
                                if (hk != null) hk.DeleteValue(r.ValueName, false);
                        }
                        else
                        {
                            using (var hk = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(r.KeyPath.Substring(5), true))
                                if (hk != null) hk.DeleteValue(r.ValueName, false);
                        }
                        fixedCount++;
                    }
                    else if (r.FixType == 1)
                    {
                        if (!string.IsNullOrEmpty(r.FilePath) && File.Exists(r.FilePath)) File.Delete(r.FilePath);
                        fixedCount++;
                    }
                    else manualCount++;
                }
                catch { }
            }
            Log("病毒修复：清理 " + fixedCount + " 项，待手动卸载 " + manualCount + " 项");
            StartVirusScan();
            if (manualCount > 0)
            {
                var r = MessageBox.Show("已修复 " + fixedCount + " 项。\n另有 " + manualCount + " 项风险软件需要手动卸载（如 360 系列、捆绑软件）。\n\n是否现在打开「软件卸载」处理？", "修复完成", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (r == DialogResult.Yes)
                {
                    using (var uf = new UninstallForm()) uf.ShowDialog(this);
                }
            }
            else MessageBox.Show("修复完成，已清理 " + fixedCount + " 项风险。", "修复完成");
            Invalidate();
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        struct RESTOREPOINTINFO
        {
            public int dwEventType;
            public int dwRestorePtType;
            public long llSequenceNumber;
            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szDescription;
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct STATEMGRSTATUS
        {
            public int nStatus;
            public long llSequenceNumber;
        }

        [System.Runtime.InteropServices.DllImport("srclient.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern bool SRSetRestorePointW(ref RESTOREPOINTINFO pRestorePtSpec, out STATEMGRSTATUS pSMgrStatus);

        bool CreateRestorePointByApi(string desc, out string err)
        {
            err = "";
            try
            {
                var rpi = new RESTOREPOINTINFO();
                rpi.dwEventType = 100;   // BEGIN_SYSTEM_CHANGE
                rpi.dwRestorePtType = 0; // APPLICATION_INSTALL
                rpi.szDescription = desc;
                STATEMGRSTATUS st;
                bool ok = SRSetRestorePointW(ref rpi, out st);
                if (ok && st.nStatus == 0) return true;
                err = "错误码 " + st.nStatus;
            }
            catch (Exception ex) { err = ex.Message; }
            return false;
        }

        bool CreateRestorePointAny(string desc, out string err)
        {
            err = "";
            // 先试 WMI
            try
            {
                var scope = new ManagementScope(@"\\.\root\default");
                scope.Connect();
                using (var mc = new ManagementClass(scope, new ManagementPath("SystemRestore"), null))
                {
                    var inParams = mc.GetMethodParameters("CreateRestorePoint");
                    inParams["Description"] = desc;
                    inParams["RestorePointType"] = 0;
                    inParams["EventType"] = 100;
                    mc.InvokeMethod("CreateRestorePoint", inParams, null);
                }
                return true;
            }
            catch (Exception ex) { err = ex.Message; }
            // WMI 不可用则用 srclient API
            string err2;
            if (CreateRestorePointByApi(desc, out err2)) { err = ""; return true; }
            if (err2.Length > 0) err = err + "；" + err2;
            return false;
        }

        static readonly string[] RogueProcNames = {
            "360tray","360safe","360sd","360rp","360rps","360leakfixer","360gat","360nrp","360update",
            "360entclient","360se","360am","360box","360speedld","360SoftMgr","qhsafe","qhsafetray","zhudongfangyu",
            "2345explorer","2345pic","2345mpc","2345svc","2345aid","2345box","2345pinyin","2345player","2345softmgr",
            "ludashi","computerz","drivergenius","drvgenius","driverlife","dgservice","dtinstaller",
            "baidusd","baidunetdisk","hao123","cmbrowser","cmcc",
            "kxetray","kxescore","kxecenter","ksomisc","kwsprotect",
            "qqpctray","qqpcmgr","qqprotect","tenprotect","tencentdl","qqpcupdate","qmdl"
        };
        static readonly string[] RoguePathTokens = {
            "\\360safe\\","\\360\\360safe","\\2345\\","\\2345explorer","\\ludashi\\","\\drivergenius\\",
            "\\driverlife\\","\\baidu\\baidusd","\\hao123\\","\\kingsoft\\kxetray","\\qqpcmgr\\","\\tencent\\qqpcmgr"
        };
        static readonly string[] RogueCompanyTokens = {
            "360","奇虎","qihoo","2345","二三四五","鲁大师","ludashi","驱动精灵","drivergenius",
            "驱动人生","driverlife","猎豹","cheetah","hao123","金山网络","kingsoft","电脑管家"
        };

        static string RogueProcReason(string name, string path, string company)
        {
            string n = (name ?? "").ToLowerInvariant();
            string p = (path ?? "").ToLowerInvariant();
            string c = (company ?? "").ToLowerInvariant();
            foreach (var rn in RogueProcNames)
                if (n == rn.ToLowerInvariant() || n.StartsWith(rn.ToLowerInvariant() + ".") || n.StartsWith(rn.ToLowerInvariant()))
                    return "已知捆绑/推广软件进程（" + name + "）";
            foreach (var rp in RoguePathTokens)
                if (p.Contains(rp.ToLowerInvariant()))
                    return "从捆绑软件目录运行";
            foreach (var rc in RogueCompanyTokens)
                if (c.Contains(rc.ToLowerInvariant()))
                    return "发行方为已知捆绑/推广软件公司（" + company + "）";
            return "";
        }

        static bool ProcNameFake(string name)
        {
            string n = (name ?? "").ToLowerInvariant();
            string[] bad = { "svch0st", "scvhost", "svchosts", "lsasss", "csrsss", "winlogon32", "winlogin", "explorer1",
                "system32.exe", "win32.exe", "updater32", "chrome32", "msedge32", "wmiprvse32", "taskhostw32", "dllhost32",
                "svhost", "svchost32", "lsass32", "csrss32", "winlogonx", "rundll32x", "regsvr32x" };
            foreach (var b in bad) if (n == b || n.StartsWith(b)) return true;
            return false;
        }

        void StartProcScan()
        {
            if (procScanning) return;
            procScanning = true;
            procStatus = "正在扫描进程…";
            Invalidate();
            var th = new Thread(delegate ()
            {
                var found = new List<MalProc>();
                int self = Process.GetCurrentProcess().Id;
                try
                {
                    foreach (var pr in Process.GetProcesses())
                    {
                        try
                        {
                            if (pr.Id == self) continue;
                            string pname = pr.ProcessName;
                            string pl = pname.ToLowerInvariant();
                            if (pl == "system" || pl == "idle" || pl == "csrss" || pl == "wininit" ||
                                pl == "services" || pl == "smss" || pl == "winlogon" || pl == "lsass" || pl == "explorer") continue;
                            string path = "";
                            string company = "";
                            try { path = pr.MainModule.FileName; } catch { }
                            try { company = pr.MainModule.FileVersionInfo.CompanyName; } catch { }
                            string reason = "";
                            if (ProcNameFake(pl)) reason = "进程名伪装系统进程";
                            else
                            {
                                reason = RogueProcReason(pname, path, company);
                                if (reason.Length == 0 && path.Length > 0)
                                {
                                    string pl2 = path.ToLowerInvariant();
                                    if (pl2.Contains("\\temp\\") || pl2.Contains("\\tmp\\") || pl2.Contains("\\downloads\\"))
                                        reason = "从临时/下载目录运行";
                                    else if (pl2.Contains("\\users\\public\\") || pl2.Contains("\\programdata\\") && (pl.Length <= 5 || pl.Contains("update") || pl.Contains("setup")))
                                        reason = "可疑目录运行的小体积程序";
                                }
                            }
                            if (reason.Length == 0) continue;
                            found.Add(new MalProc { Pid = pr.Id, Name = pname, Path = path, Reason = reason });
                        }
                        catch { }
                    }
                }
                catch { }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        procRisks.Clear();
                        procRisks.AddRange(found);
                        procScanning = false;
                        procStatus = found.Count > 0 ? ("扫描完成：发现 " + found.Count + " 个可疑进程") : "扫描完成：未发现恶意进程";
                        Log("恶意进程扫描：" + procStatus);
                        Invalidate();
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void KillProcRisks()
        {
            if (procScanning) return;
            if (procRisks.Count == 0)
            {
                MessageBox.Show("当前没有待结束的可疑进程，请先点「开始扫描」。", "恶意进程");
                return;
            }
            var ans = MessageBox.Show("将结束检测到的 " + procRisks.Count + " 个可疑进程：\n\n" +
                string.Join("\r\n", procRisks.ConvertAll(r => "· " + r.Name + " (PID " + r.Pid + ")：" + r.Reason).ToArray()) +
                "\n\n结束进程可能导致对应程序关闭，是否继续？", "结束恶意进程", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans != DialogResult.Yes) return;
            int done = 0, fail = 0;
            foreach (var r in procRisks.ToArray())
            {
                try
                {
                    using (var pr = Process.GetProcessById(r.Pid)) { pr.Kill(); pr.WaitForExit(3000); }
                    done++;
                }
                catch { fail++; }
            }
            Log("已结束可疑进程 " + done + " 个，失败 " + fail + " 个");
            MessageBox.Show("处理完成：已结束 " + done + " 个进程" + (fail > 0 ? "，失败 " + fail + " 个（可能权限不足）" : "") + "。", "恶意进程");
            StartProcScan();
        }

        void ScanRestorePoints(bool createIfNone)
        {
            if (restoreScanning) return;
            restoreScanning = true;
            restoreStatus = createIfNone ? "正在检查并创建还原点…" : "正在扫描还原点…";
            Invalidate();
            var th = new Thread(delegate ()
            {
                int count = 0;
                string lastTime = "";
                string msg = "";
                try
                {
                    var scope = new ManagementScope(@"\\.\root\default");
                    scope.Connect();
                    using (var searcher = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT * FROM SystemRestore")))
                    {
                        foreach (ManagementObject o in searcher.Get())
                        {
                            count++;
                            try
                            {
                                string ct = Convert.ToString(o["CreationTime"]);
                                if (ct.Length > 0) lastTime = ct;
                            }
                            catch { }
                        }
                    }
                    if (count == 0 && createIfNone)
                    {
                        string cerr;
                        if (CreateRestorePointAny("流萤PC清理优化助手：清理前自动备份点 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), out cerr))
                        {
                            count = 1;
                            msg = "未发现还原点，已自动创建备份点";
                        }
                        else msg = "自动创建失败：" + cerr;
                    }
                }
                catch (Exception ex)
                {
                    if (createIfNone)
                    {
                        string cerr;
                        if (CreateRestorePointAny("流萤PC清理优化助手：清理前自动备份点 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), out cerr))
                        {
                            count = 1;
                            msg = "已自动创建备份点";
                        }
                        else msg = "无法读取还原点（需以管理员运行并开启系统保护）";
                    }
                    else msg = "无法读取还原点（需以管理员运行并开启系统保护）";
                }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        restoreScanning = false;
                        restoreLastScan = DateTime.Now;
                        restorePointCount = count;
                        if (msg.StartsWith("无法读取"))
                            restoreStatus = msg;
                        else if (msg.StartsWith("自动创建失败"))
                            restoreStatus = msg;
                        else if (count > 0)
                            restoreStatus = msg.Length > 0 ? (msg + "（共 " + count + " 个）") : ("正常：共 " + count + " 个还原点");
                        else restoreStatus = "未发现还原点";
                        Log("系统还原点：" + restoreStatus);
                        Invalidate();
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void CreateRestorePointNow()
        {
            if (restoreScanning) return;
            restoreScanning = true;
            restoreStatus = "正在创建还原点…";
            Invalidate();
            var th = new Thread(delegate ()
            {
                string cerr;
                bool ok = CreateRestorePointAny("流萤PC清理优化助手：手动备份点 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), out cerr);
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        restoreScanning = false;
                        if (ok)
                        {
                            restoreStatus = "已创建系统还原点（" + DateTime.Now.ToString("HH:mm") + "）";
                            Log("已手动创建系统还原点");
                            MessageBox.Show("系统还原点创建成功。", "系统还原点");
                        }
                        else
                        {
                            restoreStatus = "创建失败：" + cerr;
                            Log("创建系统还原点失败：" + cerr);
                            MessageBox.Show("创建还原点失败：" + cerr + "\n\n请确认：\n1. 以管理员身份运行本软件\n2. 系统属性 → 系统保护 中已为 C 盘开启保护", "系统还原点", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        Invalidate();
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void DrawProcCard(Graphics g, int x, int y, int w, int h)
        {
            using (var bg = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
            using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p0);
            Txt(g, "恶意进程扫描", x + 16, y + 9, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 200);
            Color sc = procScanning ? Color.FromArgb(180, 83, 9) : (procRisks.Count > 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 148, 92));
            Txt(g, procStatus, x + 16, y + 30, 10, sc, true, StringAlignment.Near, w - 32);
            Txt(g, "说明：检测从临时/下载目录运行、伪装系统进程名的可疑进程，可一键结束",
                x + 16, y + 48, 9, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, w - 200);
            int bw = 96, bh = 26, gap = 8;
            int bx = x + w - bw * 2 - gap - 14, by = y + h - bh - 12;
            rects["procscan"] = new Rectangle(bx, by, bw, bh);
            using (var b = new SolidBrush(procScanning ? Color.FromArgb(175, 100, 116, 139) : (hover == "procscan" ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 59, 130, 246))))
            using (var p2 = RoundRect(bx, by, bw, bh, 8)) g.FillPath(b, p2);
            Txt(g, procScanning ? "扫描中…" : "开始扫描", bx, by + 5, 10, Color.White, true, StringAlignment.Center, bw);
            int bx2 = bx + bw + gap;
            rects["procfix"] = new Rectangle(bx2, by, bw, bh);
            using (var b = new SolidBrush(procRisks.Count > 0 ? (hover == "procfix" ? Color.FromArgb(235, 220, 38, 38) : Color.FromArgb(205, 190, 30, 30)) : Color.FromArgb(170, 148, 163, 184)))
            using (var p2 = RoundRect(bx2, by, bw, bh, 8)) g.FillPath(b, p2);
            Txt(g, "结束进程", bx2, by + 5, 10, Color.White, true, StringAlignment.Center, bw);
        }

        void DrawRestoreCard(Graphics g, int x, int y, int w, int h)
        {
            using (var bg = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
            using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p0);
            Txt(g, "系统还原点", x + 16, y + 9, 13, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 200);
            Color sc = restoreScanning ? Color.FromArgb(180, 83, 9) : (restorePointCount > 0 ? Color.FromArgb(22, 148, 92) : (restorePointCount == 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(90, 105, 128)));
            Txt(g, restoreStatus, x + 16, y + 30, 10, sc, true, StringAlignment.Near, w - 32);
            Txt(g, "说明：扫描本机系统还原点，一个都没有时自动新建一个，方便清理出错后回滚",
                x + 16, y + 48, 9, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, w - 200);
            int bw = 96, bh = 26, gap = 8;
            int bx = x + w - bw * 2 - gap - 14, by = y + h - bh - 12;
            rects["rpscan"] = new Rectangle(bx, by, bw, bh);
            using (var b = new SolidBrush(restoreScanning ? Color.FromArgb(175, 100, 116, 139) : (hover == "rpscan" ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 59, 130, 246))))
            using (var p2 = RoundRect(bx, by, bw, bh, 8)) g.FillPath(b, p2);
            Txt(g, restoreScanning ? "检查中…" : "扫描检查", bx, by + 5, 10, Color.White, true, StringAlignment.Center, bw);
            int bx2 = bx + bw + gap;
            rects["rpcreate"] = new Rectangle(bx2, by, bw, bh);
            using (var b = new SolidBrush(hover == "rpcreate" ? Color.FromArgb(235, 16, 185, 129) : Color.FromArgb(205, 5, 150, 105)))
            using (var p2 = RoundRect(bx2, by, bw, bh, 8)) g.FillPath(b, p2);
            Txt(g, "新建还原点", bx2, by + 5, 10, Color.White, true, StringAlignment.Center, bw);
        }

        void DrawVirusCard(Graphics g, int x, int y, int w, int h)
        {
            using (var bg = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
            using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p0);

            Txt(g, "病毒 / 风险软件扫描", x + 18, y + 10, 14, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 260);
            int sc = virusRiskCount;
            Color statusColor = virusScanning ? Color.FromArgb(180, 83, 9)
                : (sc > 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 148, 92));
            Txt(g, virusStatus, x + 18, y + 34, 11, statusColor, true, StringAlignment.Near, w - 40);
            Txt(g, "检测范围：360 系列等风险软件 · 捆绑推广软件 · 异常开机启动项 · 异常启动文件夹快捷方式",
                x + 18, y + 54, 10, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, w - 240);
            Txt(g, "发现风险会先清理启动项/快捷方式，已安装的风险软件会引导你去「软件卸载」手动卸载",
                x + 18, y + 72, 10, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, w - 240);

            int bw = 108, bh = 30, gap = 10;
            int bx = x + w - bw * 2 - gap - 18;
            int by = y + h / 2 - bh / 2;
            rects["vscan"] = new Rectangle(bx, by, bw, bh);
            bool hv1 = hover == "vscan";
            using (var b = new SolidBrush(virusScanning ? Color.FromArgb(175, 100, 116, 139) : (hv1 ? Color.FromArgb(235, 59, 130, 246) : Color.FromArgb(205, 59, 130, 246))))
            using (var p2 = RoundRect(bx, by, bw, bh, 9)) g.FillPath(b, p2);
            Txt(g, virusScanning ? "扫描中…" : "开始扫描", bx, by + 7, 11, Color.White, true, StringAlignment.Center, bw);

            int bx2 = bx + bw + gap;
            rects["vfix"] = new Rectangle(bx2, by, bw, bh);
            bool hv2 = hover == "vfix";
            using (var b = new SolidBrush(virusRiskCount > 0 ? (hv2 ? Color.FromArgb(235, 220, 38, 38) : Color.FromArgb(205, 190, 30, 30)) : Color.FromArgb(170, 148, 163, 184)))
            using (var p2 = RoundRect(bx2, by, bw, bh, 9)) g.FillPath(b, p2);
            Txt(g, "一键修复", bx2, by + 7, 11, Color.White, true, StringAlignment.Center, bw);
        }

        void DrawTempStrip(Graphics g, int x, int y, int w, int h)
        {
            using (var b = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
            using (var p2 = RoundRect(x, y, w, h, 14)) g.FillPath(b, p2);
            using (var pen = new Pen(Color.FromArgb(130, 255, 255, 255), 1))
            using (var p2 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p2);

            bool small = h < 95;
            Txt(g, "温度监控", x + 14, y + (small ? 5 : 8), small ? 11 : 12, Color.FromArgb(16, 24, 46), true, StringAlignment.Near, 100);

            bool hotCpu = cpuTemp >= 85;
            bool hotGpu = gpuTemp >= 85;
            bool hot = hotCpu || hotGpu;

            int cellW = (w - 28) / 2;
            string t1 = cpuTemp > 0 ? cpuTemp + "\u00b0C" : "—";
            string t2 = gpuTemp > 0 ? gpuTemp + "\u00b0C" : "—";
            Color c1 = hotCpu ? Color.FromArgb(220, 38, 38) : (cpuTemp >= 75 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(22, 101, 52));
            Color c2 = hotGpu ? Color.FromArgb(220, 38, 38) : (gpuTemp >= 75 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(22, 101, 52));
            Txt(g, "CPU", x + 14, y + (small ? 21 : 32), 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, cellW);
            Txt(g, t1, x + 14, y + (small ? 32 : 44), small ? 15 : 17, c1, true, StringAlignment.Near, cellW);
            Txt(g, "GPU", x + 14 + cellW, y + (small ? 21 : 32), 9, Color.FromArgb(60, 82, 112), false, StringAlignment.Near, cellW);
            Txt(g, t2, x + 14 + cellW, y + (small ? 32 : 44), small ? 15 : 17, c2, true, StringAlignment.Near, cellW);

            if (hot)
            {
                Txt(g, "⚠ 温度偏高，建议散热", x + 14, y + h - 34, 10, Color.FromArgb(220, 38, 38), true, StringAlignment.Near, w - 120);
                rects["temp_cool"] = new Rectangle(x + w - 96, y + h - 38, 82, 26);
                bool hv = hover == "temp_cool";
                using (var b = new SolidBrush(hv ? Color.FromArgb(240, 239, 68, 68) : Color.FromArgb(215, 220, 38, 38)))
                using (var p2 = RoundRect(x + w - 96, y + h - 38, 82, 26, 8)) g.FillPath(b, p2);
                Txt(g, "立即散热", x + w - 96, y + h - 32, 10, Color.White, true, StringAlignment.Center, 82);
            }
            else
            {
                Txt(g, "温度正常 · 实时刷新", x + 14, y + h - (small ? 20 : 30), 9, Color.FromArgb(70, 92, 124), false, StringAlignment.Near, w - 28);
            }
        }

        void DrawDeviceIcon(Graphics g, int x, int y, int size, bool laptop)
        {
            using (var pen = new Pen(Color.FromArgb(235, 235, 245, 255), Math.Max(1.6f, size * 0.035f)))
            using (var fill = new SolidBrush(Color.FromArgb(60, 200, 230, 255)))
            {
                if (laptop)
                {
                    float sw = size * 0.92f, sh = size * 0.58f;
                    float sx = x + (size - sw) / 2, sy = y + size * 0.05f;
                    using (var p = RoundRect((int)sx, (int)sy, (int)sw, (int)sh, (int)(size * 0.05f)))
                    { g.FillPath(fill, p); g.DrawPath(pen, p); }
                    using (var b = new SolidBrush(Color.FromArgb(70, 120, 200, 255)))
                    using (var p = RoundRect((int)(sx + sw * 0.12f), (int)(sy + sh * 0.18f), (int)(sw * 0.76f), (int)(sh * 0.28f), (int)(size * 0.03f)))
                        g.FillPath(b, p);
                    float baseY = sy + sh + size * 0.05f;
                    using (var p = RoundRect((int)(sx - size * 0.06f), (int)baseY, (int)(sw + size * 0.12f), (int)(size * 0.09f), (int)(size * 0.03f)))
                    { g.FillPath(fill, p); g.DrawPath(pen, p); }
                }
                else
                {
                    float bw = size * 0.46f, bh = size * 0.86f;
                    float bx = x + size * 0.27f, by = y + size * 0.06f;
                    using (var p = RoundRect((int)bx, (int)by, (int)bw, (int)bh, (int)(size * 0.06f)))
                    { g.FillPath(fill, p); g.DrawPath(pen, p); }
                    using (var b = new SolidBrush(Color.FromArgb(200, 120, 220, 255)))
                        g.FillEllipse(b, bx + bw * 0.30f, by + bh * 0.10f, size * 0.07f, size * 0.07f);
                }
            }
        }

        void DrawDriveCard(Graphics g, int x, int y, int w, int h, char letter, long total, long free, bool showClean, string fs = "")
        {
            using (var bg = new SolidBrush(Color.FromArgb(132, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
            using (var pen0 = new Pen(Color.FromArgb(150, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen0, p0);
            bool compactCard = h < 118;
            Txt(g, letter + " 盘空间", x + 20, y + (compactCard ? 8 : 14), 13, Color.FromArgb(31, 41, 55), false, StringAlignment.Near, 200);
            double pct = total > 0 ? (total - free) * 100.0 / total : 0;
            Color numColor = Color.FromArgb(59, 130, 246);
            if (pct >= 90) numColor = Color.FromArgb(239, 68, 68);
            else if (pct >= 75) numColor = Color.FromArgb(245, 158, 11);
            int bigSize = compactCard ? 26 : 32;
            using (var f = new Font("Microsoft YaHei UI", bigSize, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(numColor))
                g.DrawString(pct.ToString("0.0"), f, b, x + 18, y + (compactCard ? 24 : 32));
            Txt(g, "%", x + 18 + (compactCard ? 74 : 90), y + (compactCard ? 42 : 54), 12, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, 40);
            int barX = x + 20, barY = y + (compactCard ? 56 : 72), barW = w - 40, barH = compactCard ? 8 : 10;
            using (var b = new SolidBrush(Color.FromArgb(80, 255, 255, 255)))
            using (var p = RoundRect(barX, barY, barW, barH, 5)) g.FillPath(b, p);
            int fillW = (int)(barW * pct / 100.0);
            if (fillW > 3)
            {
                using (var fb = new SolidBrush(Color.FromArgb(235, 96, 165, 250)))
                using (var p = RoundRect(barX, barY, Math.Max(4, fillW), barH, 5)) g.FillPath(fb, p);
            }
            int infoY = y + (compactCard ? 70 : 92);
            int freeRightW = 128;
            Txt(g, GB(total - free) + " / " + GB(total), barX, infoY, compactCard ? 9 : 10, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, Math.Max(60, barW - freeRightW - 6));
            Txt(g, "可用 " + GB(free), barX + barW - freeRightW, infoY, compactCard ? 9 : 10, free < 10737418240L ? Color.FromArgb(239, 68, 68) : Color.FromArgb(16, 185, 129), true, StringAlignment.Near, freeRightW);
            if (!showClean && fs.Length > 0 && h >= 128)
            {
                Txt(g, "文件系统 " + fs + " · 固定磁盘", barX, infoY + 18, 9, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, Math.Max(120, w - 40));
            }
            if (showClean)
            {
                int cbW = compactCard ? 88 : 100, cbH = compactCard ? 20 : 22;
                int cbX = x + w - cbW - 12, cbY = y + h - cbH - 10;
                rects["drive_clean_" + letter] = new Rectangle(cbX, cbY, cbW, cbH);
                bool chv = hover == "drive_clean_" + letter;
                using (var cb = new SolidBrush(chv ? Color.FromArgb(235, 16, 185, 129) : Color.FromArgb(205, 5, 150, 105)))
                using (var cp = RoundRect(cbX, cbY, cbW, cbH, 7)) g.FillPath(cb, cp);
                Txt(g, "清理回收站", cbX, cbY + (compactCard ? 3 : 4), compactCard ? 9 : 10, Color.White, true, StringAlignment.Center, cbW);
            }
        }

        void DrawMemCard(Graphics g, int x, int y, int w, int h)
        {
            using (var bg = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
            using (var pen0 = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen0, p0);

            long used = Math.Max(0, memTotal - memFree);
            double pct = memTotal > 0 ? used * 100.0 / memTotal : 0;
            bool compactCard = h < 118;
            bool tight = w < 300;
            Txt(g, "运行内存", x + 14, y + (compactCard ? 8 : 12), 13, Color.FromArgb(31, 41, 55), false, StringAlignment.Near, 160);

            // 大号占用百分比（动态）
            using (var f = new Font("Microsoft YaHei UI", (tight || compactCard) ? 24 : 30, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(Color.FromArgb(139, 92, 246)))
                g.DrawString(((int)pct).ToString(), f, b, x + 12, y + (compactCard ? 22 : 26));
            Txt(g, "%", x + 12 + ((tight || compactCard) ? 52 : 68), y + (compactCard ? 36 : 46), 12, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, 30);

            // 右侧动态数据：可用（与 C 盘卡片一致）
            Txt(g, "可用 " + GB(memFree), x + w - 118, y + (compactCard ? 20 : 26), 10, Color.FromArgb(22, 148, 92), true, StringAlignment.Near, 110);
            Txt(g, "总 " + GB(memTotal), x + w - 118, y + (compactCard ? 34 : 42), 9, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, 110);

            int barX = x + 14, barY = y + (compactCard ? 52 : 62), barW = w - 28, barH = 9;
            using (var b = new SolidBrush(Color.FromArgb(70, 139, 92, 246)))
            using (var p = RoundRect(barX, barY, barW, barH, 4)) g.FillPath(b, p);
            int fillW = (int)(barW * Math.Min(1, pct / 100.0));
            if (fillW > 3)
            {
                using (var fb = new SolidBrush(pct >= 90 ? Color.FromArgb(239, 68, 68) : (pct >= 75 ? Color.FromArgb(245, 158, 11) : Color.FromArgb(139, 92, 246))))
                using (var p = RoundRect(barX, barY, Math.Max(4, fillW), barH, 4)) g.FillPath(fb, p);
            }

            // 任务管理器同款明细：总量 / 已提交 / 缓存
            string line1 = "已用 " + (used / 1073741824.0).ToString("0.0") + " / 共 " + (memTotal / 1073741824.0).ToString("0.0") + " GB";
            Txt(g, line1, x + 14, y + (compactCard ? 66 : 76), 9, Color.FromArgb(90, 105, 128), false, StringAlignment.Near, Math.Max(80, w - 28));
            if (h >= 128)
            {
                string commitTxt = memCommitLimit > 0 ? "已提交 " + (memCommitted / 1073741824.0).ToString("0.0") + "/" + (memCommitLimit / 1073741824.0).ToString("0.0") + " GB" : "";
                if (commitTxt.Length > 0) Txt(g, commitTxt, x + 14, y + 90, 9, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, Math.Max(120, w - 28));
                if (h >= 160 && memCacheBytes > 0) Txt(g, "缓存 " + (memCacheBytes / 1073741824.0).ToString("0.0") + " GB", x + 14, y + 105, 9, Color.FromArgb(80, 96, 118), false, StringAlignment.Near, Math.Max(80, w - 28));
            }

            // 释放内存按钮放到右下角
            int bw2 = tight ? 84 : 104, bh2 = compactCard ? 22 : 24;
            int bx2 = x + w - bw2 - 10, by2 = y + h - bh2 - (h >= 160 ? 12 : 8);
            rects["btn_free"] = new Rectangle(bx2, by2, bw2, bh2);
            using (var lg = new LinearGradientBrush(new Rectangle(bx2, by2, bw2, bh2), Color.FromArgb(167, 139, 250), Color.FromArgb(139, 92, 246), 0f))
            using (var p = RoundRect(bx2, by2, bw2, bh2, 8)) g.FillPath(lg, p);
            Txt(g, "释放内存", bx2, by2 + 5, 10, Color.White, true, StringAlignment.Center, bw2);
        }

        void RefreshDriveRecycleSizes()
        {
            foreach (var dc in cleanDrives)
            {
                try { dc.RecycleSize = DirSize(dc.Letter + ":\\$RECYCLE.BIN", true); }
                catch { dc.RecycleSize = 0; }
            }
        }

        void RefreshOneDrive(char letter)
        {
            foreach (var dc in cleanDrives)
            {
                if (dc.Letter != letter) continue;
                try { dc.RecycleSize = DirSize(dc.Letter + ":\\$RECYCLE.BIN", true); }
                catch { dc.RecycleSize = 0; }
                dc.LastCleaned = DateTime.Now;
                break;
            }
        }

        void DrawDriveCleanCard(Graphics g, int x, int y, int w, int h, DriveCard dc)
        {
            double pct = dc.Total > 0 ? (dc.Total - dc.Free) * 100.0 / dc.Total : 0;
            string rec = dc.RecycleSize > 0
                ? dc.Letter + " 盘回收站：清空可释放 " + SizeStr(dc.RecycleSize)
                : ((DateTime.Now - dc.LastCleaned).TotalSeconds < 60
                    ? dc.Letter + " 盘回收站：刚刚已清理，当前为空"
                    : dc.Letter + " 盘回收站为空，暂时无需清理");
            Color adviceColor = dc.RecycleSize > 0 ? Color.FromArgb(180, 83, 9) : Color.FromArgb(22, 148, 92);

            bool split = h >= 156;
            if (!split)
            {
                // 太矮：单卡 + 分隔线
                using (var bg = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
                using (var p0 = RoundRect(x, y, w, h, 14)) g.FillPath(bg, p0);
                using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
                using (var p0 = RoundRect(x, y, w, h, 14)) g.DrawPath(pen, p0);
                Txt(g, dc.Letter + " 盘清理", x + 16, y + 8, 13, Color.FromArgb(22, 30, 50), true, StringAlignment.Near, 220);
                Txt(g, "占用 " + pct.ToString("0.0") + "%", x + w - 120, y + 10, 10, Color.FromArgb(37, 99, 235), true, StringAlignment.Near, 110);
                int bx0 = x + 16, bw0 = w - 32, by0 = y + 32;
                using (var b = new SolidBrush(Color.FromArgb(70, 96, 165, 250)))
                using (var p = RoundRect(bx0, by0, bw0, 8, 4)) g.FillPath(b, p);
                int fw = (int)(bw0 * Math.Min(1, pct / 100.0));
                if (fw > 3)
                {
                    using (var fb = new SolidBrush(pct >= 90 ? Color.FromArgb(239, 68, 68) : (pct >= 75 ? Color.FromArgb(245, 158, 11) : Color.FromArgb(96, 165, 250))))
                    using (var p = RoundRect(bx0, by0, Math.Max(4, fw), 8, 4)) g.FillPath(fb, p);
                }
                Txt(g, "已用 " + GB(dc.Total - dc.Free) + " / 共 " + GB(dc.Total), x + 16, y + 48, 9, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, Math.Max(100, w - 150));
                Txt(g, "可用 " + GB(dc.Free), x + w - 140, y + 48, 9, Color.FromArgb(22, 148, 92), true, StringAlignment.Near, 130);
                Txt(g, "清理建议：" + rec, x + 16, y + h - 34, 9, adviceColor, true, StringAlignment.Near, Math.Max(120, w - 140));
                int bw1 = 104, bh1 = 24;
                int bx1 = x + w - bw1 - 12, by1 = y + h - bh1 - 8;
                rects["driveclean_" + dc.Letter] = new Rectangle(bx1, by1, bw1, bh1);
                bool hv1 = hover == "driveclean_" + dc.Letter;
                using (var bb = new SolidBrush(hv1 ? Color.FromArgb(235, 16, 185, 129) : Color.FromArgb(205, 5, 150, 105)))
                using (var bp = RoundRect(bx1, by1, bw1, bh1, 8)) g.FillPath(bb, bp);
                Txt(g, "清理", bx1, by1 + 4, 10, Color.White, true, StringAlignment.Center, bw1);
                return;
            }

            // 上下两块面板，中间留出 12px 空隙让背景成为分隔
            int gap = 12;
            int topH = (int)((h - gap) * 0.56);
            int bottomH = h - gap - topH;
            if (bottomH < 84) { topH = h - gap - 84; bottomH = 84; }
            if (topH < 72) { topH = 72; bottomH = h - gap - topH; }

            // 上面板：磁盘信息
            using (var bg = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
            using (var p0 = RoundRect(x, y, w, topH, 14)) g.FillPath(bg, p0);
            using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p0 = RoundRect(x, y, w, topH, 14)) g.DrawPath(pen, p0);
            Txt(g, dc.Letter + " 盘清理", x + 16, y + 10, 14, Color.FromArgb(22, 30, 50), true, StringAlignment.Near, 220);
            Txt(g, "占用 " + pct.ToString("0.0") + "%", x + w - 120, y + 12, 11, Color.FromArgb(37, 99, 235), true, StringAlignment.Near, 110);
            int barX = x + 16, barW = w - 32, barY = y + 38;
            using (var b = new SolidBrush(Color.FromArgb(70, 96, 165, 250)))
            using (var p = RoundRect(barX, barY, barW, 9, 4)) g.FillPath(b, p);
            int fillW = (int)(barW * Math.Min(1, pct / 100.0));
            if (fillW > 3)
            {
                using (var fb = new SolidBrush(pct >= 90 ? Color.FromArgb(239, 68, 68) : (pct >= 75 ? Color.FromArgb(245, 158, 11) : Color.FromArgb(96, 165, 250))))
                using (var p = RoundRect(barX, barY, Math.Max(4, fillW), 9, 4)) g.FillPath(fb, p);
            }
            Txt(g, "已用 " + GB(dc.Total - dc.Free) + " / 共 " + GB(dc.Total), x + 16, barY + 18, 10, Color.FromArgb(55, 72, 96), false, StringAlignment.Near, Math.Max(120, w - 150));
            Txt(g, "可用 " + GB(dc.Free), x + w - 140, barY + 18, 10, Color.FromArgb(22, 148, 92), true, StringAlignment.Near, 130);

            // 下面板：清理建议（独立区域）
            int secY = y + topH + gap;
            using (var bg2 = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
            using (var p2 = RoundRect(x, secY, w, bottomH, 14)) g.FillPath(bg2, p2);
            using (var pen2 = new Pen(Color.FromArgb(160, 255, 255, 255), 1))
            using (var p2 = RoundRect(x, secY, w, bottomH, 14)) g.DrawPath(pen2, p2);
            Txt(g, "清理建议", x + 18, secY + 10, 10, Color.FromArgb(37, 99, 235), true, StringAlignment.Near, 90);
            Txt(g, rec, x + 18, secY + 28, 10, adviceColor, true, StringAlignment.Near, Math.Max(120, w - 150));

            int bw = 108, bh = 26;
            int bx = x + w - bw - 14, by = secY + bottomH - bh - 12;
            rects["driveclean_" + dc.Letter] = new Rectangle(bx, by, bw, bh);
            bool hv = hover == "driveclean_" + dc.Letter;
            using (var bb = new SolidBrush(hv ? Color.FromArgb(235, 16, 185, 129) : Color.FromArgb(205, 5, 150, 105)))
            using (var bp = RoundRect(bx, by, bw, bh, 8)) g.FillPath(bb, bp);
            Txt(g, "清理回收站", bx, by + 5, 10, Color.White, true, StringAlignment.Center, bw);
        }

        void DrawCleanCheck(Graphics g, CleanItem it, int Cx0ref, int y)
        {
            int cbx = Cx0ref + 22, cby = y + 2;
            if (it.Checked)
            {
                using (var b = new SolidBrush(Color.FromArgb(59, 130, 246)))
                using (var p = RoundRect(cbx, cby, 14, 14, 4)) g.FillPath(b, p);
                using (var pen = new Pen(Color.White, 1.6f))
                {
                    g.DrawLine(pen, cbx + 3, cby + 7, cbx + 6, cby + 10);
                    g.DrawLine(pen, cbx + 6, cby + 10, cbx + 11, cby + 4);
                }
            }
            else
            {
                using (var pen = new Pen(Color.FromArgb(206, 213, 224), 1.4f))
                using (var p = RoundRect(cbx, cby, 14, 14, 4)) g.DrawPath(pen, p);
            }
        }

        void DrawCleanRisk(Graphics g, CleanItem it, int tagX, int y)
        {
            if (it.Risk == "安全")
            {
                using (var b = new SolidBrush(Color.FromArgb(220, 235, 247))) { using (var p = RoundRect(tagX, y, 34, 18, 9)) g.FillPath(b, p); }
                Txt(g, "安全", tagX + 4, y + 2, 10, Color.FromArgb(22, 163, 74), false, StringAlignment.Near, 40);
            }
            else
            {
                using (var b = new SolidBrush(Color.FromArgb(254, 243, 199))) { using (var p = RoundRect(tagX, y, 34, 18, 9)) g.FillPath(b, p); }
                Txt(g, it.Risk, tagX + 4, y + 2, 10, Color.FromArgb(180, 83, 9), false, StringAlignment.Near, 40);
            }
        }

        // ================= 交互 =================
        void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (cgDragging)
            {
                if ((Control.MouseButtons & MouseButtons.Left) == 0) cgDragging = false;
                else
                {
                    try
                    {
                        int mx = Math.Max(0, CgContentH - cgCardRect.Height);
                        Point rawM = ToDesign(e.Location);
                        int trackH = Math.Max(1, cgTrackRect.Height - cgThumbRect.Height);
                        cgScroll = cgDragStartScroll + (int)((long)(rawM.Y - cgDragStartY) * mx / trackH);
                        if (cgScroll < 0) cgScroll = 0;
                        if (cgScroll > mx) cgScroll = mx;
                        Invalidate();
                    }
                    catch { }
                }
                return;
            }
            if (mbViewDragging)
            {
                if ((Control.MouseButtons & MouseButtons.Left) == 0) mbViewDragging = false;
                else
                {
                    try
                    {
                        Point mbM = ToDesign(e.Location);
                        mbLastInteract = DateTime.UtcNow;
                        mbYaw = mbDragStartYaw + (mbM.X - mbDragStartPoint.X) * 0.010f;
                        mbPitch = mbDragStartPitch + (mbM.Y - mbDragStartPoint.Y) * 0.006f;
                        if (mbPitch < -1.45f) mbPitch = -1.45f;
                        if (mbPitch > -0.25f) mbPitch = -0.25f;
                        Invalidate();
                    }
                    catch { }
                }
                return;
            }
            if (chibiDragging)
            {
                if ((Control.MouseButtons & MouseButtons.Left) == 0) chibiDragging = false;
                else
                {
                    try
                    {
                        Point raw = ToDesign(e.Location);
                        int ch2 = (int)(H * 0.30);
                        int cw2 = chibiImage != null ? (int)(chibiImage.Width * (double)ch2 / chibiImage.Height) : 100;
                        float baseX = (SideW - cw2) / 2f;
                        float baseY = H * 0.27f;
                        float nx = chibiDragStartOffX + (raw.X - chibiDragStart.X);
                        float ny = chibiDragStartOffY + (raw.Y - chibiDragStart.Y);
                        if (nx < 4 - baseX) nx = 4 - baseX;
                        if (nx > W - cw2 - 4 - baseX) nx = W - cw2 - 4 - baseX;
                        if (ny < 4 - baseY) ny = 4 - baseY;
                        if (ny > H - ch2 - 4 - baseY) ny = H - ch2 - 4 - baseY;
                        chibiOffX = nx; chibiOffY = ny;
                        Invalidate();
                    }
                    catch { }
                }
                return;
            }
            if (sbDragging)
            {
                try
                {
                    Rectangle track, thumb;
                    int maxSc, cur;
                    GetScrollGeometry(sbDragPage, out track, out thumb, out maxSc, out cur);
                    int travel = Math.Max(1, track.Height - thumb.Height);
                    int target = sbDragStartScroll + (int)((long)(e.Y - sbDragStartY) * maxSc / travel);
                    if (target < 0) target = 0;
                    if (target > maxSc) target = maxSc;
                    SetScrollCur(sbDragPage, target);
                    int mx = ScrollMax(sbDragPage);
                    if (pageScrolls[sbDragPage] > mx) pageScrolls[sbDragPage] = mx;
                    if (pageScrolls[sbDragPage] < 0) pageScrolls[sbDragPage] = 0;
                    Invalidate();
                }
                catch { }
                return;
            }
            bool wasDrag = dragging;
            string h = "";
            Point dp = ApplyPageScroll(ToDesign(e.Location));
            foreach (var kv in rects)
                if (kv.Value.Contains(dp)) { h = kv.Key; break; }
            if (h != hover) { hover = h; Invalidate(); }
            Point chibiCursorPt = ToDesign(e.Location);
            Cursor = (chibiHitRect.Contains(chibiCursorPt) || (page == 3 && !mbViewRect.IsEmpty && mbViewRect.Contains(chibiCursorPt))) ? Cursors.SizeAll : (h.StartsWith("btn_") || h == "bios_enter" || h == "bios_sysinfo" || h == "bios_copy" || h == "tab_clean" || h == "tab_tools" || h == "tab_update" || h == "tab_bios" || h == "tab_perf" || h == "perf_normal" || h == "perf_esports" || h == "perf_refresh" || h == "open_vendor" || h == "open_fallback" || h == "temp_cool" || h.StartsWith("oc_") || h.StartsWith("cpu_") || h.StartsWith("mem_") || h == "about" || h == "av_help" || h == "back_clean" || h == "feedback" || h == "diskfix" || h == "upd_src" || h == "upd_check" || h == "upd_open" || h == "upd_dl" || h == "upd_copy" || h == "scan" || h == "uninstall" || h == "extreme" || h == "guard_toggle" || h == "guard_list" || h == "cpucheck" || h == "vmem" || h == "mcomp" || h.StartsWith("row") || h == "btn_free" ? Cursors.Hand : Cursors.Default);
            if (dragging)
            {
                // 鼠标没按左键 → 停止拖动（防止还原窗口后粘住鼠标）
                if ((Control.MouseButtons & MouseButtons.Left) == 0)
                {
                    dragging = false;
                }
                else
                {
                    var p = System.Windows.Forms.Cursor.Position;
                    Left = p.X - dragOffset.X;
                    Top = p.Y - dragOffset.Y;
                }
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            try
            {
                // 3D 主板视图缩放优先
                if (page == 3 && !mbViewRect.IsEmpty && mbViewRect.Contains(ToDesign(e.Location)))
                {
                    mbZoom *= (e.Delta > 0 ? 1.08f : 0.92f);
                    if (mbZoom < 0.6f) mbZoom = 0.6f;
                    if (mbZoom > 2.2f) mbZoom = 2.2f;
                    Invalidate();
                    return;
                }
                // 识别卡内部滚动优先
                if (page == 2 && !cgCardRect.IsEmpty)
                {
                    Point rawW = ToDesign(e.Location);
                    if (cgCardRect.Contains(rawW))
                    {
                        int mxW = Math.Max(0, CgContentH - cgCardRect.Height);
                        if (mxW > 0)
                        {
                            cgScroll -= Math.Sign(e.Delta) * 40;
                            if (cgScroll < 0) cgScroll = 0;
                            if (cgScroll > mxW) cgScroll = mxW;
                            Invalidate();
                            return;
                        }
                    }
                }
                int ch = PageContentHeight(page);
                int maxSc = Math.Max(0, ch - Height + 40);
                if (maxSc <= 0) return;
                pageScrolls[page] -= Math.Sign(e.Delta) * 70;
                if (pageScrolls[page] < 0) pageScrolls[page] = 0;
                if (pageScrolls[page] > maxSc) pageScrolls[page] = maxSc;
                Invalidate();
            }
            catch { }
        }

        bool dragging;
        Point dragOffset;

        void OnMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            // 识别卡内部滚动条
            try
            {
                Point rawCg = ToDesign(e.Location);
                if (page == 2 && !cgCardRect.IsEmpty && cgCardRect.Contains(rawCg))
                {
                    int mx = Math.Max(0, CgContentH - cgCardRect.Height);
                    if (mx > 0)
                    {
                        if (!cgThumbRect.IsEmpty && cgThumbRect.Contains(rawCg))
                        {
                            cgDragging = true; cgDragStartY = rawCg.Y; cgDragStartScroll = cgScroll;
                            return;
                        }
                        if (!cgTrackRect.IsEmpty && cgTrackRect.Contains(rawCg))
                        {
                            int step = Math.Max(30, mx / 3);
                            cgScroll += (rawCg.Y > cgThumbRect.Y ? step : -step);
                            if (cgScroll < 0) cgScroll = 0;
                            if (cgScroll > mx) cgScroll = mx;
                            Invalidate();
                            return;
                        }
                    }
                }
            }
            catch { }

            // 右侧滚动条：点轨道翻页、点滑块可拖动
            try
            {
                Rectangle track, thumb;
                int maxSc, cur;
                GetScrollGeometry(page, out track, out thumb, out maxSc, out cur);
                if (maxSc > 0 && e.X >= track.X - 4 && e.X <= track.X + track.Width + 4 && e.Y >= track.Y && e.Y <= track.Y + track.Height)
                {
                    if (e.Y >= thumb.Y && e.Y <= thumb.Y + thumb.Height)
                    {
                        sbDragging = true; sbDragPage = page; sbDragStartY = e.Y; sbDragStartScroll = cur;
                    }
                    else
                    {
                        int step = Math.Max(60, Height / 2);
                        int target = e.Y < thumb.Y ? cur - step : cur + step;
                        if (target < 0) target = 0;
                        int mx = ScrollMax(page);
                        if (target > mx) target = mx;
                        SetScrollCur(page, target);
                    }
                    Invalidate();
                    return;
                }
            }
            catch { }

            // 1) 真实坐标的窗口按钮
            if (phase == Phase.Done)
            {
                if (wbtnClose.Contains(e.Location)) { Close(); return; }
                if (wbtnMin.Contains(e.Location)) { WindowState = FormWindowState.Minimized; return; }
                if (wbtnMax.Contains(e.Location)) { ToggleMaximize(); return; }
            }

            Point chibiPt0 = ToDesign(e.Location);
            if (phase == Phase.Done && chibiHitRect.Contains(chibiPt0))
            {
                chibiDragging = true;
                chibiDragStart = new PointF(chibiPt0.X, chibiPt0.Y);
                chibiDragStartOffX = chibiOffX;
                chibiDragStartOffY = chibiOffY;
                return;
            }

            Point mbPt0 = ToDesign(e.Location);
            if (page == 3 && !mbViewRect.IsEmpty && mbViewRect.Contains(mbPt0))
            {
                mbViewDragging = true;
                mbDragStartPoint = mbPt0;
                mbDragStartYaw = mbYaw;
                mbDragStartPitch = mbPitch;
                return;
            }

            Point dp = ApplyPageScroll(chibiPt0);

            // 2) 标题栏区域
            if (dp.Y >= 0 && dp.Y <= TitleH)
            {
                // 2a) 页签 / 返回按钮：优先响应，最大化时也要能点
                bool titleControl = false;
                foreach (var k in new[] { "tab_clean", "tab_tools", "tab_perf", "tab_bios", "tab_update", "back_clean" })
                {
                    if (rects.ContainsKey(k) && rects[k].Contains(dp)) { titleControl = true; break; }
                }
                if (titleControl)
                {
                    HandleClick(dp);
                    return;
                }

                // 2b) 最大化状态：标题栏空白处点击不做任何事（避免误缩小）
                if (isMaximized) return;

                // 2c) 普通状态：开始拖动窗口
                dragging = true;
                dragOffset = System.Windows.Forms.Cursor.Position;
                dragOffset.Offset(-Left, -Top);
                return;
            }

            // 3) 其它区域：正常点击
            HandleClick(dp);
        }

        void HandleClick(Point p)
        {
            try
            {
                if (phase != Phase.Done)
                {
                    // 跳过动画
                    if (rects.ContainsKey("close") && rects["close"].Contains(p)) { Close(); return; }
                    if (rects.ContainsKey("min") && rects["min"].Contains(p)) { WindowState = FormWindowState.Minimized; dragging = false; return; }
                    if (rects.ContainsKey("max") && rects["max"].Contains(p))
                    {
                        ToggleMaximize();
                        return;
                    }
                    player.Stop();
                    phase = Phase.Done;
                    splashDone = true;
                    Log("已跳过启动动画");
                    return;
                }

                if (rects.ContainsKey("close") && rects["close"].Contains(p)) { Close(); return; }
                if (rects.ContainsKey("min") && rects["min"].Contains(p)) { WindowState = FormWindowState.Minimized; return; }
                if (rects.ContainsKey("max") && rects["max"].Contains(p))
                {
                    ToggleMaximize();
                    return;
                }
                if (rects.ContainsKey("tab_clean") && rects["tab_clean"].Contains(p)) { SetPage(0); return; }
                if (rects.ContainsKey("tab_tools") && rects["tab_tools"].Contains(p)) { SetPage(1); return; }
                if (rects.ContainsKey("tab_perf") && rects["tab_perf"].Contains(p)) { SetPage(2); return; }
                if (rects.ContainsKey("tab_bios") && rects["tab_bios"].Contains(p)) { SetPage(3); return; }
                if (rects.ContainsKey("tab_update") && rects["tab_update"].Contains(p)) { SetPage(4); return; }
                if (rects.ContainsKey("bios_enter") && rects["bios_enter"].Contains(p)) { EnterBios(); return; }
                if (rects.ContainsKey("bios_sysinfo") && rects["bios_sysinfo"].Contains(p))
                {
                    try { Process.Start("msinfo32.exe"); Log("已打开系统信息"); } catch (Exception ex) { Log("打开系统信息失败: " + ex.Message); }
                    return;
                }
                if (rects.ContainsKey("bios_copy") && rects["bios_copy"].Contains(p))
                {
                    try
                    {
                        string bd = Directory.Exists(@"C:\Windows\Boot\EFI") ? "UEFI" : "传统BIOS";
                        string info = "BIOS 版本: " + mach.Bios + "\r\nBIOS 日期: " + mach.BiosDate + "\r\n主板: " + mach.Board + "\r\n启动模式: " + bd;
                        Clipboard.SetText(info);
                        Log("已复制 BIOS 信息到剪贴板");
                    }
                    catch (Exception ex) { Log("复制失败: " + ex.Message); }
                    return;
                }
                if (rects.ContainsKey("perf_normal") && rects["perf_normal"].Contains(p)) { ApplyPerfMode(0); return; }
                if (rects.ContainsKey("perf_esports") && rects["perf_esports"].Contains(p)) { ApplyPerfMode(1); return; }
                if (rects.ContainsKey("oc_pw_m") && rects["oc_pw_m"].Contains(p)) { ocPower = Math.Max(0, ocPower - 10); return; }
                if (rects.ContainsKey("oc_pw_p") && rects["oc_pw_p"].Contains(p)) { ocPower = Math.Min(500, ocPower + 10); return; }
                if (rects.ContainsKey("oc_core_m") && rects["oc_core_m"].Contains(p)) { ocCore = Math.Max(0, ocCore - 50); return; }
                if (rects.ContainsKey("oc_core_p") && rects["oc_core_p"].Contains(p)) { ocCore = Math.Min(3000, ocCore + 50); return; }
                if (rects.ContainsKey("oc_mem_m") && rects["oc_mem_m"].Contains(p)) { ocMem = Math.Max(0, ocMem - 50); return; }
                if (rects.ContainsKey("oc_mem_p") && rects["oc_mem_p"].Contains(p)) { ocMem = Math.Min(3000, ocMem + 50); return; }
                if (rects.ContainsKey("oc_apply") && rects["oc_apply"].Contains(p)) { OcApply(); return; }
                if (rects.ContainsKey("oc_reset") && rects["oc_reset"].Contains(p)) { OcReset(); return; }
                if (rects.ContainsKey("oc_refresh") && rects["oc_refresh"].Contains(p))
                {
                    ocInfoLoaded = false;
                    ocInfoLoading = false;
                    ocGpuInfo = "正在读取显卡信息…";
                    RefreshOcInfo(true);
                    Log("正在重新读取显卡超频信息…");
                    return;
                }
                if (rects.ContainsKey("guard_toggle") && rects["guard_toggle"].Contains(p)) { ManualGuardClean(); return; }
                if (rects.ContainsKey("guard_list") && rects["guard_list"].Contains(p)) { OpenGuardConfig(); return; }
                if (rects.ContainsKey("temp_cool") && rects["temp_cool"].Contains(p)) { LaunchOmenHub(); return; }
                if (rects.ContainsKey("open_vendor") && rects["open_vendor"].Contains(p)) { OpenVendorTool(); return; }
            if (rects.ContainsKey("open_fallback") && rects["open_fallback"].Contains(p)) { OpenSystemPerfSettings(); return; }
                if (rects.ContainsKey("cpu_b0") && rects["cpu_b0"].Contains(p)) { cpuBoost = 0; ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_b1") && rects["cpu_b1"].Contains(p)) { cpuBoost = 1; ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_b2") && rects["cpu_b2"].Contains(p)) { cpuBoost = 2; ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_max_m") && rects["cpu_max_m"].Contains(p)) { cpuMax = Math.Max(30, cpuMax - 10); ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_max_p") && rects["cpu_max_p"].Contains(p)) { cpuMax = Math.Min(100, cpuMax + 10); ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_min_m") && rects["cpu_min_m"].Contains(p)) { cpuMin = Math.Max(5, cpuMin - 5); ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_min_p") && rects["cpu_min_p"].Contains(p)) { cpuMin = Math.Min(100, cpuMin + 5); ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_apply") && rects["cpu_apply"].Contains(p)) { ApplyCpuTune(); return; }
                if (rects.ContainsKey("cpu_reset") && rects["cpu_reset"].Contains(p)) { ResetCpuTune(); return; }
                if (rects.ContainsKey("mem_mcomp") && rects["mem_mcomp"].Contains(p)) { SetMemoryCompression(false); return; }
                if (rects.ContainsKey("mem_purge") && rects["mem_purge"].Contains(p)) { PurgeStandby(); return; }
                if (rects.ContainsKey("mem_vmem") && rects["mem_vmem"].Contains(p)) { EnableVmem(); return; }
                if (rects.ContainsKey("perf_refresh") && rects["perf_refresh"].Contains(p)) { ApplyPerfMode(perfMode); Log("已重新应用" + (perfMode == 1 ? "电竞模式" : "普通模式")); return; }
                if (rects.ContainsKey("about") && rects["about"].Contains(p))
                {
                    try { Process.Start("https://liuying-cleanmaster.surge.sh/#tutorial"); }
                    catch { MessageBox.Show("请手动打开官网观看教学视频：\r\nhttps://liuying-cleanmaster.surge.sh/#tutorial", "教学视频"); }
                    return;
                }
                if (rects.ContainsKey("upd_src") && rects["upd_src"].Contains(p)) { EditUpdateSource(); return; }
                if (rects.ContainsKey("upd_check") && rects["upd_check"].Contains(p)) { StartUpdateCheck(); return; }
                if (rects.ContainsKey("upd_open") && rects["upd_open"].Contains(p)) { OpenUpdateUrl(); return; }
            if (rects.ContainsKey("upd_dl") && rects["upd_dl"].Contains(p)) { StartUpdateDownload(); return; }
                if (rects.ContainsKey("upd_copy") && rects["upd_copy"].Contains(p)) { CopyVersionInfo(); return; }
                if (rects.ContainsKey("back_clean") && rects["back_clean"].Contains(p)) { SetPage(0); return; }
                if (rects.ContainsKey("diskfix") && rects["diskfix"].Contains(p))
                {
                    using (var f = new DiskFixForm(this)) { f.ShowDialog(this); }
                    return;
                }
                if (rects.ContainsKey("feedback") && rects["feedback"].Contains(p))
                {
                    using (var f = new FeedbackForm()) { f.ShowDialog(this); }
                    return;
                }
                if (rects.ContainsKey("av_help") && rects["av_help"].Contains(p)) { ShowAvHelp(); return; }
                if (rects.ContainsKey("font_minus") && rects["font_minus"].Contains(p)) { ChangeFontScale(-0.10f); return; }
                if (rects.ContainsKey("font_plus") && rects["font_plus"].Contains(p)) { ChangeFontScale(0.10f); return; }
                if (rects.ContainsKey("font_reset") && rects["font_reset"].Contains(p)) { fontScale = 1f; SaveFontScale(); fontCache.Clear(); Log("显示字号已恢复默认 100%"); Invalidate(); return; }
                if (rects.ContainsKey("uninstall") && rects["uninstall"].Contains(p))
                {
                    using (var f = new UninstallForm()) { f.ShowDialog(this); }
                    return;
                }
                if (rects.ContainsKey("extreme") && rects["extreme"].Contains(p))
                {
                    ExtremeClean(false);
                    return;
                }
                if (rects.ContainsKey("scan") && rects["scan"].Contains(p))
                {
                    using (var f = new ScanForm())
                    {
                        f.ShowDialog(this);
                    }
                    return;
                }
                if (rects.ContainsKey("cpucheck") && rects["cpucheck"].Contains(p)) { CpuCheck(); return; }
                if (rects.ContainsKey("vmem") && rects["vmem"].Contains(p)) { EnableVmem(); return; }
                if (rects.ContainsKey("mcomp") && rects["mcomp"].Contains(p)) { SetMemoryCompression(false); return; }
                if (rects.ContainsKey("btn_free") && rects["btn_free"].Contains(p)) { FreeMemory(); return; }
                if (rects.ContainsKey("mb_explode") && rects["mb_explode"].Contains(p))
                {
                    mbExplodeTarget = mbExplodeTarget > 0.5f ? 0f : 1f;
                    Invalidate();
                    return;
                }
                if (rects.ContainsKey("mb_autorot") && rects["mb_autorot"].Contains(p)) return;
                if (rects.ContainsKey("mb_reset") && rects["mb_reset"].Contains(p))
                {
                    mbYaw = 0.35f; mbPitch = -0.95f; mbZoom = 1f; mbExplodeTarget = 0f; mbExplodeCur = 0f;
                    Invalidate();
                    return;
                }
                if (rects.ContainsKey("vscan") && rects["vscan"].Contains(p)) { StartVirusScan(); return; }
                if (rects.ContainsKey("vfix") && rects["vfix"].Contains(p)) { FixVirusRisks(); return; }
                if (rects.ContainsKey("procscan") && rects["procscan"].Contains(p)) { StartProcScan(); return; }
                if (rects.ContainsKey("procfix") && rects["procfix"].Contains(p)) { KillProcRisks(); return; }
                if (rects.ContainsKey("rpscan") && rects["rpscan"].Contains(p)) { ScanRestorePoints(false); return; }
                if (rects.ContainsKey("rpcreate") && rects["rpcreate"].Contains(p)) { CreateRestorePointNow(); return; }
                foreach (var dc in cleanDrives)
                {
                    if (dc.Letter == 'C') continue;
                    string dkey = "driveclean_" + dc.Letter;
                    if (rects.ContainsKey(dkey) && rects[dkey].Contains(p))
                    {
                        try { SHEmptyRecycleBin(IntPtr.Zero, dc.Letter + ":\\", 7); } catch { }
                        status = dc.Letter + " 盘回收站已清理";
                        Log("已清理 " + dc.Letter + " 盘回收站（其它盘不受影响）");
                        RefreshOneDrive(dc.Letter);
                        return;
                    }
                }
                for (int di2 = 0; di2 < cleanDrives.Count; di2++)
                {
                    char dl = cleanDrives[di2].Letter;
                    string dkey = "drive_clean_" + dl;
                    if (rects.ContainsKey(dkey) && rects[dkey].Contains(p))
                    {
                        try { SHEmptyRecycleBin(IntPtr.Zero, dl + ":\\", 7); } catch { }
                        status = dl + " 盘回收站已清理";
                        Log("已清理 " + dl + " 盘回收站");
                        RefreshStats();
                        return;
                    }
                }
                if (rects.ContainsKey("btn_analyze") && rects["btn_analyze"].Contains(p))
                {
                    if (progressActive) return;
                    ProgressStart("正在扫描可清理项目…");
                    status = "正在分析…";
                    var ta = new Thread(delegate ()
                    {
                        try
                        {
                            RefreshItemSizes(delegate (int pct, string name)
                            {
                                try { BeginInvoke(new Action(delegate { ProgressSet(2 + (int)(pct * 0.88), "正在扫描：" + name); })); } catch { }
                            });
                            try
                            {
                                BeginInvoke(new Action(delegate
                                {
                                    status = "分析完成";
                                    Log("重新分析完成");
                                    ProgressFinish("分析完成");
                                }));
                            }
                            catch { }
                        }
                        catch (Exception ex)
                        {
                            try { BeginInvoke(new Action(delegate { status = "分析失败：" + ex.Message; ProgressFinish("分析失败"); })); } catch { }
                        }
                    });
                    ta.IsBackground = true;
                    ta.Start();
                    return;
                }
                if (rects.ContainsKey("btn_clean_sel") && rects["btn_clean_sel"].Contains(p)) { DoClean(false); return; }
                if (rects.ContainsKey("btn_clean_all") && rects["btn_clean_all"].Contains(p)) { DoClean(true); return; }
                if (rects.ContainsKey("btn_opt") && rects["btn_opt"].Contains(p)) { DoOptimize(); return; }
                if (rects.ContainsKey("btn_report") && rects["btn_report"].Contains(p)) { SaveReport(); return; }
                for (int i = 0; i < items.Count; i++)
                {
                    string key = "row" + i;
                    if (rects.ContainsKey(key) && rects[key].Contains(p)) { items[i].Checked = !items[i].Checked; return; }
                }
            }
            catch { }
        }

        public void Log(string msg)
        {
            logs.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + msg);
            if (logs.Count > 40) logs.RemoveAt(0);
            try { File.AppendAllText(logPath, DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine, Encoding.UTF8); } catch { }
        }

        // ================= 功能 =================
        void DoClean(bool all)
        {
            if (progressActive) return;
            var targets = new List<CleanItem>();
            foreach (var it in items)
            {
                if (!all && !it.Checked) continue;
                if (it.Tag == "drive" && !driveRegionVisible) continue;
                targets.Add(it);
            }
            if (targets.Count == 0)
            {
                status = "没有需要清理的项目";
                Log("清理：没有勾选任何项目");
                return;
            }
            ProgressStart("准备清理所选项目…");
            status = "正在清理…";
            var th = new Thread(delegate ()
            {
                long freed = 0;
                int count = 0;
                try
                {
                    try
                    {
                        string cerr;
                        if (CreateRestorePointAny("流萤PC清理优化助手：清理前自动备份点 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), out cerr))
                            BeginInvoke(new Action(delegate { Log("已创建清理前系统还原点（保底，可在系统还原中回滚）"); }));
                        else
                            BeginInvoke(new Action(delegate { Log("系统还原点创建失败（不影响清理）：" + cerr); }));
                    }
                    catch { }
                    int n = Math.Max(1, targets.Count);
                    for (int i = 0; i < targets.Count; i++)
                    {
                        var it = targets[i];
                        int pct = 5 + (int)(i * 78.0 / n);
                        string stage = "正在清理：" + it.Name;
                        try { BeginInvoke(new Action(delegate { ProgressSet(pct, stage); })); } catch { }
                        try { CleanItem(it, ref freed); count++; } catch { }
                    }
                    try { BeginInvoke(new Action(delegate () { ProgressSet(88, "正在刷新磁盘与回收站信息…"); })); } catch { }
                    try { RefreshItemSizes(); } catch { }
                    try { RefreshDriveRecycleSizes(); } catch { }
                    try
                    {
                        BeginInvoke(new Action(delegate
                        {
                            ProgressSet(99, "正在生成清理结果…");
                            status = "清理完成，释放 " + SizeStr(freed);
                            Log("清理完成: " + count + " 项, 释放 " + SizeStr(freed));
                            ProgressFinish("清理完成，释放 " + SizeStr(freed));
                        }));
                    }
                    catch { }
                }
                catch (Exception ex)
                {
                    try
                    {
                        BeginInvoke(new Action(delegate
                        {
                            status = "清理失败：" + ex.Message;
                            ProgressFinish("清理失败：" + ex.Message);
                        }));
                    }
                    catch { }
                }
            });
            th.IsBackground = true;
            th.Start();
        }

        void DoOptimize()
        {
            string res = "";
            try
            {
                // 关闭视觉效果
                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects"))
                    key.SetValue("VisualFXSetting", 2, Microsoft.Win32.RegistryValueKind.DWord);
                res += "已关闭动画特效; ";
                Log("已关闭系统动画特效");
            }
            catch { }
            try
            {
                FreeMemory();
                res += "已释放内存";
            }
            catch { }
            status = "系统优化完成";
            MessageBox.Show(res, "系统优化");
        }

        void FreeMemory()
        {
            int count = 0;
            long before = memFree;
            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    string n = p.ProcessName.ToLower();
                    if (n == "system" || n == "idle" || n == "registry" || n == "msmpeng" || n == "msmpengcomp" || n == "audiodg" || n == "csrss" || n == "wininit" || n == "smss" || n == "services" || n == "lsass") { p.Dispose(); continue; }
                    EmptyWorkingSet(p.Handle);
                    count++;
                }
                catch { }
                p.Dispose();
            }
            try
            {
                int cmd = 4;
                NtSetSystemInformation(0x50, ref cmd, sizeof(int));
            }
            catch { }
            RefreshStats();
            long freed = memFree - before;
            status = "内存清理完成, 可用 +" + SizeStr(freed);
            Log("内存清理: 处理 " + count + " 个进程, 可用 +" + SizeStr(freed));
        }

        void CpuCheck()
        {
            var first = new Dictionary<int, double>();
            int cores = Environment.ProcessorCount;
            status = "CPU 异常排查中…";
            foreach (var p in Process.GetProcesses())
            {
                try { first[p.Id] = p.TotalProcessorTime.TotalSeconds; } catch { }
                p.Dispose();
            }
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < 2500) { Application.DoEvents(); Thread.Sleep(60); }
            double elapsed = Math.Max(0.4, sw.Elapsed.TotalSeconds);

            var list = new List<Tuple<string, int, double, long, string, string>>();
            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    double t1;
                    if (first.TryGetValue(p.Id, out t1))
                    {
                        double t2 = p.TotalProcessorTime.TotalSeconds;
                        double pct = (t2 - t1) / (elapsed * cores) * 100.0;
                        if (pct > 0.2)
                        {
                            string path = "", company = "";
                            try { path = p.MainModule.FileName; } catch { }
                            try { company = p.MainModule.FileVersionInfo.CompanyName; } catch { }
                            list.Add(Tuple.Create(p.ProcessName, p.Id, Math.Round(pct, 1), p.WorkingSet64 / 1048576L, path, company));
                        }
                    }
                }
                catch { }
                p.Dispose();
            }
            list.Sort((a, b) => b.Item3.CompareTo(a.Item3));
            int anomalies = 0;
            var sb = new StringBuilder();
            sb.AppendLine("检测区间: " + elapsed.ToString("0.0") + " 秒   逻辑核心: " + cores);
            sb.AppendLine();
            if (list.Count == 0)
            {
                sb.AppendLine("没有发现明显占用 CPU 的进程，系统正常。");
            }
            else
            {
                sb.AppendLine("CPU 占用最高的进程（>8% 判定为异常占用）:");
                for (int i = 0; i < Math.Min(12, list.Count); i++)
                {
                    var it = list[i];
                    string rogue = RogueProcReason(it.Item1, it.Item5, it.Item6);
                    bool abnormal = it.Item3 >= 8.0 || rogue.Length > 0;
                    if (abnormal) anomalies++;
                    string tag = rogue.Length > 0 ? ("  【" + rogue + "】") : (it.Item3 >= 8.0 ? "  【CPU 异常占用】" : "");
                    sb.AppendLine("  " + it.Item1 + "   " + it.Item3 + "%   " + it.Item4 + " MB" + tag);
                }
                sb.AppendLine();
                sb.AppendLine(anomalies > 0 ? ("共发现 " + anomalies + " 个异常/可疑进程。") : "未发现异常占用（所有进程 CPU 均低于 8%）。");
            }
            sb.AppendLine();
            sb.AppendLine("是否结束占用最高的进程？");
            status = anomalies > 0 ? ("CPU 排查完成：发现 " + anomalies + " 个异常进程") : "CPU 排查完成：未发现异常";
            Log("CPU 异常排查：" + status);
            var ans = MessageBox.Show(sb.ToString(), "CPU 异常排查", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
            if (ans == DialogResult.Yes && list.Count > 0)
            {
                string[] critical = { "system", "idle", "csrss", "wininit", "winlogon", "services", "lsass", "smss", "svchost", "explorer", "dwm", "msmpeng", "registry" };
                var top = list[0];
                if (Array.IndexOf(critical, top.Item1.ToLower()) >= 0) MessageBox.Show("该系统进程是系统关键进程，不能结束。", "提示");
                else
                {
                    try
                    {
                        Process.GetProcessById(top.Item2).Kill();
                        Log("已结束高占用进程: " + top.Item1 + " (" + top.Item3 + "%)");
                        MessageBox.Show("已结束进程 " + top.Item1, "完成");
                    }
                    catch (Exception ex) { MessageBox.Show("结束失败: " + ex.Message, "失败"); }
                }
            }
            else if (ans == DialogResult.No)
            {
                try { Process.Start("taskmgr.exe"); } catch { }
            }
        }

        void EnableVmem()
        {
            bool auto = false;
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem"))
                    foreach (ManagementObject o in searcher.Get()) { auto = Convert.ToBoolean(o["AutomaticManagedPageFile"]); break; }
            }
            catch { }
            if (auto) { MessageBox.Show("系统已处于「自动管理页面文件」状态，虚拟内存已开启。", "虚拟内存"); return; }
            var ans = MessageBox.Show("是否开启自动管理虚拟内存？\n\n页面文件大小变更需要重启后完全生效。", "虚拟内存", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ans != DialogResult.Yes) return;
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem"))
                    foreach (ManagementObject o in searcher.Get())
                    {
                        o["AutomaticManagedPageFile"] = true;
                        o.Put();
                        break;
                    }
                Log("已开启自动管理虚拟内存");
                MessageBox.Show("已开启自动管理虚拟内存（重启后完全生效）。", "虚拟内存");
            }
            catch (Exception ex)
            {
                MessageBox.Show("开启失败: " + ex.Message + "\n可尝试用管理员权限运行。", "失败");
            }
        }

        void SetMemoryCompression(bool enable)
        {
            try
            {
                const string keyPath = @"SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management";
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(keyPath, true))
                {
                    if (key == null) throw new Exception("无法打开注册表键（需要管理员权限）");
                    key.SetValue("MemoryCompression", enable ? 1 : 0, Microsoft.Win32.RegistryValueKind.DWord);
                }
                Log("内存压缩已" + (enable ? "开启" : "关闭") + "（注册表原生设置）");
                MessageBox.Show("已" + (enable ? "开启" : "关闭") + "内存压缩，重启后完全生效。", "内存压缩");
            }
            catch (Exception ex)
            {
                MessageBox.Show("操作失败: " + ex.Message, "失败");
            }
        }

        // ================= 电竞 / 普通 模式 + 启动恢复 =================
        public int perfMode; // 0=普通 1=电竞
        int ocPower, ocCore, ocMem;          // 超频设置：0 = 自动/不设置
        int cpuBoost = 1, cpuMax = 100, cpuMin = 5;   // CPU 调优
        bool cpuTuneSynced, perfBoostSupported = true;
        volatile string memHintText = "内存超频请进 BIOS 开 XMP / EXPO";
        volatile string memInfoText = "正在读取内存信息…";
        volatile bool memInfoLoaded;
        volatile string ocGpuInfo = "正在读取显卡信息…";
        volatile string ocGpuShort = "读取中…";
        volatile bool ocInfoLoaded;
        volatile bool ocInfoLoading;
        string PerfModeFile()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster", "mode.txt");
        }

        void LoadPerfMode()
        {
            try
            {
                string f = PerfModeFile();
                if (File.Exists(f))
                {
                    string t = File.ReadAllText(f).Trim();
                    perfMode = t == "1" ? 1 : 0;
                }
                if (perfMode == 1) guardOn = true;
            }
            catch { }
        }

        static string RunSmi(string args)
        {
            try
            {
                string smi = NvSmiPath();
                if (smi == null) return "未找到 nvidia-smi.exe";
                var psi = new ProcessStartInfo(smi, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                var pr = Process.Start(psi);
                string o = pr.StandardOutput.ReadToEnd();
                string e = pr.StandardError.ReadToEnd();
                pr.WaitForExit(15000);
                string r = (o + " " + e).Trim();
                return string.IsNullOrWhiteSpace(r) ? "(无输出)" : r;
            }
            catch (Exception ex) { return "执行失败: " + ex.Message; }
        }

        void RefreshOcInfo() { RefreshOcInfo(false); }

        void RefreshOcInfo(bool force)
        {
            if (ocInfoLoading) return;
            if (ocInfoLoaded && !force) return;
            ocInfoLoading = true;
            ocInfoLoaded = true;
            var th = new Thread(delegate ()
            {
                try
                {
                    string r = RunSmi("--query-gpu=name,power.limit,power.default_limit,power.max_limit,clocks.max.graphics,clocks.max.memory --format=csv,noheader,nounits");
                    var parts = r.Split(',');
                    if (parts.Length >= 6 && !r.Contains("未找到") && !r.Contains("失败"))
                    {
                        string gpuName = parts[0].Trim();
                        if (gpuName.Length > 26) gpuName = gpuName.Substring(0, 26) + "…";
                        double cur = 0, def = 0, maxv = 0;
                        double.TryParse(parts[1].Trim(), out cur);    // 部分笔记本为 [N/A]
                        double.TryParse(parts[2].Trim(), out def);
                        double.TryParse(parts[3].Trim(), out maxv);
                        double prefill = cur > 0 ? cur : def;
                        if (prefill > 0) ocPower = (int)Math.Round(prefill);
                        string curTxt = cur > 0 ? ("当前 " + ((int)Math.Round(cur)) + "W") : "默认 " + (def > 0 ? ((int)Math.Round(def)) + "W" : "未知");
                        ocGpuInfo = "GPU：" + gpuName + "　" + curTxt + (maxv > 0 ? " / 最大 " + ((int)Math.Round(maxv)) + "W" : "");
                        string shortName = parts[0].Trim().Replace("NVIDIA", "").Replace("GeForce", "").Replace("Laptop GPU", "").Replace("Laptop", "").Trim();
                        if (shortName.Length > 22) shortName = shortName.Substring(0, 22);
                        ocGpuShort = shortName + (prefill > 0 ? "　" + ((int)Math.Round(prefill)) + "W" : "") + (maxv > 0 ? " / 最大 " + ((int)Math.Round(maxv)) + "W" : "");
                    }
                    else ocGpuInfo = "未检测到 NVIDIA 显卡（超频仅支持 NVIDIA）";
                }
                catch { ocGpuInfo = "显卡信息读取失败"; }
                finally
                {
                    ocInfoLoading = false;
                    try { BeginInvoke(new Action(delegate { try { Invalidate(); } catch { } })); } catch { }
                }
            });
            th.IsBackground = true;
            th.Start();
        }

        void OcApply()
        {
            try
            {
                var sb = new StringBuilder();
                if (ocPower > 0) sb.Append("功率=" + RunSmi("-i 0 -pl " + ocPower) + "  ");
                if (ocCore > 0) sb.Append("核心=" + RunSmi("-i 0 -lgc " + ocCore) + "  ");
                if (ocMem > 0) sb.Append("显存=" + RunSmi("-i 0 -lmc " + ocMem) + "  ");
                if (ocPower <= 0 && ocCore <= 0 && ocMem <= 0)
                {
                    Log("超频没有设置任何参数");
                    return;
                }
                Log("超频已应用：功率=" + ocPower + "W 核心=" + ocCore + "MHz 显存=" + ocMem + "MHz");
                string detail = sb.ToString().Trim();
                if (detail.Length > 110) detail = detail.Substring(0, 110) + "…";
                if (detail.Length > 0) Log("nvidia-smi: " + detail);
            }
            catch (Exception ex) { Log("超频应用失败: " + ex.Message); }
        }

        void OcReset()
        {
            try
            {
                RunSmi("-i 0 -rgc");
                RunSmi("-i 0 -rmc");
                string info = RunSmi("--query-gpu=power.default_limit --format=csv,noheader,nounits");
                double def;
                if (double.TryParse(info.Trim(), out def) && def > 0)
                {
                    RunSmi("-i 0 -pl " + ((int)Math.Round(def)));
                    ocPower = (int)Math.Round(def);
                }
                ocCore = 0;
                ocMem = 0;
                Log("超频已恢复默认（核心/显存解锁，功率回默认）");
            }
            catch (Exception ex) { Log("恢复默认失败: " + ex.Message); }
        }











        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool MoveFileEx(string lpExistingFileName, string lpNewFileName, uint dwFlags);
        const uint MOVEFILE_DELAY_UNTIL_REBOOT = 0x4;

        static bool TryDeleteFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            try { File.Delete(path); return true; } catch { }
            try { File.SetAttributes(path, FileAttributes.Normal); File.Delete(path); return true; } catch { }
            try { return MoveFileEx(path, null, MOVEFILE_DELAY_UNTIL_REBOOT); } catch { }
            return false;
        }

        static bool TryDeleteDirectory(string path)
        {
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return false;
            try { Directory.Delete(path, true); return true; } catch { }
            try
            {
                foreach (var f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                {
                    try { File.SetAttributes(f, FileAttributes.Normal); } catch { }
                }
                Directory.Delete(path, true);
                return true;
            }
            catch { }
            return false;
        }

        static void StartExternalCommand(string commandLine, string workDir, out string error)
        {
            error = null;
            string line = Environment.ExpandEnvironmentVariables((commandLine ?? "").Trim());
            if (line.Length == 0) { error = "命令为空"; return; }
            string exe, args = "";
            if (line[0] == '"')
            {
                int end = line.IndexOf('"', 1);
                if (end > 0) { exe = line.Substring(1, end - 1); args = line.Substring(end + 1).Trim(); }
                else exe = line.Trim('"');
            }
            else
            {
                int sp = line.IndexOf(' ');
                if (sp > 0) { exe = line.Substring(0, sp); args = line.Substring(sp + 1).Trim(); }
                else exe = line;
            }
            exe = Environment.ExpandEnvironmentVariables(exe);
            if (!File.Exists(exe))
            {
                string sys = Environment.GetFolderPath(Environment.SpecialFolder.System);
                try
                {
                    string candidate = Path.Combine(sys, Path.GetFileName(exe));
                    if (File.Exists(candidate)) exe = candidate;
                }
                catch { }
            }
            var psi = new ProcessStartInfo(exe, args) { UseShellExecute = true };
            try
            {
                string dir = Path.GetDirectoryName(exe);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) psi.WorkingDirectory = dir;
                else if (!string.IsNullOrEmpty(workDir) && Directory.Exists(workDir)) psi.WorkingDirectory = workDir;
            }
            catch { }
            try { Process.Start(psi); }
            catch (Exception ex) { error = ex.Message; }
        }

        static string ShortErr(Exception ex)
        {
            string m = ex.Message;
            if (m.Length > 60) m = m.Substring(0, 60) + "…";
            return m;
        }







        static string BrandKeyOfTool(string vendorName)
        {
            string n = (vendorName ?? "").ToLowerInvariant();
            if (n.Contains("omen") || n.Contains("hp ")) return "HP";
            if (n.Contains("联想") || n.Contains("lenovo") || n.Contains("legion") || n.Contains("vantage")) return "LENOVO";
            if (n.Contains("华硕") || n.Contains("asus") || n.Contains("armoury") || n.Contains("myasus") || n.Contains("rog")) return "ASUS";
            if (n.Contains("alienware") || n.Contains("dell") || n.Contains("戴尔")) return "DELL";
            if (n.Contains("msi") || n.Contains("微星")) return "MSI";
            if (n.Contains("acer") || n.Contains("宏碁") || n.Contains("nitro") || n.Contains("predator")) return "ACER";
            if (n.Contains("机械革命") || n.Contains("mechrevo")) return "MECHREVO";
            if (n.Contains("华为") || n.Contains("huawei")) return "HUAWEI";
            if (n.Contains("samsung") || n.Contains("三星")) return "SAMSUNG";
            if (n.Contains("razer") || n.Contains("雷蛇")) return "RAZER";
            if (n.Contains("gigabyte") || n.Contains("aorus") || n.Contains("技嘉")) return "GIGABYTE";
            if (n.Contains("asrock")) return "ASROCK";
            return "GENERIC";
        }

        string MachineBrandKey()
        {
            string raw = ((mach != null ? mach.Brand : "") + " " + (mach != null ? mach.BoardVendor : "") + " " +
                          (mach != null ? mach.VendorCode : "") + " " + (mach != null ? mach.Model : "")).ToLowerInvariant();
            if (raw.Contains("惠普") || raw.Contains("hp") || raw.Contains("omen")) return "HP";
            if (raw.Contains("联想") || raw.Contains("lenovo") || raw.Contains("legion")) return "LENOVO";
            if (raw.Contains("华硕") || raw.Contains("asus") || raw.Contains("rog")) return "ASUS";
            if (raw.Contains("戴尔") || raw.Contains("dell") || raw.Contains("alienware")) return "DELL";
            if (raw.Contains("微星") || raw.Contains("msi")) return "MSI";
            if (raw.Contains("宏碁") || raw.Contains("acer")) return "ACER";
            if (raw.Contains("机械革命") || raw.Contains("mechrevo")) return "MECHREVO";
            if (raw.Contains("华为") || raw.Contains("huawei")) return "HUAWEI";
            if (raw.Contains("三星") || raw.Contains("samsung")) return "SAMSUNG";
            if (raw.Contains("雷蛇") || raw.Contains("razer")) return "RAZER";
            if (raw.Contains("技嘉") || raw.Contains("gigabyte")) return "GIGABYTE";
            return "";
        }

        bool ToolBrandAllowed(string vendorName)
        {
            string mb = MachineBrandKey();
            string tb = BrandKeyOfTool(vendorName);
            if (mb.Length == 0) return true;      // 未知品牌：允许
            if (tb == "GENERIC") return true;     // 通用控制中心
            return tb == mb;                      // 只允许与整机品牌对应的性能软件
        }

        void ScanVendorTool()
        {
            string oldKind = vendorToolKind, oldTarget = vendorToolTarget, oldName = vendorToolName;
            try
            {
                // 保留已识别结果，避免每次扫描清空导致性能页在「厂商软件 / 电源模式」之间闪烁
                bool prevValid = false;
                if (vendorToolFound)
                {
                    if (vendorToolKind == "exe" && vendorToolTarget.Length > 0 && File.Exists(vendorToolTarget)) prevValid = true;
                    else if (vendorToolKind == "protocol" && vendorToolTarget.Length > 0) prevValid = true;
                    else if (vendorToolKind == "process" && vendorToolTarget.Length > 0)
                    {
                        try
                        {
                            var prs2 = Process.GetProcessesByName(vendorToolTarget);
                            prevValid = prs2.Length > 0;
                            foreach (var xx in prs2) { try { xx.Dispose(); } catch { } }
                        }
                        catch { prevValid = true; }
                    }
                }
                if (!prevValid) { vendorToolKind = ""; vendorToolTarget = ""; vendorToolName = ""; }
                // 品牌工具候选：协议名 / 进程名 / 显示名关键字
                var table = new[]
                {
                    new[] { "omencommandcenter|omenapplication|omen gaming hub", "OMEN Gaming Hub" },
                    new[] { "lenovovantage|legionzone|legion zone|lenovo pc manager|联想电脑管家", "联想 Legion Zone / Vantage" },
                    new[] { "armourycrate|armoury crate|myasus|armourycrateusersessionhelper|armourycrateservice|asusframework|asusappservice|asusoptimization|rogarmoury|asus armoury", "华硕 Armoury Crate / MyASUS" },
                    new[] { "alienwarecommandcenter|alienware command center|awcc", "Alienware Command Center" },
                    new[] { "msicenter|msi center|dragoncenter|dragon center", "MSI Center" },
                    new[] { "nitrosense|predatorsense|acer care center", "Acer NitroSense / PredatorSense" },
                    new[] { "机械革命控制中心|机械革命电竞控制台|mechrevo control center|mechrevo gaming center|mechrevocontrolcenter|mechrevo controlcenter", "机械革命控制中心" },
                    new[] { "huawei pc manager|huawei pcmanager|华为电脑管家|华为管家", "华为电脑管家" },
                    new[] { "samsung settings|samsungsettings|samsung update", "Samsung Settings" },
                    new[] { "razer synapse|razersynapse", "Razer Synapse" },
                    new[] { "gigabyte control center|gcc|easytune", "GIGABYTE Control Center" },
                    new[] { "delloptimizer|dell optimizer", "Dell Optimizer" },
                    new[] { "hpcommandcenter|hp command center|hpsupportassistant|hp support assistant", "HP Command Center / 支持助手" },
                    new[] { "asusai|ai suite|asustweaker", "华硕 AI Suite / Armoury Crate" },
                    new[] { "asrock|polychrome", "ASRock 主板工具" }
                };

                // A0) 进程名检测：覆盖商店版 Armoury Crate / MyASUS 等无固定路径、只跑进程的厂商软件
                try
                {
                    int pcount = 0;
                    foreach (var pr in Process.GetProcesses())
                    {
                        pcount++;
                        string pn = (pr.ProcessName ?? "").ToLowerInvariant().Replace(" ", "");
                        if (pn.Length < 4) continue;
                        foreach (var row in table)
                        {
                            bool hit = false;
                            foreach (var kw in row[0].Split('|'))
                            {
                                string k = kw.Replace(" ", "").ToLowerInvariant();
                                if (k.Length < 4) continue;
                                if (pn.Contains(k)) { hit = true; break; }
                            }
                            if (!hit) continue;
                            if (!ToolBrandAllowed(row[1])) continue;
                            string exePath = "";
                            try { exePath = pr.MainModule.FileName; } catch { }
                            if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
                            {
                                vendorToolKind = "exe"; vendorToolTarget = exePath;
                            }
                            else
                            {
                                vendorToolKind = "process"; vendorToolTarget = pr.ProcessName;
                            }
                            vendorToolName = row[1];
                            break;
                        }
                        if (vendorToolFound) break;
                    }
                }
                catch { }

                // A1) Microsoft Store / UWP 包检测：OMEN、Armoury Crate、Lenovo Vantage 等商店版没有安装目录
                if (!vendorToolFound)
                {
                    try
                    {
                        using (var families = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                            @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Families"))
                        {
                            if (families != null)
                            {
                                foreach (var fam in families.GetSubKeyNames())
                                {
                                    string fl = fam.ToLowerInvariant();
                                    string hitName = null, hitTarget = null, hitKind = null;
                                    if (fl.Contains("omencommandcenter")) { hitName = "OMEN Gaming Hub"; hitTarget = "omencommandcenter:"; hitKind = "store"; }
                                    else if (fl.Contains("armourycrate")) { hitName = "华硕 Armoury Crate"; hitTarget = "ms-windows-store://search?query=Armoury%20Crate"; hitKind = "store"; }
                                    else if (fl.Contains("lenovovantage")) { hitName = "联想 Vantage"; hitTarget = "ms-windows-store://search?query=Lenovo%20Vantage"; hitKind = "store"; }
                                    else if (fl.Contains("legionzone")) { hitName = "联想 Legion Zone"; hitTarget = "ms-windows-store://search?query=Lenovo%20Legion%20Zone"; hitKind = "store"; }
                                    if (hitName == null) continue;
                                    if (!ToolBrandAllowed(hitName)) continue;
                                    vendorToolKind = hitKind; vendorToolTarget = hitTarget; vendorToolName = hitName;
                                    break;
                                }
                            }
                        }
                    }
                    catch { }
                }

                // A1.5) 服务名 / AppContainer 存储检测：商店版软件未运行、无安装目录时也能识别
                if (!vendorToolFound)
                {
                    try
                    {
                        using (var services = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services"))
                        {
                            if (services != null)
                            {
                                foreach (var svc in services.GetSubKeyNames())
                                {
                                    string sl = svc.ToLowerInvariant();
                                    string hitName = null, hitTarget = null;
                                    if (sl.Contains("omencommandcenter") || sl.Contains("hpomen") || sl.Contains("omencap"))
                                    { hitName = "OMEN Gaming Hub"; hitTarget = "omencommandcenter:"; }
                                    else if (sl.Contains("armourycrate") || sl.Contains("asusappservice") || sl.Contains("asusframework"))
                                    { hitName = "华硕 Armoury Crate"; hitTarget = "ms-windows-store://search?query=Armoury%20Crate"; }
                                    else if (sl.Contains("lenovovantage") || sl.Contains("legionzone"))
                                    { hitName = "联想 Vantage"; hitTarget = "ms-windows-store://search?query=Lenovo%20Vantage"; }
                                    else if (sl.Contains("msicenter") || sl.Contains("dragoncenter"))
                                    { hitName = "MSI Center"; hitTarget = "ms-windows-store://search?query=MSI%20Center"; }
                                    if (hitName == null) continue;
                                    if (!ToolBrandAllowed(hitName)) continue;
                                    vendorToolKind = "store"; vendorToolTarget = hitTarget; vendorToolName = hitName;
                                    break;
                                }
                            }
                        }
                    }
                    catch { }
                }

                if (!vendorToolFound)
                {
                    try
                    {
                        using (var storage = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                            @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppContainer\Storage"))
                        {
                            if (storage != null)
                            {
                                foreach (var sub in storage.GetSubKeyNames())
                                {
                                    string sl = sub.ToLowerInvariant();
                                    string hitName = null, hitTarget = null;
                                    if (sl.Contains("omencommandcenter")) { hitName = "OMEN Gaming Hub"; hitTarget = "omencommandcenter:"; }
                                    else if (sl.Contains("armourycrate")) { hitName = "华硕 Armoury Crate"; hitTarget = "ms-windows-store://search?query=Armoury%20Crate"; }
                                    else if (sl.Contains("lenovovantage")) { hitName = "联想 Vantage"; hitTarget = "ms-windows-store://search?query=Lenovo%20Vantage"; }
                                    else if (sl.Contains("legionzone")) { hitName = "联想 Legion Zone"; hitTarget = "ms-windows-store://search?query=Lenovo%20Legion%20Zone"; }
                                    if (hitName == null) continue;
                                    if (!ToolBrandAllowed(hitName)) continue;
                                    vendorToolKind = "store"; vendorToolTarget = hitTarget; vendorToolName = hitName;
                                    break;
                                }
                            }
                        }
                    }
                    catch { }
                }

                // A2) 旧版 OMEN 若存在 WindowsApps 目录，也直接识别
                if (!vendorToolFound && MachineBrandKey() == "HP")
                {
                    try
                    {
                        foreach (var d in Directory.GetDirectories(@"C:\Program Files\WindowsApps", "AD2F1837.OMENCommandCenter*"))
                        {
                            vendorToolKind = "store"; vendorToolTarget = "omencommandcenter:"; vendorToolName = "OMEN Gaming Hub";
                            break;
                        }
                    }
                    catch { }
                }

                // A) 已知 exe 路径
                string[][] exeCands = new[]
                {
                    new[] { @"C:\Program Files\OMEN Gaming Hub\OMENGamingHub.exe", "OMEN Gaming Hub" },
                    new[] { @"C:\Program Files\Huawei\PCManager\PCManager.exe", "华为电脑管家" },
                    new[] { @"C:\Program Files (x86)\Huawei\PCManager\PCManager.exe", "华为电脑管家" },
                    new[] { @"C:\Program Files (x86)\Acer\NitroSense\NitroSense.exe", "Acer NitroSense" },
                    new[] { @"C:\Program Files\Acer\PredatorSense\PredatorSense.exe", "Acer PredatorSense" },
                    new[] { @"C:\Program Files (x86)\MSI\MSI Center\MSI Center.exe", "MSI Center" },
                    new[] { @"C:\Program Files\MSI\MSI Center\MSI Center.exe", "MSI Center" },
                    new[] { @"C:\Program Files\Razer\Synapse3\WPFUI\Razer Synapse 3 Host\RazerSynapse.exe", "Razer Synapse" },
                    new[] { @"C:\Program Files\Samsung\Settings\Settings.exe", "Samsung Settings" },
                    new[] { @"C:\Program Files\GIGABYTE\Control Center\GCC.exe", "GIGABYTE Control Center" },
                    new[] { @"C:\Program Files\ASUS\ARMOURY CRATE\ArmouryCrate.exe", "华硕 Armoury Crate" },
                    new[] { @"C:\Program Files\ASUS\ArmouryDevice\ArmouryCrate.exe", "华硕 Armoury Crate" },
                    new[] { @"C:\Program Files (x86)\ASUS\ARMOURY CRATE\ArmouryCrate.exe", "华硕 Armoury Crate" },
                    new[] { @"C:\Program Files\ASUS\MyASUS\MyASUS.exe", "华硕 MyASUS" },
                    new[] { @"C:\Program Files (x86)\ASUS\MyASUS\MyASUS.exe", "华硕 MyASUS" },
                    new[] { @"C:\Program Files\ASUS\ASUS Framework Service\AsusFrameworkService.exe", "华硕 Armoury Crate 服务" },
                    new[] { @"C:\Program Files (x86)\ASRock Utility\ASRock APP Shop\ASRock APP Shop.exe", "ASRock APP Shop" },
                    new[] { @"C:\Program Files\GIGABYTE\Control Center\GCC.exe", "GIGABYTE Control Center" }
                };
                foreach (var c in exeCands)
                {
                    try
                    {
                        if (File.Exists(c[0]) && ToolBrandAllowed(c[1]))
                        {
                            vendorToolKind = "exe"; vendorToolTarget = c[0]; vendorToolName = c[1];
                            break;
                        }
                    }
                    catch { }
                }

                // B) UWP 协议扫描（HKCU\Software\Classes 下 URL:xxx 协议）
                if (!vendorToolFound)
                {
                    try
                    {
                        using (var classes = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Classes"))
                        {
                            if (classes != null)
                            {
                                var names = classes.GetSubKeyNames();
                                var protocols = new List<string>();
                                foreach (var n in names)
                                {
                                    if (n.StartsWith(".") || n.Contains("\\")) continue;
                                    try
                                    {
                                        using (var sk = classes.OpenSubKey(n))
                                        {
                                            if (sk == null) continue;
                                            object url = sk.GetValue("URL Protocol");
                                            string dv = Convert.ToString(sk.GetValue(""));
                                            if (url != null || (dv != null && dv.StartsWith("URL:", StringComparison.OrdinalIgnoreCase)))
                                                protocols.Add(n.ToLowerInvariant());
                                        }
                                    }
                                    catch { }
                                }
                                // 按候选表优先级匹配协议
                                foreach (var row in table)
                                {
                                    string[] kws = row[0].Split('|');
                                    string best = null;
                                    foreach (var pn in protocols)
                                    {
                                        foreach (var kw in kws)
                                        {
                                            if (kw.Length == 0) continue;
                                            if (pn == kw.Replace(" ", "")) { best = pn; break; }
                                            if (best == null && pn.Contains(kw.Replace(" ", ""))) best = pn;
                                        }
                                        if (best != null && pn == best) { }
                                    }
                                    if (best != null && ToolBrandAllowed(row[1]))
                                    {
                                        vendorToolKind = "protocol"; vendorToolTarget = best + ":"; vendorToolName = row[1];
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }

                // C) 卸载注册表扫描（找安装目录主程序）
                if (!vendorToolFound)
                {
                    string[] uninstRoots =
                    {
                        @"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall",
                        @"SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall"
                    };
                    foreach (var root in uninstRoots)
                    {
                        if (vendorToolFound) break;
                        foreach (var hive in new[] { Microsoft.Win32.Registry.LocalMachine, Microsoft.Win32.Registry.CurrentUser })
                        {
                            if (vendorToolFound) break;
                            try
                            {
                                using (var un = hive.OpenSubKey(root))
                                {
                                    if (un == null) continue;
                                    foreach (var sub in un.GetSubKeyNames())
                                    {
                                        try
                                        {
                                            using (var k = un.OpenSubKey(sub))
                                            {
                                                if (k == null) continue;
                                                string dn = Convert.ToString(k.GetValue("DisplayName"));
                                                if (dn.Length == 0) continue;
                                                string dl = dn.ToLowerInvariant();
                                                foreach (var row in table)
                                                {
                                                    bool hit = false;
                                                    foreach (var kw in row[0].Split('|'))
                                                        if (kw.Length > 0 && dl.Contains(kw)) { hit = true; break; }
                                                    if (!hit) continue;
                                                    if (!ToolBrandAllowed(dn)) continue;
                                                    string loc = Convert.ToString(k.GetValue("InstallLocation"));
                                                    if (loc.Length > 0 && Directory.Exists(loc))
                                                    {
                                                        foreach (var exe in Directory.GetFiles(loc, "*.exe", SearchOption.TopDirectoryOnly))
                                                        {
                                                            string fn = Path.GetFileNameWithoutExtension(exe).ToLowerInvariant();
                                                            if (fn.Contains("unins") || fn.Contains("setup") || fn.Contains("update") || fn.Contains("helper")) continue;
                                                            vendorToolKind = "exe"; vendorToolTarget = exe; vendorToolName = dn;
                                                            break;
                                                        }
                                                    }
                                                    if (vendorToolFound) break;
                                                }
                                            }
                                        }
                                        catch { }
                                        if (vendorToolFound) break;
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
            catch { }

            // D) 机械革命专用：在卸载列表里找品牌自带控制软件
            if (!vendorToolFound && mach != null && mach.VendorCode == "MECHREVO")
            {
                string[] roots2 = { @"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall", @"SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall" };
                foreach (var root2 in roots2)
                {
                    if (vendorToolFound) break;
                    foreach (var hive2 in new[] { Microsoft.Win32.Registry.LocalMachine, Microsoft.Win32.Registry.CurrentUser })
                    {
                        if (vendorToolFound) break;
                        try
                        {
                            using (var un2 = hive2.OpenSubKey(root2))
                            {
                                if (un2 == null) continue;
                                foreach (var sub2 in un2.GetSubKeyNames())
                                {
                                    try
                                    {
                                        using (var k2 = un2.OpenSubKey(sub2))
                                        {
                                            if (k2 == null) continue;
                                            string dn2 = Convert.ToString(k2.GetValue("DisplayName"));
                                            if (dn2.Length == 0) continue;
                                            string low2 = dn2.ToLowerInvariant();
                                            if (!(low2.Contains("机械革命") || low2.Contains("mechrevo") || low2.Contains("同方") || low2.Contains("tongfang"))) continue;
                                            string loc2 = Convert.ToString(k2.GetValue("InstallLocation"));
                                            if (loc2.Length > 0 && Directory.Exists(loc2))
                                            {
                                                foreach (var exe2 in Directory.GetFiles(loc2, "*.exe", SearchOption.TopDirectoryOnly))
                                                {
                                                    string fn2 = Path.GetFileNameWithoutExtension(exe2).ToLowerInvariant();
                                                    if (fn2.Contains("unins") || fn2.Contains("setup") || fn2.Contains("update") || fn2.Contains("helper")) continue;
                                                    vendorToolKind = "exe"; vendorToolTarget = exe2; vendorToolName = dn2;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    catch { }
                                    if (vendorToolFound) break;
                                }
                            }
                        }
                        catch { }
                    }
                }
            }

            // E) 通用兜底：任意品牌自带的控制中心/性能工具（含机械革命、七彩虹、神舟等未知品牌）
            if (!vendorToolFound)
            {
                string[] roots3 = { @"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall", @"SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall" };
                string[] perfKeys = { "控制中心", "control center", "gaming center", "电竞控制", "性能控制", "性能模式", "超频", "风扇控制", "fan control", "tuning", "overclock", "游戏中心", "控制台", "center" };
                string[] badKeys = { "监视", "monitor", "perfmon", "uninstall", "卸载", "update", "driver", "驱动", "nvidia", "amd", "intel", "鲁大师", "360", "腾讯", "管家", "安全", "杀毒", "浏览器", "browser", "audio", "声卡", "network", "网络", "remote", "rustdesk", "anydesk", "teamviewer" };
                foreach (var root3 in roots3)
                {
                    if (vendorToolFound) break;
                    foreach (var hive3 in new[] { Microsoft.Win32.Registry.LocalMachine, Microsoft.Win32.Registry.CurrentUser })
                    {
                        if (vendorToolFound) break;
                        try
                        {
                            using (var un3 = hive3.OpenSubKey(root3))
                            {
                                if (un3 == null) continue;
                                foreach (var sub3 in un3.GetSubKeyNames())
                                {
                                    if (vendorToolFound) break;
                                    try
                                    {
                                        using (var k3 = un3.OpenSubKey(sub3))
                                        {
                                            if (k3 == null) continue;
                                            string dn3 = Convert.ToString(k3.GetValue("DisplayName"));
                                            if (dn3.Length < 2) continue;
                                            string low3 = dn3.ToLowerInvariant();
                                            bool bad = false;
                                            foreach (var bk in badKeys) if (low3.Contains(bk)) { bad = true; break; }
                                            if (bad) continue;
                                            bool hit3 = false;
                                            foreach (var pk in perfKeys) if (low3.Contains(pk)) { hit3 = true; break; }
                                            if (!hit3) continue;
                                            if (!ToolBrandAllowed(dn3)) continue;
                                            string loc3 = Convert.ToString(k3.GetValue("InstallLocation"));
                                            if (loc3.Length == 0 || !Directory.Exists(loc3)) continue;
                                            foreach (var exe3 in Directory.GetFiles(loc3, "*.exe", SearchOption.TopDirectoryOnly))
                                            {
                                                string fn3 = Path.GetFileNameWithoutExtension(exe3).ToLowerInvariant();
                                                if (fn3.Contains("unins") || fn3.Contains("setup") || fn3.Contains("update") || fn3.Contains("helper") || fn3.Contains("crash")) continue;
                                                vendorToolKind = "exe"; vendorToolTarget = exe3; vendorToolName = dn3;
                                                break;
                                            }
                                        }
                                    }
                                    catch { }
                                }
                            }
                        }
                        catch { }
                    }
                }
            }

            // 品牌一致性校验：机械革命电脑不允许被识别成华为管家等其它品牌工具
            try
            {
                if (vendorToolFound && mach != null)
                {
                    string code = mach.VendorCode;
                    string nm = vendorToolName ?? "";
                    if (code == "MECHREVO" && (nm.Contains("华为") || nm.Contains("Huawei") || nm.Contains("HP") || nm.Contains("联想") || nm.Contains("华硕")))
                    {
                        vendorToolName = ""; vendorToolKind = ""; vendorToolTarget = "";
                    }
                }
            }
            catch { }

            if (vendorToolFound) vendorFoundAt = DateTime.UtcNow;
            else if (oldKind.Length > 0 && oldName.Length > 0 && vendorFoundAt != DateTime.MinValue &&
                     (DateTime.UtcNow - vendorFoundAt).TotalSeconds < 600)
            {
                // 短暂识别失败（进程重启等）保留上次结果，避免频繁跳回电源模式
                vendorToolKind = oldKind; vendorToolTarget = oldTarget; vendorToolName = oldName;
            }
            vendorToolScanned = true;
            if (mach != null) vendorScannedWithMach = true;
            bool changed = oldKind != vendorToolKind || oldTarget != vendorToolTarget || oldName != vendorToolName;
            if (!changed) return;
            try
            {
                if (vendorToolFound) Log("检测到厂商性能工具：" + vendorToolName + "（" + vendorToolKind + "）");
                else Log("未检测到厂商性能工具，性能页自动改用系统电源设置");
                BeginInvoke(new Action(delegate { try { Invalidate(); } catch { } }));
            }
            catch { }
        }

        void OpenVendorTool()
        {
            if (!vendorToolFound) { OpenSystemPerfSettings(); return; }
            try
            {
                if (vendorToolKind == "store" || (vendorToolTarget ?? "").Contains("WindowsApps"))
                {
                    if (!string.IsNullOrEmpty(vendorToolTarget) && vendorToolTarget.StartsWith("ms-"))
                    {
                        Process.Start(new ProcessStartInfo(vendorToolTarget) { UseShellExecute = true });
                        Log("已打开商店页面：" + vendorToolName);
                        return;
                    }
                    if (vendorToolName.IndexOf("OMEN", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        LaunchOmenHub();
                        return;
                    }
                    Process.Start(new ProcessStartInfo("ms-windows-store://search?query=" + Uri.EscapeDataString(vendorToolName)) { UseShellExecute = true });
                    Log("已打开厂商软件商店页：" + vendorToolName);
                    return;
                }
                Process.Start(new ProcessStartInfo(vendorToolTarget) { UseShellExecute = true });
                Log("已打开厂商性能控制软件：" + vendorToolName);
            }
            catch
            {
                try
                {
                    if (vendorToolKind == "process" && vendorToolTarget.Length > 0)
                    {
                        Process.Start(new ProcessStartInfo(vendorToolTarget) { UseShellExecute = true });
                        Log("已启动厂商性能控制进程：" + vendorToolName);
                        return;
                    }
                }
                catch { }
                Log("打开 " + vendorToolName + " 失败，已改为打开电源模式");
                OpenSystemPerfSettings();
            }
        }

        void OpenSystemPerfSettings()
        {
            try
            {
                try
                {
                    Process.Start(new ProcessStartInfo("control.exe", "powercfg.cpl") { UseShellExecute = true });
                    Log("未检测到厂商性能工具，已打开系统电源设置（替代方案）");
                    return;
                }
                catch { }
                try
                {
                    Process.Start(new ProcessStartInfo("ms-settings:powersleep") { UseShellExecute = true });
                    Log("已打开 Windows 电源设置");
                    return;
                }
                catch { }
                Log("打开系统电源设置失败，请手动打开控制面板 → 电源选项");
            }
            catch (Exception ex) { Log("打开系统电源设置失败: " + ex.Message); }
        }

        void LaunchOmenHub()
        {
            try
            {
                // 1) 协议直接拉起 OMEN Gaming Hub（UWP，已注册 omencommandcenter:）
                try
                {
                    Process.Start(new ProcessStartInfo("omencommandcenter:") { UseShellExecute = true });
                    Log("已打开 OMEN Gaming Hub，可在「风扇/性能」里调整风扇曲线");
                    return;
                }
                catch { }

                // 2) 回退：通过 AppsFolder 启动
                try
                {
                    Process.Start(new ProcessStartInfo("explorer.exe",
                        @"shell:AppsFolder\AD2F1837.OMENCommandCenter_v10z8vjag6ke6!AD2F1837.OMENCommandCenter")
                        { UseShellExecute = true });
                    Log("已通过应用列表启动 OMEN Gaming Hub");
                    return;
                }
                catch { }

                // 3) 回退：直接启动进程
                foreach (var exe in new[] { "OmenCommandCenterBackground", "HP.Omen.OmenCommandCenter" })
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
                        Log("已启动 " + exe);
                        return;
                    }
                    catch { }
                }
                Log("未找到 OMEN Gaming Hub，请到 Microsoft Store 安装");
            }
            catch (Exception ex) { Log("打开 OMEN Gaming Hub 失败: " + ex.Message); }
        }





        string CpuTuneFile()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster", "cpu_tune.txt");
        }

        void LoadCpuTune()
        {
            try
            {
                string f = CpuTuneFile();
                if (!File.Exists(f)) return;
                var parts = File.ReadAllText(f).Split(',');
                if (parts.Length >= 3)
                {
                    int.TryParse(parts[0], out cpuBoost);
                    int.TryParse(parts[1], out cpuMax);
                    int.TryParse(parts[2], out cpuMin);
                }
            }
            catch { }
        }

        static string RunCapture(string exe, string args)
        {
            try
            {
                var psi = new ProcessStartInfo(exe, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                var pr = Process.Start(psi);
                string o = pr.StandardOutput.ReadToEnd();
                string e = pr.StandardError.ReadToEnd();
                pr.WaitForExit(4000);
                return o + e;
            }
            catch { return ""; }
        }

        static bool ParsePowerIndex(string text, out int value)
        {
            value = -1;
            if (string.IsNullOrEmpty(text)) return false;
            var re = new System.Text.RegularExpressions.Regex(@"0x([0-9A-Fa-f]{1,8})");
            foreach (var line in text.Split('\n'))
            {
                if (line.IndexOf("当前", StringComparison.Ordinal) < 0 && line.IndexOf("Current", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                var m = re.Match(line);
                if (m.Success)
                {
                    try { value = Convert.ToInt32(m.Groups[1].Value, 16); return true; }
                    catch { }
                }
            }
            return false;
        }

        void SyncCpuTuneFromSystem()
        {
            if (cpuTuneSynced) return;
            cpuTuneSynced = true;
            try
            {
                int v;
                if (ParsePowerIndex(RunCapture("powercfg.exe", "/query SCHEME_CURRENT SUB_PROCESSOR PERFBOOSTMODE"), out v) && v >= 0 && v <= 2)
                    cpuBoost = v;
                else
                    perfBoostSupported = false;   // 老系统 / 部分平台没有睿频策略项

                if (ParsePowerIndex(RunCapture("powercfg.exe", "/query SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMAX"), out v) && v >= 5 && v <= 100)
                    cpuMax = v;
                if (ParsePowerIndex(RunCapture("powercfg.exe", "/query SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMIN"), out v) && v >= 5 && v <= 100)
                    cpuMin = v;

                // 轻薄本默认更保守
                if (mach != null && mach.FormFactor.StartsWith("轻薄本") && cpuMax > 90) cpuMax = 90;
            }
            catch { }
            try { BeginInvoke(new Action(delegate { try { Invalidate(); } catch { } })); } catch { }
        }

        void ApplyCpuTune()
        {
            var sb = new StringBuilder();
            try
            {
                if (perfBoostSupported)
                {
                    RunHidden("powercfg.exe", "/setacvalueindex SCHEME_CURRENT SUB_PROCESSOR PERFBOOSTMODE " + cpuBoost, sb);
                    RunHidden("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT SUB_PROCESSOR PERFBOOSTMODE " + cpuBoost, sb);
                }
                RunHidden("powercfg.exe", "/setacvalueindex SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMAX " + cpuMax, sb);
                RunHidden("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMAX " + cpuMax, sb);
                RunHidden("powercfg.exe", "/setacvalueindex SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMIN " + cpuMin, sb);
                RunHidden("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMIN " + cpuMin, sb);
                RunHidden("powercfg.exe", "/setactive SCHEME_CURRENT", sb);
                Directory.CreateDirectory(Path.GetDirectoryName(CpuTuneFile()));
                File.WriteAllText(CpuTuneFile(), cpuBoost + "," + cpuMax + "," + cpuMin);
                Log("CPU 调节已应用：加速=" + (cpuBoost == 0 ? "关闭" : (cpuBoost == 2 ? "激进" : "标准")) +
                    " 上限=" + cpuMax + "% 下限=" + cpuMin + "%");
                status = "CPU 调节已应用";
            }
            catch (Exception ex) { Log("CPU 调节失败: " + ex.Message); }
        }

        void ResetCpuTune()
        {
            cpuBoost = 1;
            cpuMax = 100;
            cpuMin = 5;
            ApplyCpuTune();
            Log("CPU 调节已恢复默认");
        }

        void LoadMemInfo()
        {
            if (memInfoLoaded) return;
            memInfoLoaded = true;
            var th = new Thread(delegate ()
            {
                try
                {
                    double totalGB = 0;
                    int speed = 0, cfgSpeed = 0, slots = 0, memType = 0;
                    string mf = "", part = "";
                    using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory"))
                    {
                        foreach (ManagementObject o in searcher.Get())
                        {
                            try
                            {
                                slots++;
                                totalGB += Convert.ToDouble(o["Capacity"]) / 1073741824.0;
                                int sp = Convert.ToInt32(o["Speed"]);
                                if (sp > speed) speed = sp;
                                try { int cs = Convert.ToInt32(o["ConfiguredClockSpeed"]); if (cs > cfgSpeed) cfgSpeed = cs; } catch { }
                                if (mf.Length == 0) mf = Convert.ToString(o["Manufacturer"]).Trim();
                                if (part.Length == 0) part = Convert.ToString(o["PartNumber"]).Trim();
                                try { int mt = Convert.ToInt32(o["SMBIOSMemoryType"]); if (mt > 0) memType = mt; } catch { }
                            }
                            catch { }
                        }
                    }
                    string freq = cfgSpeed > 0 ? cfgSpeed.ToString() : (speed > 0 ? speed.ToString() : "未知");
                    string m = string.IsNullOrEmpty(mf) ? "内存" : mf;
                    string pn = string.IsNullOrEmpty(part) ? "" : (" " + part);
                    string typeTxt = memType == 34 ? "DDR5" : (memType == 26 ? "DDR4" : (memType == 24 ? "DDR3" : ""));
                    memInfoText = m + pn + "　" + typeTxt + " " + totalGB.ToString("0.#") + " GB × " + slots + " 条　" + freq + " MHz";
                    bool amd = mach != null && mach.CpuVendor == "AMD";
                    memHintText = amd ? "AMD 平台：进 BIOS 开启 EXPO 超频内存" : "Intel 平台：进 BIOS 开启 XMP 超频内存";
                }
                catch { memInfoText = "内存信息读取失败"; }
                try { BeginInvoke(new Action(delegate { Invalidate(); })); } catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void PurgeStandby()
        {
            try
            {
                long before = memFree;
                int cmd = 4;
                NtSetSystemInformation(0x50, ref cmd, sizeof(int));
                RefreshStats();
                Log("已释放待机内存，可用 +" + SizeStr(memFree - before));
                status = "待机内存已释放，可用 +" + SizeStr(memFree - before);
            }
            catch (Exception ex) { Log("释放待机内存失败: " + ex.Message); }
        }

        public void ApplyPerfMode(int mode)
        {
            perfMode = mode;
            var log = new StringBuilder();
            try
            {
                if (mode == 1)
                {
                    RunHidden("powercfg.exe", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", log); // 高性能
                    SetRegDword(Microsoft.Win32.Registry.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 0, log);
                    SetRegDword(Microsoft.Win32.Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, log);
                    SetRegDword(Microsoft.Win32.Registry.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", 1, log);
                    guardOn = true;
                    guardCleaned.Clear();
                }
                else
                {
                    RunHidden("powercfg.exe", "/setactive 381b4222-f694-41f0-9685-ff5bb260df2e", log); // 平衡
                    SetRegDword(Microsoft.Win32.Registry.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 1, log);
                    guardOn = false;
                }
                Directory.CreateDirectory(Path.GetDirectoryName(PerfModeFile()));
                File.WriteAllText(PerfModeFile(), mode.ToString());
                Log("已切换到" + (mode == 1 ? "电竞模式" : "普通模式") + "（" + ProfileText() + "）");
                if (mode == 1 && mach != null && mach.FormFactor.StartsWith("轻薄本"))
                    Log("提示：轻薄本开启电竞模式后发热与风扇噪音会明显上升，建议搭配散热支架使用");
                if (log.Length > 0) Log(log.ToString().Trim());
            }
            catch (Exception ex) { Log("模式切换失败: " + ex.Message); }
        }

        static void RunHidden(string exe, string args, StringBuilder log)
        {
            try
            {
                var psi = new ProcessStartInfo(exe, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                var pr = Process.Start(psi);
                string o = pr.StandardOutput.ReadToEnd();
                string e = pr.StandardError.ReadToEnd();
                pr.WaitForExit(8000);
                if (!string.IsNullOrWhiteSpace(o)) log.AppendLine(o.Trim());
                if (!string.IsNullOrWhiteSpace(e)) log.AppendLine(e.Trim());
            }
            catch (Exception ex) { log.AppendLine(ex.Message); }
        }

        static void SetRegDword(Microsoft.Win32.RegistryKey hive, string path, string name, int value, StringBuilder log)
        {
            try
            {
                using (var k = hive.CreateSubKey(path))
                {
                    if (k != null) k.SetValue(name, value, Microsoft.Win32.RegistryValueKind.DWord);
                }
            }
            catch (Exception ex) { log.AppendLine(ex.Message); }
        }

        // ================= Pavise 等价：极限清理 + 游戏守护 =================
        bool guardOn;
        int guardCount;
        readonly HashSet<int> guardCleaned = new HashSet<int>();
        DateTime lastGuardCheck = DateTime.MinValue;

        static string GuardConfigPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster", "guard.txt");
        }

        static string[] LoadGuardNames()
        {
            try
            {
                string path = GuardConfigPath();
                if (!File.Exists(path))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path,
                        "# 每行一个进程名（不带 .exe），游戏启动时自动极限清理\r\n" +
                        "left4dead2\r\ngarrysmod\r\ncs2\r\ncsgo\r\nhl2\r\ndota2\r\n" +
                        "wutheringwaves\r\ngenshinimpact\r\n", Encoding.UTF8);
                }
                var list = new List<string>();
                foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string t = line.Trim();
                    if (t.Length == 0 || t.StartsWith("#")) continue;
                    list.Add(Path.GetFileNameWithoutExtension(t).ToLowerInvariant());
                }
                return list.ToArray();
            }
            catch { return new string[0]; }
        }

        void RefreshGuardCount()
        {
            try { guardCount = LoadGuardNames().Length; } catch { guardCount = 0; }
        }

        void OpenGuardConfig()
        {
            try
            {
                string path = GuardConfigPath();
                LoadGuardNames();
                var psi = new ProcessStartInfo("notepad.exe", "\"" + path + "\"");
                psi.UseShellExecute = true;
                Process.Start(psi);
                RefreshGuardCount();
                Log("已打开守护名单（当前 " + guardCount + " 个进程）");
            }
            catch (Exception ex) { MessageBox.Show("打开失败: " + ex.Message, "守护名单"); }
        }

        void ToggleGameGuard()
        {
            guardOn = !guardOn;
            guardCleaned.Clear();
            if (guardOn)
            {
                RefreshGuardCount();
                Log("游戏守护已开启（监控 " + guardCount + " 个进程）");
            }
            else
            {
                RefreshGuardCount();
                Log("游戏守护已关闭");
            }
        }

        void ExtremeClean(bool silent)
        {
            try
            {
                long before = memFree;
                int count = 0;
                foreach (var p in Process.GetProcesses())
                {
                    try
                    {
                        string n = p.ProcessName.ToLowerInvariant();
                        if (n == "system" || n == "idle" || n == "registry") { p.Dispose(); continue; }
                        EmptyWorkingSet(p.Handle);
                        count++;
                    }
                    catch { }
                    p.Dispose();
                }
                try
                {
                    int cmd = 4; // MemoryPurgeStandbyList
                    NtSetSystemInformation(0x50, ref cmd, sizeof(int));
                }
                catch { }
                RefreshStats();
                long freed = memFree - before;
                status = "极限清理完成，可用内存 +" + SizeStr(freed);
                Log("极限清理: " + count + " 个进程, 可用 +" + SizeStr(freed));
                if (!silent)
                    MessageBox.Show("极限清理完成。\n\n处理进程: " + count + " 个\n可用内存增加: " + SizeStr(freed), "极限清理");
            }
            catch (Exception ex)
            {
                Log("极限清理失败: " + ex.Message);
                if (!silent) MessageBox.Show("清理失败: " + ex.Message, "极限清理");
            }
        }

        void ManualGuardClean()
        {
            try
            {
                int n = 0;
                var names = LoadGuardNames();
                foreach (var pr in Process.GetProcesses())
                {
                    try
                    {
                        if (Array.IndexOf(names, pr.ProcessName.ToLowerInvariant()) >= 0) n++;
                    }
                    catch { }
                    pr.Dispose();
                }
                Log("手动清理后台：名单命中 " + n + " 个进程，执行一次极限清理（不常驻）");
                ExtremeClean(true);
                Log("后台清理完成（未开启任何后台监控）");
            }
            catch (Exception ex) { Log("后台清理失败：" + ex.Message); }
        }

        void CheckGameGuard()
        {
            if (!guardOn) return;
            if ((DateTime.UtcNow - lastGuardCheck).TotalSeconds < 3) return;
            lastGuardCheck = DateTime.UtcNow;
            try
            {
                var names = LoadGuardNames();
                if (names.Length == 0) return;
                foreach (var p in Process.GetProcesses())
                {
                    try
                    {
                        string n = p.ProcessName.ToLowerInvariant();
                        if (Array.IndexOf(names, n) >= 0 && !guardCleaned.Contains(p.Id))
                        {
                            guardCleaned.Add(p.Id);
                            Log("守护: 检测到游戏 " + p.ProcessName + "，执行极限清理");
                            ExtremeClean(true);
                        }
                    }
                    catch { }
                    p.Dispose();
                }
            }
            catch { }
        }

        void LaunchBundledTool(string resName, string fileName, string title)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster", "tools");
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, fileName);
                byte[] bytes = LoadResBytes(resName);
                if (bytes == null || bytes.Length == 0)
                {
                    MessageBox.Show("内置工具缺失: " + resName, title);
                    return;
                }
                if (!File.Exists(path) || new FileInfo(path).Length != bytes.Length)
                    File.WriteAllBytes(path, bytes);
                var psi = new ProcessStartInfo(path);
                psi.WorkingDirectory = dir;
                psi.UseShellExecute = true;
                Process.Start(psi);
                Log(title + " 已启动（内置工具）");
            }
            catch (Exception ex)
            {
                MessageBox.Show("启动失败: " + ex.Message, title);
            }
        }

        void EnterBios()
        {
            var ans = MessageBox.Show("将重启电脑并进入 BIOS（UEFI）设置界面。\n\n请先保存所有工作！\n确定继续吗？", "进入 BIOS 设置", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans != DialogResult.Yes) return;
            try
            {
                var psi = new ProcessStartInfo("shutdown.exe", "/r /fw /t 0");
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                Process.Start(psi);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("无法进入 BIOS: " + ex.Message + "\n\n开机时按 F10 可进入 HP 的 BIOS 设置", "提示");
            }
        }

        void SaveReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("流萤PC清理优化助手 清理报告");
            sb.AppendLine("生成时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine();
            sb.AppendLine("磁盘: " + GB(diskFree) + " 可用 / " + GB(diskTotal));
            sb.AppendLine("内存: " + GB(memFree) + " 可用 / " + GB(memTotal));
            sb.AppendLine("CPU: " + cpuPct + "%   显卡: " + gpuPct + "%");
            if (mach != null)
            {
                sb.AppendLine("机型: " + mach.Brand + " " + mach.Model);
                sb.AppendLine("CPU: " + mach.Cpu);
                sb.AppendLine("GPU: " + mach.Gpu);
                sb.AppendLine("系统: " + mach.OS);
                sb.AppendLine("BIOS: " + mach.Bios + " " + mach.BiosDate);
            }
            sb.AppendLine();
            sb.AppendLine("可清理项目:");
            foreach (var it in items) sb.AppendLine("  " + it.Name + "  " + SizeStr(it.Size) + (it.Checked ? "  [已选]" : ""));
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "清理报告_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
                Log("报告已保存: " + path);
                MessageBox.Show("报告已保存到桌面:\n" + path, "完成");
            }
            catch (Exception ex) { MessageBox.Show("保存失败: " + ex.Message, "错误"); }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { timer.Stop(); } catch { }
            try { player.Stop(); } catch { }
            try { wmiPerfStop = true; } catch { }
            try { foreach (var f in fontCache.Values) f.Dispose(); fontCache.Clear(); } catch { }
            try { foreach (var b in brushCache.Values) b.Dispose(); brushCache.Clear(); } catch { }
            try { foreach (var pn in penCache.Values) pn.Dispose(); penCache.Clear(); } catch { }
            try { if (bgCache != null) bgCache.Dispose(); } catch { }
            base.OnFormClosed(e);
        }

        bool lastMinimized;
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            try { if (phase == Phase.Done) Log("窗口尺寸: " + Width + "x" + Height + "  位置: " + Left + "," + Top); } catch { }
            try
            {
                bool min = WindowState == FormWindowState.Minimized;
                if (min != lastMinimized)
                {
                    lastMinimized = min;
                    if (min) timer.Stop(); else timer.Start();
                }
            }
            catch { }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            try { Log("窗口失焦（切到其它程序）"); } catch { }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            try { Log("窗口重新获得焦点"); } catch { }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BuildSplashLines();
            LoadPerfMode();
            LoadCpuTune();
            try
            {
                var tuneTh = new Thread(delegate () { SyncCpuTuneFromSystem(); });
                tuneTh.IsBackground = true;
                tuneTh.Start();
            }
            catch { }
            try
            {
                if (Program.NoVendor) vendorToolScanned = true;
                else
                {
                    var scanTh = new Thread(delegate () { ScanVendorTool(); });
                    scanTh.IsBackground = true;
                    scanTh.Start();
                }
            }
            catch { }
            try
            {
                if (mach != null)
                    Log("设备识别：" + mach.Brand + " · " + mach.FormFactor + " · " + mach.Model + " · " + mach.Gpu);
                else
                {
                    var infoTh = new Thread(delegate ()
                    {
                        try
                        {
                            var m0 = QueryMachinePublic();
                            Log("设备识别：" + m0.Brand + " · " + m0.FormFactor + " · " + m0.Model + " · " + m0.Gpu);
                        }
                        catch { }
                    });
                    infoTh.IsBackground = true;
                    infoTh.Start();
                }
            }
            catch { }
            Log("启动动画开始");
        }
    }








    // ================= 简单输入框 =================
    public class SimpleInputForm : Form
    {
        readonly TextBox txt;
        public string Value { get { return txt.Text.Trim(); } }

        public SimpleInputForm(string title, string caption, string initial)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 150);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);

            var lbl = new Label();
            lbl.Text = caption;
            lbl.ForeColor = Color.FromArgb(190, 210, 230);
            lbl.AutoSize = true;
            lbl.Location = new Point(16, 16);
            Controls.Add(lbl);

            txt = new TextBox();
            txt.Text = initial ?? "";
            txt.Location = new Point(16, 44);
            txt.Size = new Size(528, 26);
            txt.BackColor = Color.FromArgb(28, 36, 54);
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(txt);

            var ok = new Button();
            ok.Text = "确定";
            ok.Location = new Point(330, 96);
            ok.Size = new Size(100, 34);
            ok.BackColor = Color.FromArgb(59, 130, 246);
            ok.ForeColor = Color.White;
            ok.FlatStyle = FlatStyle.Flat;
            ok.DialogResult = DialogResult.OK;
            Controls.Add(ok);

            var cancel = new Button();
            cancel.Text = "取消";
            cancel.Location = new Point(440, 96);
            cancel.Size = new Size(100, 34);
            cancel.BackColor = Color.FromArgb(71, 85, 105);
            cancel.ForeColor = Color.White;
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }
    }



    // ================= PDH 通用计数器 =================
    public class PdhCounter
    {
        IntPtr hQuery = IntPtr.Zero;
        IntPtr hCounter = IntPtr.Zero;
        bool ok;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
        struct VAL
        {
            [System.Runtime.InteropServices.FieldOffset(0)] public uint CStatus;
            [System.Runtime.InteropServices.FieldOffset(8)] public double DoubleValue;
        }

        [System.Runtime.InteropServices.DllImport("pdh.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int PdhOpenQueryW(string src, IntPtr ud, out IntPtr q);
        [System.Runtime.InteropServices.DllImport("pdh.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int PdhAddEnglishCounterW(IntPtr q, string path, IntPtr ud, out IntPtr c);
        [System.Runtime.InteropServices.DllImport("pdh.dll")]
        static extern int PdhCollectQueryData(IntPtr q);
        [System.Runtime.InteropServices.DllImport("pdh.dll")]
        static extern int PdhGetFormattedCounterValue(IntPtr c, uint fmt, IntPtr t, ref VAL v);
        [System.Runtime.InteropServices.DllImport("pdh.dll")]
        static extern int PdhCloseQuery(IntPtr q);

        public bool Init(string path)
        {
            try
            {
                if (PdhOpenQueryW(null, IntPtr.Zero, out hQuery) != 0) return false;
                if (PdhAddEnglishCounterW(hQuery, path, IntPtr.Zero, out hCounter) != 0)
                {
                    PdhCloseQuery(hQuery); hQuery = IntPtr.Zero; return false;
                }
                PdhCollectQueryData(hQuery);
                ok = true;
                return true;
            }
            catch { return false; }
        }

        public double Sample()
        {
            if (!ok) return double.NaN;
            try
            {
                if (PdhCollectQueryData(hQuery) != 0) return double.NaN;
                var v = new VAL();
                if (PdhGetFormattedCounterValue(hCounter, 0x00000200, IntPtr.Zero, ref v) != 0) return double.NaN;
                if (v.CStatus != 0) return double.NaN;
                return v.DoubleValue;
            }
            catch { return double.NaN; }
        }
    }

    // ================= PDH CPU 计数器（任务管理器同源，Windows Vista+） =================
    public class PdhCpu
    {
        IntPtr hQuery = IntPtr.Zero;
        IntPtr hCounter = IntPtr.Zero;
        bool ok;

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
        struct PDH_FMT_COUNTERVALUE
        {
            [System.Runtime.InteropServices.FieldOffset(0)] public uint CStatus;
            [System.Runtime.InteropServices.FieldOffset(8)] public double DoubleValue;
        }

        [System.Runtime.InteropServices.DllImport("pdh.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int PdhOpenQueryW(string szDataSource, IntPtr dwUserData, out IntPtr phQuery);

        [System.Runtime.InteropServices.DllImport("pdh.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int PdhAddEnglishCounterW(IntPtr hQuery, string szFullCounterPath, IntPtr dwUserData, out IntPtr phCounter);

        [System.Runtime.InteropServices.DllImport("pdh.dll")]
        static extern int PdhCollectQueryData(IntPtr hQuery);

        [System.Runtime.InteropServices.DllImport("pdh.dll")]
        static extern int PdhGetFormattedCounterValue(IntPtr hCounter, uint dwFormat, IntPtr lpdwType, ref PDH_FMT_COUNTERVALUE pValue);

        [System.Runtime.InteropServices.DllImport("pdh.dll")]
        static extern int PdhCloseQuery(IntPtr hQuery);

        public bool Init()
        {
            try
            {
                if (PdhOpenQueryW(null, IntPtr.Zero, out hQuery) != 0) return false;
                int rc = PdhAddEnglishCounterW(hQuery, @"\Processor Information(_Total)\% Processor Utility", IntPtr.Zero, out hCounter);
                if (rc != 0)
                {
                    rc = PdhAddEnglishCounterW(hQuery, @"\Processor Information(_Total)\% Processor Time", IntPtr.Zero, out hCounter);
                    if (rc != 0) { PdhCloseQuery(hQuery); hQuery = IntPtr.Zero; return false; }
                }
                PdhCollectQueryData(hQuery);
                ok = true;
                return true;
            }
            catch { return false; }
        }

        public int Sample()
        {
            if (!ok) return -1;
            try
            {
                if (PdhCollectQueryData(hQuery) != 0) return -1;
                var val = new PDH_FMT_COUNTERVALUE();
                if (PdhGetFormattedCounterValue(hCounter, 0x00000200, IntPtr.Zero, ref val) != 0) return -1;
                if (val.CStatus != 0) return -1;   // 数据无效时丢弃
                double d = val.DoubleValue;
                if (double.IsNaN(d) || double.IsInfinity(d)) return -1;
                int v = (int)Math.Round(d);
                if (v < 0) v = 0;
                if (v > 100) v = 100;
                return v;
            }
            catch { return -1; }
        }

        public void Close()
        {
            try { if (hQuery != IntPtr.Zero) PdhCloseQuery(hQuery); } catch { }
            hQuery = IntPtr.Zero;
            ok = false;
        }
    }

    // ================= 磁盘占用异常扫描与修复 =================
    public class DiskIssue
    {
        public string Name = "", Category = "", Path = "", Action = "";
        public long Size;
        public bool Safe = true;
        public bool Checked = true;
        public bool Abnormal = true;
        public string Note = "";
    }

    public class DiskFixForm : Form
    {
        readonly MainForm owner;
        readonly ListView lv;
        readonly ListView lvFixed;
        readonly List<DiskIssue> repaired = new List<DiskIssue>();
        readonly Button btnScan, btnFix, btnOpen, btnClose;
        readonly TextBox txtLog;
        readonly Label lblSummary;
        readonly ProgressBar pbar;
        readonly Label lblDisk;
        readonly List<DiskIssue> issues = new List<DiskIssue>();
        volatile bool scanning;

        [System.Runtime.InteropServices.DllImport("shell32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        [System.Runtime.InteropServices.DllImport("shell32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern int SHQueryRecycleBin(string pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        struct SHQUERYRBINFO
        {
            public int cbSize;
            public long i64Size;
            public long i64NumItems;
        }

        public DiskFixForm(MainForm ownerForm = null)
        {
            owner = ownerForm;
            Text = "磁盘占用异常修复";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 640);
            MinimumSize = new Size(980, 620);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);

            int half = (ClientSize.Width - 30) / 2;

            var lblTitle = new Label();
            lblTitle.Text = "磁盘占用异常修复";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(14, 12);
            Controls.Add(lblTitle);

            // 左半：扫描结果
            var lblLeft = new Label();
            lblLeft.Text = "占用异常项（勾选后修复）";
            lblLeft.ForeColor = Color.FromArgb(147, 197, 253);
            lblLeft.AutoSize = true;
            lblLeft.Location = new Point(14, 44);
            Controls.Add(lblLeft);

            lv = new ListView();
            lv.Location = new Point(14, 64);
            lv.Size = new Size(half, 238);
            lv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            lv.View = View.Details;
            lv.CheckBoxes = true;
            lv.FullRowSelect = true;
            lv.BackColor = Color.FromArgb(28, 36, 54);
            lv.ForeColor = Color.FromArgb(229, 231, 235);
            lv.BorderStyle = BorderStyle.None;
            lv.Columns.Add("项目", 210);
            lv.Columns.Add("分类", 90);
            lv.Columns.Add("大小", 90, HorizontalAlignment.Right);
            lv.Columns.Add("说明", 120);
            lv.ItemCheck += delegate (object o, ItemCheckEventArgs ea)
            {
                try
                {
                    if (ea.Index >= 0 && ea.Index < lv.Items.Count && lv.Items[ea.Index].Tag is DiskIssue)
                        ((DiskIssue)lv.Items[ea.Index].Tag).Checked = (ea.NewValue == CheckState.Checked);
                }
                catch { }
            };
            Controls.Add(lv);

            var lblFixed = new Label();
            lblFixed.Text = "已修复项目（本次修复结果）";
            lblFixed.ForeColor = Color.FromArgb(52, 211, 153);
            lblFixed.AutoSize = true;
            lblFixed.Location = new Point(14, 310);
            Controls.Add(lblFixed);

            lvFixed = new ListView();
            lvFixed.Location = new Point(14, 331);
            lvFixed.Size = new Size(half, 196);
            lvFixed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            lvFixed.View = View.Details;
            lvFixed.FullRowSelect = true;
            lvFixed.BackColor = Color.FromArgb(24, 32, 48);
            lvFixed.ForeColor = Color.FromArgb(220, 240, 230);
            lvFixed.BorderStyle = BorderStyle.None;
            lvFixed.Columns.Add("已修复项", 190);
            lvFixed.Columns.Add("释放", 100, HorizontalAlignment.Right);
            lvFixed.Columns.Add("时间", 110);
            Controls.Add(lvFixed);

            // 右半：说明与操作
            var lblRight = new Label();
            lblRight.Text = "修复说明";
            lblRight.ForeColor = Color.FromArgb(147, 197, 253);
            lblRight.AutoSize = true;
            lblRight.Location = new Point(14 + half + 16, 48);
            Controls.Add(lblRight);

            var txtInfo = new TextBox();
            txtInfo.Location = new Point(14 + half + 16, 70);
            txtInfo.Size = new Size(half - 16, 168);
            txtInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtInfo.Multiline = true;
            txtInfo.ReadOnly = true;
            txtInfo.ScrollBars = ScrollBars.Vertical;
            txtInfo.BackColor = Color.FromArgb(28, 36, 54);
            txtInfo.ForeColor = Color.FromArgb(220, 235, 245);
            txtInfo.Text = "扫描范围：\r\n" +
                "· 临时文件与系统缓存（Temp / 更新缓存 / 传递优化 / 日志 / 错误报告）\r\n" +
                "· 回收站占用\r\n" +
                "· 休眠文件 / 页面文件 / 交换文件\r\n" +
                "· 用户目录里最大的文件（Top 15）\r\n" +
                "· C 盘各顶层目录占用（Top 12）\r\n" +
                "· WinSxS 组件缓存（只提示，不自动动）\r\n\r\n" +
                "修复动作：\r\n" +
                "· 可安全删除项 → 直接清理\r\n" +
                "· 回收站 → 清空\r\n" +
                "· 休眠文件 → 执行 powercfg /h off 关闭休眠并删除\r\n" +
                "· WinSxS → 给出 DISM 清理命令，不自动执行";
            Controls.Add(txtInfo);

            lblDisk = new Label();
            lblDisk.Location = new Point(14 + half + 16, 244);
            lblDisk.Size = new Size(half - 16, 54);
            lblDisk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDisk.ForeColor = Color.FromArgb(52, 211, 153);
            lblDisk.Font = new Font("Microsoft YaHei UI", 9, FontStyle.Bold);
            lblDisk.Text = "整体磁盘：读取中…";
            Controls.Add(lblDisk);

            txtLog = new TextBox();
            txtLog.Location = new Point(14 + half + 16, 296);
            txtLog.Size = new Size(half - 16, 244);
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.BackColor = Color.FromArgb(20, 28, 44);
            txtLog.ForeColor = Color.FromArgb(200, 220, 240);
            Controls.Add(txtLog);

            lblSummary = new Label();
            lblSummary.Text = "尚未扫描（阈值判定异常占用）";
            lblSummary.ForeColor = Color.FromArgb(251, 191, 36);
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(14, 548);
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(lblSummary);

            pbar = new ProgressBar();
            pbar.Location = new Point(14, 572);
            pbar.Size = new Size(half, 12);
            pbar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pbar.Style = ProgressBarStyle.Continuous;
            Controls.Add(pbar);

            btnScan = MakeBtn("开始扫描", 14, 592, 110, Color.FromArgb(59, 130, 246));
            btnScan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnScan.Click += delegate { StartScan(); };
            Controls.Add(btnScan);

            btnFix = MakeBtn("修复选中项", 132, 592, 110, Color.FromArgb(16, 185, 129));
            btnFix.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnFix.Click += delegate { DoFix(); };
            Controls.Add(btnFix);

            var btnFixAll = MakeBtn("一键修复异常", 250, 592, 116, Color.FromArgb(245, 158, 11));
            btnFixAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnFixAll.Click += delegate { DoFix(true); };
            Controls.Add(btnFixAll);

            btnOpen = MakeBtn("打开位置", 374, 592, 96, Color.FromArgb(100, 116, 139));
            btnOpen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOpen.Click += delegate { OpenSelected(); };
            Controls.Add(btnOpen);

            btnClose = MakeBtn("关闭", ClientSize.Width - 110, 592, 96, Color.FromArgb(71, 85, 105));
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Click += delegate { if (!scanning) Close(); };
            Controls.Add(btnClose);

            Shown += delegate { StartScan(); };
        }

        static Button MakeBtn(string text, int x, int y, int w, Color back)
        {
            var b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, 34);
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            return b;
        }

        void NotifyOwner(long freed, int count)
        {
            try
            {
                if (owner == null || owner.IsDisposed) return;
                owner.BeginInvoke(new Action(delegate
                {
                    try { owner.RefreshAfterDiskFix(freed, count); } catch { }
                }));
            }
            catch { }
        }

        void UpdateDiskInfo(string prefix)
        {
            string txt;
            try
            {
                long sumTotal = 0, sumFree = 0;
                var detail = new StringBuilder();
                foreach (var d in DriveInfo.GetDrives())
                {
                    try
                    {
                        if (d.DriveType != DriveType.Fixed || !d.IsReady) continue;
                        sumTotal += d.TotalSize;
                        sumFree += d.AvailableFreeSpace;
                        double t = d.TotalSize, f = d.AvailableFreeSpace;
                        if (t <= 0) continue;
                        if (detail.Length > 0) detail.Append("   ");
                        detail.Append(d.Name.TrimEnd('\\') + " ");
                        detail.Append(((t - f) * 100.0 / t).ToString("0.0") + "%");
                    }
                    catch { }
                }
                double pctAll = sumTotal > 0 ? (sumTotal - sumFree) * 100.0 / sumTotal : 0;
                txt = (prefix ?? "整体磁盘") + "：已用 " + pctAll.ToString("0.0") + "%    可用 " +
                      (sumFree / 1073741824.0).ToString("0.0") + " GB / 共 " + (sumTotal / 1073741824.0).ToString("0.0") + " GB";
                if (detail.Length > 0) txt += "\r\n" + detail.ToString();
            }
            catch (Exception ex) { txt = "磁盘：读取失败 " + ex.Message; }
            try
            {
                if (InvokeRequired) { BeginInvoke(new Action(delegate { lblDisk.Text = txt; })); }
                else lblDisk.Text = txt;
            }
            catch { }

        }

        void LogLine(string t)
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired) { BeginInvoke(new Action(delegate { txtLog.AppendText(t + Environment.NewLine); })); return; }
                txtLog.AppendText(t + Environment.NewLine);
            }
            catch { }
        }

        static long DirSize(string path, int depth)
        {
            long total = 0;
            try
            {
                if (depth <= 0 || !Directory.Exists(path)) return 0;
                foreach (var f in Directory.EnumerateFiles(path))
                {
                    try { total += new FileInfo(f).Length; } catch { }
                }
                foreach (var d in Directory.EnumerateDirectories(path))
                {
                    try
                    {
                        var di = new DirectoryInfo(d);
                        if ((di.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                        total += DirSize(d, depth - 1);
                    }
                    catch { }
                }
            }
            catch { }
            return total;
        }

        static long AbnThreshold(string name)
        {
            switch (name)
            {
                case "用户临时文件": return 500L * 1024 * 1024;
                case "Windows 临时目录": return 500L * 1024 * 1024;
                case "Windows 更新缓存": return 1024L * 1024 * 1024;
                case "传递优化缓存": return 1024L * 1024 * 1024;
                case "CBS 日志": return 300L * 1024 * 1024;
                case "错误报告缓存": return 300L * 1024 * 1024;
                case "预读取文件": return 1024L * 1024 * 1024;
                case "回收站": return 1024L * 1024 * 1024;
                case "hiberfil.sys": return 1;
                case "WinSxS 组件缓存": return 8L * 1024 * 1024 * 1024;
                default:
                    if (name.StartsWith("目录 ")) return 20L * 1024 * 1024 * 1024;
                    return 1024L * 1024 * 1024;
            }
        }

        void AddIssue(string name, string cat, string path, long size, string action, bool safe, string note)
        {
            var it = new DiskIssue();
            it.Name = name; it.Category = cat; it.Path = path; it.Size = size;
            it.Action = action; it.Safe = safe;
            it.Abnormal = size > 0 && size >= AbnThreshold(name);
            if (it.Abnormal) it.Note = note;
            issues.Add(it);
        }

        void StartScan() { StartScan(false); }

        void StartScan(bool keepLog)
        {
            if (scanning) return;
            scanning = true;
            issues.Clear();
            lv.Items.Clear();
            if (!keepLog) txtLog.Clear();
            lblSummary.Text = "正在扫描…";
            pbar.Value = 0;
            UpdateDiskInfo(keepLog ? "修复后整体磁盘" : "扫描前整体磁盘");
            btnScan.Enabled = false;
            var th = new Thread(delegate ()
            {
                try { ScanAll(); }
                catch (Exception ex) { LogLine("扫描异常: " + ex.Message); }
                if (IsDisposed) return;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        FillList();
                        FillFixed();
                        scanning = false;
                        btnScan.Enabled = true;
                        pbar.Value = 100;
                        long total = 0;
                        int abn = 0;
                        foreach (var i in issues) { if (i.Abnormal) { total += i.Size; abn++; } }
                        lblSummary.Text = "扫描完成：发现 " + abn + " 项异常占用，共 " + SizeStr(total);
                        lblSummary.ForeColor = abn > 0 ? Color.FromArgb(251, 191, 36) : Color.FromArgb(52, 211, 153);
                        UpdateDiskInfo(keepLog ? "修复后 C 盘" : "修复前 C 盘");
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void SetProgress(int p, string stage)
        {
            try
            {
                if (IsDisposed) return;
                BeginInvoke(new Action(delegate
                {
                    try { pbar.Value = Math.Max(0, Math.Min(100, p)); lblSummary.Text = stage; } catch { }
                }));
            }
            catch { }
        }

        static string SizeStr(long b)
        {
            if (b >= 1073741824L) return (b / 1073741824.0).ToString("0.00") + " GB";
            if (b >= 1048576L) return (b / 1048576.0).ToString("0.0") + " MB";
            if (b >= 1024L) return (b / 1024.0).ToString("0") + " KB";
            return b + " B";
        }

        void ScanAll()
        {
            string root = Environment.GetEnvironmentVariable("SystemRoot") ?? "C:\\Windows";
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string common = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            SetProgress(4, "扫描临时文件…");
            long tempSize = DirSize(Path.GetTempPath(), 6);
            AddIssue("用户临时文件", "临时文件", Path.GetTempPath(), tempSize, "delete", true, "可安全删除");
            LogLine("扫描: 用户临时文件 " + SizeStr(tempSize));

            SetProgress(12, "扫描系统临时目录…");
            long sysTemp = DirSize(Path.Combine(root, "Temp"), 6);
            AddIssue("Windows 临时目录", "临时文件", Path.Combine(root, "Temp"), sysTemp, "delete", true, "可安全删除");
            LogLine("扫描: Windows 临时目录 " + SizeStr(sysTemp));

            SetProgress(22, "扫描更新缓存…");
            long wu = DirSize(Path.Combine(root, "SoftwareDistribution\\Download"), 6);
            AddIssue("Windows 更新缓存", "系统缓存", Path.Combine(root, "SoftwareDistribution\\Download"), wu, "delete", true, "更新残留，可删");
            long doCache = DirSize(Path.Combine(root, "SoftwareDistribution\\DeliveryOptimization"), 6);
            AddIssue("传递优化缓存", "系统缓存", Path.Combine(root, "SoftwareDistribution\\DeliveryOptimization"), doCache, "delete", true, "P2P 缓存，可删");
            LogLine("扫描: 更新缓存 " + SizeStr(wu) + " / 传递优化 " + SizeStr(doCache));

            SetProgress(34, "扫描日志与错误报告…");
            long cbs = DirSize(Path.Combine(root, "Logs\\CBS"), 4);
            AddIssue("CBS 日志", "日志", Path.Combine(root, "Logs\\CBS"), cbs, "delete", true, "系统日志，可删");
            long wer = DirSize(Path.Combine(common, "Microsoft\\Windows\\WER"), 6);
            AddIssue("错误报告缓存", "日志", Path.Combine(common, "Microsoft\\Windows\\WER"), wer, "delete", true, "崩溃转储，可删");
            long pref = DirSize(Path.Combine(root, "Prefetch"), 2);
            AddIssue("预读取文件", "系统缓存", Path.Combine(root, "Prefetch"), pref, "delete", false, "删了会短暂变慢");

            SetProgress(46, "扫描回收站…");
            long rbSize = 0, rbCount = 0;
            try
            {
                var rb = new SHQUERYRBINFO();
                rb.cbSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(SHQUERYRBINFO));
                if (SHQueryRecycleBin(null, ref rb) == 0) { rbSize = rb.i64Size; rbCount = rb.i64NumItems; }
            }
            catch { }
            AddIssue("回收站", "回收站", "", rbSize, "recycle", true, rbCount + " 个文件");
            LogLine("扫描: 回收站 " + SizeStr(rbSize) + "（" + rbCount + " 个文件）");

            SetProgress(56, "扫描休眠/页面文件…");
            foreach (var f in new[] { "hiberfil.sys", "pagefile.sys", "swapfile.sys" })
            {
                try
                {
                    string fp = Path.Combine(Path.GetPathRoot(root) ?? "C:\\", f);
                    if (File.Exists(fp))
                    {
                        long sz = new FileInfo(fp).Length;
                        string act = f == "hiberfil.sys" ? "hiber" : "";
                        AddIssue(f, "系统文件", fp, sz, act, f == "hiberfil.sys", f == "hiberfil.sys" ? "关闭休眠可释放" : "系统管理，勿动");
                    }
                }
                catch { }
            }

            SetProgress(66, "扫描用户目录大文件…");
            var bigFiles = new List<FileInfo>();
            try
            {
                CollectBigFiles(user, 4, bigFiles, 0);
            }
            catch { }
            bigFiles.Sort((a, b) => b.Length.CompareTo(a.Length));
            int added = 0;
            foreach (var fi in bigFiles)
            {
                if (added >= 15) break;
                if (fi.Length < 200L * 1024 * 1024) continue;
                AddIssue(Path.GetFileName(fi.FullName), "大文件", fi.FullName, fi.Length, "delete", false, "手动确认后删");
                added++;
            }
            LogLine("扫描: 用户目录 >200MB 文件 " + added + " 个");

            SetProgress(82, "扫描 C 盘顶层目录…");
            string drive = Path.GetPathRoot(root) ?? "C:\\";
            var dirs = new List<Tuple<string, long>>();
            try
            {
                foreach (var d in Directory.GetDirectories(drive))
                {
                    try
                    {
                        var di = new DirectoryInfo(d);
                        if ((di.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                        if (di.Name.Equals("Windows", StringComparison.OrdinalIgnoreCase)) continue;
                        if (di.Name.Equals("$Recycle.Bin", StringComparison.OrdinalIgnoreCase)) continue;
                        long sz = DirSize(d, 3);
                        dirs.Add(Tuple.Create(d, sz));
                    }
                    catch { }
                }
            }
            catch { }
            dirs.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            int di2 = 0;
            foreach (var t in dirs)
            {
                if (di2 >= 12) break;
                if (t.Item2 < 500L * 1024 * 1024) continue;
                AddIssue("目录 " + Path.GetFileName(t.Item1), "目录占用", t.Item1, t.Item2, "openonly", false, "只提示，不自动删");
                di2++;
            }
            LogLine("扫描: C 盘顶层目录 " + di2 + " 个");

            SetProgress(94, "扫描 WinSxS…");
            long winsxs = DirSize(Path.Combine(root, "WinSxS"), 2);
            if (winsxs > 0)
                AddIssue("WinSxS 组件缓存", "系统组件", Path.Combine(root, "WinSxS"), winsxs, "dism", false, "用 DISM 清理");
            LogLine("扫描: WinSxS " + SizeStr(winsxs));

            SetProgress(100, "扫描完成");
        }

        static void CollectBigFiles(string dir, int depth, List<FileInfo> list, int level)
        {
            if (depth <= 0 || list.Count > 4000) return;
            try
            {
                foreach (var f in new DirectoryInfo(dir).GetFiles())
                {
                    try { if (f.Length >= 200L * 1024 * 1024) list.Add(f); } catch { }
                }
                foreach (var d in Directory.GetDirectories(dir))
                {
                    try
                    {
                        var di = new DirectoryInfo(d);
                        if ((di.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                        CollectBigFiles(d, depth - 1, list, level + 1);
                    }
                    catch { }
                }
            }
            catch { }
        }

        void FillFixed()
        {
            lvFixed.BeginUpdate();
            lvFixed.Items.Clear();
            foreach (var it in repaired)
            {
                var row = new ListViewItem(it.Name);
                row.SubItems.Add(SizeStr(it.Size));
                row.SubItems.Add(DateTime.Now.ToString("HH:mm:ss"));
                lvFixed.Items.Add(row);
            }
            lvFixed.EndUpdate();
        }

        void FillList(string keepKey = null)
        {
            lv.BeginUpdate();
            lv.Items.Clear();
            foreach (var it in issues)
            {
                var row = new ListViewItem(it.Name);
                row.SubItems.Add(it.Category);
                row.SubItems.Add(SizeStr(it.Size));
                row.SubItems.Add(it.Abnormal ? (it.Safe ? "异常·可修复" : "异常·需手动") : "正常");
                row.Tag = it;
                row.Checked = it.Abnormal && it.Safe && it.Size > 0;
                lv.Items.Add(row);
            }
            lv.EndUpdate();
        }

        void OpenSelected()
        {
            if (lv.SelectedItems.Count == 0) return;
            var it = lv.SelectedItems[0].Tag as DiskIssue;
            if (it == null) return;
            try
            {
                string target = it.Path;
                if (string.IsNullOrEmpty(target)) return;
                if (Directory.Exists(target)) Process.Start("explorer.exe", "\"" + target + "\"");
                else if (File.Exists(target)) Process.Start("explorer.exe", "/select,\"" + target + "\"");
                else Process.Start("explorer.exe", "\"" + Path.GetDirectoryName(target) + "\"");
            }
            catch { }
        }

        void DoFix() { DoFix(false); }

        void DoFix(bool allAbnormal)
        {
            if (scanning) return;
            long freed = 0;
            int count = 0;
            txtLog.Clear();
            var fixedNow = new List<DiskIssue>();
            foreach (var it in issues)
            {
                bool pick = allAbnormal ? (it.Abnormal && it.Safe) : it.Checked;
                if (!pick || it.Size <= 0) continue;
                try
                {
                    if (it.Action == "delete")
                    {
                        long before = it.Size;
                        DeletePath(it.Path);
                        freed += before;
                        count++;
                        fixedNow.Add(it);
                        LogLine("已清理: " + it.Name + " 约 " + SizeStr(before));
                    }
                    else if (it.Action == "recycle")
                    {
                        SHEmptyRecycleBin(IntPtr.Zero, null, 7);
                        freed += it.Size;
                        count++;
                        fixedNow.Add(it);
                        LogLine("已清空回收站 约 " + SizeStr(it.Size));
                    }
                    else if (it.Action == "hiber")
                    {
                        RunCmd("powercfg.exe", "/h off");
                        freed += it.Size;
                        count++;
                        fixedNow.Add(it);
                        LogLine("已关闭休眠并删除 hiberfil.sys 约 " + SizeStr(it.Size));
                    }
                    else if (it.Action == "dism")
                    {
                        LogLine("WinSxS 建议手动执行: DISM /Online /Cleanup-Image /StartComponentCleanup");
                    }
                    else
                    {
                        LogLine("跳过（需手动处理）: " + it.Name);
                    }
                }
                catch (Exception ex) { LogLine("失败: " + it.Name + " - " + ex.Message); }
            }
            // 记录已修复项并从异常列表移除
            foreach (var it in fixedNow)
            {
                if (!repaired.Contains(it)) repaired.Add(it);
                issues.Remove(it);
            }
            FillList();
            FillFixed();
            LogLine("");
            LogLine("========== 修复结果 ==========");
            LogLine("处理项数: " + count + " 项");
            LogLine("释放空间: " + SizeStr(freed));
            LogLine("修复后整体可用: " + SizeStr(TotalFreeGB()));
            try
            {
                var mc = new Microsoft.VisualBasic.Devices.ComputerInfo();
                LogLine("当前内存可用: " + SizeStr((long)mc.AvailablePhysicalMemory) + " / " + SizeStr((long)mc.TotalPhysicalMemory));
            }
            catch { }
            LogLine("==============================");
            LogLine("");
            LogLine("正在重扫异常项…");
            lblSummary.Text = "修复完成：处理 " + count + " 项，释放约 " + SizeStr(freed);
            lblSummary.ForeColor = Color.FromArgb(52, 211, 153);
            UpdateDiskInfo("修复后整体磁盘");
            NotifyOwner(freed, count);
            StartScan(true);
        }

        static void DeletePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (File.Exists(path))
            {
                try { File.Delete(path); } catch { }
                return;
            }
            if (!Directory.Exists(path)) return;
            try
            {
                foreach (var f in Directory.GetFiles(path))
                {
                    try { File.Delete(f); } catch { }
                }
                foreach (var d in Directory.GetDirectories(path))
                {
                    try { DeletePath(d); } catch { }
                    try { if (Directory.Exists(d) && Directory.GetFileSystemEntries(d).Length == 0) Directory.Delete(d, true); } catch { }
                }
            }
            catch { }
        }

        static long TotalFreeGB()
        {
            long sum = 0;
            try
            {
                foreach (var d in DriveInfo.GetDrives())
                {
                    try { if (d.DriveType == DriveType.Fixed && d.IsReady) sum += d.AvailableFreeSpace; } catch { }
                }
            }
            catch { }
            return sum;
        }

        static void RunCmd(string exe, string args)
        {
            try
            {
                var psi = new ProcessStartInfo(exe, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                var pr = Process.Start(psi);
                pr.WaitForExit(30000);
            }
            catch { }
        }
    }

    // ================= 版本更新检查 =================
    public class UpdateForm : Form
    {
        readonly Label lblCurrent;
        readonly Label lblResult;
        readonly TextBox txtSrc;
        readonly Button btnCheck, btnSaveSrc, btnOpen;
        readonly TextBox txtNotes;
        string latestUrl = "";
        string latestVersion = "";

        public UpdateForm()
        {
            Text = "检查版本更新";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(660, 470);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);

            var lblTitle = new Label();
            lblTitle.Text = "检查更新";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 16);
            Controls.Add(lblTitle);

            lblCurrent = new Label();
            lblCurrent.Text = "当前版本：v" + Application.ProductVersion;
            lblCurrent.Font = new Font("Microsoft YaHei UI", 12, FontStyle.Bold);
            lblCurrent.ForeColor = Color.FromArgb(147, 197, 253);
            lblCurrent.AutoSize = true;
            lblCurrent.Location = new Point(20, 58);
            Controls.Add(lblCurrent);

            var lblSrcCap = new Label();
            lblSrcCap.Text = "更新源（URL 或本地 json 文件路径）：";
            lblSrcCap.ForeColor = Color.FromArgb(190, 210, 230);
            lblSrcCap.AutoSize = true;
            lblSrcCap.Location = new Point(20, 94);
            Controls.Add(lblSrcCap);

            txtSrc = new TextBox();
            txtSrc.Location = new Point(20, 116);
            txtSrc.Size = new Size(470, 26);
            txtSrc.BackColor = Color.FromArgb(28, 36, 54);
            txtSrc.ForeColor = Color.White;
            txtSrc.BorderStyle = BorderStyle.FixedSingle;
            txtSrc.Text = LoadSource();
            Controls.Add(txtSrc);

            btnSaveSrc = new Button();
            btnSaveSrc.Text = "保存";
            btnSaveSrc.Location = new Point(500, 115);
            btnSaveSrc.Size = new Size(70, 28);
            btnSaveSrc.BackColor = Color.FromArgb(100, 116, 139);
            btnSaveSrc.ForeColor = Color.White;
            btnSaveSrc.FlatStyle = FlatStyle.Flat;
            btnSaveSrc.Click += delegate { SaveSource(); };
            Controls.Add(btnSaveSrc);

            btnCheck = new Button();
            btnCheck.Text = "检查更新";
            btnCheck.Location = new Point(576, 115);
            btnCheck.Size = new Size(70, 28);
            btnCheck.BackColor = Color.FromArgb(59, 130, 246);
            btnCheck.ForeColor = Color.White;
            btnCheck.FlatStyle = FlatStyle.Flat;
            btnCheck.Click += delegate { CheckUpdate(); };
            Controls.Add(btnCheck);

            lblResult = new Label();
            lblResult.Text = "点击「检查更新」开始";
            lblResult.ForeColor = Color.FromArgb(190, 210, 230);
            lblResult.AutoSize = true;
            lblResult.Location = new Point(20, 158);
            Controls.Add(lblResult);

            txtNotes = new TextBox();
            txtNotes.Location = new Point(20, 190);
            txtNotes.Size = new Size(626, 180);
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.ReadOnly = true;
            txtNotes.BackColor = Color.FromArgb(28, 36, 54);
            txtNotes.ForeColor = Color.FromArgb(220, 235, 245);
            txtNotes.Text = "更新源格式说明：\r\n" +
                "\r\n" +
                "JSON 格式：\r\n" +
                "{\r\n" +
                "  \"version\": \"2.4\",\r\n" +
                "  \"download\": \"https://example.com/LiuyingCleanMaster-v8.2.1.exe\",\r\n" +
                "  \"notes\": \"修复 xx 问题\"\r\n" +
                "}\r\n" +
                "\r\n" +
                "或纯文本两行：\r\n" +
                "2.4\r\n" +
                "https://example.com/LiuyingCleanMaster-v8.2.1.exe\r\n" +
                "\r\n" +
                "更新源可以是 HTTP(S) 网址，也可以是本地 json 文件路径（离线更新）。";
            Controls.Add(txtNotes);

            btnOpen = new Button();
            btnOpen.Text = "打开下载页";
            btnOpen.Location = new Point(20, 392);
            btnOpen.Size = new Size(140, 34);
            btnOpen.BackColor = Color.FromArgb(16, 185, 129);
            btnOpen.ForeColor = Color.White;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Enabled = false;
            btnOpen.Click += delegate
            {
                if (latestUrl.Length == 0) return;
                try
                {
                    if (latestUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        Process.Start(latestUrl);
                    else if (File.Exists(latestUrl))
                        Process.Start("explorer.exe", "\"" + latestUrl + "\"");
                    else Process.Start(latestUrl);
                }
                catch (Exception ex) { MessageBox.Show("打开失败: " + ex.Message, "提示"); }
            };
            Controls.Add(btnOpen);

            var btnCopy = new Button();
            btnCopy.Text = "复制版本信息";
            btnCopy.Location = new Point(170, 392);
            btnCopy.Size = new Size(140, 34);
            btnCopy.BackColor = Color.FromArgb(100, 116, 139);
            btnCopy.ForeColor = Color.White;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Click += delegate
            {
                try
                {
                    Clipboard.SetText("流萤PC清理优化助手 v" + Application.ProductVersion +
                        "\r\n更新源: " + txtSrc.Text.Trim() +
                        "\r\n检查结果: " + lblResult.Text +
                        "\r\n" + (latestVersion.Length > 0 ? "最新版本: v" + latestVersion + "\r\n下载: " + latestUrl : ""));
                    MessageBox.Show("已复制", "提示");
                }
                catch { }
            };
            Controls.Add(btnCopy);

            var btnClose = new Button();
            btnClose.Text = "关闭";
            btnClose.Location = new Point(540, 392);
            btnClose.Size = new Size(106, 34);
            btnClose.BackColor = Color.FromArgb(71, 85, 105);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);

            Shown += delegate { if (txtSrc.Text.Trim().Length > 0) CheckUpdate(); };
        }

        static string SourceFile()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "CleanMaster", "update_source.txt");
        }

        static string LoadSource()
        {
            try
            {
                string f = SourceFile();
                if (File.Exists(f))
                {
                    string t = File.ReadAllText(f, Encoding.UTF8).Trim();
                    if (t.Length > 0 && !t.StartsWith("#")) return t;
                }
            }
            catch { }
            return "";
        }

        void SaveSource()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SourceFile()));
                File.WriteAllText(SourceFile(), txtSrc.Text.Trim(), Encoding.UTF8);
                MessageBox.Show("更新源已保存。", "已保存");
            }
            catch (Exception ex) { MessageBox.Show("保存失败: " + ex.Message, "提示"); }
        }

        static string Fetch(string src)
        {
            if (src.Length == 0) throw new Exception("更新源为空");
            if (File.Exists(src)) return File.ReadAllText(src, Encoding.UTF8);
            if (!src.StartsWith("http", StringComparison.OrdinalIgnoreCase)) throw new Exception("更新源既不是文件路径也不是网址");
            try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch { }
            var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(src);
            req.Timeout = 15000;
            req.ReadWriteTimeout = 15000;
            req.UserAgent = "LiuyingUpdateChecker/1.1";
            req.KeepAlive = false;
            req.Accept = "application/json,text/plain,*/*";
            using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return sr.ReadToEnd();
        }

        static string Pick(string json, string key)
        {
            var m = System.Text.RegularExpressions.Regex.Match(json, "\"" + key + "\"\\s*:\\s*\"([^\"]*)\"");
            return m.Success ? m.Groups[1].Value : "";
        }

        void CheckUpdate()
        {
            string src = txtSrc.Text.Trim();
            lblResult.Text = "正在检查…";
            lblResult.ForeColor = Color.FromArgb(190, 210, 230);
            btnOpen.Enabled = false;
            latestUrl = "";
            latestVersion = "";
            Application.DoEvents();
            string content;
            try { content = Fetch(src); }
            catch (Exception ex)
            {
                lblResult.Text = "检查失败：" + ex.Message;
                lblResult.ForeColor = Color.FromArgb(248, 113, 113);
                return;
            }

            string ver = Pick(content, "version");
            string url = Pick(content, "download");
            string notes = Pick(content, "notes");
            notes = notes.Replace("\\n", "\r\n").Replace("\\r", "").Replace("\\\"", "\"");
            if (ver.Length == 0)
            {
                var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length >= 1) ver = lines[0].Trim();
                if (lines.Length >= 2) url = lines[1].Trim();
            }
            if (ver.Length == 0)
            {
                lblResult.Text = "更新源内容无法识别（缺少 version）";
                lblResult.ForeColor = Color.FromArgb(248, 113, 113);
                return;
            }

            latestVersion = ver;
            latestUrl = url;
            string cur = Application.ProductVersion;
            int cmp = CompareVersion(ver, cur);
            if (cmp > 0)
            {
                lblResult.Text = "发现新版本：v" + ver + "（当前 v" + cur + "）";
                lblResult.ForeColor = Color.FromArgb(52, 211, 153);
                btnOpen.Enabled = url.Length > 0;
                if (notes.Length > 0) txtNotes.Text = "新版本说明：\r\n" + notes;
            }
            else if (cmp == 0)
            {
                lblResult.Text = "当前已是最新版本（v" + cur + "）";
                lblResult.ForeColor = Color.FromArgb(52, 211, 153);
            }
            else
            {
                lblResult.Text = "本地版本（v" + cur + "）比更新源（v" + ver + "）还新，可能是测试版";
                lblResult.ForeColor = Color.FromArgb(251, 191, 36);
            }
        }

        static int CompareVersion(string a, string b)
        {
            try
            {
                var va = new Version(a.Replace("v", "").Trim());
                var vb = new Version(b.Replace("v", "").Trim());
                return va.CompareTo(vb);
            }
            catch
            {
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    // ================= 问题反馈 / 联系方式 =================
    public class FeedbackForm : Form
    {
        public FeedbackForm()
        {
            Text = "问题反馈与联系方式";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(620, 760);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);
            MaximizeBox = false;
            MinimizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            var lblTitle = new Label();
            lblTitle.Text = "问题反馈";
            lblTitle.Font = new Font("Microsoft YaHei UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 16);
            Controls.Add(lblTitle);

            var lblMailCaption = new Label();
            lblMailCaption.Text = "有问题邮箱联系我";
            lblMailCaption.Font = new Font("Microsoft YaHei UI", 12, FontStyle.Bold);
            lblMailCaption.ForeColor = Color.FromArgb(147, 197, 253);
            lblMailCaption.AutoSize = true;
            lblMailCaption.Location = new Point(20, 60);
            Controls.Add(lblMailCaption);

            var txtMail = new TextBox();
            txtMail.Text = "256761972@qq.com";
            txtMail.ReadOnly = true;
            txtMail.Location = new Point(20, 90);
            txtMail.Size = new Size(360, 28);
            txtMail.BackColor = Color.FromArgb(28, 36, 54);
            txtMail.ForeColor = Color.White;
            txtMail.BorderStyle = BorderStyle.FixedSingle;
            txtMail.Font = new Font("Consolas", 11);
            Controls.Add(txtMail);

            var btnCopy = new Button();
            btnCopy.Text = "复制邮箱";
            btnCopy.Location = new Point(390, 88);
            btnCopy.Size = new Size(110, 32);
            btnCopy.BackColor = Color.FromArgb(59, 130, 246);
            btnCopy.ForeColor = Color.White;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Click += delegate
            {
                try { Clipboard.SetText("256761972@qq.com"); MessageBox.Show("邮箱已复制：256761972@qq.com", "完成"); }
                catch { }
            };
            Controls.Add(btnCopy);

            var line = new Label();
            line.BorderStyle = BorderStyle.Fixed3D;
            line.Location = new Point(20, 132);
            line.Size = new Size(580, 2);
            Controls.Add(line);

            var lblWx = new Label();
            lblWx.Text = "没有邮箱微信联系我";
            lblWx.Font = new Font("Microsoft YaHei UI", 12, FontStyle.Bold);
            lblWx.ForeColor = Color.FromArgb(120, 240, 190);
            lblWx.AutoSize = true;
            lblWx.Location = new Point(20, 146);
            Controls.Add(lblWx);

            var pic = new PictureBox();
            pic.Location = new Point(20, 176);
            pic.Size = new Size(340, 520);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.FromArgb(245, 245, 248);
            try
            {
                byte[] qr = LoadQr();
                if (qr != null)
                {
                    var ms = new MemoryStream(qr);
                    pic.Image = Image.FromStream(ms);
                }
            }
            catch { }
            Controls.Add(pic);

            var lblHint = new Label();
            lblHint.Text = "用微信扫左侧二维码添加好友\r\n\r\n或者发邮件到：\r\n256761972@qq.com\r\n\r\n反馈时请说明：\r\n· 遇到的问题\r\n· 电脑型号与系统版本\r\n· 截图或日志（如果有）";
            lblHint.ForeColor = Color.FromArgb(190, 210, 230);
            lblHint.AutoSize = true;
            lblHint.Location = new Point(380, 186);
            Controls.Add(lblHint);

            var btnClose = new Button();
            btnClose.Text = "关闭";
            btnClose.Location = new Point(490, 706);
            btnClose.Size = new Size(110, 34);
            btnClose.BackColor = Color.FromArgb(71, 85, 105);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);
        }

        static byte[] LoadQr()
        {
            var asm = typeof(Program).Assembly;
            foreach (var n in asm.GetManifestResourceNames())
            {
                if (n == "fb_qr.jpg")
                {
                    using (var s = asm.GetManifestResourceStream(n))
                    {
                        var ms = new MemoryStream();
                        s.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
            return null;
        }
    }

    // ================= Pavise 等价：电竞/普通模式 + 超频自定义 =================
    public class PerfForm : Form
    {
        readonly MainForm owner;
        readonly TabControl tabs;
        readonly Label lblMode;
        readonly NumericUpDown numPower, numCore, numMem;
        readonly TextBox txtOut;
        readonly Label lblGpu;

        public PerfForm(MainForm o)
        {
            owner = o;
            Text = "性能中心（模式切换 / 超频自定义）";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(880, 600);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);

            var lblTitle = new Label();
            lblTitle.Text = "性能中心";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 12);
            Controls.Add(lblTitle);

            tabs = new TabControl();
            tabs.Location = new Point(16, 52);
            tabs.Size = new Size(848, 500);
            tabs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            // ---- 页 1：模式切换 ----
            var pageMode = new TabPage("性能模式（普通 / 电竞）");
            pageMode.BackColor = Color.FromArgb(24, 32, 48);
            pageMode.ForeColor = Color.White;

            lblMode = new Label();
            int curMode = owner != null ? owner.perfMode : 0;
            lblMode.Text = "当前模式：" + (curMode == 1 ? "电竞模式" : "普通模式");
            lblMode.Font = new Font("Microsoft YaHei UI", 13, FontStyle.Bold);
            lblMode.ForeColor = Color.FromArgb(147, 197, 253);
            lblMode.AutoSize = true;
            lblMode.Location = new Point(24, 24);
            pageMode.Controls.Add(lblMode);

            var btnNormal = BigButton("普通模式\n平衡功耗 · 关闭游戏守护", 24, 70, 380, 90, Color.FromArgb(71, 85, 105));
            btnNormal.Click += delegate { ApplyMode(0); };
            pageMode.Controls.Add(btnNormal);

            var btnEsports = BigButton("电竞模式\n高性能电源 · 关闭 GameDVR · 开启游戏守护", 24, 175, 380, 90, Color.FromArgb(239, 68, 68));
            btnEsports.Click += delegate { ApplyMode(1); };
            pageMode.Controls.Add(btnEsports);

            var lblDesc = new Label();
            lblDesc.Text = "电竞模式会执行：\r\n" +
                "  1. 切换电源计划到「高性能」\r\n" +
                "  2. 关闭 Xbox GameDVR 录制（减少后台开销）\r\n" +
                "  3. 开启 Windows 游戏模式\r\n" +
                "  4. 开启游戏守护（检测到游戏启动自动极限清理）\r\n\r\n" +
                "普通模式会恢复：平衡电源计划、GameDVR、关闭游戏守护。\r\n" +
                "模式会记住，下次启动自动恢复。";
            lblDesc.ForeColor = Color.FromArgb(190, 210, 230);
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(430, 60);
            pageMode.Controls.Add(lblDesc);

            tabs.TabPages.Add(pageMode);

            // ---- 页 2：超频自定义 ----
            var pageOc = new TabPage("超频自定义（显卡）");
            pageOc.BackColor = Color.FromArgb(24, 32, 48);
            pageOc.ForeColor = Color.White;

            lblGpu = new Label();
            lblGpu.Text = "正在读取显卡信息…";
            lblGpu.ForeColor = Color.FromArgb(147, 197, 253);
            lblGpu.AutoSize = true;
            lblGpu.Location = new Point(20, 16);
            pageOc.Controls.Add(lblGpu);

            pageOc.Controls.Add(MakeLabel("功率上限 (W)", 20, 60));
            numPower = MakeNum(220, 56, 0, 500, 0);
            pageOc.Controls.Add(numPower);

            pageOc.Controls.Add(MakeLabel("核心锁频 (MHz)", 20, 100));
            numCore = MakeNum(220, 96, 0, 5000, 0);
            pageOc.Controls.Add(numCore);

            pageOc.Controls.Add(MakeLabel("显存锁频 (MHz)", 20, 140));
            numMem = MakeNum(220, 136, 0, 15000, 0);
            pageOc.Controls.Add(numMem);

            var btnApply = BigButton("应用超频", 400, 56, 180, 44, Color.FromArgb(59, 130, 246));
            btnApply.Click += delegate { ApplyOc(); };
            pageOc.Controls.Add(btnApply);

            var btnReset = BigButton("恢复默认", 400, 108, 180, 44, Color.FromArgb(245, 158, 11));
            btnReset.Click += delegate { ResetOc(); };
            pageOc.Controls.Add(btnReset);

            var btnRefresh = BigButton("刷新读取", 400, 160, 180, 44, Color.FromArgb(16, 185, 129));
            btnRefresh.Click += delegate { RefreshGpu(); };
            pageOc.Controls.Add(btnRefresh);

            txtOut = new TextBox();
            txtOut.Location = new Point(600, 56);
            txtOut.Size = new Size(220, 150);
            txtOut.Multiline = true;
            txtOut.ScrollBars = ScrollBars.Vertical;
            txtOut.ReadOnly = true;
            txtOut.BackColor = Color.FromArgb(28, 36, 54);
            txtOut.ForeColor = Color.FromArgb(200, 220, 240);
            pageOc.Controls.Add(txtOut);

            var lblTip = new Label();
            lblTip.Text = "说明：\r\n" +
                "• 功率上限：限制显卡最大功耗，越低越省电越凉\r\n" +
                "• 核心锁频：把 GPU 核心固定在某个频率（0 = 不锁）\r\n" +
                "• 显存锁频：把显存固定在某个频率（0 = 不锁）\r\n" +
                "• 笔记本显卡不一定支持锁频，底部输出会显示结果\r\n" +
                "• 超频有风险，建议小步调整、观察温度与稳定性";
            lblTip.ForeColor = Color.FromArgb(190, 210, 230);
            lblTip.AutoSize = true;
            lblTip.Location = new Point(20, 190);
            pageOc.Controls.Add(lblTip);

            tabs.TabPages.Add(pageOc);
            Controls.Add(tabs);

            Shown += delegate { RefreshGpu(); };
        }

        static Label MakeLabel(string text, int x, int y)
        {
            var l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = Color.White;
            l.Location = new Point(x, y);
            return l;
        }

        static NumericUpDown MakeNum(int x, int y, int min, int max, int val)
        {
            var n = new NumericUpDown();
            n.Location = new Point(x, y);
            n.Size = new Size(150, 26);
            n.Minimum = min;
            n.Maximum = max;
            n.Value = val;
            n.BackColor = Color.FromArgb(30, 38, 56);
            n.ForeColor = Color.White;
            n.BorderStyle = BorderStyle.FixedSingle;
            return n;
        }

        static Button BigButton(string text, int x, int y, int w, int h, Color back)
        {
            var b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.TextAlign = ContentAlignment.MiddleLeft;
            return b;
        }

        public void StartTab(int idx)
        {
            if (idx >= 0 && idx < tabs.TabPages.Count) tabs.SelectedIndex = idx;
        }

        void ApplyMode(int mode)
        {
            if (owner != null) owner.ApplyPerfMode(mode);
            lblMode.Text = "当前模式：" + (mode == 1 ? "电竞模式" : "普通模式");
            txtOut.Text = (mode == 1 ? "已切换：电竞模式" : "已切换：普通模式") + "\r\n查看主界面日志了解细节";
        }

        // ---------- nvidia-smi ----------
        static string SmiPath()
        {
            string[] cands = {
                Path.Combine(Environment.SystemDirectory, "nvidia-smi.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative\\nvidia-smi.exe"),
                "C:\\Program Files\\NVIDIA Corporation\\NVSMI\\nvidia-smi.exe"
            };
            foreach (var c in cands) if (File.Exists(c)) return c;
            return null;
        }

        static string RunSmi(string args)
        {
            try
            {
                string smi = SmiPath();
                if (smi == null) return "未找到 nvidia-smi.exe";
                var psi = new ProcessStartInfo(smi, args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                var pr = Process.Start(psi);
                string o = pr.StandardOutput.ReadToEnd();
                string e = pr.StandardError.ReadToEnd();
                pr.WaitForExit(15000);
                string r = (o + " " + e).Trim();
                return string.IsNullOrWhiteSpace(r) ? "(无输出)" : r;
            }
            catch (Exception ex) { return "执行失败: " + ex.Message; }
        }

        void RefreshGpu()
        {
            string r = RunSmi("--query-gpu=name,power.limit,power.default_limit,power.max_limit,clocks.max.graphics,clocks.max.memory --format=csv,noheader,nounits");
            txtOut.Text = r;
            var parts = r.Split(',');
            if (parts.Length >= 6)
            {
                lblGpu.Text = "GPU：" + parts[0].Trim() + "   功率上限 " + parts[1].Trim() + "W / 默认 " + parts[2].Trim() +
                    "W / 最大 " + parts[3].Trim() + "W";
                SetNumSafe(numPower, parts[1]);
                double tmp;
                if (!double.TryParse(parts[1].Trim(), out tmp)) SetNumSafe(numPower, parts[2]);
                try { numPower.Maximum = Math.Max(50, (int)Math.Ceiling(Convert.ToDouble(parts[3]) + 5)); } catch { }
            }
            else
            {
                lblGpu.Text = "GPU：读取失败";
            }
        }

        static void SetNumSafe(NumericUpDown n, string s)
        {
            double v;
            if (double.TryParse(s.Trim(), out v))
            {
                if (v < (double)n.Minimum) v = (double)n.Minimum;
                if (v > (double)n.Maximum) v = (double)n.Maximum;
                n.Value = (decimal)v;
            }
        }

        void ApplyOc()
        {
            var sb = new StringBuilder();
            try
            {
                int pl = (int)numPower.Value;
                int core = (int)numCore.Value;
                int mem = (int)numMem.Value;
                if (pl > 0) sb.AppendLine("功率: " + RunSmi("-i 0 -pl " + pl));
                if (core > 0) sb.AppendLine("核心锁频: " + RunSmi("-i 0 -lgc " + core));
                if (mem > 0) sb.AppendLine("显存锁频: " + RunSmi("-i 0 -lmc " + mem));
                if (pl <= 0 && core <= 0 && mem <= 0) sb.AppendLine("没有填写任何参数");
                if (owner != null) owner.Log("超频设置已应用（PL=" + pl + "W 核心=" + core + " 显存=" + mem + "）");
            }
            catch (Exception ex) { sb.AppendLine("失败: " + ex.Message); }
            txtOut.Text = sb.ToString();
        }

        void ResetOc()
        {
            var sb = new StringBuilder();
            sb.AppendLine("核心: " + RunSmi("-i 0 -rgc"));
            sb.AppendLine("显存: " + RunSmi("-i 0 -rmc"));
            string info = RunSmi("--query-gpu=power.default_limit --format=csv,noheader,nounits");
            var p = info.Split(',');
            double def;
            if (p.Length >= 1 && double.TryParse(p[0].Trim(), out def))
                sb.AppendLine("功率: " + RunSmi("-i 0 -pl " + ((int)def)));
            txtOut.Text = sb.ToString();
            numCore.Value = 0;
            numMem.Value = 0;
            if (owner != null) owner.Log("超频已恢复默认");
            RefreshGpu();
        }
    }

    // ================= Geek 等价：原生软件卸载 =================
    public class InstalledApp
    {
        public string Name = "", Version = "", Publisher = "", Location = "";
        public string Uninstall = "", QuietUninstall = "", InstallDate = "";
        public string KeyPath = "", Hive = "";
        public long SizeKB;
    }

    public class UninstallForm : Form
    {
        readonly List<InstalledApp> apps = new List<InstalledApp>();
        readonly ListView lv;
        readonly TextBox txtSearch;
        readonly Label lblCount;
        readonly Label lblDesc, lblAdvice;
        readonly Button btnUninstall, btnForce, btnOpenDir, btnRefresh, btnClose;
        readonly System.Windows.Forms.Timer autoTimer;

        public UninstallForm()
        {
            Text = "软件深度卸载（清残留）";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(980, 620);
            MinimumSize = new Size(760, 420);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);

            var lblTitle = new Label();
            lblTitle.Text = "软件卸载";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 12);
            Controls.Add(lblTitle);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(16, 50);
            txtSearch.Size = new Size(300, 26);
            txtSearch.BackColor = Color.FromArgb(30, 38, 56);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Text = "搜索软件名 / 发行商…";
            txtSearch.GotFocus += delegate { if (txtSearch.Text.StartsWith("搜索")) txtSearch.Text = ""; };
            txtSearch.TextChanged += delegate { FillList(); };
            Controls.Add(txtSearch);

            lblCount = new Label();
            lblCount.ForeColor = Color.FromArgb(147, 197, 253);
            lblCount.AutoSize = true;
            lblCount.Location = new Point(330, 54);
            Controls.Add(lblCount);

            lv = new ListView();
            lv.Location = new Point(16, 86);
            lv.Size = new Size(948, 372);
            lv.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.MultiSelect = false;
            lv.BackColor = Color.FromArgb(28, 36, 54);
            lv.ForeColor = Color.FromArgb(229, 231, 235);
            lv.BorderStyle = BorderStyle.None;
            lv.Columns.Add("软件名称", 300);
            lv.Columns.Add("版本", 110);
            lv.Columns.Add("发行商", 200);
            lv.Columns.Add("大小", 80, HorizontalAlignment.Right);
            lv.Columns.Add("安装日期", 100);
            lv.Columns.Add("安装位置", 140);
            lv.DoubleClick += delegate { UninstallSelected(); };
            lv.SelectedIndexChanged += delegate { UpdateSelectionInfo(); };
            Controls.Add(lv);

            lblDesc = new Label();
            lblDesc.Location = new Point(16, 466);
            lblDesc.Size = new Size(948, 48);
            lblDesc.ForeColor = Color.FromArgb(203, 213, 225);
            lblDesc.Font = new Font("Microsoft YaHei UI", 9.5f);
            lblDesc.Text = "选中软件后显示用途和建议；点「深度卸载（清残留）」会连残留一起清干净。";
            lblDesc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblDesc);

            lblAdvice = new Label();
            lblAdvice.Location = new Point(16, 520);
            lblAdvice.Size = new Size(800, 28);
            lblAdvice.ForeColor = Color.FromArgb(147, 197, 253);
            lblAdvice.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            lblAdvice.Text = "";
            lblAdvice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblAdvice);

            btnUninstall = MakeButton("深度卸载（清残留）", 16, 566, 170, Color.FromArgb(59, 130, 246));
            btnUninstall.Click += delegate { UninstallSelected(); };
            Controls.Add(btnUninstall);

            btnForce = MakeButton("强制删除", 194, 566, 120, Color.FromArgb(239, 68, 68));
            btnForce.Click += delegate { ForceDeleteSelected(); };
            Controls.Add(btnForce);

            btnOpenDir = MakeButton("打开安装目录", 322, 566, 130, Color.FromArgb(100, 116, 139));
            btnOpenDir.Click += delegate { OpenSelectedDir(); };
            Controls.Add(btnOpenDir);

            btnRefresh = MakeButton("刷新", 460, 566, 90, Color.FromArgb(16, 185, 129));
            btnRefresh.Click += delegate { LoadApps(); };
            Controls.Add(btnRefresh);

            btnClose = MakeButton("关闭", 840, 566, 124, Color.FromArgb(71, 85, 105));
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);

            autoTimer = new System.Windows.Forms.Timer();
            autoTimer.Interval = 3000;
            autoTimer.Tick += delegate { try { if (btnUninstall.Enabled) QuickRefresh(); } catch { } };
            FormClosed += delegate { try { autoTimer.Stop(); } catch { } };
            Shown += delegate { LoadApps(); try { autoTimer.Start(); } catch { } };
        }

        static Button MakeButton(string text, int x, int y, int w, Color back)
        {
            var b = new Button();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, 34);
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            return b;
        }

        static Microsoft.Win32.RegistryKey OpenHive(string hive, Microsoft.Win32.RegistryView view)
        {
            var root = hive == "HKCU" ? Microsoft.Win32.RegistryHive.CurrentUser : Microsoft.Win32.RegistryHive.LocalMachine;
            return Microsoft.Win32.RegistryKey.OpenBaseKey(root, view);
        }

        List<InstalledApp> ScanApps()
        {
            var list = new List<InstalledApp>();
            var roots = new[] {
                new object[] { "HKLM", Microsoft.Win32.RegistryView.Registry64 },
                new object[] { "HKLM", Microsoft.Win32.RegistryView.Registry32 },
                new object[] { "HKCU", Microsoft.Win32.RegistryView.Default }
            };
            foreach (var r in roots)
            {
                try
                {
                    using (var baseKey = OpenHive((string)r[0], (Microsoft.Win32.RegistryView)r[1]))
                    using (var uninstall = baseKey.OpenSubKey(@"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall"))
                    {
                        if (uninstall == null) continue;
                        foreach (var sub in uninstall.GetSubKeyNames())
                        {
                            try
                            {
                                using (var key = uninstall.OpenSubKey(sub))
                                {
                                    if (key == null) continue;
                                    string name = Convert.ToString(key.GetValue("DisplayName", ""));
                                    if (string.IsNullOrWhiteSpace(name)) continue;
                                    if (Convert.ToInt32(key.GetValue("SystemComponent", 0)) == 1) continue;
                                    if (!string.IsNullOrEmpty(Convert.ToString(key.GetValue("ParentKeyName", "")))) continue;
                                    string rel = Convert.ToString(key.GetValue("ReleaseType", ""));
                                    if (rel.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        rel.IndexOf("Hotfix", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                                    var a = new InstalledApp();
                                    a.Name = name.Trim();
                                    a.Version = Convert.ToString(key.GetValue("DisplayVersion", "")).Trim();
                                    a.Publisher = Convert.ToString(key.GetValue("Publisher", "")).Trim();
                                    a.Location = Convert.ToString(key.GetValue("InstallLocation", "")).Trim().Trim('"');
                                    a.Uninstall = Convert.ToString(key.GetValue("UninstallString", "")).Trim();
                                    a.QuietUninstall = Convert.ToString(key.GetValue("QuietUninstallString", "")).Trim();
                                    a.InstallDate = Convert.ToString(key.GetValue("InstallDate", "")).Trim();
                                    try { a.SizeKB = Convert.ToInt64(key.GetValue("EstimatedSize", 0)); } catch { }
                                    a.KeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + sub;
                                    a.Hive = (string)r[0];
                                    list.Add(a);
                                }
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }
            list.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        void LoadApps()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var fresh = ScanApps();
                apps.Clear();
                apps.AddRange(fresh);
                FillList();
            }
            finally { Cursor = Cursors.Default; }
        }

        void QuickRefresh()
        {
            var fresh = ScanApps();
            var freshKeys = new HashSet<string>();
            foreach (var a in fresh) freshKeys.Add(a.Hive + "|" + a.KeyPath);
            string selKey = null;
            if (lv.SelectedItems.Count > 0)
            {
                var sel = lv.SelectedItems[0].Tag as InstalledApp;
                if (sel != null) selKey = sel.Hive + "|" + sel.KeyPath;
            }
            bool changed = false;
            for (int i = apps.Count - 1; i >= 0; i--)
            {
                string k = apps[i].Hive + "|" + apps[i].KeyPath;
                if (!freshKeys.Contains(k)) { apps.RemoveAt(i); changed = true; }
            }
            var existing = new HashSet<string>();
            foreach (var a in apps) existing.Add(a.Hive + "|" + a.KeyPath);
            foreach (var a in fresh)
            {
                string k = a.Hive + "|" + a.KeyPath;
                if (!existing.Contains(k)) { apps.Add(a); changed = true; }
            }
            if (!changed) return;
            apps.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase));
            FillList(selKey);
        }

        void FillList(string keepKey = null)
        {
            string q = txtSearch.Text.Trim();
            if (q.StartsWith("搜索")) q = "";
            lv.BeginUpdate();
            lv.Items.Clear();
            int shown = 0;
            foreach (var a in apps)
            {
                if (q.Length > 0 &&
                    a.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                    a.Publisher.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                var it = new ListViewItem(a.Name);
                it.SubItems.Add(a.Version);
                it.SubItems.Add(a.Publisher);
                it.SubItems.Add(a.SizeKB > 0 ? (a.SizeKB / 1024.0).ToString("0.0") + " MB" : "");
                it.SubItems.Add(a.InstallDate);
                it.SubItems.Add(a.Location);
                it.Tag = a;
                lv.Items.Add(it);
                shown++;
            }
            lv.EndUpdate();
            lblCount.Text = "共 " + shown + " 个软件（每 3 秒自动同步）";
            ListViewItem pick = null;
            if (!string.IsNullOrEmpty(keepKey))
            {
                foreach (ListViewItem it2 in lv.Items)
                {
                    var aa = it2.Tag as InstalledApp;
                    if (aa != null && (aa.Hive + "|" + aa.KeyPath) == keepKey) { pick = it2; break; }
                }
            }
            if (pick == null && lv.Items.Count > 0) pick = lv.Items[0];
            if (pick != null) pick.Selected = true;
            UpdateSelectionInfo();
        }

        void UpdateSelectionInfo()
        {
            if (lblDesc == null || lblAdvice == null) return;
            if (lv.SelectedItems.Count == 0)
            {
                lblDesc.Text = "选中软件后显示用途和建议；点「深度卸载（清残留）」会连残留一起清干净。";
                lblAdvice.Text = "";
                return;
            }
            var a = lv.SelectedItems[0].Tag as InstalledApp;
            if (a == null) return;
            string desc, advice;
            int level;
            AppNote(a.Name, a.Publisher, a.Location, out desc, out advice, out level);
            lblDesc.Text = desc;
            lblAdvice.Text = advice;
            lblAdvice.ForeColor = level == 0 ? Color.FromArgb(248, 113, 113)
                : (level == 1 ? Color.FromArgb(251, 191, 36) : Color.FromArgb(52, 211, 153));
        }

        static void AppNote(string name, string publisher, string location, out string desc, out string advice, out int level)
        {
            AppDB.Lookup(name, publisher, location, out desc, out advice, out level);
        }

        static void AppNoteOld(string name, string publisher, out string desc, out string advice, out int level)
        {
            string n = ((name ?? "") + " " + (publisher ?? "")).ToLowerInvariant();
            desc = ""; advice = ""; level = 1;
            if (n.Contains("visual c++") || n.Contains("vcredist") || n.Contains("redistributable") ||
                n.Contains(".net framework") || n.Contains(".net runtime") || n.Contains(".net sdk") ||
                n.Contains("directx") || n.Contains("runtime") || n.Contains("sdk") ||
                n.Contains("driver") || n.Contains("驱动") || n.Contains("chipset") || n.Contains("realtek") ||
                n.Contains("msxml") || n.Contains("webview2") || n.Contains("vulkan") || n.Contains("openal") ||
                n.Contains("servicing stack") || n.Contains("update for") || n.Contains("更新 for"))
            {
                desc = "这是系统运行库 / 驱动 / 组件类软件，很多程序运行都要依赖它。";
                advice = "不建议卸载：卸载后可能出现软件打不开、游戏报错、画面异常等问题。";
                level = 0;
                return;
            }
            if (n.Contains("defender") || n.Contains("security") || n.Contains("杀毒") || n.Contains("安全") ||
                n.Contains("火绒") || n.Contains("360") || n.Contains("kaspersky") || n.Contains("卡巴") ||
                n.Contains("norton") || n.Contains("mcafee") || n.Contains("avast") || n.Contains("eset"))
            {
                desc = "这是安全 / 杀毒防护类软件，负责实时防护和病毒查杀。";
                advice = "谨慎卸载：卸载后电脑会失去实时防护，建议先换装其它安全软件。";
                level = 1;
                return;
            }
            if (n.Contains("omen") || n.Contains("vantage") || n.Contains("armoury") || n.Contains("msi center") ||
                n.Contains("nitrosense") || n.Contains("predator") || n.Contains("legion") || n.Contains("command center") ||
                n.Contains("机械革命") || n.Contains("控制中心") || n.Contains("overlay") || n.Contains("gaming hub") ||
                n.Contains("性能") || n.Contains("风扇"))
            {
                desc = "这是厂商自带的控制中心 / 性能调节工具，负责风扇、性能模式和驱动更新。";
                advice = "建议保留：卸载后可能无法调风扇、性能模式或接收驱动更新。";
                level = 1;
                return;
            }
            if (n.Contains("2345") || n.Contains("驱动精灵") || n.Contains("驱动人生") || n.Contains("快压") ||
                n.Contains("hao123") || n.Contains("导航") || n.Contains("全家桶") || n.Contains("推广") ||
                n.Contains("浏览器助手") || n.Contains("软件管家") || n.Contains("游戏盒子") || n.Contains("压缩"))
            {
                desc = "疑似捆绑 / 推广类软件，通常随其它软件一起安装，实际用途有限。";
                advice = "建议卸载：一般不影响系统，卸载后更清爽。";
                level = 2;
                return;
            }
            if (n.Contains("steam") || n.Contains("epic games") || n.Contains("ea app") || n.Contains("battle.net") ||
                n.Contains("wegame") || n.Contains("游戏平台") || n.Contains("game launcher"))
            {
                desc = "这是游戏平台 / 游戏启动器，用来下载、更新和启动游戏。";
                advice = "按需卸载：不玩对应游戏时可以卸载，游戏本体和存档一般不受影响。";
                level = 2;
                return;
            }
            if (n.Contains("blender") || n.Contains("adobe") || n.Contains("photoshop") || n.Contains("premiere") ||
                n.Contains("autocad") || n.Contains("unity") || n.Contains("剪映") || n.Contains("obs") ||
                n.Contains("达芬奇") || n.Contains("design") || n.Contains("建模") || n.Contains("创作"))
            {
                desc = "这是设计 / 创作类软件，通常用于建模、修图、剪辑或开发。";
                advice = "按需卸载：卸载前确认工程文件已导出备份，重新安装可恢复。";
                level = 2;
                return;
            }
            if (n.Contains("微信") || n.Contains("wechat") || n.Contains("qq") || n.Contains("浏览器") ||
                n.Contains("browser") || n.Contains("chrome") || n.Contains("edge") || n.Contains("firefox") ||
                n.Contains("输入法") || n.Contains("office") || n.Contains("wps") || n.Contains("steam") ||
                n.Contains("迅雷") || n.Contains("音乐") || n.Contains("视频") || n.Contains("播放器"))
            {
                desc = "这是常用软件（通讯 / 浏览器 / 办公 / 娱乐类），按自己的使用习惯决定。";
                advice = "按需卸载：不用了可以卸载，需要时官网可重新安装。";
                level = 2;
                return;
            }
            desc = "没有识别出具体用途，建议先点「打开安装目录」确认是什么软件再决定。";
            advice = "不确定时先不要卸载，避免误删系统组件。";
            level = 1;
        }

        InstalledApp Selected()
        {
            if (lv.SelectedItems.Count == 0) { MessageBox.Show("请先选中一个软件。", "提示"); return null; }
            return lv.SelectedItems[0].Tag as InstalledApp;
        }

        void UninstallSelected()
        {
            var a = Selected();
            if (a == null) return;
            string cmd = string.IsNullOrWhiteSpace(a.Uninstall) ? a.QuietUninstall : a.Uninstall;
            string warn = "将彻底卸载「" + a.Name + "」并清除所有残留：\n\n" +
                "· 安装目录、AppData 数据目录\n" +
                "· 注册表项、开机启动项\n" +
                "· 快捷方式、指向该目录的服务和计划任务\n\n" +
                (string.IsNullOrWhiteSpace(cmd)
                    ? "该软件没有登记卸载程序，将直接强制删除残留。"
                    : "会先弹出软件自带卸载程序，完成后自动清理残留。") +
                "\n\n此操作不可撤销，是否继续？";
            var ans = MessageBox.Show(warn, "深度卸载确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans != DialogResult.Yes) return;

            btnUninstall.Enabled = false; btnForce.Enabled = false; btnRefresh.Enabled = false;
            btnUninstall.Text = "正在卸载…";
            lblAdvice.Text = "正在执行深度卸载，请在弹出的卸载程序里完成操作…";
            lblAdvice.ForeColor = Color.FromArgb(251, 191, 36);

            var th = new Thread(delegate ()
            {
                string result;
                try
                {
                    if (!string.IsNullOrWhiteSpace(cmd))
                    {
                        string launchErr;
                        var proc = CmUtils.StartExternalCommandProcess(cmd, Environment.GetFolderPath(Environment.SpecialFolder.System), out launchErr);
                        if (launchErr != null && proc == null) result = "调用卸载程序失败: " + launchErr;
                        else if (proc != null)
                        {
                            try { proc.WaitForExit(300000); } catch { }
                            try { if (!proc.HasExited) proc.Kill(); } catch { }
                            var rep = DeepCleaner.Clean(a, true);
                            result = DeepCleaner.Summarize(a, rep);
                        }
                        else result = "无法启动卸载程序";
                    }
                    else
                    {
                        var rep = DeepCleaner.Clean(a, true);
                        result = DeepCleaner.Summarize(a, rep);
                    }
                }
                catch (Exception ex) { result = "深度卸载出错: " + ex.Message; }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        btnUninstall.Enabled = true; btnForce.Enabled = true; btnRefresh.Enabled = true;
                        btnUninstall.Text = "深度卸载（清残留）";
                        MessageBox.Show(result, "深度卸载完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadApps();
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }


        void ForceDeleteSelected()
        {
            var a = Selected();
            if (a == null) return;
            var ans = MessageBox.Show("彻底删除「" + a.Name + "」的所有文件和残留？\n\n" +
                "会删除：安装目录、AppData 数据、注册表、快捷方式、开机启动、服务、计划任务。" +
                "\n\n不调用软件自带卸载程序，直接清理，此操作不可撤销。", "强制删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ans != DialogResult.Yes) return;
            Cursor = Cursors.WaitCursor;
            btnUninstall.Enabled = false; btnForce.Enabled = false; btnRefresh.Enabled = false;
            try
            {
                var rep = DeepCleaner.Clean(a, true);
                MessageBox.Show(DeepCleaner.Summarize(a, rep), "强制删除完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("删除失败: " + ex.Message, "失败"); }
            finally
            {
                Cursor = Cursors.Default;
                btnUninstall.Enabled = true; btnForce.Enabled = true; btnRefresh.Enabled = true;
                LoadApps();
            }
        }


        void OpenSelectedDir()
        {
            var a = Selected();
            if (a == null) return;
            string dir = a.Location;
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                MessageBox.Show("没有可用的安装目录。", "提示");
                return;
            }
            try { Process.Start("explorer.exe", "\"" + dir + "\""); } catch { }
        }
    }

    // ================= 硬件扫描引擎 =================
    public class ScanData
    {
        public string Report = "";
        public MachineInfo Machine;
        public string DiskModel = "";
        public double DiskGB;
        public bool HasBattery;
        public int BatteryPct;
        public string NetIp = "";
        public string NetAdapter = "";
    }

    public static class HardwareScan
    {
        public static ScanData Data;
        public static volatile bool Done;
        public static volatile int Percent;
        public static volatile string Stage = "准备中";
        static readonly object Sync = new object();
        static volatile bool running;

        public static void Report(int pct, string stage)
        {
            Percent = pct;
            Stage = stage;
        }

        public static ScanData Rescan()
        {
            lock (Sync)
            {
                Data = new ScanData();
                string rep = RunCore(null);
                Data.Report = rep;
                try { Data.Machine = MainForm.QueryMachinePublic(); } catch { }
                Done = true;
                Percent = 100;
                Stage = "扫描完成";
                return Data;
            }
        }

        public static ScanData Run(Action<int, string> progress)
        {
            // 已扫描过：直接返回缓存
            if (Done && Data != null)
            {
                if (progress != null) { progress(100, "扫描完成"); }
                return Data;
            }
            lock (Sync)
            {
                if (Done && Data != null) return Data;
                running = true;
                try
                {
                    Data = new ScanData();
                    string report = RunCore(progress);
                    Data.Report = report;
                    try { Data.Machine = MainForm.QueryMachinePublic(); } catch { }
                    Done = true;
                    Percent = 100;
                    Stage = "扫描完成";
                }
                finally { running = false; }
            }
            return Data;
        }

        internal static string Line(string k, string v) { return k + ": " + v + Environment.NewLine; }
        internal static string H(string title) { return Environment.NewLine + "===== " + title + " =====" + Environment.NewLine; }

        static string RunCore(Action<int, string> progress)
        {
            Stage = "准备中"; Percent = 0;
            var sb = new StringBuilder();
            sb.AppendLine("PC 清理与优化助手 · 硬件与系统扫描报告");
            sb.AppendLine("扫描时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("计算机名: " + Environment.MachineName + "    用户: " + Environment.UserName);

            // ---- 操作系统 ----
            Report(6, "正在读取操作系统");
            sb.Append(H("操作系统"));
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem").Get())
                {
                    sb.Append(Line("版本", Convert.ToString(o["Caption"])));
                    sb.Append(Line("版本号", Convert.ToString(o["Version"]) + " (Build " + Convert.ToString(o["BuildNumber"]) + ")"));
                    sb.Append(Line("架构", Convert.ToString(o["OSArchitecture"])));
                    try
                    {
                        var inst = ManagementDateTimeConverter.ToDateTime(Convert.ToString(o["InstallDate"]));
                        var boot = ManagementDateTimeConverter.ToDateTime(Convert.ToString(o["LastBootUpTime"]));
                        sb.Append(Line("安装日期", inst.ToString("yyyy-MM-dd")));
                        sb.Append(Line("开机时间", boot.ToString("yyyy-MM-dd HH:mm") + "（已运行 " + ((DateTime.Now - boot).TotalHours).ToString("0.0") + " 小时）"));
                    }
                    catch { }
                    break;
                }
            }
            catch (Exception ex) { sb.AppendLine("读取失败: " + ex.Message); }
            try
            {
                using (var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\SecureBoot\State"))
                {
                    if (k != null)
                    {
                        var v = k.GetValue("UEFISecureBootEnabled");
                        sb.Append(Line("安全启动", (v != null && Convert.ToInt32(v) == 1) ? "已开启" : "已关闭"));
                    }
                }
            }
            catch { }
            sb.AppendLine("BIOS 模式: " + (Directory.Exists(@"C:\Windows\Boot\EFI") ? "UEFI" : "传统/未知"));
            sb.AppendLine("逻辑处理器: " + Environment.ProcessorCount);

            // ---- 处理器 ----
            Report(22, "正在识别处理器");
            sb.Append(H("处理器"));
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_Processor").Get())
                {
                    sb.Append(Line("型号", Convert.ToString(o["Name"]).Trim()));
                    sb.Append(Line("物理核心", Convert.ToString(o["NumberOfCores"])));
                    sb.Append(Line("逻辑线程", Convert.ToString(o["NumberOfLogicalProcessors"])));
                    sb.Append(Line("最大频率", Convert.ToString(o["MaxClockSpeed"]) + " MHz"));
                    sb.Append(Line("当前频率", Convert.ToString(o["CurrentClockSpeed"]) + " MHz"));
                    sb.Append(Line("插槽", Convert.ToString(o["SocketDesignation"])));
                    sb.Append(Line("缓存 L2/L3", Convert.ToString(o["L2CacheSize"]) + " KB / " + Convert.ToString(o["L3CacheSize"]) + " KB"));
                    break;
                }
            }
            catch (Exception ex) { sb.AppendLine("读取失败: " + ex.Message); }

            // ---- 内存 ----
            Report(36, "正在检查内存条");
            sb.Append(H("内存"));
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem").Get())
                {
                    sb.Append(Line("物理内存总量", Math.Round(Convert.ToDouble(o["TotalPhysicalMemory"]) / 1073741824.0, 1) + " GB"));
                    break;
                }
            }
            catch { }
            try
            {
                int idx = 0;
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMemory").Get())
                {
                    idx++;
                    double gb = Convert.ToDouble(o["Capacity"]) / 1073741824.0;
                    sb.AppendLine("  内存条 " + idx + ": " + gb.ToString("0.#") + " GB  " +
                        Convert.ToString(o["Speed"]) + " MHz  " + Convert.ToString(o["Manufacturer"]).Trim() +
                        "  " + Convert.ToString(o["PartNumber"]).Trim() + "  [" + Convert.ToString(o["DeviceLocator"]) + "]");
                }
                if (idx == 0) sb.AppendLine("  未读取到内存条信息");
            }
            catch (Exception ex) { sb.AppendLine("读取失败: " + ex.Message); }

            // ---- 显卡 ----
            Report(50, "正在读取显卡");
            sb.Append(H("显卡"));
            try
            {
                int gi = 0;
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_VideoController").Get())
                {
                    string n = Convert.ToString(o["Name"]);
                    if (n.IndexOf("Basic", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    gi++;
                    sb.AppendLine("  显卡 " + gi + ": " + n);
                    try
                    {
                        long ram = Convert.ToInt64(o["AdapterRAM"]);
                        if (ram > 0) sb.AppendLine("    显存: " + (ram / 1073741824.0).ToString("0.0") + " GB");
                    }
                    catch { }
                    sb.AppendLine("    驱动版本: " + Convert.ToString(o["DriverVersion"]));
                    try
                    {
                        sb.AppendLine("    当前分辨率: " + Convert.ToString(o["CurrentHorizontalResolution"]) + " x " + Convert.ToString(o["CurrentVerticalResolution"]) +
                            "  " + Convert.ToString(o["CurrentRefreshRate"]) + " Hz");
                    }
                    catch { }
                }
            }
            catch (Exception ex) { sb.AppendLine("读取失败: " + ex.Message); }

            // ---- 磁盘 ----
            Report(64, "正在扫描磁盘");
            sb.Append(H("磁盘"));
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive").Get())
                {
                    double gb = 0;
                    try { gb = Convert.ToDouble(o["Size"]) / 1073741824.0; } catch { }
                    if (Data.DiskModel.Length == 0)
                    {
                        Data.DiskModel = Convert.ToString(o["Model"]).Trim();
                        Data.DiskGB = gb;
                    }
                    sb.AppendLine("  物理磁盘: " + Convert.ToString(o["Model"]).Trim());
                    sb.AppendLine("    容量: " + gb.ToString("0.0") + " GB   接口: " + Convert.ToString(o["InterfaceType"]) + "   介质: " + Convert.ToString(o["MediaType"]));
                }
            }
            catch (Exception ex) { sb.AppendLine("读取失败: " + ex.Message); }
            try
            {
                foreach (var d in DriveInfo.GetDrives())
                {
                    if (d.DriveType != DriveType.Fixed) continue;
                    sb.AppendLine("  分区 " + d.Name + "  总容量 " + (d.TotalSize / 1073741824.0).ToString("0.0") + " GB   可用 " +
                        (d.AvailableFreeSpace / 1073741824.0).ToString("0.0") + " GB   格式 " + d.DriveFormat);
                }
            }
            catch { }

            // ---- 主板 / BIOS ----
            Report(76, "正在读取主板与 BIOS");
            sb.Append(H("主板与 BIOS"));
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard").Get())
                {
                    sb.Append(Line("主板厂商", Convert.ToString(o["Manufacturer"])));
                    sb.Append(Line("主板型号", Convert.ToString(o["Product"])));
                    sb.Append(Line("主板序列号", Convert.ToString(o["SerialNumber"])));
                    break;
                }
            }
            catch { }
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_BIOS").Get())
                {
                    sb.Append(Line("BIOS 厂商", Convert.ToString(o["Manufacturer"])));
                    sb.Append(Line("BIOS 版本", Convert.ToString(o["SMBIOSBIOSVersion"])));
                    try
                    {
                        var dt = ManagementDateTimeConverter.ToDateTime(Convert.ToString(o["ReleaseDate"]));
                        sb.Append(Line("BIOS 日期", dt.ToString("yyyy-MM-dd")));
                    }
                    catch { }
                    break;
                }
            }
            catch { }
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystemProduct").Get())
                {
                    sb.Append(Line("整机厂商/型号", Convert.ToString(o["Vendor"]) + " / " + Convert.ToString(o["Name"])));
                    break;
                }
            }
            catch { }

            // ---- 网络 ----
            Report(88, "正在检查网络");
            sb.Append(H("网络"));
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = TRUE").Get())
                {
                    string[] ips = (string[])o["IPAddress"];
                    Data.NetAdapter = Convert.ToString(o["Description"]);
                    if (ips != null && ips.Length > 0) Data.NetIp = ips[0];
                    sb.AppendLine("  网卡: " + Data.NetAdapter);
                    sb.AppendLine("    MAC: " + Convert.ToString(o["MACAddress"]));
                    if (ips != null) sb.AppendLine("    IP: " + string.Join(", ", ips));
                }
            }
            catch (Exception ex) { sb.AppendLine("读取失败: " + ex.Message); }

            // ---- 电池 ----
            Report(95, "正在检测电池");
            sb.Append(H("电池"));
            bool hasBat = false;
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher("SELECT * FROM Win32_Battery").Get())
                {
                    hasBat = true;
                    Data.HasBattery = true;
                    try { Data.BatteryPct = Convert.ToInt32(o["EstimatedChargeRemaining"]); } catch { }
                    sb.AppendLine("  剩余电量: " + Convert.ToString(o["EstimatedChargeRemaining"]) + "%");
                    sb.AppendLine("  状态: " + Convert.ToString(o["Status"]));
                }
            }
            catch { }
            if (!hasBat) sb.AppendLine("  未检测到电池（台式机）");

            sb.AppendLine();
            sb.AppendLine("扫描完成。");
            Report(100, "扫描完成");
            return sb.ToString();
        }

    }

    // ================= 硬件自动扫描 =================
    public class ScanForm : Form
    {
        readonly RichTextBox rtb;
        readonly Label lblStatus;
        readonly ProgressBar pbar;
        readonly Label lblDisk;
        readonly Button btnSave, btnCopy, btnClose;
        string report = "";
        bool scanning = true;

        public ScanForm()
        {
            Text = "硬件与系统自动扫描";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(820, 600);
            BackColor = Color.FromArgb(18, 24, 40);
            ForeColor = Color.FromArgb(229, 231, 235);
            Font = new Font("Microsoft YaHei UI", 9);

            var lblTitle = new Label();
            lblTitle.Text = "硬件与系统自动扫描";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(18, 14);
            Controls.Add(lblTitle);

            lblStatus = new Label();
            lblStatus.Text = "正在扫描…";
            lblStatus.ForeColor = Color.FromArgb(147, 197, 253);
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 52);
            Controls.Add(lblStatus);

            pbar = new ProgressBar();
            pbar.Location = new Point(20, 76);
            pbar.Size = new Size(780, 12);
            pbar.Style = ProgressBarStyle.Continuous;
            Controls.Add(pbar);

            rtb = new RichTextBox();
            rtb.Location = new Point(20, 100);
            rtb.Size = new Size(780, 420);
            rtb.ReadOnly = true;
            rtb.BackColor = Color.FromArgb(28, 36, 54);
            rtb.ForeColor = Color.FromArgb(229, 231, 235);
            rtb.BorderStyle = BorderStyle.None;
            rtb.Font = new Font("Consolas", 10);
            rtb.WordWrap = true;
            Controls.Add(rtb);

            btnSave = new Button();
            btnSave.Text = "保存报告到桌面";
            btnSave.Location = new Point(20, 536);
            btnSave.Size = new Size(150, 34);
            btnSave.BackColor = Color.FromArgb(59, 130, 246);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Enabled = false;
            btnSave.Click += (a, b) => SaveReport();
            Controls.Add(btnSave);

            btnCopy = new Button();
            btnCopy.Text = "复制全部";
            btnCopy.Location = new Point(184, 536);
            btnCopy.Size = new Size(110, 34);
            btnCopy.BackColor = Color.FromArgb(71, 85, 105);
            btnCopy.ForeColor = Color.White;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Enabled = false;
            btnCopy.Click += (a, b) => { try { if (rtb.Text.Length > 0) Clipboard.SetText(rtb.Text); } catch { } };
            Controls.Add(btnCopy);

            btnClose = new Button();
            btnClose.Text = "关闭";
            btnClose.Location = new Point(690, 536);
            btnClose.Size = new Size(110, 34);
            btnClose.BackColor = Color.FromArgb(71, 85, 105);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Click += (a, b) => { if (!scanning) Close(); };
            Controls.Add(btnClose);

            Shown += (a, b) => StartScan();
        }

        void SetStatus(string t, int pct)
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired) BeginInvoke(new Action(delegate { SetStatus(t, pct); }));
                else { lblStatus.Text = t; pbar.Value = Math.Max(0, Math.Min(100, pct)); }
            }
            catch { }
        }

        void StartScan()
        {
            var th = new Thread(delegate ()
            {
                var r = new StringBuilder();
                try { r.Append(ScanAll()); }
                catch (Exception ex) { r.AppendLine("扫描出错: " + ex.Message); }
                report = r.ToString();
                if (IsDisposed) return;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        scanning = false;
                        rtb.Text = report;
                        lblStatus.Text = "扫描完成（可保存或复制）";
                        pbar.Value = 100;
                        btnSave.Enabled = true;
                        btnCopy.Enabled = true;
                        btnClose.Enabled = true;
                    }));
                }
                catch { }
            });
            th.IsBackground = true;
            th.Start();
        }

        void SaveReport()
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    "硬件扫描_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
                File.WriteAllText(path, report, Encoding.UTF8);
                MessageBox.Show("报告已保存到桌面:\n" + path, "完成");
            }
            catch (Exception ex) { MessageBox.Show("保存失败: " + ex.Message, "错误"); }
        }

        static string Line(string k, string v) { return k + ": " + v + Environment.NewLine; }

        static string H(string title)
        {
            return Environment.NewLine + "===== " + title + " =====" + Environment.NewLine;
        }

        public static string ScanAll() { return HardwareScan.Run(null).Report; }
    }

    // 简单 WAV 播放器（嵌入资源）
    public class SoundPlayerSimple
    {
        readonly System.Media.SoundPlayer player = new System.Media.SoundPlayer();
        byte[][] wavs = new byte[5][];

        public void Load(byte[] sfx, byte[] l1, byte[] l2, byte[] l3, byte[] l4)
        {
            wavs[0] = sfx; wavs[1] = l1; wavs[2] = l2; wavs[3] = l3; wavs[4] = l4;
        }

        public double PlayRes(int idx)
        {
            try
            {
                if (idx < 0 || idx >= wavs.Length || wavs[idx] == null) return 0;
                var ms = new MemoryStream(wavs[idx]);
                player.Stream = ms;
                player.Play();
                return WavDuration(wavs[idx]);
            }
            catch { return 0; }
        }

        public void PlaySfx() { try { PlayRes(0); } catch { } }
        public void Stop() { try { player.Stop(); } catch { } }

        static double WavDuration(byte[] b)
        {
            try
            {
                int rate = BitConverter.ToInt32(b, 24);
                int channels = BitConverter.ToInt16(b, 22);
                int bits = BitConverter.ToInt16(b, 34);
                int dataLen = b.Length - 44;
                int bytesPerSec = rate * channels * bits / 8;
                if (bytesPerSec <= 0) return 2.5;
                return (double)dataLen / bytesPerSec;
            }
            catch { return 2.5; }
        }
    }



    // ================= 深度卸载引擎（清掉所有残留，不依赖 cmd / PowerShell） =================
    public class DeepReport
    {
        public readonly List<string> Removed = new List<string>();
        public readonly List<string> Failed = new List<string>();
        public readonly List<string> PendingReboot = new List<string>();
        public long Freed;
        public int RegistryCount, ShortcutCount, ServiceCount, TaskCount, ProcessCount;
    }

    public static class DeepCleaner
    {
        [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr OpenSCManager(string machineName, string databaseName, uint access);
        [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr OpenService(IntPtr scm, string serviceName, uint access);
        [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        static extern bool DeleteService(IntPtr service);
        [System.Runtime.InteropServices.DllImport("advapi32.dll", SetLastError = true)]
        static extern bool CloseServiceHandle(IntPtr handle);

        const uint SC_MANAGER_CONNECT = 0x0001;
        const uint DELETE_ACCESS = 0x00010000;

        static string Norm(string p)
        {
            try
            {
                if (string.IsNullOrEmpty(p)) return "";
                return Path.GetFullPath(p).TrimEnd('\\').ToLowerInvariant();
            }
            catch { return ""; }
        }

        static bool IsProtected(string path)
        {
            string n = Norm(path);
            if (n.Length < 12) return true;
            if (n.Split('\\').Length < 4) return true; // 只删至少 3 层深的目录
            string[] roots = {
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                Environment.GetEnvironmentVariable("ProgramData"),
                Environment.GetEnvironmentVariable("LOCALAPPDATA"),
                Environment.GetEnvironmentVariable("APPDATA"),
                @"C:\Users", @"C:\Program Files", @"C:\Program Files (x86)"
            };
            foreach (var r in roots)
            {
                if (string.IsNullOrEmpty(r)) continue;
                string nr = Norm(r);
                if (nr.Length > 0 && (n == nr || n.StartsWith(nr + "\\") == false && nr.StartsWith(n + "\\"))) return true;
                if (nr.Length > 0 && n == nr) return true;
            }
            if (n.StartsWith(@"c:\\windows")) return true;
            if (n == @"c:\users") return true;
            return false;
        }

        static long DirSizeSafe(string dir)
        {
            long total = 0;
            try
            {
                foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
                    try { total += new FileInfo(f).Length; } catch { }
            }
            catch { }
            return total;
        }

        static List<string> Tokens(InstalledApp a)
        {
            var list = new List<string>();
            string name = (a.Name ?? "").ToLowerInvariant();
            // 去掉版本号/括号/版权符号
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*[-–—]\s*\d[\d\.]*.*$", "");
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*\(.*?\)", "");
            name = name.Replace("™", "").Replace("®", "").Replace("（", " ").Replace("）", " ").Replace("：", " ").Trim();
            foreach (var part in name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (part.Length >= 4 && !"microsoft windows application".Contains(part)) list.Add(part);
            }
            if (list.Count == 0 && name.Trim().Length >= 3) list.Add(name.Trim());
            return list;
        }

        public static List<string> CandidateDirs(InstalledApp a)
        {
            var dirs = new List<string>();
            var tokens = Tokens(a);
            // 1) 注册表登记的安装目录
            if (!string.IsNullOrEmpty(a.Location))
            {
                string loc = a.Location.Trim().Trim('"').TrimEnd('\\');
                if (Directory.Exists(loc)) dirs.Add(loc);
            }
            // 2) AppData / ProgramData 下的同名目录
            string[] parents = {
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetEnvironmentVariable("ProgramData"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp")
            };
            foreach (var parent in parents)
            {
                if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent)) continue;
                try
                {
                    foreach (var d in Directory.GetDirectories(parent))
                    {
                        string leaf = Path.GetFileName(d).ToLowerInvariant();
                        if (leaf.Length < 3) continue;
                        foreach (var t in tokens)
                        {
                            if (t.Length >= 3 && (leaf.Contains(t) || t.Contains(leaf)))
                            {
                                if (!dirs.Contains(d)) dirs.Add(d);
                                break;
                            }
                        }
                    }
                }
                catch { }
            }
            return dirs;
        }

        static void KillProcessesIn(IEnumerable<string> dirs, DeepReport rep)
        {
            var normDirs = new List<string>();
            foreach (var d in dirs) { string n = Norm(d); if (n.Length > 0) normDirs.Add(n); }
            if (normDirs.Count == 0) return;
            foreach (var pr in Process.GetProcesses())
            {
                try
                {
                    string exe = pr.MainModule.FileName;
                    string ne = Norm(exe);
                    foreach (var d in normDirs)
                    {
                        if (ne.StartsWith(d + "\\"))
                        {
                            try { pr.Kill(); pr.WaitForExit(3000); rep.ProcessCount++; } catch { }
                            break;
                        }
                    }
                }
                catch { }
            }
        }

        static void RemoveShortcuts(InstalledApp a, DeepReport rep)
        {
            var tokens = Tokens(a);
            string full = (a.Name ?? "").ToLowerInvariant();
            var roots = new List<string>();
            try
            {
                roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs"));
                roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs"));
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
            }
            catch { }
            foreach (var root in roots)
            {
                if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) continue;
                try
                {
                    var files = Directory.GetFiles(root, "*.*", SearchOption.AllDirectories);
                    // 先清空空目录
                    foreach (var f in files)
                    {
                        string ext = Path.GetExtension(f).ToLowerInvariant();
                        if (ext != ".lnk" && ext != ".url") continue;
                        string leaf = Path.GetFileNameWithoutExtension(f).ToLowerInvariant();
                        bool match = leaf == full;
                        if (!match)
                            foreach (var t in tokens) { if (t.Length >= 3 && leaf.Contains(t)) { match = true; break; } }
                        if (!match) continue;
                        try { File.Delete(f); rep.Removed.Add("快捷方式: " + f); rep.ShortcutCount++; } catch { }
                    }
                    // 清空文件夹（仅当名字匹配时）
                    foreach (var d in Directory.GetDirectories(root))
                    {
                        string leaf = Path.GetFileName(d).ToLowerInvariant();
                        bool match = leaf == full;
                        if (!match) foreach (var t in tokens) { if (t.Length >= 3 && leaf.Contains(t)) { match = true; break; } }
                        if (!match) continue;
                        if (Directory.GetFileSystemEntries(d).Length == 0)
                        {
                            try { Directory.Delete(d, false); rep.Removed.Add("开始菜单目录: " + d); rep.ShortcutCount++; } catch { }
                        }
                    }
                }
                catch { }
            }
        }

        static void RemoveRunEntries(InstalledApp a, DeepReport rep)
        {
            var tokens = Tokens(a);
            var paths = new[] { @"Software\Microsoft\Windows\CurrentVersion\Run", @"Software\Microsoft\Windows\CurrentVersion\RunOnce" };
            var hives = new[] {
                new object[] { "HKCU", Microsoft.Win32.Registry.CurrentUser },
                new object[] { "HKLM", Microsoft.Win32.Registry.LocalMachine }
            };
            foreach (var h in hives)
            {
                foreach (var p2 in paths)
                {
                    try
                    {
                        using (var key = ((Microsoft.Win32.RegistryKey)h[1]).OpenSubKey(p2, true))
                        {
                            if (key == null) continue;
                            foreach (var v in key.GetValueNames())
                            {
                                string data = Convert.ToString(key.GetValue(v, "")).ToLowerInvariant();
                                string vn = v.ToLowerInvariant();
                                bool match = false;
                                foreach (var t in tokens)
                                    if (t.Length >= 3 && (data.Contains(t) || vn.Contains(t))) { match = true; break; }
                                if (!match) continue;
                                try { key.DeleteValue(v, false); rep.Removed.Add("开机启动: " + h[0] + "\\" + p2 + "\\" + v); rep.RegistryCount++; } catch { }
                            }
                        }
                    }
                    catch { }
                }
            }
        }

        static void RemoveUninstallKeys(InstalledApp a, DeepReport rep)
        {
            string full = (a.Name ?? "").ToLowerInvariant();
            var tokens = Tokens(a);
            var views = new[] {
                new object[] { "HKLM64", Microsoft.Win32.RegistryView.Registry64 },
                new object[] { "HKLM32", Microsoft.Win32.RegistryView.Registry32 },
                new object[] { "HKCU", Microsoft.Win32.RegistryView.Default }
            };
            foreach (var v in views)
            {
                try
                {
                    var baseKey = v[0].ToString().StartsWith("HKCU") ? Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.CurrentUser, (Microsoft.Win32.RegistryView)v[1])
                        : Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, (Microsoft.Win32.RegistryView)v[1]);
                    using (baseKey)
                    using (var un = baseKey.OpenSubKey(@"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall", true))
                    {
                        if (un == null) continue;
                        foreach (var sub in un.GetSubKeyNames())
                        {
                            try
                            {
                                using (var k = un.OpenSubKey(sub))
                                {
                                    if (k == null) continue;
                                    string dn = Convert.ToString(k.GetValue("DisplayName", "")).ToLowerInvariant();
                                    bool match = dn == full;
                                    if (!match) foreach (var t in tokens) { if (t.Length >= 3 && dn.Contains(t)) { match = true; break; } }
                                    if (!match) continue;
                                }
                                un.DeleteSubKeyTree(sub, false);
                                rep.Removed.Add("卸载注册项: " + v[0] + @"\\Uninstall\\" + sub);
                                rep.RegistryCount++;
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }
        }

        static void RemoveSoftwareKeys(InstalledApp a, DeepReport rep)
        {
            var tokens = Tokens(a);
            if (tokens.Count == 0) return;
            var views = new[] {
                new object[] { "HKLM64", Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64 },
                new object[] { "HKLM32", Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry32 },
                new object[] { "HKCU", Microsoft.Win32.RegistryHive.CurrentUser, Microsoft.Win32.RegistryView.Default }
            };
            foreach (var v in views)
            {
                try
                {
                    using (var baseKey = Microsoft.Win32.RegistryKey.OpenBaseKey((Microsoft.Win32.RegistryHive)v[1], (Microsoft.Win32.RegistryView)v[2]))
                    using (var software = baseKey.OpenSubKey("Software", true))
                    {
                        if (software == null) continue;
                        foreach (var sub in software.GetSubKeyNames())
                        {
                            if (sub.Equals("Microsoft", StringComparison.OrdinalIgnoreCase) ||
                                sub.Equals("Windows", StringComparison.OrdinalIgnoreCase) ||
                                sub.Equals("Classes", StringComparison.OrdinalIgnoreCase) ||
                                sub.Equals("Policies", StringComparison.OrdinalIgnoreCase)) continue;
                            string sl = sub.ToLowerInvariant();
                            foreach (var t in tokens)
                            {
                                if (t.Length < 3) continue;
                                if (sl == t || sl.Contains(t))
                                {
                                    try { software.DeleteSubKeyTree(sub, false); rep.Removed.Add("注册表: " + v[0] + @"\\Software\\" + sub); rep.RegistryCount++; } catch { }
                                    break;
                                }
                            }
                        }
                    }
                }
                catch { }
            }
        }

        static void RemoveServicesIn(IEnumerable<string> dirs, DeepReport rep)
        {
            var normDirs = new List<string>();
            foreach (var d in dirs) { string n = Norm(d); if (n.Length > 0) normDirs.Add(n); }
            if (normDirs.Count == 0) return;
            try
            {
                using (var services = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services"))
                {
                    if (services == null) return;
                    IntPtr scm = OpenSCManager(null, null, SC_MANAGER_CONNECT);
                    if (scm == IntPtr.Zero) return;
                    try
                    {
                        foreach (var svc in services.GetSubKeyNames())
                        {
                            string image = "";
                            try
                            {
                                using (var k = services.OpenSubKey(svc))
                                    if (k != null) image = Convert.ToString(k.GetValue("ImagePath", "")).Trim('"').ToLowerInvariant();
                            }
                            catch { }
                            if (image.Length == 0) continue;
                            bool match = false;
                            foreach (var d in normDirs)
                                if (image.Contains(d)) { match = true; break; }
                            if (!match) continue;
                            IntPtr h = OpenService(scm, svc, DELETE_ACCESS);
                            if (h == IntPtr.Zero) { rep.Failed.Add("服务删除失败: " + svc); continue; }
                            try
                            {
                                if (DeleteService(h)) { rep.Removed.Add("服务: " + svc); rep.ServiceCount++; }
                                else rep.Failed.Add("服务删除失败: " + svc);
                            }
                            finally { CloseServiceHandle(h); }
                        }
                    }
                    finally { CloseServiceHandle(scm); }
                }
            }
            catch { }
        }

        static void RemoveTasksIn(IEnumerable<string> dirs, DeepReport rep)
        {
            var normDirs = new List<string>();
            foreach (var d in dirs) { string n = Norm(d); if (n.Length > 0) normDirs.Add(n); }
            if (normDirs.Count == 0) return;
            try
            {
                Type t = Type.GetTypeFromProgID("Schedule.Service");
                if (t == null) return;
                object svc = Activator.CreateInstance(t);
                t.InvokeMember("Connect", System.Reflection.BindingFlags.InvokeMethod, null, svc, new object[] { });
                object root = t.InvokeMember("GetFolder", System.Reflection.BindingFlags.InvokeMethod, null, svc, new object[] { "\\" });
                RemoveTasksInFolder(root, "", normDirs, rep, 0);
            }
            catch { }
        }

        static void RemoveTasksInFolder(object folder, string pathPrefix, List<string> normDirs, DeepReport rep, int depth)
        {
            if (folder == null || depth > 4) return;
            try
            {
                object tasks = folder.GetType().InvokeMember("GetTasks", System.Reflection.BindingFlags.InvokeMethod, null, folder, new object[] { 1 });
                int count = Convert.ToInt32(tasks.GetType().InvokeMember("Count", System.Reflection.BindingFlags.GetProperty, null, tasks, null));
                for (int i = 1; i <= count; i++)
                {
                    try
                    {
                        object task = tasks.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, tasks, new object[] { i });
                        object def = task.GetType().InvokeMember("Definition", System.Reflection.BindingFlags.GetProperty, null, task, null);
                        object actions = def.GetType().InvokeMember("Actions", System.Reflection.BindingFlags.GetProperty, null, def, null);
                        int ac = Convert.ToInt32(actions.GetType().InvokeMember("Count", System.Reflection.BindingFlags.GetProperty, null, actions, null));
                        bool match = false;
                        for (int j = 1; j <= ac && !match; j++)
                        {
                            object act = actions.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, actions, new object[] { j });
                            string exec = Convert.ToString(act.GetType().InvokeMember("Exec", System.Reflection.BindingFlags.GetProperty, null, act, null)).ToLowerInvariant();
                            string args = Convert.ToString(act.GetType().InvokeMember("Arguments", System.Reflection.BindingFlags.GetProperty, null, act, null)).ToLowerInvariant();
                            string work = Convert.ToString(act.GetType().InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.GetProperty, null, act, null)).ToLowerInvariant();
                            string all = exec + " " + args + " " + work;
                            foreach (var d in normDirs) if (all.Contains(d)) { match = true; break; }
                        }
                        if (match)
                        {
                            string name = Convert.ToString(task.GetType().InvokeMember("Name", System.Reflection.BindingFlags.GetProperty, null, task, null));
                            try
                            {
                                folder.GetType().InvokeMember("DeleteTask", System.Reflection.BindingFlags.InvokeMethod, null, folder, new object[] { name, 0 });
                                rep.Removed.Add("计划任务: " + pathPrefix + name);
                                rep.TaskCount++;
                            }
                            catch { rep.Failed.Add("计划任务删除失败: " + pathPrefix + name); }
                        }
                    }
                    catch { }
                }
                object folders = folder.GetType().InvokeMember("GetFolders", System.Reflection.BindingFlags.InvokeMethod, null, folder, new object[] { 0 });
                int fc = Convert.ToInt32(folders.GetType().InvokeMember("Count", System.Reflection.BindingFlags.GetProperty, null, folders, null));
                for (int i = 1; i <= fc; i++)
                {
                    object sub = folders.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, folders, new object[] { i });
                    string name = Convert.ToString(sub.GetType().InvokeMember("Name", System.Reflection.BindingFlags.GetProperty, null, sub, null));
                    RemoveTasksInFolder(sub, pathPrefix + name + "\\", normDirs, rep, depth + 1);
                }
            }
            catch { }
        }

        public static DeepReport Clean(InstalledApp a, bool includeRegistry)
        {
            var rep = new DeepReport();
            var dirs = CandidateDirs(a);
            KillProcessesIn(dirs, rep);
            System.Threading.Thread.Sleep(400);

            // 1) 删除目录
            foreach (var d in dirs)
            {
                if (IsProtected(d)) { rep.Failed.Add("跳过受保护目录: " + d); continue; }
                long before = DirSizeSafe(d);
                if (CmUtils.TryDeleteDirectory(d) || !Directory.Exists(d))
                {
                    rep.Freed += before;
                    rep.Removed.Add("目录: " + d + (before > 0 ? "（约 " + (before / 1048576.0).ToString("0.0") + " MB）" : ""));
                }
                else
                {
                    int pending = CmUtils.ScheduleTreeDelete(d);
                    if (pending > 0)
                    {
                        rep.PendingReboot.Add(d + "（已登记重启后删除）");
                        rep.Removed.Add("重启后自动删除: " + d);
                        rep.Freed += before;
                    }
                    else rep.PendingReboot.Add(d + "（已登记重启后删除）");
                }
            }

            // 2) 服务 / 计划任务（指向被删目录的）
            RemoveServicesIn(dirs, rep);
            RemoveTasksIn(dirs, rep);

            // 3) 注册表
            if (includeRegistry)
            {
                RemoveUninstallKeys(a, rep);
                RemoveSoftwareKeys(a, rep);
                RemoveRunEntries(a, rep);
            }

            // 4) 快捷方式
            RemoveShortcuts(a, rep);
            return rep;
        }

        public static string Summarize(InstalledApp a, DeepReport rep)
        {
            var sb = new StringBuilder();
            sb.AppendLine("「" + (a != null ? a.Name : "") + "」深度卸载完成");
            sb.AppendLine("已清理残留 " + rep.Removed.Count + " 项：" + (rep.Freed > 0 ? "释放约 " + (rep.Freed / 1048576.0).ToString("0.0") + " MB" : "无大文件"));
            if (rep.Removed.Count > 0)
            {
                int show = Math.Min(rep.Removed.Count, 18);
                sb.AppendLine();
                for (int i = 0; i < show; i++) sb.AppendLine("· " + rep.Removed[i]);
                if (rep.Removed.Count > show) sb.AppendLine("· … 另有 " + (rep.Removed.Count - show) + " 项已清理");
            }
            if (rep.PendingReboot.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("以下文件被占用，已登记为「重启后自动删除」（重启后不会残留）：");
                int showP = Math.Min(rep.PendingReboot.Count, 6);
                for (int i = 0; i < showP; i++) sb.AppendLine("· " + rep.PendingReboot[i]);
                if (rep.PendingReboot.Count > showP) sb.AppendLine("· … 另有 " + (rep.PendingReboot.Count - showP) + " 项");
                sb.AppendLine("提示：可以直接关闭窗口，重启后这些残留会自动消失，无需手动操作。");
            }
            if (rep.Failed.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("未能清理（可能需要重启后再删）：");
                int showF = Math.Min(rep.Failed.Count, 6);
                for (int i = 0; i < showF; i++) sb.AppendLine("· " + rep.Failed[i]);
                if (rep.Failed.Count > showF) sb.AppendLine("· … 另有 " + (rep.Failed.Count - showF) + " 项");
            }
            return sb.ToString();
        }
    }

    // ================= 软件用途数据库（内置，离线可用） =================
    public static class AppDB
    {
        // 格式：匹配关键字|用途说明|卸载建议|等级(0=不建议卸载 1=谨慎/建议保留 2=按需卸载 3=建议卸载)
        public static readonly string[] Lines =
        {
            // ---- 系统组件 / 运行库 / 驱动（不建议卸载）----
            "prerequisites|开发工具的预备组件（运行时/工具链）|不建议卸载：被开发工具依赖|0",
            "visual c++ 2010 express|Visual C++ 2010 学习版（旧版编程工具）|按需卸载：老开发工具，不用可卸载|2",
            "visual c++|Microsoft Visual C++ 运行库，很多游戏和软件依赖它才能启动|不建议卸载：卸载后部分软件/游戏会报缺少 DLL 无法启动|0",
            "vcredist|Visual C++ 运行库组件，供其它软件调用|不建议卸载：属于系统运行库|0",
            ".net framework|微软 .NET 运行框架，大量软件基于它开发|不建议卸载：卸载后很多软件无法打开|0",
            ".net runtime|.NET 运行时组件，供 .NET 软件运行|不建议卸载：系统组件|0",
            ".net sdk|.NET 开发工具包，编程开发用|不建议卸载：开发/运行 .NET 程序需要|0",
            "webview2|Edge WebView2 运行组件，很多软件用它显示网页界面|不建议卸载：大量软件依赖|0",
            "directx|微软图形接口运行库，游戏必需|不建议卸载：卸载后游戏可能无法运行|0",
            "sql server compact|微软 SQL Server 精简版数据库组件|不建议卸载：属于软件运行依赖|0",
            "gameinput|微软游戏输入组件，手柄/游戏驱动相关|不建议卸载：系统游戏组件|0",
            "application error reporting|微软程序错误报告组件，属于系统组件|不建议卸载：系统自带组件|0",
            "compatibility fix database|Windows 应用程序兼容性数据库|不建议卸载：系统兼容性组件|0",
            "help viewer|微软帮助文档查看器，属于开发工具组件|不建议卸载：Visual Studio 组件|0",
            "windows application compatibility|Windows 兼容性修复组件|不建议卸载：系统组件|0",
            "unity web player|旧版 Unity 网页播放器，早已被淘汰，现在网页不再使用|建议卸载：不影响任何现有软件|3",
            "nvidia|NVIDIA 显卡驱动组件（驱动/控制面板/音频/PhysX 等）|不建议卸载：卸载后可能黑屏、掉驱动、游戏异常|0",
            "amd software|AMD 显卡驱动与控制面板|不建议卸载：显卡驱动，需用官方工具更新|0",
            "intel graphics|Intel 核显驱动组件|不建议卸载：核显驱动|0",
            "realtek|Realtek 声卡/网卡驱动组件|不建议卸载：音频/网络驱动|0",
            "chipset|主板芯片组驱动|不建议卸载：主板驱动组件|0",
            "hp unified io|HP 打印机驱动与扫描组件|建议保留：卸载后打印机可能无法打印/扫描|0",
            "hplj|HP 激光打印机驱动组件|建议保留：打印机驱动，不打印可保留|0",
            "hppl|HP 打印机后台服务|建议保留：打印机相关服务|0",
            "hpstatusalerts|HP 打印机状态提醒组件|建议保留：打印机耗材提醒|0",
            "printer|打印机驱动/管理软件|建议保留：卸载后打印机可能无法使用|0",

            // ---- 开发 / 运行环境 ----
            "python|Python 编程语言运行环境，用于运行 Python 程序/脚本|谨慎卸载：有脚本或工具依赖它时不要卸载|1",
            "java|Java 运行环境（JRE/JDK），用于运行 Java 程序|谨慎卸载：部分软件依赖 Java|1",
            "node.js|Node.js 运行环境，前端开发和命令行工具用|谨慎卸载：有项目或工具依赖时不要卸载|1",
            "git|Git 版本控制工具，程序员管理代码用|按需卸载：不做开发可卸载|2",
            "visual studio|Visual Studio 开发工具，用于写代码/开发软件|按需卸载：不做开发可卸载（体积较大）|2",
            "unity|Unity 游戏引擎，用于开发游戏|按需卸载：不做游戏开发可卸载|2",
            "blender|Blender 免费开源 3D 建模/渲染/动画软件，用来做模型、动画和游戏资产|按需卸载：工程 .blend 文件会保留，重装可继续用|2",
            "deepseek|DeepSeek AI 助手客户端，用于 AI 对话和编程辅助|按需卸载：确认不再使用可卸载|2",

            // ---- 安全软件（谨慎）----
            "defender|Windows 自带安全防护，负责实时查杀病毒|不建议卸载：系统安全核心组件|0",
            "火绒|火绒安全软件，轻量杀毒防护|谨慎卸载：卸载后失去实时防护|1",
            "360安全卫士|360 安全卫士，综合安全/清理软件|谨慎卸载：建议先换其它安全软件再卸载|1",
            "360|360 系列安全软件|谨慎卸载：卸载后失去对应防护功能|1",
            "kaspersky|卡巴斯基杀毒软件|谨慎卸载：卸载后失去实时防护|1",
            "norton|诺顿杀毒软件|谨慎卸载：卸载后失去实时防护|1",
            "mcafee|迈克菲杀毒软件|谨慎卸载：卸载后失去实时防护|1",

            // ---- 厂商控制中心 / 性能工具（建议保留）----
            "omen|惠普 OMEN 控制中心，调节风扇/性能模式/灯效|建议保留：卸载后无法调性能模式和风扇|1",
            "vantage|联想电脑管家/控制中心|建议保留：负责性能模式和驱动更新|1",
            "armoury|华硕奥创控制中心，调风扇/灯效/性能|建议保留：卸载后无法调节相关设置|1",
            "msi center|微星控制中心|建议保留：性能/风扇/灯效设置|1",
            "nitrosense|宏碁掠夺者控制中心|建议保留：风扇和性能设置|1",
            "predator|宏碁掠夺者控制中心|建议保留：风扇和性能设置|1",
            "legion|联想拯救者控制中心|建议保留：性能/风扇设置|1",
            "command center|厂商电脑控制中心（性能/风扇/灯效）|建议保留：与硬件调节相关|1",
            "机械革命|机械革命控制中心，调性能模式和风扇|建议保留：卸载后无法调风扇/性能模式|1",
            "control center|厂商控制中心（性能/风扇/灯效）|建议保留：硬件调节工具|1",
            "e-hub|键盘/鼠标外设驱动与灯效设置工具|建议保留：卸载后可能无法调灯效/宏|1",
            "eweadn|外设（键盘/鼠标）驱动工具|建议保留：外设设置相关|1",
            "wallpaper engine|Steam 动态壁纸软件，让桌面播放动态壁纸|按需卸载：不想要动态壁纸可卸载|2",

            // ---- 游戏平台 / 加速器 ----
            "steam|Steam 游戏平台客户端，用来买/下载/启动游戏|按需卸载：不玩 Steam 游戏可卸载，游戏可重新下载|2",
            "epic games|Epic 游戏平台客户端|按需卸载：游戏存档在云端|2",
            "ea app|EA 游戏平台客户端|按需卸载：不玩 EA 游戏可卸载|2",
            "ubisoft|育碧游戏平台客户端|按需卸载：不玩育碧游戏可卸载|2",
            "battle.net|暴雪战网游戏平台|按需卸载：不玩暴雪游戏可卸载|2",
            "wegame|腾讯 WeGame 游戏平台|按需卸载：不玩对应游戏可卸载|2",
            "uu加速器|网易 UU 游戏加速器，降低游戏延迟|按需卸载：不玩外服/联机游戏可卸载|2",
            "迅游|迅游游戏加速器|按需卸载：不加速时可卸载|2",
            "雷神加速器|雷神游戏加速器|按需卸载：不加速时可卸载|2",
            "游戏加加|游戏加加，显示游戏帧数/性能监控|按需卸载：不做游戏监控可卸载|2",

            // ---- 常用软件（按需）----
            "微信|微信电脑版，即时通讯/办公沟通软件|按需卸载：聊天记录在服务器，可重新登录恢复|2",
            "wechat|微信电脑版|按需卸载：可重新安装登录|2",
            "企业微信|企业微信，办公沟通软件|按需卸载：公司要求时再装回|2",
            "钉钉|钉钉，办公沟通/审批软件|按需卸载：公司要求时再装回|2",
            "飞书|飞书，办公协作软件|按需卸载：团队协作软件，按需保留|2",
            "tim|TIM，QQ 办公版即时通讯软件|按需卸载：不用可卸载|2",
            "qq|腾讯 QQ，即时通讯软件|按需卸载：聊天记录在服务器端|2",
            "tencent|腾讯系软件（QQ/微信/游戏等）|按需卸载：确认具体用途再决定|2",
            "百度网盘|百度网盘客户端，用于云存储/下载文件|按需卸载：需要存文件时再装回|2",
            "阿里云盘|阿里云盘客户端|按需卸载：不存文件可卸载|2",
            "夸克网盘|夸克网盘客户端|按需卸载：不存文件可卸载|2",
            "迅雷|迅雷下载工具|按需卸载：不下载大文件可卸载|2",
            "idm|Internet Download Manager 下载工具|按需卸载：不下载可卸载|2",
            "酷狗|酷狗音乐客户端|按需卸载：可用网页版替代|2",
            "网易云音乐|网易云音乐客户端|按需卸载：可用网页版替代|2",
            "qq音乐|QQ 音乐客户端|按需卸载：可用网页版替代|2",
            "哔哩哔哩|哔哩哔哩客户端|按需卸载：可用网页版替代|2",
            "抖音|抖音电脑版客户端|按需卸载：可用网页版替代|2",
            "腾讯视频|腾讯视频客户端|按需卸载：可用网页版替代|2",
            "爱奇艺|爱奇艺客户端|按需卸载：可用网页版替代|2",
            "优酷|优酷客户端|按需卸载：可用网页版替代|2",
            "剪映|剪映视频剪辑软件|按需卸载：工程草稿在本地，先备份再卸载|2",
            "obs|OBS 直播/录屏软件|按需卸载：不做直播录制可卸载|2",
            "potplayer|PotPlayer 视频播放器|按需卸载：可用系统播放器替代|2",
            "vlc|VLC 视频播放器|按需卸载：可用系统播放器替代|2",
            "格式工厂|格式工厂，音视频格式转换工具|按需卸载：不需转换格式可卸载|2",
            "7-zip|7-Zip 免费压缩解压软件|建议保留：解压常用，体积小|1",
            "winrar|WinRAR 压缩解压软件|建议保留：解压常用；不常用可换 7-Zip|1",
            "bandizip|Bandizip 压缩解压软件|按需卸载：可用 7-Zip 替代|2",
            "everything|Everything 文件搜索工具，秒搜全盘文件|建议保留：体积小、效率高|1",
            "wps|WPS Office 办公软件（文字/表格/演示）|按需卸载：需要办公时再装回|2",
            "office|Microsoft Office 办公套件|按需卸载：办公必需，不用可卸载|2",
            "adobe|Adobe 系列设计软件（PS/PR/AI 等）|按需卸载：先备份工程文件再卸载|2",
            "photoshop|Adobe Photoshop 图像处理软件|按需卸载：先备份 PSD 文件|2",
            "premiere|Adobe Premiere 视频剪辑软件|按需卸载：先备份工程文件|2",
            "illustrator|Adobe Illustrator 矢量绘图软件|按需卸载：先备份 AI 文件|2",
            "autocad|AutoCAD 制图软件|按需卸载：先备份图纸文件|2",
            "chrome|Google Chrome 浏览器|按需卸载：注意系统里很多程序依赖它，用 Edge 也可替代|1",
            "firefox|Firefox 浏览器|按需卸载：可用 Edge/Chrome 替代|2",
            "microsoft edge|微软 Edge 浏览器（Windows 自带）|谨慎卸载：与系统集成较深，卸载可能影响系统组件|1",
            "搜狗输入法|搜狗输入法|按需卸载：可换用系统输入法|2",
            "qq输入法|QQ 输入法|按需卸载：可换用系统输入法|2",
            "输入法|中文输入法软件|按需卸载：确认已装其它输入法再卸载|2",
            "todesk|ToDesk 远程控制软件|按需卸载：不远程控制电脑可卸载|2",
            "向日葵|向日葵远程控制软件|按需卸载：不远程控制电脑可卸载|2",
            "anydesk|AnyDesk 远程控制软件|按需卸载：不远程控制电脑可卸载|2",
            "teamviewer|TeamViewer 远程控制软件|按需卸载：不远程控制电脑可卸载|2",
            "腾讯会议|腾讯会议，视频会议软件|按需卸载：开会时再装回|2",
            "zoom|Zoom 视频会议软件|按需卸载：开会时再装回|2",
            "钉钉会议|钉钉会议组件|按需卸载：随钉钉一起使用|2",
            "鲁大师|鲁大师硬件检测/清理软件|建议卸载：广告较多，功能可用系统自带替代|3",
            "驱动精灵|驱动精灵，驱动安装工具|建议卸载：常捆绑其它软件，可用厂商官网驱动替代|3",
            "驱动人生|驱动人生，驱动安装工具|建议卸载：常捆绑推广，可用厂商官网驱动替代|3",
            "360驱动大师|360 驱动大师|建议卸载：用厂商官网驱动即可|3",
            "2345|2345 系列软件（浏览器/看图/压缩等），常捆绑安装|建议卸载：广告和推广较多|3",
            "快压|快压压缩软件，常捆绑广告|建议卸载：可用 7-Zip 替代|3",
            "hao123|hao123 导航/主页推广组件|建议卸载：属于推广组件|3",
            "游戏盒子|游戏盒子类推广软件|建议卸载：多数带广告/捆绑|3",
            "手游模拟器|安卓模拟器（在电脑上玩手游）|按需卸载：不玩手游可卸载|2",
            "mumu|网易 MuMu 模拟器|按需卸载：不玩手游可卸载|2",
            "雷电模拟器|雷电模拟器|按需卸载：不玩手游可卸载|2",
            "夜神模拟器|夜神模拟器|按需卸载：不玩手游可卸载|2",
            "bluestacks|BlueStacks 安卓模拟器|按需卸载：不玩手游可卸载|2",
        };

        public static void Lookup(string name, string publisher, string location, out string desc, out string advice, out int level)
        {
            string n = ((name ?? "") + " " + (publisher ?? "")).ToLowerInvariant();
            string loc = (location ?? "").ToLowerInvariant();
            foreach (var line in Lines)
            {
                int a = line.IndexOf('|');
                if (a <= 0) continue;
                int b = line.IndexOf('|', a + 1);
                if (b <= 0) continue;
                int c = line.IndexOf('|', b + 1);
                if (c <= 0) continue;
                string key = line.Substring(0, a);
                if (n.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    desc = line.Substring(a + 1, b - a - 1);
                    advice = line.Substring(b + 1, c - b - 1);
                    int lv;
                    int.TryParse(line.Substring(c + 1).Trim(), out lv);
                    level = lv;
                    return;
                }
            }
            // 游戏识别：Steam 目录 / 游戏发行商
            if (loc.Contains("steamapps") || loc.Contains("steamlibrary") ||
                n.Contains("valve") || n.Contains("capcom") || n.Contains("4a games") ||
                n.Contains("facepunch") || n.Contains("dazed games") || n.Contains("perfect world") ||
                n.Contains("sonnori") || n.Contains("aihaso") || n.Contains("philosophy") || n.Contains("unity technologies") || n.Contains("steam"))
            {
                desc = "这是一款游戏（" + (name ?? "") + "），游戏本体和存档通常在平台云端或游戏安装目录。";
                advice = "按需卸载：不玩了可以卸载，通过 Steam/对应平台可重新下载。";
                level = 2;
                return;
            }
            // 发行商兜底
            if (n.Contains("microsoft") || n.Contains("hewlett") || n.Contains("hp "))
            {
                desc = "微软 / HP 系统组件或驱动类软件，通常供系统或外设使用。";
                advice = "不建议卸载：属于系统/驱动组件，卸载可能影响功能。";
                level = 0;
                return;
            }
            if (n.Contains("python software") || n.Contains("open source"))
            {
                desc = "开源运行环境或开发工具组件。";
                advice = "谨慎卸载：有程序依赖它时删掉会导致异常。";
                level = 1;
                return;
            }
            desc = "没有识别出具体用途（" + (publisher ?? "未知发行商") + "）。建议点「打开安装目录」先确认是什么软件。";
            advice = "不确定时先不要卸载，避免误删系统组件。";
            level = 1;
        }
    }

    // ================= 原生工具（不依赖 cmd / PowerShell） =================
    public static class CmUtils
    {
        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        static extern bool MoveFileEx(string lpExistingFileName, string lpNewFileName, uint dwFlags);
        const uint MOVEFILE_DELAY_UNTIL_REBOOT = 0x4;

        public static bool TryDeleteFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            try { File.Delete(path); return true; } catch { }
            try { File.SetAttributes(path, FileAttributes.Normal); File.Delete(path); return true; } catch { }
            try { return MoveFileEx(path, null, MOVEFILE_DELAY_UNTIL_REBOOT); } catch { }
            return false;
        }

        public static int ScheduleTreeDelete(string path)
        {
            int n = 0;
            try
            {
                if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return 0;
                foreach (var f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                {
                    try { File.SetAttributes(f, FileAttributes.Normal); } catch { }
                    try { if (MoveFileEx(f, null, MOVEFILE_DELAY_UNTIL_REBOOT)) n++; } catch { }
                }
                var dirs = Directory.GetDirectories(path, "*", SearchOption.AllDirectories);
                Array.Sort(dirs, (x, y) => y.Length.CompareTo(x.Length));
                foreach (var d in dirs)
                {
                    try { MoveFileEx(d, null, MOVEFILE_DELAY_UNTIL_REBOOT); } catch { }
                }
                try { MoveFileEx(path, null, MOVEFILE_DELAY_UNTIL_REBOOT); } catch { }
                n++;
            }
            catch { }
            return n;
        }

        public static bool TryDeleteDirectory(string path)
        {
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return false;
            try { Directory.Delete(path, true); return true; } catch { }
            try
            {
                foreach (var f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                {
                    try { File.SetAttributes(f, FileAttributes.Normal); } catch { }
                }
                Directory.Delete(path, true);
                return true;
            }
            catch { }
            return false;
        }

        public static Process StartExternalCommandProcess(string commandLine, string workDir, out string error)
        {
            error = null;
            string line = Environment.ExpandEnvironmentVariables((commandLine ?? "").Trim());
            if (line.Length == 0) { error = "命令为空"; return null; }
            string exe, args = "";
            if (line[0] == '"')
            {
                int end = line.IndexOf('"', 1);
                if (end > 0) { exe = line.Substring(1, end - 1); args = line.Substring(end + 1).Trim(); }
                else exe = line.Trim('"');
            }
            else
            {
                int sp = line.IndexOf(' ');
                if (sp > 0) { exe = line.Substring(0, sp); args = line.Substring(sp + 1).Trim(); }
                else exe = line;
            }
            exe = Environment.ExpandEnvironmentVariables(exe);
            var psi = new ProcessStartInfo(exe, args) { UseShellExecute = true };
            try
            {
                string dir = Path.GetDirectoryName(exe);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) psi.WorkingDirectory = dir;
                else if (!string.IsNullOrEmpty(workDir) && Directory.Exists(workDir)) psi.WorkingDirectory = workDir;
            }
            catch { }
            try { return Process.Start(psi); }
            catch (Exception ex) { error = ex.Message; return null; }
        }

        public static void StartExternalCommand(string commandLine, string workDir, out string error)
        {
            error = null;
            string line = Environment.ExpandEnvironmentVariables((commandLine ?? "").Trim());
            if (line.Length == 0) { error = "命令为空"; return; }
            string exe, args = "";
            if (line[0] == '"')
            {
                int end = line.IndexOf('"', 1);
                if (end > 0) { exe = line.Substring(1, end - 1); args = line.Substring(end + 1).Trim(); }
                else exe = line.Trim('"');
            }
            else
            {
                int sp = line.IndexOf(' ');
                if (sp > 0) { exe = line.Substring(0, sp); args = line.Substring(sp + 1).Trim(); }
                else exe = line;
            }
            exe = Environment.ExpandEnvironmentVariables(exe);
            if (!File.Exists(exe))
            {
                try
                {
                    string candidate = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), Path.GetFileName(exe));
                    if (File.Exists(candidate)) exe = candidate;
                }
                catch { }
            }
            var psi = new ProcessStartInfo(exe, args) { UseShellExecute = true };
            try
            {
                string dir = Path.GetDirectoryName(exe);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) psi.WorkingDirectory = dir;
                else if (!string.IsNullOrEmpty(workDir) && Directory.Exists(workDir)) psi.WorkingDirectory = workDir;
            }
            catch { }
            try { Process.Start(psi); }
            catch (Exception ex) { error = ex.Message; }
        }
    }

}
