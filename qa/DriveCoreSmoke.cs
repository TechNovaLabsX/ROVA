using System;
using RovaStudio;
class DriveCoreSmoke {
 static void Check(bool ok,string s){if(!ok) throw new Exception(s);}
 static void Main(){
  var d=new DriveCore(0,0);
  for(int i=0;i<80;i++)d.Tick(1,0,false,.02f,DistrictMap.CanDrive);
  Check(d.Z>10&&d.Speed>0,"accelerate");
  for(int i=0;i<100;i++)d.Tick(0,0,true,.02f,DistrictMap.CanDrive);
  Check(d.Speed==0,"stop");
  for(int i=0;i<50;i++)d.Tick(-1,0,false,.02f,DistrictMap.CanDrive);
  Check(d.Speed<0,"reverse");
  d.Reset(0,95);
  for(int i=0;i<110;i++)d.Tick(1,0,false,.02f,DistrictMap.CanDrive);
  Check(d.Z<=98,"boundary");
  Check(!DistrictMap.CanDrive(20,20)&&DistrictMap.CanDrive(20,0),"block and road");
  var mission=new Delivery();
  Check(!mission.Tick(80,40,0),"route order");
  Check(!mission.Tick(0,40,4),"require low speed");
  Check(mission.Tick(0,40,0)&&mission.Stage==1,"pickup");
  Check(mission.Tick(80,40,0)&&mission.Complete,"delivery");
  Check(!mission.Tick(80,40,0),"complete idempotent");
  Console.WriteLine("PASS: acceleration, stopping, reversing, map collision and ordered delivery.");
 }
}
