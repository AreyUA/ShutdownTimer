using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("ShutdownTimer")]
[assembly: System.Reflection.AssemblyVersion("0.2.1.0")]
[assembly: System.Reflection.AssemblyFileVersion("0.2.1.0")]

namespace ShutdownTimer {
 static class Program {
  [STAThread] static void Main(string[] args) {
   Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
   if(args.Length>0 && args[0]=="--self-test") { Environment.Exit(TimerMath.Test()?0:1); }
   if(args.Length>0 && args[0]=="--menu-test") { using(var f=new MainForm(true)){ f.Show(); Application.DoEvents(); Environment.Exit(f.TestMenus()?0:1); } }
   if(args.Length>1 && args[0]=="--preview") { using(var f=new MainForm(true)) { f.Show(); Application.DoEvents(); for(int i=0;i<4;i++){ f.SetTheme(i); f.Refresh(); Application.DoEvents(); using(var b=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,new Rectangle(0,0,b.Width,b.Height));b.Save(Path.Combine(args[1],"theme-"+(i+1)+".png"));}} } return; }
   bool created; using(var mutex=new Mutex(true,"Local\\ShutdownTimer-Desktop-0.2",out created)){if(!created){MessageBox.Show("ShutdownTimer is already running.","ShutdownTimer");return;} Application.Run(new MainForm(false));}
  }
 }
 static class TimerMath {
  public static int Seconds(int h,int m){if(h<0||h>99||m<0||m>59)throw new ArgumentOutOfRangeException();return h*3600+m*60;}
  public static int Remaining(DateTime end,DateTime now){return Math.Max(0,(int)Math.Ceiling((end-now).TotalSeconds));}
  public static string Format(int s){s=Math.Max(0,s);return String.Format(CultureInfo.InvariantCulture,"{0:00}:{1:00}:{2:00}",s/3600,(s/60)%60,s%60);}
  public static bool Test(){var n=DateTime.UtcNow;return Seconds(2,30)==9000&&Seconds(0,0)==0&&Seconds(99,59)==359940&&Remaining(n.AddSeconds(61),n)==61&&Remaining(n.AddSeconds(-1),n)==0&&Format(9001)=="02:30:01"&&Format(359940)=="99:59:00";}
 }
 sealed class Palette {
  public Color Bg,Panel,Text,Muted,Accent,Track,Border,OnAccent;
  public Palette(string bg,string panel,string text,string muted,string accent,string track,string border,string on){Bg=C(bg);Panel=C(panel);Text=C(text);Muted=C(muted);Accent=C(accent);Track=C(track);Border=C(border);OnAccent=C(on);}
  static Color C(string s){return ColorTranslator.FromHtml(s);}
 }
 sealed class Dial : Control {
  public Palette P; public int Theme; public string TimeText="02:00:00",Caption=""; public float Fraction=1;
  public Dial(){SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.UserPaint,true);}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;g.Clear(P.Bg);float w=Width,h=Height;float cx=w/2,cy=h/2;float d=Math.Min(w-48,h-12);var r=new RectangleF(cx-d/2,cy-d/2,d,d);using(var accent=new Pen(P.Accent,9))using(var track=new Pen(P.Track,9)){accent.StartCap=accent.EndCap=LineCap.Round;track.StartCap=track.EndCap=LineCap.Round;
   if(Theme==0||Theme==2){g.DrawEllipse(track,r);if(Fraction>0){if(Fraction>=.999f)g.DrawEllipse(accent,r);else g.DrawArc(accent,r,-90,360*Fraction);}}
   if(Theme==1){using(var b=new SolidBrush(P.Panel))g.FillRoundedRectangle(b,new RectangleF(12,28,w-24,h-56),18);using(var t=new Pen(P.Track,7))using(var a=new Pen(P.Accent,7)){t.StartCap=t.EndCap=a.StartCap=a.EndCap=LineCap.Round;g.DrawLine(t,36,h-49,w-36,h-49);if(Fraction>0)g.DrawLine(a,36,h-49,36+(w-72)*Fraction,h-49);}}
   if(Theme==3){float dd=Math.Min(w-44,h+45);var arc=new RectangleF(cx-dd/2,12,dd,dd);for(int i=0;i<30;i++){float angle=145+i*250f/30;using(var pen=new Pen(i<Math.Ceiling(30*Fraction)?P.Accent:P.Track,11)){g.DrawArc(pen,arc,angle,6.1f);}}}
   float y=Theme==1?cy-9:Theme==3?cy+10:cy-10;using(var font=new Font(Theme==1?"Consolas":"Segoe UI",Theme==1?36:34,FontStyle.Bold))using(var b=new SolidBrush(Theme==1?P.Accent:P.Text))using(var fmt=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){g.DrawString(TimeText,font,b,new RectangleF(0,y-38,w,76),fmt);using(var small=new Font("Segoe UI",10))using(var muted=new SolidBrush(P.Muted))g.DrawString(Caption,small,muted,new RectangleF(0,y+33,w,24),fmt);}
  }}
 }
 static class DrawingExt { public static void FillRoundedRectangle(this Graphics g,Brush brush,RectangleF r,float rad){using(var p=new GraphicsPath()){float d=rad*2;p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();g.FillPath(brush,p);}} }
 sealed class ThemeButton : Button { protected override void OnPaint(PaintEventArgs e) { if(Enabled){base.OnPaint(e);return;} using(var b=new SolidBrush(BackColor))e.Graphics.FillRectangle(b,ClientRectangle); using(var pen=new Pen(FlatAppearance.BorderColor))e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1); Color c=ForeColor; TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,c,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter); } }
 sealed class MainForm: Form {
  static readonly Palette[] Themes={new Palette("#0D1522","#1B2838","#F3F7FC","#AABBD0","#24C6FF","#303E50","#46576D","#08202E"),new Palette("#080F0E","#11221E","#F2FFF8","#97B9AF","#2DF5AD","#29443B","#41675A","#06241B"),new Palette("#EAF1FF","#FFFFFF","#14234C","#5E6D91","#6946E9","#CBD8F2","#B4C2E4","#FFFFFF"),new Palette("#0C172B","#18283F","#F5F7FC","#A8B8D1","#FFA62E","#2F4667","#425777","#292012")};
  readonly bool demo; readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ShutdownTimer");
  int theme=0,language=0,total=0; bool uk,active=false,loading=true; DateTime deadline; string statusOverride=""; Palette p;
  Label heading,status,hlabel,mlabel,note,themeLabel,langLabel; Button themeBox,langBox; NumericUpDown hours,minutes; Button start,cancel; Button[] quick=new Button[4]; Dial dial; System.Windows.Forms.Timer ticker; int[] presets={30,60,120,240};
  public MainForm(bool preview){demo=preview;Text="ShutdownTimer";FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;ClientSize=new Size(438,650);AutoScaleMode=AutoScaleMode.Dpi;Font=new Font("Segoe UI",10);LoadSettings();
   heading=LabelAt(24,18,390,38,20,true);status=LabelAt(24,58,390,25,10,false);
   themeLabel=LabelAt(24,91,184,22,9,false);langLabel=LabelAt(230,91,184,22,9,false);
   themeBox=ButtonAt(24,114,184,30);langBox=ButtonAt(230,114,184,30);
   dial=new Dial(){Location=new Point(24,151),Size=new Size(390,232),P=Themes[theme]};Controls.Add(dial);
   hlabel=LabelAt(24,388,184,24,10,false);mlabel=LabelAt(230,388,184,24,10,false);
   hours=NumberAt(24,414,184,99,2);minutes=NumberAt(230,414,184,59,0);
   for(int i=0;i<4;i++){int k=i;quick[i]=ButtonAt(24+i*99,461,94,39);quick[i].Click+=(s,e)=>{hours.Value=presets[k]/60;minutes.Value=presets[k]%60;RefreshState();};}
   start=ButtonAt(24,516,390,49);cancel=ButtonAt(24,572,390,40);note=LabelAt(24,618,390,27,8,false);note.TextAlign=ContentAlignment.MiddleCenter;
   hours.ValueChanged+=(s,e)=>RefreshState();minutes.ValueChanged+=(s,e)=>RefreshState();start.Click+=(s,e)=>BeginTimer();cancel.Click+=(s,e)=>CancelTimer();
   themeBox.Click+=(s,e)=>Choose(themeBox,new[]{"Midnight","Cyber","Fluent","Gaming"},i=>SetTheme(i));langBox.Click+=(s,e)=>Choose(langBox,new[]{T("System (automatic)","Системна (авто)"),"English","Українська"},i=>{language=i;statusOverride="";Localize();SaveSettings();RefreshState();});
   Localize();SetTheme(theme);loading=false;RestoreTimer();RefreshState();ticker=new System.Windows.Forms.Timer(){Interval=250};ticker.Tick+=(s,e)=>RefreshState();ticker.Start();FormClosing+=(s,e)=>{if(!demo)SaveSettings();};FormClosed+=(s,e)=>{ticker.Stop();ticker.Dispose();foreach(var b in new[]{themeBox,langBox}){var menu=b.Tag as ContextMenuStrip;if(menu!=null)menu.Dispose();}};
  }
  string T(string en,string ua){return uk?ua:en;}
  void LoadSettings(){if(demo)return;try{var a=File.ReadAllLines(Path.Combine(folder,"settings.txt"));int v;if(a.Length>0&&Int32.TryParse(a[0],out v)&&v>=0&&v<4)theme=v;if(a.Length>1&&Int32.TryParse(a[1],out v)&&v>=0&&v<3)language=v;}catch{}}
  void SaveSettings(){if(demo||loading)return;try{Directory.CreateDirectory(folder);File.WriteAllLines(Path.Combine(folder,"settings.txt"),new[]{theme.ToString(),language.ToString()});}catch{}}
  void SaveTimer(){if(demo)return;try{Directory.CreateDirectory(folder);File.WriteAllLines(Path.Combine(folder,"timer.txt"),new[]{deadline.Ticks.ToString(CultureInfo.InvariantCulture),total.ToString(CultureInfo.InvariantCulture),BootStamp().Ticks.ToString(CultureInfo.InvariantCulture)});}catch{}}
  static DateTime BootStamp(){return DateTime.UtcNow.AddMilliseconds(-(uint)Environment.TickCount);}
  void ClearTimer(){if(demo)return;try{File.Delete(Path.Combine(folder,"timer.txt"));}catch{}}
  void RestoreTimer(){if(demo)return;try{var a=File.ReadAllLines(Path.Combine(folder,"timer.txt"));var end=new DateTime(Int64.Parse(a[0],CultureInfo.InvariantCulture),DateTimeKind.Utc);var duration=Int32.Parse(a[1],CultureInfo.InvariantCulture);var boot=new DateTime(Int64.Parse(a[2],CultureInfo.InvariantCulture),DateTimeKind.Utc);if(end>DateTime.UtcNow&&duration>0&&Math.Abs((boot-BootStamp()).TotalMinutes)<5){deadline=end;total=duration;active=true;}else ClearTimer();}catch{}}
  Label LabelAt(int x,int y,int w,int h,float size,bool bold){var l=new Label(){Location=new Point(x,y),Size=new Size(w,h),Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),TextAlign=ContentAlignment.MiddleLeft};Controls.Add(l);return l;}
  ComboBox ComboAt(int x,int y,int w){var c=new ComboBox(){Location=new Point(x,y),Size=new Size(w,31),DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=23};c.DrawItem+=(sender,e)=>{if(e.Index<0)return;bool sel=(e.State & DrawItemState.Selected)!=0;var pal=p??Themes[theme];using(var b=new SolidBrush(sel?pal.Accent:pal.Panel))e.Graphics.FillRectangle(b,e.Bounds);TextRenderer.DrawText(e.Graphics,c.Items[e.Index].ToString(),c.Font,e.Bounds,sel?pal.OnAccent:pal.Text,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);};Controls.Add(c);return c;}
  void Choose(Button b,string[] names,Action<int> act){var menu=b.Tag as ContextMenuStrip;if(menu==null){menu=new ContextMenuStrip();b.Tag=menu;for(int i=0;i<names.Length;i++){int k=i;menu.Items.Add(names[i],null,(s,e)=>act(k));}}else{for(int i=0;i<names.Length;i++)menu.Items[i].Text=names[i];}menu.Show(b,new Point(0,b.Height));}
  public bool TestMenus(){for(int pass=0;pass<3;pass++){for(int i=0;i<4;i++){themeBox.PerformClick();Application.DoEvents();var menu=themeBox.Tag as ContextMenuStrip;if(menu==null||menu.IsDisposed||!menu.Visible)return false;menu.Items[i].PerformClick();menu.Close();Application.DoEvents();if(theme!=i||menu.IsDisposed)return false;}for(int i=0;i<3;i++){langBox.PerformClick();Application.DoEvents();var menu=langBox.Tag as ContextMenuStrip;if(menu==null||menu.IsDisposed||!menu.Visible)return false;menu.Items[i].PerformClick();menu.Close();Application.DoEvents();if(language!=i||menu.IsDisposed||i==1&&heading.Text!="Shutdown timer"||i==2&&heading.Text!="Таймер вимкнення")return false;}}return true;}
 NumericUpDown NumberAt(int x,int y,int w,int max,int v){var n=new NumericUpDown(){Location=new Point(x,y),Size=new Size(w,34),Minimum=0,Maximum=max,Value=v,Font=new Font("Segoe UI",15),BorderStyle=BorderStyle.FixedSingle,TextAlign=HorizontalAlignment.Center};Controls.Add(n);return n;}
  Button ButtonAt(int x,int y,int w,int h){var b=new ThemeButton(){Location=new Point(x,y),Size=new Size(w,h),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,UseVisualStyleBackColor=false,Font=new Font("Segoe UI",10,FontStyle.Bold)};Controls.Add(b);return b;}
  void Localize(){uk=language==2||(language==0&&CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="uk");bool old=loading;loading=true;heading.Text=T("Shutdown timer","Таймер вимкнення");themeLabel.Text=T("Theme","Тема");langLabel.Text=T("Language","Мова");themeBox.Text=new[]{"Midnight","Cyber","Fluent","Gaming"}[theme]+"  ▾";langBox.Text=new[]{T("System (automatic)","Системна (авто)"),"English","Українська"}[language]+"  ▾";hlabel.Text=T("Hours","Години");mlabel.Text=T("Minutes","Хвилини");quick[0].Text=T("30 min","30 хв");quick[1].Text=T("1 hr","1 год");quick[2].Text=T("2 hrs","2 год");quick[3].Text=T("4 hrs","4 год");start.Text=T("Start timer","Запустити таймер");cancel.Text=T("Cancel shutdown","Скасувати");note.Text=T("Save your open files before shutdown.","Збережіть відкриті файли перед вимкненням.");dial.Caption=T("Until shutdown","До вимкнення");loading=old;}
  public void SetTheme(int index){if(index<0||index>3)return;theme=index;p=Themes[theme];BackColor=p.Bg;ForeColor=p.Text;foreach(Control c in Controls){if(c is Label){c.BackColor=p.Bg;c.ForeColor=p.Muted;}else if(c is NumericUpDown||c is ComboBox){c.BackColor=p.Panel;c.ForeColor=p.Text;}}heading.ForeColor=p.Text;start.BackColor=p.Accent;start.ForeColor=p.OnAccent;start.FlatAppearance.BorderSize=0;cancel.BackColor=p.Panel;cancel.ForeColor=p.Text;cancel.FlatAppearance.BorderColor=p.Border;dial.P=p;dial.Theme=theme;themeBox.Text=new[]{"Midnight","Cyber","Fluent","Gaming"}[theme]+"  ▾";foreach(var b in new[]{themeBox,langBox}){b.BackColor=p.Panel;b.ForeColor=p.Text;b.FlatAppearance.BorderColor=p.Border;}RefreshState();SaveSettings();}
  void RefreshState(){if(p==null||dial==null)return;int selected=TimerMath.Seconds((int)hours.Value,(int)minutes.Value);int remaining=active?TimerMath.Remaining(deadline,DateTime.UtcNow):selected;if(active&&remaining==0){active=false;ClearTimer();statusOverride=T("Timer elapsed. Windows is handling shutdown.","Час вичерпано. Windows виконує вимкнення.");}dial.TimeText=TimerMath.Format(remaining);dial.Fraction=active&&total>0?Math.Min(1f,(float)remaining/total):selected>0?1f:0f;dial.Invalidate();status.Text=active?T("●  Shutdown scheduled","●  Вимкнення заплановано"):statusOverride.Length>0?statusOverride:T("●  Ready to start","●  Готовий до запуску");status.ForeColor=active?p.Accent:p.Muted;hours.Enabled=minutes.Enabled=start.Enabled=!active;cancel.Enabled=active;for(int i=0;i<4;i++){bool chosen=selected==presets[i]*60;quick[i].Enabled=!active;quick[i].BackColor=chosen?p.Accent:p.Panel;quick[i].ForeColor=chosen?p.OnAccent:p.Text;quick[i].FlatAppearance.BorderColor=chosen?p.Accent:p.Border;} }
  int RunShutdown(string args){if(demo)return 0;try{using(var proc=Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"shutdown.exe"),args){UseShellExecute=false,CreateNoWindow=true})){proc.WaitForExit();return proc.ExitCode;}}catch{return -1;}}
  void BeginTimer(){if(active)return;int s=TimerMath.Seconds((int)hours.Value,(int)minutes.Value);if(s==0){MessageBox.Show(T("Choose a time greater than zero.","Вкажіть час більше нуля."),Text);return;}if(MessageBox.Show(T("Windows will shut down in ","Windows вимкнеться через ")+TimerMath.Format(s)+T(". Unsaved work may be lost. Continue?",". Незбережені дані можуть бути втрачені. Продовжити?"),Text,MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;DateTime end=DateTime.UtcNow.AddSeconds(s);int code=RunShutdown("/s /t "+s.ToString(CultureInfo.InvariantCulture));if(code!=0){MessageBox.Show(T("Windows could not schedule shutdown. Error: ","Windows не змогла запланувати вимкнення. Помилка: ")+code,Text);return;}active=true;deadline=end;total=s;statusOverride="";SaveTimer();RefreshState();}
  void CancelTimer(){if(!active)return;int code=RunShutdown("/a");if(code!=0&&code!=1116){MessageBox.Show(T("Could not cancel shutdown. Windows error: ","Не вдалося скасувати вимкнення. Помилка Windows: ")+code,Text);return;}active=false;ClearTimer();statusOverride=T("Shutdown canceled or no longer scheduled.","Вимкнення скасовано або вже не заплановано.");RefreshState();}
 }
}



