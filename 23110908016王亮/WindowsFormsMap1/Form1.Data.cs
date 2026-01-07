using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Geodatabase;

namespace WindowsFormsMap1
{
    // [Member D] Created: Data Fabric Module
    public partial class Form1
    {
        public void InitDataModule()
        {
            // 启动时的数据自检
            CheckDataAvailability();
        }

        private void CheckDataAvailability()
        {
            string targetDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\", "Data");
            string gdbPath = System.IO.Path.Combine(targetDir, "ShandongICH.gdb");

            // 仅在调试模式下输出，避免打扰用户
            System.Diagnostics.Debug.WriteLine($"[Member D] Checking data at: {gdbPath}");
            
            if (!System.IO.Directory.Exists(targetDir))
            {
                System.Diagnostics.Debug.WriteLine("[Member D] Data directory missing.");
            }
        }
    }
}
