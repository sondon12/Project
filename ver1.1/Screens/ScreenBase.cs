using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudyOrganizer
{
    public abstract class ScreenBase : UserControl
    {
        public MainForm Main;
        public string ScreenKey = "";
        public string ScreenTitle = "";

        protected ScreenBase()
        {
            Dock = DockStyle.Fill;
            BackColor = Ui.Bg;
            Font = Ui.Font(9.5f);
            AutoScaleMode = AutoScaleMode.None;
        }

        public virtual void OnActivated()
        {
        }

        public virtual void OnDataChanged()
        {
        }
    }
}
