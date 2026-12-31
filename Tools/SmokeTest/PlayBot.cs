using System; using System.Collections.Generic; using System.Globalization; using System.Linq; using UnityEditor; using UnityEngine; using Sahara; using Terrain=Sahara.Terrain; using Tools=Sahara.Tools;
/// Plays the whole game without pictures, on the real sand grid with the real numbers of the game, and measures how long it takes.
/// BOT_PLAN=1 turns it round: everything is bought at the minute written down in Plan, and the bot prints the price that fits.
public static class PlayBot {
  static float Env(string n,float d)=>float.TryParse(Environment.GetEnvironmentVariable(n),NumberStyles.Float,CultureInfo.InvariantCulture,out var v)?v:d;
  static readonly (float min,string name)[] Plan={ (1.5f,"Beach Bucket"),(4,"Dustpan Deluxe"),(6.5f,"Burning Flip-Flops"),(9.5f,"Crumb Sucker 3000"),(12.5f,"Duct Tape"),(16,"Luxury Label"),(20,"Grandma's Vacuum"),(24,"Bob"),(29,"Backwards Leafblower"),(35,"Trolley Turbo"),(39,"Forty Espressos"),(44,"Rent-an-Elephant"),(48,"Red Button"),(53,"Hourglass Deal"),(57,"Rocco Raccoon"),(62,"Sandzooka"),(67,"Pocket Backpack"),(72,"Tornado in a Can"),(79,"The Big Comb"),(83,"Bob's Cousins"),(88,"Grandma Gerda"),(94,"Octo-Vac"),(99,"Bathtub Tank"),(104,"Black Hole Jam"),(108,"Rocco Raccoon"),(113,"Sand Express"),(118,"Spring Boots"),(124,"Hungry Shark"),(132,"Professor Mole"),(137,"Moon Sand Scam"),(142,"Grandma Gerda"),(147,"Bottomless Bag"),(152,"Shrink Ray"),(158,"Boomer"),(163,"More Nozzles"),(169,"Ctrl+Z"),(174,"Sand Express"),(178,"Nuclear Bobs"),(184,"Portal to Mars"),(192,"Cow Abductor 9000"),(197,"Boomer"),(201,"Rocco Raccoon"),(206,"Grandma Gerda"),(213,"The Holy Vacuum"),(219,"Sand Express"),(225,"Boomer") };
  class Worker { public Vector3 At, Goal; public float Next, Clock, Load; public int Phase; }
  public static void Run(){
    System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
    float skill=Env("BOT_SKILL",0.8f), fuss=Env("BOT_FUSS",6), dt=0.2f, limit=Env("BOT_LIMIT",330); bool plan=Env("BOT_PLAN",0)>0; var sw=System.Diagnostics.Stopwatch.StartNew(); int planned=0;
    var s=new GameObject("Sand").AddComponent<SandField>(); s.Build(false);
    var shop=new Upgrades(null); var items=shop.Categories.SelectMany(c=>c.Items).ToList(); var got=new HashSet<Item>();
    double money=0,t=0,foot=0,wheel=0; var pos=new Vector3(0,0,-20); int mark=0; double[] marks={0.1,1,5,10,25,50,75,90,95,99}; string m2=""; var log=new List<string>(); double lastBuy=0,longest=0; string gap0="";
    int L(Shelf sh)=>shop.Find(sh).Items.Count(got.Contains); int H(int i)=>shop.Find(Shelf.Helpers).Items[i].Level; bool Has(Shelf sh,int i)=>got.Contains(shop.Find(sh).Items[i]);
    var crew=Enumerable.Range(0,7).Select(i=>new Worker{At=new Vector3(i%2==0?-34:33,0,i*5-15),Clock=i*11}).ToArray(); var rnd=new System.Random(3);
    double Pct()=>s.RemovedLitres/s.TotalLitres*100; float Fame()=>1+0.02f*Mathf.Floor(24*(1-Mathf.Exp(-(float)Pct()/11)));
    float Price()=>Upgrades.Prices[L(Shelf.Sales)]*0.1f; float Home(Vector3 p)=>new Vector2(p.x-20,p.z).magnitude;
    (float R,float B,float rad,float v,float walk) Gear(int id)=>id>=100
      ?(Machine.All[id-100].Rate*(Has(Shelf.Tuning,2)?Upgrades.MoreSuction:1),Machine.All[id-100].Tank*(Has(Shelf.Tuning,1)?Upgrades.BigTank:1),Machine.All[id-100].Radius,Machine.All[id-100].Speed*0.7f*(Has(Shelf.Tuning,0)?Upgrades.FastDrive:1),Machine.All[id-100].Speed*(Has(Shelf.Tuning,0)?Upgrades.FastDrive:1))
      :(Tools.All[id].Rate,Tools.All[id].Bag*Upgrades.Bags[L(Shelf.Bags)],Tools.All[id].Radius,5.2f*Upgrades.Walks[L(Shelf.Boots)],8.5f*Upgrades.Walks[L(Shelf.Boots)]);
    // litres per second including the way home: how good is this thing right now
    float Worth(int id,float d){ var g=Gear(id); float rate=g.R*skill*0.75f, thin=g.v*g.rad*(id==101?6:2)*900*0.6f; rate=rate*thin/(rate+thin); return g.B/(g.B/rate+2*d/g.walk+2+fuss); }
    (float v,int id) Best(float d){ (float,int) b=(Worth(0,d),0); for(int i=1;i<16;i++) if(got.Contains(items[i-1])){ float v=Worth(i,d); if(v>b.Item1) b=(v,i); } for(int i=0;i<Machine.All.Length;i++) if(Has(Shelf.Machines,i)){ float v=Worth(100+i,d); if(v>b.Item1) b=(v,100+i); } return b; }
    double Helped(){ double litres=0; for(int i=0;i<4;i++){ int l=H(i); if(l==0||i==Helpers.Coon) continue; var w=crew[i]; w.Clock+=dt; if(w.Phase==0&&w.Clock%(Helpers.Shift[l]+Helpers.Nap[l])>Helpers.Shift[l]) continue;
        if(i==Helpers.Granny){ if((w.Next-=dt)<=0){ w.Next=1.5f; s.NearestSand(w.At+new Vector3(rnd.Next(-5,5),0,rnd.Next(-5,5)),out w.Goal); } w.At=Vector3.MoveTowards(w.At,w.Goal,4*dt); litres+=s.Dig(w.At,Helpers.Broom[l],Helpers.Sweep[l]*dt); }
        else if(i==Helpers.Boomer){ if((w.Next-=dt)<=0){ w.Next=Helpers.Fuse[l]+3; if(s.NearestSand(w.At+new Vector3(rnd.Next(-14,14),0,rnd.Next(-14,14)),out var c)){ w.At=c; for(int q=0;q<3;q++) litres+=s.Dig(c,Helpers.Crater[l]*(1-0.2f*q),Helpers.Blast[l]/3); } } }
        else if(w.Phase==0){ if((w.Next-=dt)<=0){ w.Next=2; s.NearestSand(w.At,out w.Goal); } w.At=Vector3.MoveTowards(w.At,w.Goal,6*dt); w.Load+=s.Dig(w.At,Helpers.Snout[l],Mathf.Min(Helpers.Haul[l]-w.Load,Helpers.Haul[l]/Helpers.FillTime*dt)); if(w.Load>=Helpers.Haul[l]-2){ w.Phase=1; w.Next=Home(w.At)/10*2+Helpers.PourTime+6; } }
        else if((w.Next-=dt)<=0){ w.Phase=0; litres+=w.Load; w.Load=0; } }
      int bobs=L(Shelf.Robots); for(int i=0;i<(bobs==0?0:bobs==1?1:3);i++){ var w=crew[4+i]; if((w.Next-=dt)<=0){ w.Next=5; w.Goal=w.At+new Vector3(rnd.Next(-12,12),0,rnd.Next(-12,12)); w.Goal=Terrain.Keep(w.Goal,4); } w.At=Vector3.MoveTowards(w.At,w.Goal,2.2f*dt); litres+=s.Dig(w.At,bobs==3?2.2f:1.4f,(bobs==3?Robots.Nuclear:Robots.Plain)*dt); }
      return litres; }
    bool On()=>s.CleanPixels<s.TotalPixels*Finale.Part&&sw.Elapsed.TotalSeconds<limit;
    void Take(Item i){ log.Add($"{t/60:0}min({Pct():0.##}%) {i.Name}{(i.Prices!=null?" "+(i.Level+1):"")}"); if(t-lastBuy>longest){ longest=t-lastBuy; gap0=i.Name; } lastBuy=t; if(i.Prices!=null){ i.Level++; if(i.Level>=i.Prices.Length) got.Add(i); else { i.Price=i.Prices[i.Level]; i.Need=i.Needs[i.Level]; } } else got.Add(i); t+=8; }
    while(On()&&t<12*3600){
      if(!s.NearestSand(pos,out var goal)) break;
      int id=Best(Home(goal)).id; var g=Gear(id); float load=0,next=0; double t0=t; int idle=0;
      while(load<g.B-0.5f&&t-t0<420&&On()){
        if(next<=0){ if(!s.NearestSand(pos,out goal)) break; next=0.3f; }
        var way=goal-pos; way.y=0; float gap=way.magnitude, stop=g.rad*0.35f; if(gap>stop) pos+=way/gap*Mathf.Min(g.v*dt,gap-stop);
        float dug=0, want=Mathf.Min(g.R*dt,g.B-load);
        if(gap<g.rad+3){ var f=gap>0.1f?way/gap:Vector3.forward; if(id==101){ var side=Vector3.Cross(Vector3.up,f); for(int i=-1;i<=1;i++) dug+=s.Dig(pos+f+side*i*2.1f,g.rad,want/3); } else dug=s.Dig(id>=100?pos+f*stop*0.5f:goal,g.rad,want); }
        load+=dug; money+=Helped()*Price()*Fame(); t+=dt/skill; if(id>=100) wheel+=dt/skill; else foot+=dt/skill; next-=dt; if(dug<=0&&++idle>3000) break;
      }
      float trip=(t-t0>=420?0:1)*Home(pos)*2/(g.walk*0.9f)+2+fuss; for(float q=0;q<trip;q+=dt) money+=Helped()*Price()*Fame(); t+=trip; money+=Mathf.Min(load,g.B)*Price()*Fame();
      if(plan){ while(planned<Plan.Length&&t>=Plan[planned].min*60*Env("BOT_PACE",0.85f)&&money>1){ var i=items.First(x=>x.Name==Plan[planned].name); Debug.Log($"PLAN {i.Name}|{i.Level}|{t/60:0.0}|{Pct():0.00000}|{money:0}"); money=0; Take(i); planned++; } }
      else for(int guard=0;guard<40;guard++){
        // whatever pays back fastest, one step per shelf, like the shop allows it
        Item pick=null; double best=0; float d=Home(pos), now=Best(d).v*Price();
        foreach(var i in items){ if(got.Contains(i)||i.Price>money||Pct()<i.Need) continue; var b=shop.Before(i); if(b!=null&&!got.Contains(b)) continue;
          double gain; if(i.Prices!=null) gain=now*(i.Index==Helpers.Coon?0.03:0.12); else if(i.Category.Shelf==Shelf.Robots) gain=now*0.05; else { got.Add(i); gain=Best(d).v*Price()-now; got.Remove(i); if(i.Category.Shelf is Shelf.Tools or Shelf.Machines or Shelf.Tuning) gain=Math.Max(gain,now*0.04); }
          gain/=i.Price; if(gain>best){ best=gain; pick=i; } }
        if(pick==null) break; money-=pick.Price; Take(pick); }
      while(mark<marks.Length&&Pct()>=marks[mark]) m2+=$"{marks[mark++]}%={t/3600:0.00}h ";
    }
    Debug.Log($"BOT result skill={skill} hours={t/3600:0.00} pixels={100.0*s.CleanPixels/s.TotalPixels:0.00}% litres={Pct():0.00}% digging: tools {foot/(foot+wheel)*100:0}% vehicles {wheel/(foot+wheel)*100:0}% money={money:N0} bought {log.Count} longest wait {longest/60:0}min for {gap0} real={sw.Elapsed.TotalSeconds:0}s");
    Debug.Log("BOT marks "+m2); Debug.Log("BOT buys "+string.Join(", ",log));
    EditorApplication.Exit(0);
  }
}
