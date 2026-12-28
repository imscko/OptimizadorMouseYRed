using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Management;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Optimizador de Mouse (4k/8k Hz) y Red Ethernet")]
[assembly: AssemblyDescription("Herramienta de optimización de interrupciones USB xHCI y adaptadores Ethernet para baja latencia.")]
[assembly: AssemblyCompany("Iván Maldonado")]
[assembly: AssemblyProduct("Optimizador Mouse y Red")]
[assembly: AssemblyCopyright("© 2026 Iván Maldonado")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace OptimizadorMouseYRed
{
    public class DeviceItem
    {
        public string DisplayName { get; set; }
        public string InstanceId { get; set; }
        public string AdapterName { get; set; }
        public override string ToString() { return DisplayName; }
    }

    public class MainForm : Form
    {
        private Label lblAdmin;
        private Button btnElevate;

        private ComboBox cmbMouse;
        private ComboBox cmbUsbController;
        private ComboBox cmbUsbCpu;
        private Label lblUsbStatus;
        private Button btnOptMouse;
        private Button btnRevMouse;

        private ComboBox cmbNic;
        private ComboBox cmbNicCpu;
        private Label lblNicStatus;
        private Button btnOptNic;
        private Button btnRevNic;

        private TextBox txtLog;
        private int cpuCount;

        public MainForm()
        {
            cpuCount = Environment.ProcessorCount;
            BuildUI();
            CheckAdminStatus();
            DetectAll();
        }

        private void BuildUI()
        {
            this.Text = "Optimizador de Mouse (4k/8k Hz) y Red Ethernet - por Iván Maldonado";
            this.Size = new Size(760, 620);
            this.MinimumSize = new Size(760, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(24, 26, 32);
            this.ForeColor = Color.FromArgb(230, 234, 240);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Header
            Panel header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(32, 36, 46) };
            Label lblTitle = new Label
            {
                Text = "Optimizador Automático de Mouse y Red Ethernet",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(110, 200, 255),
                Location = new Point(18, 10),
                AutoSize = true
            };
            Label lblSub = new Label
            {
                Text = string.Format("CPU detectada: {0} hilos lógicos  |  Créditos: Iván Maldonado", cpuCount),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(175, 185, 200),
                Location = new Point(20, 38),
                AutoSize = true
            };
            lblAdmin = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(520, 14),
                Size = new Size(120, 20),
                TextAlign = ContentAlignment.MiddleRight
            };
            btnElevate = new Button
            {
                Text = "Abrir como Admin",
                Location = new Point(595, 34),
                Size = new Size(132, 24),
                BackColor = Color.FromArgb(210, 140, 40),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            btnElevate.FlatAppearance.BorderSize = 0;
            btnElevate.Click += (s, e) => RestartAsAdmin();

            header.Controls.AddRange(new Control[] { lblTitle, lblSub, lblAdmin, btnElevate });
            this.Controls.Add(header);

            // Group 1: Mouse / USB
            GroupBox grpMouse = new GroupBox
            {
                Text = "  1. Mouse / Controlador USB xHCI (4000Hz / 8000Hz)  ",
                ForeColor = Color.FromArgb(130, 210, 255),
                Location = new Point(18, 76),
                Size = new Size(708, 178),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            Label l1 = MakeLabel("Mouse detectado:", 16, 28);
            cmbMouse = MakeCombo(165, 24, 520);

            Label l2 = MakeLabel("Controlador USB:", 16, 62);
            cmbUsbController = MakeCombo(165, 58, 520);
            cmbUsbController.SelectedIndexChanged += (s, e) => UpdateUsbStatus();

            Label l3 = MakeLabel("Aislar en núcleo:", 16, 96);
            cmbUsbCpu = MakeCombo(165, 92, 140);
            lblUsbStatus = new Label
            {
                Text = "Estado: -",
                Location = new Point(320, 96),
                Size = new Size(370, 22),
                ForeColor = Color.FromArgb(180, 200, 180),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular)
            };

            btnOptMouse = MakeButton("Optimizar Mouse / USB", 16, 130, 220, Color.FromArgb(46, 160, 100));
            btnOptMouse.Click += (s, e) => OptimizeMouse();

            btnRevMouse = MakeButton("Revertir Mouse / USB", 250, 130, 190, Color.FromArgb(80, 86, 102));
            btnRevMouse.Click += (s, e) => RevertMouse();

            Button btnRefresh1 = MakeButton("Re-detectar todo", 515, 130, 170, Color.FromArgb(55, 95, 150));
            btnRefresh1.Click += (s, e) => DetectAll();

            grpMouse.Controls.AddRange(new Control[] { l1, cmbMouse, l2, cmbUsbController, l3, cmbUsbCpu, lblUsbStatus, btnOptMouse, btnRevMouse, btnRefresh1 });
            this.Controls.Add(grpMouse);

            // Group 2: Ethernet
            GroupBox grpNic = new GroupBox
            {
                Text = "  2. Red Ethernet (latencia y estabilidad)  ",
                ForeColor = Color.FromArgb(130, 210, 255),
                Location = new Point(18, 266),
                Size = new Size(708, 144),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            Label l4 = MakeLabel("Adaptador de red:", 16, 28);
            cmbNic = MakeCombo(165, 24, 520);
            cmbNic.SelectedIndexChanged += (s, e) => UpdateNicStatus();

            Label l5 = MakeLabel("Aislar en núcleo:", 16, 62);
            cmbNicCpu = MakeCombo(165, 58, 140);
            lblNicStatus = new Label
            {
                Text = "Estado: -",
                Location = new Point(320, 62),
                Size = new Size(370, 22),
                ForeColor = Color.FromArgb(180, 200, 180),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular)
            };

            btnOptNic = MakeButton("Optimizar Red Ethernet", 16, 96, 220, Color.FromArgb(46, 160, 100));
            btnOptNic.Click += (s, e) => OptimizeEthernet();

            btnRevNic = MakeButton("Revertir Red Ethernet", 250, 96, 190, Color.FromArgb(80, 86, 102));
            btnRevNic.Click += (s, e) => RevertEthernet();

            grpNic.Controls.AddRange(new Control[] { l4, cmbNic, l5, cmbNicCpu, lblNicStatus, btnOptNic, btnRevNic });
            this.Controls.Add(grpNic);

            // Populate CPU choices
            for (int i = 0; i < cpuCount; i++)
            {
                cmbUsbCpu.Items.Add("CPU " + i);
                cmbNicCpu.Items.Add("CPU " + i);
            }
            if (cpuCount >= 2) cmbUsbCpu.SelectedIndex = cpuCount - 1;
            if (cpuCount >= 4) cmbNicCpu.SelectedIndex = Math.Max(2, cpuCount - 3);
            else if (cpuCount >= 2) cmbNicCpu.SelectedIndex = cpuCount - 1;

            // Log
            Label lblLogTitle = new Label
            {
                Text = "Registro de operaciones:",
                Location = new Point(20, 418),
                AutoSize = true,
                ForeColor = Color.FromArgb(170, 180, 195),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            txtLog = new TextBox
            {
                Location = new Point(18, 440),
                Size = new Size(708, 112),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(16, 18, 22),
                ForeColor = Color.FromArgb(190, 225, 200),
                Font = new Font("Consolas", 8.8F)
            };
            this.Controls.Add(lblLogTitle);
            this.Controls.Add(txtLog);

            // Footer
            Label lblFooter = new Label
            {
                Text = "Créditos: Iván Maldonado  |  Reinicia la PC después de aplicar cambios de afinidad de interrupciones.",
                Location = new Point(18, 558),
                Size = new Size(708, 20),
                ForeColor = Color.FromArgb(145, 155, 170),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };
            this.Controls.Add(lblFooter);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(140, 22),
                ForeColor = Color.FromArgb(220, 225, 232),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
        }

        private ComboBox MakeCombo(int x, int y, int w)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(42, 46, 56),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
        }

        private Button MakeButton(string text, int x, int y, int w, Color bg)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 34),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private bool IsAdmin()
        {
            WindowsIdentity id = WindowsIdentity.GetCurrent();
            WindowsPrincipal p = new WindowsPrincipal(id);
            return p.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private void CheckAdminStatus()
        {
            if (IsAdmin())
            {
                lblAdmin.Text = "ADMIN: SÍ";
                lblAdmin.ForeColor = Color.FromArgb(100, 230, 140);
                btnElevate.Visible = false;
            }
            else
            {
                lblAdmin.Text = "ADMIN: NO";
                lblAdmin.ForeColor = Color.FromArgb(255, 130, 110);
                btnElevate.Visible = true;
            }
        }

        private void RestartAsAdmin()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = Application.ExecutablePath,
                    UseShellExecute = true,
                    Verb = "runas"
                };
                Process.Start(psi);
                Application.Exit();
            }
            catch (Exception ex)
            {
                Log("No se pudo reiniciar como Administrador: " + ex.Message);
            }
        }

        private void Log(string msg)
        {
            txtLog.AppendText(string.Format("[{0:HH:mm:ss}] {1}{2}", DateTime.Now, msg, Environment.NewLine));
        }

        private void DetectAll()
        {
            cmbMouse.Items.Clear();
            cmbUsbController.Items.Clear();
            cmbNic.Items.Clear();

            // Detect pointing devices
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, DeviceID FROM Win32_PointingDevice"))
                {
                    foreach (ManagementObject o in s.Get())
                    {
                        string name = Convert.ToString(o["Name"]);
                        string id = Convert.ToString(o["DeviceID"]);
                        cmbMouse.Items.Add(new DeviceItem { DisplayName = name + "  [" + id + "]", InstanceId = id });
                    }
                }
            }
            catch (Exception ex) { Log("Error detectando mouse: " + ex.Message); }
            if (cmbMouse.Items.Count > 0) cmbMouse.SelectedIndex = 0;

            // Detect PCI USB controllers
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, DeviceID FROM Win32_USBController"))
                {
                    foreach (ManagementObject o in s.Get())
                    {
                        string name = Convert.ToString(o["Name"]);
                        string id = Convert.ToString(o["DeviceID"]);
                        if (id.StartsWith("PCI\\", StringComparison.OrdinalIgnoreCase))
                        {
                            cmbUsbController.Items.Add(new DeviceItem { DisplayName = name + "  [" + id + "]", InstanceId = id });
                        }
                    }
                }
            }
            catch (Exception ex) { Log("Error detectando controladores USB: " + ex.Message); }
            if (cmbUsbController.Items.Count > 0) cmbUsbController.SelectedIndex = 0;

            // Detect physical PCI Ethernet adapters
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, NetConnectionID, PNPDeviceID, PhysicalAdapter FROM Win32_NetworkAdapter WHERE PhysicalAdapter = True"))
                {
                    foreach (ManagementObject o in s.Get())
                    {
                        string pnp = Convert.ToString(o["PNPDeviceID"]);
                        if (string.IsNullOrEmpty(pnp) || !pnp.StartsWith("PCI\\", StringComparison.OrdinalIgnoreCase)) continue;
                        string name = Convert.ToString(o["Name"]);
                        string conn = Convert.ToString(o["NetConnectionID"]);
                        cmbNic.Items.Add(new DeviceItem { DisplayName = conn + " - " + name, InstanceId = pnp, AdapterName = conn });
                    }
                }
            }
            catch (Exception ex) { Log("Error detectando Ethernet: " + ex.Message); }
            if (cmbNic.Items.Count > 0) cmbNic.SelectedIndex = 0;

            UpdateUsbStatus();
            UpdateNicStatus();
            Log("Detección completada.");
        }

        private string GetAffinityText(string instanceId)
        {
            try
            {
                string keyPath = @"SYSTEM\CurrentControlSet\Enum\" + instanceId + @"\Device Parameters\Interrupt Management\Affinity Policy";
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath))
                {
                    if (key == null) return "Por defecto (Windows)";
                    object pol = key.GetValue("DevicePolicy");
                    byte[] mask = key.GetValue("AssignmentSetOverride") as byte[];
                    if (pol != null && Convert.ToInt32(pol) == 4 && mask != null)
                    {
                        return "Fijada (máscara " + BitConverter.ToString(mask).Replace("-", " ") + ")";
                    }
                    return "Por defecto (Windows)";
                }
            }
            catch { return "Desconocido"; }
        }

        private void UpdateUsbStatus()
        {
            DeviceItem item = cmbUsbController.SelectedItem as DeviceItem;
            lblUsbStatus.Text = item == null ? "Sin controlador USB PCI" : "Afinidad actual: " + GetAffinityText(item.InstanceId);
        }

        private void UpdateNicStatus()
        {
            DeviceItem item = cmbNic.SelectedItem as DeviceItem;
            lblNicStatus.Text = item == null ? "Sin adaptador Ethernet PCI" : "Afinidad actual: " + GetAffinityText(item.InstanceId);
        }

        private bool RequireAdmin()
        {
            if (IsAdmin()) return true;
            MessageBox.Show("Debes ejecutar el programa como Administrador para aplicar cambios.", "Permisos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private byte[] BuildCpuMask(int cpuIndex)
        {
            ulong bit = 1UL << cpuIndex;
            int bytesNeeded = (cpuIndex / 8) + 1;
            if (bytesNeeded < 2) bytesNeeded = 2;
            byte[] res = new byte[bytesNeeded];
            for (int i = 0; i < bytesNeeded; i++)
            {
                res[i] = (byte)((bit >> (8 * i)) & 0xFF);
            }
            return res;
        }

        private void SetAffinity(string instanceId, int cpuIndex)
        {
            string keyPath = @"SYSTEM\CurrentControlSet\Enum\" + instanceId + @"\Device Parameters\Interrupt Management\Affinity Policy";
            using (RegistryKey key = Registry.LocalMachine.CreateSubKey(keyPath))
            {
                key.SetValue("DevicePolicy", 4, RegistryValueKind.DWord);
                key.SetValue("AssignmentSetOverride", BuildCpuMask(cpuIndex), RegistryValueKind.Binary);
            }
        }

        private void ClearAffinity(string instanceId)
        {
            string keyPath = @"SYSTEM\CurrentControlSet\Enum\" + instanceId + @"\Device Parameters\Interrupt Management\Affinity Policy";
            using (RegistryKey key = Registry.LocalMachine.OpenSubKey(keyPath, true))
            {
                if (key != null)
                {
                    key.DeleteValue("DevicePolicy", false);
                    key.DeleteValue("AssignmentSetOverride", false);
                }
            }
        }

        private void RunCmd(string file, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = file,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using (Process p = Process.Start(psi))
            {
                p.WaitForExit(15000);
            }
        }

        private void OptimizeMouse()
        {
            if (!RequireAdmin()) return;
            DeviceItem ctrl = cmbUsbController.SelectedItem as DeviceItem;
            if (ctrl == null) { Log("No hay controlador USB seleccionado."); return; }

            int cpuIdx = cmbUsbCpu.SelectedIndex;
            try
            {
                RunCmd("powercfg", "/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0");
                RunCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0");
                RunCmd("powercfg", "/setactive SCHEME_CURRENT");
                SetAffinity(ctrl.InstanceId, cpuIdx);

                Log("OK: Suspensión selectiva de USB deshabilitada.");
                Log("OK: Interrupciones USB aisladas en CPU " + cpuIdx + ".");
                Log("IMPORTANTE: Reinicia la PC para aplicar la afinidad.");
                UpdateUsbStatus();
                MessageBox.Show("Optimización de Mouse/USB aplicada correctamente.\nReinicia la PC para que la afinidad en CPU " + cpuIdx + " surta efecto.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { Log("Error optimizando Mouse/USB: " + ex.Message); }
        }

        private void RevertMouse()
        {
            if (!RequireAdmin()) return;
            DeviceItem ctrl = cmbUsbController.SelectedItem as DeviceItem;
            if (ctrl == null) return;
            try
            {
                RunCmd("powercfg", "/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1");
                RunCmd("powercfg", "/setdcvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1");
                RunCmd("powercfg", "/setactive SCHEME_CURRENT");
                ClearAffinity(ctrl.InstanceId);

                Log("OK: Mouse/USB revertido a valores por defecto.");
                UpdateUsbStatus();
                MessageBox.Show("Cambios revertidos. Reinicia la PC para aplicar.", "Revertido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { Log("Error revirtiendo Mouse/USB: " + ex.Message); }
        }

        private void OptimizeEthernet()
        {
            if (!RequireAdmin()) return;
            DeviceItem nic = cmbNic.SelectedItem as DeviceItem;
            if (nic == null) { Log("No hay adaptador Ethernet seleccionado."); return; }

            int cpuIdx = cmbNicCpu.SelectedIndex;
            try
            {
                string psCmd = string.Format(
                    "Disable-NetAdapterPowerManagement -Name '{0}' -ErrorAction SilentlyContinue; " +
                    "foreach ($k in @('*EEE','AdvancedEEE','EnableGreenEthernet','PowerSavingMode','AutoDisableGigabit')) {{ " +
                    "  Set-NetAdapterAdvancedProperty -Name '{0}' -RegistryKeyword $k -RegistryValue 0 -ErrorAction SilentlyContinue " +
                    "}}",
                    nic.AdapterName.Replace("'", "''")
                );
                RunCmd("powershell", "-NoProfile -ExecutionPolicy Bypass -Command \"" + psCmd + "\"");
                SetAffinity(nic.InstanceId, cpuIdx);

                Log("OK: Ahorro de energía Ethernet deshabilitado (" + nic.AdapterName + ").");
                Log("OK: Interrupciones Ethernet aisladas en CPU " + cpuIdx + ".");
                Log("IMPORTANTE: Reinicia la PC para aplicar la afinidad.");
                UpdateNicStatus();
                MessageBox.Show("Optimización de Red Ethernet aplicada correctamente.\nReinicia la PC para que la afinidad en CPU " + cpuIdx + " surta efecto.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { Log("Error optimizando Ethernet: " + ex.Message); }
        }

        private void RevertEthernet()
        {
            if (!RequireAdmin()) return;
            DeviceItem nic = cmbNic.SelectedItem as DeviceItem;
            if (nic == null) return;
            try
            {
                string psCmd = string.Format("Enable-NetAdapterPowerManagement -Name '{0}' -ErrorAction SilentlyContinue", nic.AdapterName.Replace("'", "''"));
                RunCmd("powershell", "-NoProfile -ExecutionPolicy Bypass -Command \"" + psCmd + "\"");
                ClearAffinity(nic.InstanceId);

                Log("OK: Ethernet revertido a valores por defecto.");
                UpdateNicStatus();
                MessageBox.Show("Cambios revertidos. Reinicia la PC para aplicar.", "Revertido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { Log("Error revirtiendo Ethernet: " + ex.Message); }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
