using System; using System.Collections; using System.IO; using System.Linq; using UnityEngine; using Sahara;
/// Two or more copies of the game play together on one computer. Started with -nettest host|guest|late; see README.
public class NetTest : MonoBehaviour {
  static string role, dir; static int fails; SaharaGame g; static bool back;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Go(){
    var a=Environment.GetCommandLineArgs(); int i=Array.IndexOf(a,"-nettest"); if(i<0||role!=null) return; role=a[i+1]; dir=a[i+2];
    Steam.Loopback=!role.StartsWith("p2p"); Application.runInBackground=true; Application.targetFrameRate=60; QualitySettings.vSyncCount=0; AudioListener.volume=0; var o=new GameObject("NetTest"); DontDestroyOnLoad(o); o.AddComponent<NetTest>(); }
  static void Log(string s){ Debug.Log("NET "+s); File.AppendAllText(Path.Combine(dir,role+".txt"),$"{Time.realtimeSinceStartup:0.0} {s}\n"); }
  static void Check(string s,bool ok){ if(!ok) fails++; Log((ok?"ok   ":"FAIL ")+s); }
  void OnEnable()=>Application.logMessageReceived+=Seen; void OnDisable()=>Application.logMessageReceived-=Seen; void Seen(string m,string st,LogType t){ if(t==LogType.Exception||t==LogType.Error||(t==LogType.Warning&&((m.Contains("strange")&&!m.StartsWith(" sent"))||m.Contains("From the host")))){ fails++; File.AppendAllText(Path.Combine(dir,role+".txt"),"FAIL log: "+m+"\n"+st+"\n"); } }
  static void Flag(string n)=>File.WriteAllText(Path.Combine(dir,n+".flag"),"x");
  static bool Is(string n)=>File.Exists(Path.Combine(dir,n+".flag"));
  IEnumerator Wait(string what,Func<bool> f,float max=25){ float t=Time.realtimeSinceStartup; while(!f()&&Time.realtimeSinceStartup-t<max) yield return null; Check($"{what} ({Time.realtimeSinceStartup-t:0.0} s)",f()); }
  IEnumerator For(string flag,float max=120){ yield return Wait("waited for "+flag,()=>Is(flag),max); }
  IEnumerator Secs(float s){ float t=Time.realtimeSinceStartup; while(Time.realtimeSinceStartup-t<s) yield return null; }
  void Shot(string n)=>ScreenCapture.CaptureScreenshot(Path.Combine(dir,role+"_"+n+".png"));
  Friend Mate(int id)=>g.Net.Friends.FirstOrDefault(f=>f.Id==id);
  long Hash(){ long h=17; foreach(var s in g.Sand.Snapshot()) h=h*31+s; return h; }
  (int n,int worst) Differ(string file){ var b=File.ReadAllBytes(file); var o=SandField.Unpack(b); var m=g.Sand.Snapshot(); int n=0,w=0; for(int i=0;i<m.Length;i++){ int d=Math.Abs(m[i]-o[i]); if(d>2){n++; w=Math.Max(w,d);} } return (n,w); }
  Item It(Shelf s,int i)=>g.Upgrades.Find(s).Items[i];
  void Put(float x,float z,float yaw=0,float pitch=30)=>g.Player.Teleport(new Vector3(x,g.Sand.Height(x,z)+0.1f,z),yaw,pitch);
  IEnumerator Start(){ yield return null; yield return null; g=FindFirstObjectByType<SaharaGame>(); g.Player.TestMode=true;
    PlayerPrefs.SetFloat("sahara.behind",1);
    if(role.StartsWith("p2p")) { yield return RealRun(); Log(fails==0?"ALL GOOD":"FAILS "+fails); yield return Secs(1); Application.Quit(fails); yield break; }
    if(role.StartsWith("quit")) { yield return QuitRun(); yield break; }
    if(role=="host") yield return HostRun(); else if(role=="guest") yield return GuestRun(); else yield return LateRun();
    Log(fails==0?"ALL GOOD":"FAILS "+fails); yield return Secs(1); Application.Quit(fails); }

  IEnumerator HostRun(){ foreach(var x in Worlds.List()) Worlds.Delete(x.Id);
    g.Main.Show(MainMenu.Page.Multiplayer); yield return Secs(1); Shot("menu"); yield return Secs(0.5f);
    Options.Nick="Hanna"; Options.Mascot=0; var w=Worlds.Fresh("Testwueste"); g.Main.Prepare(w); g.Main.Play(); g.World.Free=g.Upgrades.Free=true; g.Player.AddMoney(1000000);
    for(float x=-60;x<-40;x+=1.5f) for(int k=0;k<12;k++) g.Sand.Dig(new Vector3(x,0,-45),4,8000);      // an old hole, from before anybody came
    Check("hosting",g.Net.Host()); yield return Wait("steam gives a code",()=>g.Net.Code!=null,20); Log("code "+g.Net.Code); File.WriteAllText(Path.Combine(dir,"code.txt"),g.Net.Code); Flag("open");
    yield return Wait("guest is here",()=>Mate(1)!=null&&Mate(1).gameObject.activeSelf,90); Check("guest name",Mate(1).Name=="Gustav"&&Mate(1).Mascot==3);
    Put(-3,-20,20,12); yield return Secs(1);
    yield return For("g_moved"); Check("guest stands where he says "+Mate(1).transform.position,Vector3.Distance(Mate(1).transform.position,new Vector3(4,Mate(1).transform.position.y,-21))<1.5f); g.Player.Emote(0); yield return Secs(0.7f); Shot("see_guest"); yield return Secs(0.3f); Flag("h_emote");
    yield return For("g_dug"); yield return Secs(2.5f); Check("guest's hole is here",g.Sand.Height(30,-30)<SandField.NaturalHeight(30,-30)-0.3f);
    float y0=g.Player.transform.position.y; Flag("h_watch"); yield return Wait("host sees the wave of the guest",()=>g.Attacks.Busy>0,10); Shot("paw"); yield return Wait("it throws the host into the air",()=>g.Player.transform.position.y>y0+0.8f,5); yield return Wait("and it goes away again",()=>g.Attacks.Busy==0,10); Flag("h_sawpaw");
    // both dig in the same place at the same time
    Flag("h_both"); for(int i=0;i<180;i++){ g.Sand.Dig(new Vector3(40+i*0.03f,0,-32),3,900); yield return null; }
    yield return For("g_bothdone"); yield return Secs(3); File.WriteAllBytes(Path.Combine(dir,"sand1.bin"),SandField.Pack(g.Sand.Snapshot())); Flag("h_sand1"); yield return For("g_sand1");
    // money and shop
    long m0=g.Player.Money; Flag("h_money"); yield return For("g_sold"); yield return Secs(1); Check($"guest's money is in the till {g.Player.Money-m0}",g.Player.Money-m0==5000);
    yield return For("g_bought"); Check("guest's tool is not mine",!g.Player.Owns(1)); Check("guest bought for the team",g.Upgrades.SandPrice==1.5f&&g.Upgrades.Robots==1);
    Check("price paid "+(m0+5000-g.Player.Money),m0+5000-g.Player.Money>=30+1500+6000-3000&&m0+5000-g.Player.Money<=7530); g.Player.AddMoney(5000000); for(int i=0;i<3;i++) Check("garage "+i,g.Upgrades.Buy(It(Shelf.Machines,i))); Check("gerda",g.Upgrades.Buy(It(Shelf.Helpers,0))); g.Helpers.Name(0,"Uschi"); g.Net.Rename(0,"Uschi"); Flag("h_bought");
    yield return For("g_rides"); var car=g.Base.Garaged(1); Check("guest sits in the comb",car.Driver==1&&Mate(1).Now.Ride==1); Put(-30.6f,-10,0,10); yield return Secs(0.3f); g.Base.Interact(g.Player,false); Check("seat is taken "+g.Hud.Prompt,g.Hud.Prompt!=null&&g.Hud.Prompt.Contains("taken")); Flag("h_sawride");
    yield return For("g_drove"); yield return Secs(1); File.WriteAllText(Path.Combine(dir,"car.txt"),$"{car.transform.position.x} {car.transform.position.z} {car.Load}"); Log("car "+car.transform.position+" load "+car.Load); Check("the comb came along",car.AwayFromHome); Check("free again",car.Driver==-1); Flag("h_car");
    // steal a seat at the same moment
    yield return For("g_seat"); g.Player.Board(car); yield return Secs(1.5f); Check("one driver",car.Driver==0&&g.Player.Ride==car); Shot("drive"); yield return For("g_thrown"); g.Player.Leave(true); g.Base.Garaged(1).SendHome(); g.Net.SendHome(1,false);
    // both load the truck, both may name a helper
    var truck=g.Base.Garaged(2); truck.transform.position=new Vector3(-20,g.Sand.Height(-20,-30),-30); g.Player.Board(truck); yield return Secs(1); g.Player.Leave(true); g.Player.TestFill(1); float mine=g.Player.Load; Flag("h_truck"); yield return For("g_bag"); g.Player.Fill(truck); yield return For("g_loaded"); yield return Secs(1); float his=float.Parse(File.ReadAllText(Path.Combine(dir,"load.txt"))); Check($"truck has both loads {truck.Load} = {mine} + {his}",Mathf.Abs(truck.Load-mine-his)<0.5f&&his>1); Check("guest's name for gerda "+g.Helpers.Title(0),g.Helpers.Title(0)=="Gustavs Oma"); File.WriteAllText(Path.Combine(dir,"truck.txt"),truck.Load.ToString()); Put(-24,-36,40,10); yield return Secs(0.4f); Shot("truck"); yield return Secs(0.4f); Flag("h_trucked"); yield return For("g_trucked");
    // finds, museum, box
    yield return For("g_find"); yield return Secs(0.5f); Check("the find is gone here, too",g.Finds.Remaining<Finds.Total&&g.Finds.Left().All(x=>File.ReadAllText(Path.Combine(dir,"finds.txt")).Split(' ').Contains(x.ToString()))); yield return For("g_museum"); Check("on display",g.Base.Museum.Count==1);
    // mountain, casino, a third player, leaving
    g.Mountains.Begin(5); Flag("h_peak"); yield return Secs(1.5f); Flag("late_go"); yield return Wait("late is here",()=>Mate(2)!=null&&Mate(2).gameObject.activeSelf,90);
    yield return Wait("mountain is flat",()=>g.Mountains.Count==1,20); g.World.Casino=true; g.Net.Knock(); g.Base.Casino.SetBet(100); Check("spin",g.Base.Casino.Spin(0)); Flag("h_spin"); yield return Secs(8);
    Put(-6,-22,10,8); yield return Secs(2); Shot("three"); yield return Secs(0.5f);
    g.Main.Pause(); Check("time goes on in the menu",Time.timeScale==1); yield return Secs(0.5f); Shot("pause"); yield return Secs(0.5f); g.Main.Resume();
    g.Robots.enabled=g.Helpers.enabled=false; yield return Secs(4); File.WriteAllBytes(Path.Combine(dir,"sand2.bin"),SandField.Pack(g.Sand.Snapshot())); Flag("h_sand2"); yield return For("g_sand2"); yield return For("l_sand2"); yield return Wait("late sits in the buggy",()=>g.Base.Garaged(0).Driver==2,10); yield return Wait("late has crashed, the buggy is free",()=>Mate(2)==null&&g.Base.Garaged(0).Driver==-1,15);
    g.Robots.enabled=g.Helpers.enabled=true; yield return For("g_left"); yield return Wait("guest has left",()=>Mate(1)==null); g.Save(true); var saved=Worlds.Load(g.World.Id,false); var bag=saved.Guests.Find(x=>x.Name=="Gustav"); Check("guest's tools are saved",bag!=null&&bag.Tools.Contains(1)); Check("what the guest still carried is in the museum now",g.Base.Museum.Count==2&&g.Base.Museum.Has(22));
    Flag("h_rejoin"); yield return Wait("guest is back",()=>Mate(1)!=null&&Mate(1).gameObject.activeSelf,60); yield return For("g_back");
    Flag("h_finale"); g.Sand.ClearRest(); yield return Wait("finale",()=>g.Finale.Running); yield return For("g_finale"); yield return Secs(1); Flag("h_bye"); g.BackToMenu(); yield return Secs(4); }

  /// The real way through Steam's network. One account cannot call itself, so an anonymous Steam game server plays the guest.
  IEnumerator RealRun(){ if(role=="p2p_guest"){ yield return For("p2p_open",60); foreach(var x in FindObjectsByType<Steam>(FindObjectsSortMode.None)) Destroy(x.gameObject); yield return null; Steamworks.SteamAPI.Shutdown(); yield return Secs(1); } else { g.Main.Prepare(Worlds.Fresh("p2p")); g.Main.Play(); Check("hosting",g.Net.Host()); yield return Wait("code",()=>g.Net.Code!=null,20);
    File.WriteAllText(Path.Combine(dir,"host.txt"),Steamworks.SteamUser.GetSteamID().m_SteamID.ToString()); Flag("p2p_open"); yield return Wait("guest through steam",()=>Mate(1)!=null,50); Check("name",Mate(1)!=null&&Mate(1).Name=="Server"); yield return Wait("and sees them leave",()=>Mate(1)==null,30); yield break; }
    var init=Steamworks.GameServer.InitEx(0,0,47790,Steamworks.EServerMode.eServerModeNoAuthentication,"1.0.0.0",out _); Check("game server "+init,init==Steamworks.ESteamAPIInitResult.k_ESteamAPIInitResult_OK); Steamworks.SteamGameServer.SetProduct("sahara-test"); Steamworks.SteamGameServer.LogOnAnonymous();
    float t=Time.realtimeSinceStartup; while(!Steamworks.SteamGameServer.BLoggedOn()&&Time.realtimeSinceStartup-t<25){ Steamworks.GameServer.RunCallbacks(); yield return null; } Check("logged on",Steamworks.SteamGameServer.BLoggedOn());
    var who=new Steamworks.SteamNetworkingIdentity(); who.SetSteamID(new Steamworks.CSteamID(ulong.Parse(File.ReadAllText(Path.Combine(dir,"host.txt"))))); Steamworks.SteamGameServerNetworkingUtils.InitRelayNetworkAccess(); var c=Steamworks.SteamGameServerNetworkingSockets.ConnectP2P(ref who,0,1,new[]{new Steamworks.SteamNetworkingConfigValue_t{m_eValue=Steamworks.ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_P2P_Transport_ICE_Enable,m_eDataType=Steamworks.ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32,m_val=new(){m_int32=0}}});
    var info=new Steamworks.SteamNetConnectionInfo_t(); t=Time.realtimeSinceStartup; do { Steamworks.GameServer.RunCallbacks(); Steamworks.SteamGameServerNetworkingSockets.GetConnectionInfo(c,out info); yield return null; } while(info.m_eState!=Steamworks.ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connected&&Time.realtimeSinceStartup-t<30);
    Check($"connected through steam after {Time.realtimeSinceStartup-t:0.0} s: {info.m_eState} reason {info.m_eEndReason}",info.m_eState==Steamworks.ESteamNetworkingConnectionState.k_ESteamNetworkingConnectionState_Connected);
    var p=Packet.Of(Msg.Hello); p.Write(Net.Protocol); p.Write("p2pkey"); p.Write("Server"); p.Write((byte)2); var b=new byte[]{0}.Concat(p.Done()).ToArray(); var h=System.Runtime.InteropServices.GCHandle.Alloc(b,System.Runtime.InteropServices.GCHandleType.Pinned); Steamworks.SteamGameServerNetworkingSockets.SendMessageToConnection(c,h.AddrOfPinnedObject(),(uint)b.Length,8,out _); h.Free();
    var got=new IntPtr[16]; long bytes=0; int first=-1, whole=0; t=Time.realtimeSinceStartup; while(Time.realtimeSinceStartup-t<8){ Steamworks.GameServer.RunCallbacks(); int n=Steamworks.SteamGameServerNetworkingSockets.ReceiveMessagesOnConnection(c,got,16); for(int i=0;i<n;i++){ var m=Steamworks.SteamNetworkingMessage_t.FromIntPtr(got[i]); if(first<0) first=System.Runtime.InteropServices.Marshal.ReadByte(m.m_pData,1); if(System.Runtime.InteropServices.Marshal.ReadByte(m.m_pData)==0) whole++; bytes+=m.m_cbSize; Steamworks.SteamNetworkingMessage_t.Release(got[i]); } yield return null; }
    Check($"the world arrived: {bytes/1024} KB, {whole} messages, first {(Msg)first}",first==(int)Msg.Welcome&&whole>20);
    Steamworks.SteamGameServerNetworkingSockets.GetDetailedConnectionStatus(c,out string how,4096); File.WriteAllText(Path.Combine(dir,"how.txt"),how);
    Steamworks.SteamGameServerNetworkingSockets.CloseConnection(c,0,"",false); yield return Secs(1); Steamworks.GameServer.Shutdown(); }

  /// Only starts and quits again: quit_solo never touches the network, quit_host quits with the game still open.
  IEnumerator QuitRun(){ yield return Secs(1); if(role.StartsWith("quit_join")){ yield return Wait("code",()=>File.Exists(Path.Combine(dir,role.Replace("join","host")+".code")),30); yield return Secs(1); g.Net.Join(File.ReadAllText(Path.Combine(dir,role.Replace("join","host")+".code"))); yield return Wait("joined",()=>g.Net.Guest,20); }
    else if(!role.StartsWith("quit_menu")){ g.Main.Prepare(Worlds.Fresh(role)); g.Main.Play(); if(role.StartsWith("quit_host")) { g.Net.Host(); yield return Wait("code",()=>g.Net.Code!=null,20); File.WriteAllText(Path.Combine(dir,role+".code"),g.Net.Code); } }
    yield return Secs(role.StartsWith("quit_host")?9:3); Log("quits"); Application.Quit(0); }

  IEnumerator Join(string nick,int mascot){ g.Main.Show(MainMenu.Page.Multiplayer); yield return null; string code=File.ReadAllText(Path.Combine(dir,"code.txt")); foreach(char c in code.ToLowerInvariant()) g.Main.Type(c); yield return null; yield return null; Shot("menu"); yield return Secs(0.4f);
    Options.Nick=nick; Options.Mascot=mascot; g.Main.Type('\r'); yield return Wait("joined",()=>g.Playing&&g.Net.Guest,60); }

  IEnumerator GuestRun(){ g.Net.Join("ABC"); Check("too short: "+g.Net.Trouble,g.Net.Trouble!=null&&!g.Net.Joining); g.Net.Join("ZZZZZ2"); yield return Wait("steam does not know this code",()=>g.Net.Trouble!=null&&!g.Net.Joining,20); Log(g.Net.Trouble); int files=Worlds.List().Count; yield return For("open"); yield return Join("Gustav",3);
    Check("money of the host "+g.Player.Money,g.Player.Money==1000000); Check("old hole is here",g.Sand.Height(-50,-45)<SandField.NaturalHeight(-50,-45)-0.3f); Check("only hands",g.Player.Tier==0&&!g.Player.Owns(1)); yield return Wait("host's name",()=>Mate(0)!=null&&Mate(0).Name=="Hanna"&&Mate(0).Mascot==0,5);
    Put(4,-21,-60,10); yield return Secs(1.2f); Flag("g_moved"); yield return For("h_emote"); Check("host waves",Mate(0).Body.Emoting); Shot("see_host"); yield return Secs(0.3f);
    for(int i=0;i<60;i++){ g.Sand.Dig(new Vector3(30,0,-30),3,900); yield return null; } Flag("g_dug"); yield return For("h_watch"); { var me=Mate(0).transform.position; var dir=(me-g.Player.transform.position).normalized; g.Attacks.Strike(Sahara.Tools.All[13],me-dir*12,me+dir*20,1,0); } yield return For("h_sawpaw");
    yield return For("h_both"); for(int i=0;i<180;i++){ g.Sand.Dig(new Vector3(45-i*0.03f,0,-32.5f),3.5f,900); yield return null; } Flag("g_bothdone");
    yield return For("h_sand1"); var d=Differ(Path.Combine(dir,"sand1.bin")); Check($"same sand: {d.n} points differ, worst {d.worst} mm",d.n==0); Check("same pixels free "+g.Sand.CleanPixels,g.Sand.CleanPixels>0); Flag("g_sand1");
    yield return For("h_money"); long m=g.Player.Money; g.Player.AddMoney(5000); yield return Secs(1); Check("till is right "+(g.Player.Money-m),g.Player.Money-m==5000); Flag("g_sold"); yield return Secs(1.5f);
    g.Menu.Show(); g.Menu.Select(0); g.Menu.PressCard(0); yield return Wait("bucket",()=>g.Player.Owns(1)&&g.Player.Tier==1,5); yield return Secs(0.4f); Shot("shop"); yield return Secs(0.3f); g.Menu.Hide();
    Check("ask jar",g.Net.Ask(It(Shelf.Sales,0))); yield return Wait("jar",()=>g.Upgrades.SandPrice==1.5f,5); yield return Secs(0.1f); Check("ask bob at once",g.Net.Ask(It(Shelf.Robots,0))); yield return Wait("bob",()=>g.Upgrades.Robots==1,5); yield return Secs(0.6f); Flag("g_bought");
    yield return For("h_bought"); yield return Wait("garages and gerda",()=>g.Upgrades.Owned(It(Shelf.Machines,2))&&g.Upgrades.HelperLevel(0)==1&&g.Helpers.Title(0)=="Uschi",5); yield return Secs(1); Check("gerda walks here "+g.Helpers.Of(0)?.position,g.Helpers.Of(0)!=null);
    var car=g.Base.Garaged(1); car.transform.position=new Vector3(-32,g.Sand.Height(-32,-10),-10); g.Player.Board(car); yield return Secs(0.8f); Flag("g_rides"); yield return For("h_sawride"); yield return Secs(4);
    g.Player.TestMove=new Vector2(0,1); g.Player.TestWork=true; yield return Secs(5); g.Player.TestMove=Vector2.zero; yield return Secs(1.5f); g.Player.TestWork=false; Log("drove to "+car.transform.position+" load "+car.Load); Check("sand in the tank",car.Load>10); yield return Secs(1); Check("out",g.Player.Leave()); var at=car.transform.position; float load=car.Load; Flag("g_drove");
    yield return For("h_car"); var t=File.ReadAllText(Path.Combine(dir,"car.txt")).Split(' ').Select(float.Parse).ToArray(); Check($"comb at the same place, {Math.Abs(t[0]-at.x)+Math.Abs(t[1]-at.z):0.00} m, {t[2]-load:0} L",Math.Abs(t[0]-at.x)+Math.Abs(t[1]-at.z)<0.3f&&Math.Abs(t[2]-load)<1);
    Flag("g_seat"); while(car.Driver<0) yield return null; car.Driver=-1; g.Player.Board(car); yield return Wait("thrown out",()=>!g.Player.Ride&&car.Driver==0,5); Flag("g_thrown");
    yield return For("h_truck"); var truck=g.Base.Garaged(2); yield return Wait("truck stands out there",()=>truck.AwayFromHome&&truck.Driver<0,5); g.Player.TestFill(1); float mine=g.Player.Load; Flag("g_bag"); g.Player.Fill(truck); Check("bag is empty",g.Player.Load<0.5f); g.Helpers.Name(0,"Gustavs Oma"); g.Net.Rename(0,"Gustavs Oma"); File.WriteAllText(Path.Combine(dir,"load.txt"),mine.ToString()); Flag("g_loaded"); yield return For("h_trucked"); yield return Secs(0.5f); Check($"truck is as full as at the host {truck.Load}",Mathf.Abs(truck.Load-float.Parse(File.ReadAllText(Path.Combine(dir,"truck.txt"))))<0.5f); Check("name stays",g.Helpers.Title(0)=="Gustavs Oma"); Flag("g_trucked");
    // a find: dig next to it and walk over it
    yield return Secs(1); g.Finds.Nearest(new Vector3(0,0,-20),out var f); for(int i=0;i<40;i++){ g.Sand.Dig(new Vector3(f.x,0,f.z),2.5f,4000); yield return null; } Put(f.x,f.z); yield return Wait("find in the pocket",()=>g.Player.Pockets.Count==1,8); File.WriteAllText(Path.Combine(dir,"finds.txt"),string.Join(" ",g.Finds.Left())); Flag("g_find"); yield return Secs(1);
    int kind=g.Player.Pockets[0].kind; g.Base.Museum.Deliver(g.Player,kind); yield return Wait("museum",()=>g.Base.Museum.Has(kind),5); Flag("g_museum");
    Check("one more in the pocket",g.Player.Pocket(22)&&!g.Player.Pocket(22)); g.Net.SendKit();
    yield return For("h_peak"); yield return Wait("mountain falls here",()=>g.Mountains.Count==1,25); yield return For("h_spin",60); yield return Secs(0.3f); Check("watching roulette",g.Base.Casino.Spinning); long before=g.Player.Money; yield return Secs(7.5f); Check("zero",g.Base.Casino.Last==0&&!g.Base.Casino.Spinning); Put(-2,-16,200,8);
    yield return For("h_sand2",60); var e=Differ(Path.Combine(dir,"sand2.bin")); Check($"still the same sand: {e.n} points differ, worst {e.worst} mm",e.n==0); Flag("g_sand2");
    g.BackToMenu(); yield return Secs(3); g=FindFirstObjectByType<SaharaGame>(); g.Player.TestMode=true; Check("back in the menu",!g.Playing&&g.Main.Open); Check("no world of the host on this disk",Worlds.List().Count<=Math.Max(files,1)&&!Worlds.List().Exists(x=>x.Id=="")); Flag("g_left");
    yield return For("h_rejoin"); yield return Join("Gustav",3); Check("tools are still there, the find is in the museum",g.Player.Owns(1)&&g.Player.Pockets.Count==0&&g.Base.Museum.Has(22)); Check("names and truck after joining again",g.Helpers.Title(0)=="Gustavs Oma"&&g.Base.Garaged(2).Load>1); Check("mountain is still flat",g.Mountains.Count==1); yield return Secs(1); Flag("g_back");
    yield return For("h_finale"); yield return Wait("finale here, too",()=>g.Finale.Running,10); yield return Secs(1); Flag("g_finale"); yield return For("h_bye"); yield return Secs(5); g=FindFirstObjectByType<SaharaGame>(); Check("host gone: "+Net.Farewell,!g.Playing&&g.Main.Current==MainMenu.Page.Multiplayer&&Net.Farewell!=null); Shot("farewell"); yield return Secs(0.5f); }

  IEnumerator LateRun(){ yield return For("late_go",240); yield return Join("Lotte",5); yield return Wait("sees both",()=>Mate(0)!=null&&Mate(1)!=null,5); Put(0,-15,190,8); yield return Wait("joined during the fall, flat now",()=>g.Mountains.Count==1,25); Check("sold things are known",g.Upgrades.SandPrice==1.5f&&g.Upgrades.Robots==1&&g.Base.Museum.Count==1);
    yield return For("h_sand2",60); var e=Differ(Path.Combine(dir,"sand2.bin")); Check($"same sand: {e.n} points differ, worst {e.worst} mm",e.n==0); Shot("see"); yield return Secs(0.5f); Flag("l_sand2");
    foreach(var junk in new[]{new byte[]{0,255,1},new byte[]{0},new byte[]{0,9,9,9},new byte[300000]}){ var ip=new Steamworks.SteamNetworkingIPAddr(); ip.Clear(); ip.SetIPv4(0x7f000001,47777); var c=Steamworks.SteamNetworkingSockets.ConnectByIPAddress(ref ip,0,new Steamworks.SteamNetworkingConfigValue_t[0]); yield return Secs(0.7f);
      var h=System.Runtime.InteropServices.GCHandle.Alloc(junk,System.Runtime.InteropServices.GCHandleType.Pinned); var sent=Steamworks.SteamNetworkingSockets.SendMessageToConnection(c,h.AddrOfPinnedObject(),(uint)junk.Length,8,out _); h.Free(); Log("junk "+sent); yield return Secs(0.3f); Steamworks.SteamNetworkingSockets.CloseConnection(c,0,"",false); }
    g.Player.Board(g.Base.Garaged(0)); yield return Secs(2); Log(fails==0?"ALL GOOD":"FAILS "+fails); yield return Secs(0.2f); System.Diagnostics.Process.GetCurrentProcess().Kill(); }
}
