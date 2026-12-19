using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
class PrivateChat : Form {
 [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr h,uint mode);
 [DllImport("user32.dll")] static extern bool GetWindowDisplayAffinity(IntPtr h,out uint mode);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 bool shortcut;
 async void FocusPrompt(){
   if(!ready||!web.Visible||!Safe()||!ContainsFocus)return;
   try{
     await web.CoreWebView2.ExecuteScriptAsync(@"if(location.hostname==='chatgpt.com'){
       let attempts=0;
       function focusEntry(){
         const target=document.querySelector('#prompt-textarea')||document.querySelector('main textarea');
         if(!document.hasFocus()||document.querySelector('[role=dialog]'))return;
         if(target && target.getClientRects().length){target.focus();return;}
         if(++attempts<40 && document.activeElement===document.body)setTimeout(focusEntry,200);
       }
       focusEntry();
     }");
   }catch(Exception){}
 }
 void ToggleChat(){
   if(!Safe())return;
   if(WindowState!=FormWindowState.Minimized && ContainsFocus && web.Visible){
     WindowState=FormWindowState.Minimized;return;
   }
   WindowState=FormWindowState.Normal;Activate();OpenChat();
 }
 protected override void WndProc(ref Message m){
   if(m.Msg==0x0312 && m.WParam.ToInt32()==42){ToggleChat();return;}
   base.WndProc(ref m);
 }
 readonly WebView2 web=new WebView2();
 readonly Label test=new Label();
 readonly Label status=new Label();
 readonly Button chat=new Button();
 readonly Button sample=new Button();
 bool ready=false;
 bool loading=false;
 bool Safe(){uint mode;return GetWindowDisplayAffinity(Handle,out mode)&&mode==17;}
 void ShowTest(){
   web.Visible=false;test.Visible=true;
   test.Text="ПРИВАТНЕ ВІКНО\n\nЯкщо цей напис видно в демонстрації,\nне відкривайте чат.\n\nПеревіряйте саме весь екран.";
 }
 static bool Allowed(string address){
   Uri u;
   if(!Uri.TryCreate(address,UriKind.Absolute,out u)||u.Scheme!="https")return false;
   foreach(string d in new[]{"chatgpt.com","openai.com","accounts.google.com","login.live.com","login.microsoftonline.com","appleid.apple.com","account.apple.com"})
    if(u.Host==d||u.Host.EndsWith("."+d,StringComparison.OrdinalIgnoreCase))return true;
   return false;
 }
 async void OpenChat(){
   if(!Safe()||loading)return;
   loading=true;
   try{
    if(!ready){
     status.Text="Завантаження…";
     var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrivateChatWindow","Profile"));
     await web.EnsureCoreWebView2Async(env);
     var core=web.CoreWebView2;
     core.Settings.AreDefaultContextMenusEnabled=false;
     core.Settings.AreDevToolsEnabled=false;
     core.Settings.IsStatusBarEnabled=false;
     core.Settings.IsPasswordAutosaveEnabled=false;
     core.Settings.IsGeneralAutofillEnabled=false;
     await core.AddScriptToExecuteOnDocumentCreatedAsync(@"if(location.hostname==='chatgpt.com'){
       document.addEventListener('DOMContentLoaded',()=>{
         const style=document.createElement('style');
         style.textContent='html,body,body *{cursor:default!important}';
         document.head.appendChild(style);
       },{once:true});
     }");
     core.NewWindowRequested+=(a,b)=>{b.Handled=true;status.Text="Окремі вікна заблоковано";};
     core.DownloadStarting+=(a,b)=>{b.Cancel=true;};
     core.PermissionRequested+=(a,b)=>{b.State=CoreWebView2PermissionState.Deny;};
     core.NavigationStarting+=(a,b)=>{if(!Allowed(b.Uri)){b.Cancel=true;status.Text="Перехід заблоковано";}else status.Text=new Uri(b.Uri).Host;};
     core.NavigationCompleted+=(a,b)=>{if(!b.IsSuccess)status.Text="Помилка. Натисніть ↻";else FocusPrompt();};
     core.Navigate("https://chatgpt.com/");
     ready=true;
    }
    if(Safe()){test.Visible=false;web.Visible=true;web.Focus();FocusPrompt();}
   }catch(Exception){status.Text="Помилка WebView2";ShowTest();}
   finally{loading=false;}
 }
 void ControlsButton(Button b,string text,int left,int width,EventHandler action){
   b.Text=text;b.SetBounds(left,8,width,33);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.ForeColor=Color.White;b.BackColor=Color.FromArgb(35,66,83);b.Click+=action;Controls.Add(b);
 }
 PrivateChat(){
   Text="PrivateChat";TopMost=true;StartPosition=FormStartPosition.Manual;
   var r=Screen.PrimaryScreen.WorkingArea;
   MinimumSize=new Size(440,360);Size=new Size(Math.Min(r.Width,500),Math.Min(r.Height-40,720));
   Location=new Point(r.Right-Width-18,r.Top+18);
   Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(18,33,48);
   ControlsButton(chat,"ChatGPT",9,88,(s,e)=>OpenChat());
   ControlsButton(sample,"Тест",104,65,(s,e)=>ShowTest());
   ControlsButton(new Button(),"↻",176,40,(s,e)=>{if(ready)web.Reload();});
   status.ForeColor=Color.White;status.SetBounds(224,9,ClientSize.Width-230,32);status.TextAlign=ContentAlignment.MiddleLeft;status.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;Controls.Add(status);
   test.BackColor=Color.FromArgb(0,114,108);test.ForeColor=Color.White;test.TextAlign=ContentAlignment.MiddleCenter;test.Font=new Font("Segoe UI",14,FontStyle.Bold);
   foreach(Control c in new Control[]{test,web}){c.SetBounds(0,50,ClientSize.Width,ClientSize.Height-88);c.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom;Controls.Add(c);}
   var opacityText=new Label{ForeColor=Color.White,TextAlign=ContentAlignment.MiddleLeft,Text="Видимість 100%",Anchor=AnchorStyles.Bottom|AnchorStyles.Left};
   opacityText.SetBounds(10,ClientSize.Height-35,158,32);
   var slider=new TrackBar{Minimum=30,Maximum=100,Value=100,SmallChange=5,LargeChange=10,TickStyle=TickStyle.None,AutoSize=false,AccessibleName="Видимість вікна",Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom};
   slider.SetBounds(170,ClientSize.Height-32,ClientSize.Width-182,30);
   slider.ValueChanged+=delegate{
     Opacity=slider.Value/100.0;
     opacityText.Text="Видимість "+slider.Value+"%";
     if(!Safe()){web.Visible=false;Close();}
   };
   Controls.Add(opacityText);Controls.Add(slider);
   ShowTest(); chat.Enabled=false;
   Shown+=(s,e)=>{
    if(!SetWindowDisplayAffinity(Handle,17)||!Safe()){status.Text="Виключення недоступне";return;}
    status.Text="Виключення Windows активне";chat.Enabled=true;
    shortcut=RegisterHotKey(Handle,42,0x4003,0x20);
    Text=shortcut?"PrivateChat   •   Ctrl + Alt + Пробіл":"PrivateChat   •   Комбінація зайнята";
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--chat")>=0)BeginInvoke(new Action(OpenChat));
    var timer=new Timer{Interval=500};timer.Tick+=(a,b)=>{if(!Safe()){web.Visible=false;Close();}};timer.Start();
   };
   FormClosed+=(s,e)=>{if(shortcut)UnregisterHotKey(Handle,42);};
 }
 [STAThread] static void Main(){SetProcessDPIAware();Application.EnableVisualStyles();Application.Run(new PrivateChat());}
}

