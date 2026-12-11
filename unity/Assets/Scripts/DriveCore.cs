// Original simulation, independent of Unity so its rules can be tested directly.
using System;
namespace RovaStudio {
    public sealed class DriveCore {
        public float Speed { get; private set; }
        public float Heading { get; private set; }
        public float X { get; private set; }
        public float Z { get; private set; }
        public DriveCore(float x,float z) { Reset(x,z); }
        public void Reset(float x,float z) { X=x; Z=z; Speed=0; Heading=0; }
        static float Clamp(float x,float lo,float hi) { return Math.Max(lo,Math.Min(hi,x)); }
        static float Approach(float x,float target,float step) {
            return x<target ? Math.Min(target,x+step):Math.Max(target,x-step);
        }
        public void Tick(float throttle,float steering,bool brake,float delta,Func<float,float,bool> canOccupy) {
            if (float.IsNaN(delta)||float.IsInfinity(delta)||delta<=0) return;
            if (float.IsNaN(steering)) steering=0;
            if (float.IsNaN(throttle)) throttle=0;
            float dt=Clamp(delta,0,0.05f), t=Clamp(throttle,-1,1), steer=Clamp(steering,-1,1);
            float target=brake?0:t>=0?t*22:t*7;
            Speed=Approach(Speed,target,(brake?22:t==0?8:11)*dt);
            Heading=(Heading+steer*Clamp(Speed/5,-1,1)*96*dt+360)%360;
            double angle=Heading*Math.PI/180;
            float nx=X+(float)Math.Sin(angle)*Speed*dt,nz=Z+(float)Math.Cos(angle)*Speed*dt;
            if (canOccupy==null||canOccupy(nx,nz)) { X=nx; Z=nz; } else Speed=0;
        }
    }
    public sealed class Delivery {
        public int Stage { get; private set; }
        public const int TotalStops=2;
        public bool Complete { get { return Stage>=TotalStops; } }
        public string ProgressLabel { get { return Complete?"Delivered 2/2":Stage==0?"Stop 1/2: pickup":"Stop 2/2: drop-off"; } }
        public float DistanceToStop(float x,float z) {
            if(Complete||float.IsNaN(x)||float.IsNaN(z)||float.IsInfinity(x)||float.IsInfinity(z)) return -1;
            double dz=(double)z-(Stage==0?DistrictMap.PickupZ:DistrictMap.DropoffZ);
            double distance=Math.Sqrt((double)x*x+dz*dz);
            return distance<=float.MaxValue?(float)distance:-1;
        }
        public bool Tick(float x,float z,float speed) {
            if(Complete||Math.Abs(speed)>3) return false;
            float tx=0, tz=Stage==0?DistrictMap.PickupZ:DistrictMap.DropoffZ;
            float dx=x-tx,dz=z-tz;
            if(dx*dx+dz*dz>25) return false;
            Stage++;
            return true;
        }
        public void Reset(){Stage=0;}
    }
    public static class DistrictMap {
        public const float RidgeCenterZ=260f;
        public const float PickupZ=40f;
        public const float DropoffZ=300f;
        const float Half=98f, RoadHalf=7f;
        static bool OnGrid(float x,float localZ) {
            if (Math.Abs(x)>Half || Math.Abs(localZ)>Half) return false;
            double nearX=Math.Abs(x-Math.Round(x/40.0)*40);
            double nearZ=Math.Abs(localZ-Math.Round(localZ/40.0)*40);
            return nearX<RoadHalf || nearZ<RoadHalf;
        }
        public static bool CanDrive(float x,float z) {
            if (float.IsNaN(x)||float.IsInfinity(x)||float.IsNaN(z)||float.IsInfinity(z)) return false;
            return OnGrid(x,z) || OnGrid(x,z-RidgeCenterZ) ||
                   (z>=Half && z<=RidgeCenterZ-Half && Math.Abs(x)<RoadHalf);
        }
        public static string Area(float z) {
            if(z<Half) return "Harbor District";
            if(z>RidgeCenterZ-Half) return "Ridge Heights";
            return "Bay Bridge";
        }
    }
}
