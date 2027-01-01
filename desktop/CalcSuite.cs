using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using Glyph=NillyHub.AkIcon;
using Draw=NillyHub.AkDraw;
namespace NillyCalcPro
{
    internal sealed partial class MainForm
    {
        private Panel _suiteBar;
        private Button _account;
        private Label _logo;
        private string StatusText { get {
            if(!_primary && _lease!=null) return "Προσωρινό παράθυρο · Χωρίς αποθήκευση";
            if(!Member) return "Επισκέπτης  ·  Χωρίς αποθήκευση ιστορικού";
            return _unreadable ? "Η αποθήκευση προφίλ δεν είναι διαθέσιμη" : "Τοπικό ιστορικό λογαριασμού";
        } }
        private void BuildSuiteBar() {
            _suiteBar=new Panel{Dock=DockStyle.Top,Height=61};

            _logo=new Label {Text="NillyCalc Pro",Font=new Font("Segoe UI",11.5f,FontStyle.Bold),Bounds=new Rectangle(50,0,180,60),TextAlign=ContentAlignment.MiddleLeft};
            _suiteBar.Controls.Add(_logo);
            var logo=NillyHub.IconLoader.LoadEmbeddedResourceIcon("NillyCalcPro.ico",22);
            if(logo==null && Icon!=null)logo=Icon.ToBitmap();
            _suiteBar.Paint+=delegate(object sender,PaintEventArgs e) {
                if(logo!=null)e.Graphics.DrawImage(logo,20,19,22,22);
                using(var p=new Pen(_theme.CardBorder))e.Graphics.DrawLine(p,0,60,_suiteBar.Width,60);
            };
            _suiteBar.Disposed+=delegate {if(logo!=null)logo.Dispose();};
            _account=new Button {Text="",FlatStyle=FlatStyle.Flat,Width=57,Height=42,Cursor=Cursors.Hand,AccessibleName="Λογαριασμός"};
            _account.FlatAppearance.BorderSize=0;
            _account.Paint+=delegate(object sender,PaintEventArgs e){
                var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
                var c=_owner==""?_theme.TextPrimary:_theme.AccentBg;
                using(var brush=new SolidBrush(_theme.TabActiveBg))g.FillEllipse(brush,4,5,32,32);
                using(var p=new Pen(_owner==""?_theme.TextMuted:c,1f))g.DrawEllipse(p,4,5,32,32);
                Draw.DrawIcon(g,Glyph.Person,20,21,19,c);
                using(var p=new Pen(c,1.5f))g.DrawLines(p,new Point[]{new Point(43,19),new Point(47,23),new Point(51,19)});
            };
            _account.Click+=delegate{ShowAccountMenu();};
            _suiteBar.Controls.Add(_account);
            _account.Location=new Point(392,9);
            int x=258;
            foreach(var tool in new AkButton[]{_btnPipetteTop,_btnPin,_btnTheme}) {
                _suiteBar.Controls.Add(tool);
                tool.Bounds=new Rectangle(x,14,36,32);
                tool.Radius=9;
                x+=43;
            }
            Controls.Add(_suiteBar);
        }
        private void ShowAccountMenu() {
            var menu=NillyHub.HubMenuColors.CreateMenu(_theme.IsDark,new Font("Segoe UI",10f));
            var header=menu.Items.Add(Member?"Nilly Graphics   ·   Συνδεδεμένος":"Nilly Graphics   ·   Επισκέπτης");
            header.ForeColor=_theme.AccentBg;
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Member?"Ο λογαριασμός μου":"Σύνδεση / Εγγραφή",null,delegate {BeginInvoke((Action)ManageAccount);});
            menu.Items.Add(_theme.IsDark?"Φωτεινό θέμα":"Σκούρο θέμα",null,delegate{ChangeTheme();});
            foreach(ToolStripItem item in menu.Items)if(!(item is ToolStripSeparator))item.Padding=new Padding(10,9,10,9);
            menu.Closed+=delegate {BeginInvoke((Action)delegate{menu.Dispose();});};
            menu.Show(_account,new Point(_account.Width-menu.PreferredSize.Width,_account.Height+4));
        }
        private void StyleSuite(){
            _suiteBar.BackColor=_theme.CardBg;
            _logo.ForeColor=_theme.TextPrimary;
            _suiteBar.Invalidate(true);
            _historyOverlay.BackColor=_theme.CardBg;
            _historyList.ForeColor=_theme.TextPrimary;
            _lblToast.Parent.BackColor=_theme.CardBg;
            _topBar.BackColor=_theme.WindowBg;
        }
    }
}