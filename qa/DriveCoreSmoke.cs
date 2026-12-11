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
  d.Reset(85,95);
  for(int i=0;i<110;i++)d.Tick(1,0,false,.02f,DistrictMap.CanDrive);
  Check(d.Z<=98,"boundary");
  Check(!DistrictMap.CanDrive(20,20)&&DistrictMap.CanDrive(20,0),"block and road");
  Check(DistrictMap.CanDrive(0,130),"central bridge");
  Check(!DistrictMap.CanDrive(8,130),"water beside blend");
  Check(DistrictMap.Area(130)=="Bay Bridge","bridge label");
  Check(DistrictMap.Area(280)=="Ridge Heights","ridge label");
  Check(DistrictMap.CanDrive(0,300)&&!DistrictMap.CanDrive(20,280),"ridge roads and blocks");
  Check(!DistrictMap.CanDrive(float.NaN,40),"nonfinite position rejected");
  var trip=new DriveCore(0,92);
  for(int i=0;i<480;i++)trip.Tick(1,0,false,.02f,DistrictMap.CanDrive);
  Check(trip.Z>270&&trip.Z<310,"drive continuously across the bridge into Ridge");
  var mission=new Delivery();
  Check(mission.ProgressLabel=="Stop 1/2: pickup","initial HUD state");
  Check(Math.Abs(mission.DistanceToStop(3,36)-5)<.001,"straight-line pickup distance");
  Check(mission.DistanceToStop(float.NaN,40)==-1,"invalid HUD position");
  Check(!mission.Tick(0,DistrictMap.DropoffZ,0),"route order");
  Check(!mission.Tick(0,40,4),"require low speed");
  Check(mission.Tick(0,40,0)&&mission.Stage==1,"pickup");
  Check(mission.ProgressLabel=="Stop 2/2: drop-off","drop-off HUD state");
  Check(Math.Abs(mission.DistanceToStop(0,40)-260)<.001,"drop-off distance from pickup");
  Check(mission.Tick(0,DistrictMap.DropoffZ,0)&&mission.Complete,"delivery");
  Check(!mission.Tick(0,DistrictMap.DropoffZ,0),"complete idempotent");
  Check(mission.ProgressLabel=="Delivered 2/2"&&mission.DistanceToStop(0,300)==-1,"completion HUD state");
  mission.Reset();
  Check(mission.ProgressLabel=="Stop 1/2: pickup","restart HUD state");
  Console.WriteLine("PASS: acceleration, stopping, reversing, map collision, continuity across the bridge, ordered two-district delivery, and progress and distance states.");
 }
}
