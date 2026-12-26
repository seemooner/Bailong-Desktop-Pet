using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;
using System.Threading.Tasks;
[assembly:AssemblyVersion("2.0.0.0")]
class Setup {
    const string V="2.0.0-local", Title="白龙桌宠 2.0 · 完整版";
    static string Install(string root) {
        string exe=Path.Combine(root,V,"AntigravityPet.exe");
        if(Directory.Exists(Path.Combine(root,V)))throw new Exception("此版本已经存在，未覆盖任何文件。");
        string temp=Path.Combine(Path.GetTempPath(),"Bailong-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try {
            using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("payload"))
            using(var archive=new ZipArchive(s,ZipArchiveMode.Read))archive.ExtractToDirectory(temp);
            var ps=Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe");
            var cmd=new ProcessStartInfo(ps,"-NoProfile -NonInteractive -File \""+Path.Combine(temp,"Install.ps1")+"\" -PackageRoot \""+temp+"\" -InstallRoot \""+root+"\"");
            cmd.UseShellExecute=false;cmd.EnvironmentVariables["PSModulePath"]=Path.Combine(Path.GetDirectoryName(ps),"Modules");cmd.CreateNoWindow=true;cmd.RedirectStandardError=true;
            using(var p=Process.Start(cmd)){
                string error=p.StandardError.ReadToEnd(); p.WaitForExit();
                if(p.ExitCode!=0 || !File.Exists(exe))throw new Exception("安装未完成。请检查磁盘空间和 PowerShell 执行策略。\n"+error);
            }
            return exe;
        } finally { Directory.Delete(temp,true); }
    }
    [STAThread] static int Main(string[] args){
        Application.EnableVisualStyles();
        if(args.Length==2 && args[0]=="--test"){
            try {Install(Path.GetFullPath(args[1]));return 0;}
            catch(Exception e){File.WriteAllText(Path.GetFullPath(args[1])+".error.txt",e.ToString());return 1;}
        }
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AntigravityPet","versions");
        if(MessageBox.Show("安装五套造型和全部动作，完成后启动桌宠。\n\n安装位置："+root+"\n请预留 3 GB 空间，并退出运行中的桌宠。\n\n角色原型：ZipZipPipe（胖次狐）· Gemini 娘\n素材仅限非商业使用。继续安装？",Title,MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 0;
        var form=new Form{Text=Title,Width=450,Height=115,ControlBox=false,StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog};
        form.Controls.Add(new Label{Text="正在解压、校验并安装，请稍候…",Left=20,Top=12,Width=390});
        form.Controls.Add(new ProgressBar{Style=ProgressBarStyle.Marquee,Left=20,Top=40,Width=390});
        int rc=0;
        form.Shown+=async delegate{
            try {
                string exe=await Task.Run(()=>Install(root));
                var link=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"白龙桌宠 2.0.lnk");
                if(!File.Exists(link))File.Copy(Path.Combine(root,"AntigravityPet.lnk"),link);
                Process.Start(new ProcessStartInfo(exe){WorkingDirectory=Path.GetDirectoryName(exe)});
            }catch(Exception ex){rc=1;MessageBox.Show(ex.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
            form.Close();
        };
        Application.Run(form);return rc;
    }
}


