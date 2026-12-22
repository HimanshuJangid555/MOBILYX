using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MobilyxHJ
{
    public class MobilyxForm : Form
    {
        private const string BrandName = "MOBILYX";
        private const string AuthorName = "Himanshu Sharma";
        private DataGridView grid;
        private Label statusLbl;
        private Button scanBtn;
        private Button exportBtn;
        private List<DeviceRow> lastRows = new List<DeviceRow>();

        public class DeviceRow
        {
            public string MobilePhone { get; set; }
            public string Legitimacy { get; set; }
            public string Category { get; set; }
            public string DeviceName { get; set; }
            public string Manufacturer { get; set; }
            public string VidPid { get; set; }
            public string Status { get; set; }
            public string InstanceId { get; set; }
        }

        public MobilyxForm()
        {
            this.Text = "HJ MOBILYX — Windows Mobile Forensics & Legitimacy Scanner (by Himanshu Sharma)";
            this.Size = new Size(1120, 680);
            this.BackColor = Color.FromArgb(6, 11, 22);
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(12, 20, 38) };
            var hjBadge = new Label
            {
                Text = "HJ",
                Font = new Font("Consolas", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(6, 182, 212),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(16, 14),
                Size = new Size(38, 36)
            };
            var title = new Label
            {
                Text = BrandName + " — Windows Mobile & Micro-Device Scanner  |  by " + AuthorName,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(64, 10),
                Size = new Size(650, 24)
            };
            statusLbl = new Label
            {
                Text = "Ready — Click Scan All Devices to identify Mobile Phones vs Peripherals & check legitimacy",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(56, 189, 248),
                Location = new Point(64, 36),
                Size = new Size(680, 20)
            };
            scanBtn = new Button
            {
                Text = "Scan All Devices",
                BackColor = Color.FromArgb(6, 182, 212),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(780, 15),
                Size = new Size(145, 34)
            };
            scanBtn.Click += (s, e) => RunScan();

            exportBtn = new Button
            {
                Text = "Export Report",
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(935, 15),
                Size = new Size(145, 34)
            };
            exportBtn.Click += (s, e) => ExportHtml();

            header.Controls.AddRange(new Control[] { hjBadge, title, statusLbl, scanBtn, exportBtn });

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(16, 27, 51),
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.None
            };

            var footer = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Text = "  HJ MOBILYX (Protected Brand Build) — Watermarked Forensic Output | by Himanshu Sharma",
                BackColor = Color.FromArgb(12, 20, 38),
                ForeColor = Color.FromArgb(148, 163, 184),
                TextAlign = ContentAlignment.MiddleLeft
            };

            this.Controls.Add(grid);
            this.Controls.Add(header);
            this.Controls.Add(footer);
            RunScan();
        }

        private DeviceRow Classify(string name, string pnpClass, string mfg, string id)
        {
            string low = (name + " " + pnpClass + " " + mfg + " " + id).ToLowerInvariant();
            var mVid = Regex.Match(id, @"VID_([0-9A-Fa-f]{4})");
            var mPid = Regex.Match(id, @"PID_([0-9A-Fa-f]{4})");
            string vid = mVid.Success ? mVid.Groups[1].Value.ToUpper() : "-";
            string pid = mPid.Success ? mPid.Groups[1].Value.ToUpper() : "-";

            string isMob = "NO (Micro / Peripheral)";
            string cat = string.IsNullOrEmpty(pnpClass) ? "USB Hardware" : pnpClass;
            string leg = "NON-MOBILE PERIPHERAL";

            if (low.Contains("mouse") || low.Contains("keyboard") || low.Contains("hid") || low.Contains("webcam"))
            {
                isMob = "NO (Input Peripheral)";
                cat = "Mouse / Keyboard / HID";
            }
            else if (low.Contains("iphone") || low.Contains("ipad") || vid == "05AC")
            {
                isMob = "YES (Mobile - Apple iOS)";
                cat = "Apple iPhone / iPad";
                leg = "LEGITIMATE OEM (APPLE) — TRUST/BACKUP CHECK";
            }
            else if (low.Contains("android") || low.Contains("adb") || low.Contains("mtp") || low.Contains("wpd") ||
                     low.Contains("samsung") || low.Contains("pixel") || low.Contains("xiaomi") || low.Contains("oneplus") ||
                     low.Contains("qualcomm") || low.Contains("mediatek") || vid == "04E8" || vid == "18D1" || vid == "2717")
            {
                isMob = "YES (Mobile - Android/Phone)";
                cat = "Android / Mobile Smartphone";
                leg = "LEGITIMATE OEM — AUTH/ADB CHECK";
            }
            else if (low.Contains("bluetooth") || low.Contains("bthenum") || low.Contains("airpods") || low.Contains("watch"))
            {
                isMob = "NO (Wearable / Audio)";
                cat = "Bluetooth Accessory";
            }
            else if (low.Contains("usbstor") || low.Contains("disk") || low.Contains("card reader"))
            {
                isMob = "NO (USB / SD Storage)";
                cat = "Storage / Flash";
            }

            return new DeviceRow
            {
                MobilePhone = isMob,
                Legitimacy = leg,
                Category = cat,
                DeviceName = name,
                Manufacturer = string.IsNullOrEmpty(mfg) ? "Unknown" : mfg,
                VidPid = "VID:" + vid + " PID:" + pid,
                Status = "Detected",
                InstanceId = id
            };
        }

        private void RunScan()
        {
            lastRows.Clear();
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Name, Manufacturer, PNPClass, Status, PNPDeviceID FROM Win32_PnPEntity"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string id = Convert.ToString(obj["PNPDeviceID"] ?? "");
                        if (!Regex.IsMatch(id, "USB|BTHENUM|WPD|MODEM|SD", RegexOptions.IgnoreCase)) continue;
                        var row = Classify(
                            Convert.ToString(obj["Name"] ?? "Unknown Device"),
                            Convert.ToString(obj["PNPClass"] ?? ""),
                            Convert.ToString(obj["Manufacturer"] ?? ""),
                            id
                        );
                        row.Status = Convert.ToString(obj["Status"] ?? "OK");
                        lastRows.Add(row);
                    }
                }
            }
            catch (Exception ex)
            {
                lastRows.Add(new DeviceRow { MobilePhone = "ERR", Legitimacy = "ERROR", DeviceName = ex.Message });
            }

            int mobCount = 0;
            foreach (var r in lastRows) if (r.MobilePhone.StartsWith("YES")) mobCount++;
            grid.DataSource = null;
            grid.DataSource = lastRows;
            statusLbl.Text = string.Format("Scanned {0} device(s) — {1} Mobile Phone(s) detected | HJ MOBILYX", lastRows.Count, mobCount);
        }

        private void ExportHtml()
        {
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset='utf-8'><title>HJ MOBILYX Windows Report</title><style>body{font-family:sans-serif;margin:28px;}table{width:100%;border-collapse:collapse;}th,td{border:1px solid #cbd5e1;padding:6px;font-size:12px;}.wm{position:fixed;inset:0;opacity:.08;pointer-events:none;background-image:url(\"data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='240' height='160'%3E%3Ctext x='20' y='90' transform='rotate(-24 120 80)' font-family='monospace' font-weight='900' font-size='18' fill='%230284c7'%3EHJ MOBILYX • Himanshu Sharma%3C/text%3E%3C/svg%3E\");}</style></head><body><div class='wm'></div>");
            sb.Append("<h1>HJ MOBILYX Windows Device &amp; Legitimacy Report</h1><table><tr><th>Mobile?</th><th>Legitimacy</th><th>Category</th><th>Name</th><th>Manufacturer</th><th>VID/PID</th><th>Status</th></tr>");
            foreach (var r in lastRows)
                sb.AppendFormat("<tr><td>{0}</td><td>{1}</td><td>{2}</td><td>{3}</td><td>{4}</td><td>{5}</td><td>{6}</td></tr>",
                    r.MobilePhone, r.Legitimacy, r.Category, r.DeviceName, r.Manufacturer, r.VidPid, r.Status);
            sb.Append("</table></body></html>");
            string outFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "MOBILYX_Windows_Report.html");
            File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Saved watermarked report to Desktop:\n" + outFile, "HJ MOBILYX");
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MobilyxForm());
        }
    }
}
