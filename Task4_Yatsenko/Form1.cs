using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task4_Yatsenko
{
    public partial class Form1 : Form
    {
        private MemoryMappedFile mmf;
        private MemoryMappedViewAccessor accessor;

        public Form1()
        {
            InitializeComponent();
            this.MouseClick += ParentForm_MouseClick;

            mmf = MemoryMappedFile.CreateOrOpen("procfile", 1024);
            accessor = mmf.CreateViewAccessor();

            StartChild();
        }

        private void StartChild()
        {
            System.Diagnostics.Process.Start("C:\\Users\\vlady\\source\\repos\\Task4-1_Yatsenko\\Task4-1_Yatsenko\\bin\\Debug\\Task4-1_Yatsenko.exe");
        }

        private void ParentForm_MouseClick(object sender, MouseEventArgs e)
        {
            accessor.Write(0, e.X);
            accessor.Write(4, e.Y);
            accessor.Write(8, 1);
        }
    }
}