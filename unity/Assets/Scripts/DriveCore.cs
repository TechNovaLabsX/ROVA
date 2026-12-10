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
        public bool Complete { get { return Stage>=2; } }
        public bool Tick(float x,float z,float speed) {
            if(Complete||Math.Abs(speed)>3) return false;
            float tx=Stage==0?0:80, tz=40;
            float dx=x-tx,dz=z-tz;
            if(dx*dx+dz*dz>25) return false;
            Stage++;
            return true;
        }
        public void Reset(){Stage=0;}
    }
    public static class DistrictMap {
        public static bool CanDrive(float x, float z) {
            // Road centres every 40 m with 14 m clear carriageways.
            if(Math.Abs(x)>98||Math.Abs(z)>98) return false;
            float nearX=(float)Math.Abs(x-Math.Round(x/40.0)*40);
            float nearZ=(float)Math.Abs(z-Math.Round(z/40.0)*40);
            return nearX<7 || nearZ<7;
        }
    }
}
