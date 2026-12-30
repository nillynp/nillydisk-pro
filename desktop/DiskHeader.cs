using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using Glyph=NillyHub.AkIcon;
using Draw=NillyHub.AkDraw;
namespace NillyDiskPro
{
    internal sealed partial class MainForm
    {
        private Button _account;
        private Label _logo;
        private Panel _brand,_welcome;
        private DiskProfile Profile;
        private bool Dark {get{return _dark;}}
        private Color Ink {get{return _fgMain;}}
        private Color Orange {get{return _accent;}}
        private Color Surface {get{return _bgCard;}}
        private Color Muted {get{return _fgMuted;}}
        private void ChangeTheme(){Profile.ChangeTheme();_dark=Profile.Options.Dark;ApplyTheme();}
        private void SyncOptions(){
            Profile.Options.Min=_cmbDupMin.SelectedIndex;
            Profile.Options.Asc=_nodeSortAsc; Profile.Options.Column=_nodeSortCol;
        }
        private void BuildWelcome(){
            _welcome=new Panel{Dock=DockStyle.Fill};
            _pages[0].Controls.Add(_welcome);_welcome.BringToFront();
            _welcome.Resize+=delegate{_welcome.Invalidate();};
            _welcome.Paint+=delegate(object sender,PaintEventArgs e){
                var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
                int x=_welcome.Width/2,y=_welcome.Height/2-34;
                Color[] colors={Orange,Color.FromArgb(86,196,217),Color.FromArgb(164,132,237),Color.FromArgb(113,200,137)};
                float[] sizes={142,92,68,34};float start=-90;
                for(int i=0;i<4;i++){using(var pen=new Pen(colors[i],16))g.DrawArc(pen,x-46,y-46,92,92,start,sizes[i]);start+=sizes[i]+6;}
                Draw.DrawIcon(g,Glyph.Folder,x,y,27,Ink);
                var flags=TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter;
                using(var font=new Font("Segoe UI",16,FontStyle.Bold))
                    TextRenderer.DrawText(g,_scanning?"Σάρωση σε εξέλιξη":"Πού χρησιμοποιείται ο χώρος σου;",font,new Rectangle(0,y+66,x*2,36),Ink,flags);
                using(var font=new Font("Segoe UI",10))
                    TextRenderer.DrawText(g,_scanning?"Τα αποτελέσματα θα εμφανιστούν εδώ.":"Διάλεξε δίσκο ή φάκελο και πάτησε «Σάρωση».",font,new Rectangle(0,y+103,x*2,25),Muted,flags);
            };
        }
        private void BuildSuiteBar() {
            _brand=new Panel{Dock=DockStyle.Top,Height=60,Width=ClientSize.Width};
            _logo=new Label {Text="NillyDisk Pro",Font=new Font("Segoe UI",11.5f,FontStyle.Bold),Bounds=new Rectangle(50,0,144,60),TextAlign=ContentAlignment.MiddleLeft};
            _brand.Controls.Add(_logo);
            var logo=NillyHub.IconLoader.LoadEmbeddedResourceIcon("NillyDiskPro.ico",22);
            if(logo==null && Icon!=null)logo=Icon.ToBitmap();
            _brand.Paint+=delegate(object sender,PaintEventArgs e) {
                if(logo!=null)e.Graphics.DrawImage(logo,20,19,22,22);
                
            };
            _brand.Disposed+=delegate {if(logo!=null)logo.Dispose();};
            _account=new Button {Text="",FlatStyle=FlatStyle.Flat,Width=57,Height=42,Cursor=Cursors.Hand,AccessibleName="Λογαριασμός"};
            _account.FlatAppearance.BorderSize=0;
            _account.Paint+=delegate(object sender,PaintEventArgs e){
                var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
                var c=!_signed?Ink:Orange;
                using(var brush=new SolidBrush(Surface))g.FillEllipse(brush,4,5,32,32);
                using(var p=new Pen(!_signed?Muted:c,1f))g.DrawEllipse(p,4,5,32,32);
                Draw.DrawIcon(g,Glyph.Person,20,21,19,c);
                using(var p=new Pen(c,1.5f))g.DrawLines(p,new Point[]{new Point(43,19),new Point(47,23),new Point(51,19)});
            };
            _account.Click+=delegate{ShowAccountMenu();};
            _brand.Controls.Add(_account);
            _btnTheme.SetBounds(ClientSize.Width-119,12,37,36);
            _brand.Controls.Add(_btnTheme);_btnTheme.Anchor=AnchorStyles.Top|AnchorStyles.Right;
            _brand.Paint+=delegate(object o,PaintEventArgs e){using(var p=new Pen(_border))e.Graphics.DrawLine(p,0,59,_brand.Width,59);};
            _account.Location=new Point(ClientSize.Width-72,9);
            _account.Anchor=AnchorStyles.Top|AnchorStyles.Right;
        }
        private void ShowAccountMenu() {
            var menu=NillyHub.HubMenuColors.CreateMenu(Dark,new Font("Segoe UI",10f));
            var header=menu.Items.Add(Profile.Member?"Nilly Graphics   ·   Συνδεδεμένος":"Nilly Graphics   ·   Επισκέπτης");
            header.ForeColor=Orange;
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Profile.Member?"Ο λογαριασμός μου":"Σύνδεση / Εγγραφή",null,delegate {BeginInvoke((Action)ManageAccount);});
            menu.Items.Add(Dark?"Φωτεινό θέμα":"Σκούρο θέμα",null,delegate{ChangeTheme();});
            foreach(ToolStripItem item in menu.Items)if(!(item is ToolStripSeparator))item.Padding=new Padding(10,9,10,9);
            menu.Closed+=delegate {BeginInvoke((Action)delegate{menu.Dispose();});};
            menu.Show(_account,new Point(_account.Width-menu.PreferredSize.Width,_account.Height+4));
        }

        private bool _signed;
        internal bool Busy;
        private void ManageAccount(){
            if(Busy || IsDisposed)return;
            if(_scanning||!_btnFindDups.Enabled||!_btnCleanCache.Enabled||!_btnRefreshCache.Enabled){
                MessageBox.Show(this,"Περίμενε να ολοκληρωθεί η τρέχουσα εργασία.","NillyDisk Pro");return;
            }
            SyncOptions();
            Busy=true;
            try {Profile.ManageAccount(this);}
            finally{Busy=false;}
            if(Profile.ReloadProfile)Close();
        }
    }
}
