using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;
using NillyShellAI;
using NillyHub;

namespace NillyCalcPro
{
    internal sealed partial class MainForm
    {
        private readonly FileStream _lease;
        private readonly string _owner="";
        private bool _unreadable;
        private readonly bool _primary;
        internal bool ReloadProfile { get; private set; }

        private bool Member {
            get {
                if(_owner=="" || _lease==null || !AccountScope.CanPersist || _owner!=AccountScope.Key) return false;
                string current;
                return HubIdentity.Load(out current)!="" && current==_owner;
            }
        }
        private string ThemePath {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NillyHub","profiles",_owner,"suite.theme"); }
        }
        private void ChangeTheme() {
            ChooseTheme(_theme.IsDark?CalcTheme.Win11Light():CalcTheme.Win11Dark());
        }
        private void ChooseTheme(CalcTheme value) {
            ApplyTheme(value);
            if(!Member || !_primary) return;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(ThemePath));
                WriteAtomic(ThemePath,Encoding.ASCII.GetBytes(_theme.IsDark ? "dark" : "light"));
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
        private static void WriteAtomic(string file, byte[] data) {
            string tmp=Path.Combine(Path.GetDirectoryName(file),Guid.NewGuid().ToString("N")+".tmp");
            try {
                File.WriteAllBytes(tmp,data);
                if(File.Exists(file)) File.Replace(tmp,file,null);
                else File.Move(tmp,file);
            } finally { if(File.Exists(tmp))File.Delete(tmp); }
        }
        private byte[] Entropy(string path) {
            return Encoding.UTF8.GetBytes("NillyCalcPro|"+_owner+"|"+Path.GetFileName(path));
        }
        private void WritePrivate(string path,byte[] plain) {
            try {
                if(!Member)throw new UnauthorizedAccessException();
                WriteAtomic(path, ProtectedData.Protect(plain,Entropy(path),DataProtectionScope.CurrentUser));
            } finally { Array.Clear(plain,0,plain.Length); }
        }
        private byte[] ReadPrivate(string path) {
            if(!Member)throw new UnauthorizedAccessException();
            return ProtectedData.Unprotect(File.ReadAllBytes(path),Entropy(path),DataProtectionScope.CurrentUser);
        }
        private string ReadPrivateText(string path) {
            byte[] data=ReadPrivate(path);
            try {return Encoding.UTF8.GetString(data);}finally{Array.Clear(data,0,data.Length);}
        }
        private void ManageAccount() {
            if(_primary && Member && !SaveSettings()) {
                MessageBox.Show(this,"Δεν αποθηκεύτηκαν οι ρυθμίσεις και το ιστορικό υπολογισμών.","NillyCalc Pro");
            }
            if(!_primary) { MessageBox.Show(this,"Χρησιμοποίησε το κύριο παράθυρο για αλλαγή λογαριασμού.","NillyCalc Pro");return; }
            if(_lease==null) {
                MessageBox.Show(this,"Ο λογαριασμός δεν είναι διαθέσιμος. Άνοιξε ξανά την εφαρμογή αφού κλείσεις το παράθυρο σύνδεσης της σουίτας.","NillyCalc Pro");
                return;
            }
            bool available=false;
            
            try {
                available=AccountScope.Change(_lease,delegate {
                    using(var dialog=new AccountDialog(_theme.IsDark,1f,HubIdentity.Load(),delegate(string value,string scope){
                        if(value=="")HubIdentity.Forget();else HubIdentity.Remember(value,scope);
                    },HubIdentity.Post)) dialog.ShowDialog(this);
                    return true;
                });
            } catch(IOException){} catch(UnauthorizedAccessException){}
            string next;
            HubIdentity.Load(out next);
            if(next!=_owner || (next!="" && !Member) ) {
                ReloadProfile=true;

                Close();
                return;
            }
            
            if(!available) MessageBox.Show(this,"Κλείσε τις άλλες εφαρμογές της σουίτας που χρησιμοποιούν τον λογαριασμό και δοκίμασε ξανά.","NillyCalc Pro");
        }
    }
}