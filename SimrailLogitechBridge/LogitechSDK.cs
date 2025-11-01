namespace SimrailLogitechBridge;

using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

public class LogitechSDK
{
    #region definitions
    public const int MaxControllerCount = 4;

    public enum ButtonsG920 : int
    {
        LeftPadA,
        LeftPadB,
        LeftPadX,
        LeftPadY,
        ShifterRight,
        ShifterLeft,
        MenuButton, // Right side center button
        AltButton, // Left side center button
        RSB,
        LSB,
        XBoxLogo
    }

    public enum ForceMode
    {
        None = -1,
        Spring,
        Constant,
        Damper,
        SideCollision,
        FrontalCollision,
        DirtRoad,
        BumpyRoad,
        SlipperyRoad,
        SurfaceEffect,
        ForceEffects,
        SoftStop,
        CarAirborne
    }

    public enum PeriodicType
    {
        None = -1,
        Sine,
        Square,
        Triangle
    }

    public enum DeviceType
    {
        None = -1,
        Wheel,
        Joystick,
        Gamepad,
        Other,
        DeviceTypes
    }

    public enum Manufacturer
    {
        None = -1,
        Logitech,
        Microsoft,
        Other
    }

    public enum ModelTypes
    {
        G27,
        DrivingForceGT,
        G25,
        MomoRacing,
        MomoForce,
        DrivingForcePro,
        DrivingForce,
        NascarRacingWheel,
        FormulaForce,
        FormulaForceGP,
        Force3DPro,
        Extreme3DPro,
        Freedom24,
        Attack3,
        Force3D,
        StrikeForce3D,
        G940Joystick,
        G940Throttle,
        G940Pedals,
        Rumblepad,
        Rumblepad2,
        CordlessRumblePad2,
        CordlessGamepad,
        DualActionGamepad,
        PrecisionGamepad2,
        Chillstream,
        G29,
        G920,
        ModelCount
    }

    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    public struct LogiControllerPropertiesData
    {
        public bool forceEnable;
        public int overallGain;
        public int springGain;
        public int damperGain;
        public bool defaultSpringEnabled;
        public int defaultSpringGain;
        public bool combinePedals;
        public int wheelRange;
        public bool gameSettingsEnabled;
        public bool allowGameSettings;

        public override string ToString()
        {
            return "LogiControllerPropertiesData{"
                + "forceEnable=" + forceEnable.ToString()
                + ", overallGain=" + overallGain.ToString()
                + ", springGain=" + springGain.ToString()
                + ", damperGain=" + damperGain.ToString()
                + ", defaultSpringEnabled=" + defaultSpringEnabled.ToString()
                + ", defaultSpringGain=" + defaultSpringGain.ToString()
                + ", combinePedals=" + combinePedals.ToString()
                + ", wheelRange=" + wheelRange.ToString()
                + ", gameSettingsEnabled=" + gameSettingsEnabled.ToString()
                + ", allowGameSettings=" + allowGameSettings.ToString()
                + "}";
        }
    }


    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    public struct DIJOYSTATE2ENGINES
    {
        public int lX;              /* x-axis position              */
        public int lY;              /* y-axis position              */
        public int lZ;              /* z-axis position              */
        public int lRx;             /* x-axis rotation              */
        public int lRy;             /* y-axis rotation              */
        public int lRz;             /* z-axis rotation              */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public int[] rglSlider;     /* extra axes positions         */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public uint[] rgdwPOV;      /* POV directions               */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
        public byte[] rgbButtons;   /* 128 buttons                  */
        public int lVX;             /* x-axis velocity              */
        public int lVY;             /* y-axis velocity              */
        public int lVZ;             /* z-axis velocity              */
        public int lVRx;            /* x-axis angular velocity      */
        public int lVRy;            /* y-axis angular velocity      */
        public int lVRz;            /* z-axis angular velocity      */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public int[] rglVSlider;    /* extra axes velocities        */
        public int lAX;             /* x-axis acceleration          */
        public int lAY;             /* y-axis acceleration          */
        public int lAZ;             /* z-axis acceleration          */
        public int lARx;            /* x-axis angular acceleration  */
        public int lARy;            /* y-axis angular acceleration  */
        public int lARz;            /* z-axis angular acceleration  */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public int[] rglASlider;    /* extra axes accelerations     */
        public int lFX;             /* x-axis force                 */
        public int lFY;             /* y-axis force                 */
        public int lFZ;             /* z-axis force                 */
        public int lFRx;            /* x-axis torque                */
        public int lFRy;            /* y-axis torque                */
        public int lFRz;            /* z-axis torque                */
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public int[] rglFSlider;    /* extra axes forces            */
    };
    #endregion

    #region P/Invokes
    /// <summary>
    /// Make necessary initializations, if there is not another instance already running with an existing window.
    /// </summary>
    /// <param name="ignoreXInputControllers">If set to true, the SDK will ignore any X-input controller.</param>
    /// <returns>If the method succeeds, it returns true. Otherwise false. If it returns false, it is because the main window
    /// of your application has not come to foreground yet. This means that the window handler cannot be retrieved yet.</returns>
    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiSteeringInitializeWithWindow(bool ignoreXInputControllers, IntPtr hwnd);

    /// <summary>
    /// Make necessary initializations, if there is not another instance already running. 
    /// Makes sure the main window has come to foreground.
    /// </summary>
    /// <param name="ignoreXInputControllers">If set to true, the SDK will ignore any X-input controller.</param>
    /// <returns>If the method succeeds, it returns true. Otherwise false. If it returns false, it is because the main window
    /// of your application has not come to foreground yet. This means that the window handler cannot be retrieved yet.</returns>
    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiSteeringInitialize(bool ignoreXInputControllers);

    /// <summary>
    /// Looks for the main window handler. If it has been found keeps forces and controller connections up to date. 
    /// It has to be called every frame of your application.
    /// </summary>
    /// <returns>If the function succeeds, it returns true. Otherwise false. The function will return false if LogiSteeringInitialize()
    /// has not been called or it has been unable to find the main window handler.</returns>
    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiUpdate();

    /// <summary>
    /// Returns the state of the controller in the struct DIJOYSTATE2ENGINES. Use this if working with DirectInput from Microsoft Windows, it requires
    /// dinput.h.
    /// </summary>
    /// <param name="index">Index of game controller. Index 0 corresponds to the first game controller. Index 1 to the second game controller.</param>
    /// <returns>DIJOYSTATE2ENGINES struct containing the device's positional information for axes, POVs and buttons.</returns>
    [DllImport("LogitechSteeringWheelEnginesWrapper", CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr LogiGetStateENGINES(int index);

    public static DIJOYSTATE2ENGINES LogiGetStateCSharp(int index)
    {
        DIJOYSTATE2ENGINES ret = new DIJOYSTATE2ENGINES();
        ret.rglSlider = new int[2];
        ret.rgdwPOV = new uint[4];
        ret.rgbButtons = new byte[128];
        ret.rglVSlider = new int[2];
        ret.rglASlider = new int[2];
        ret.rglFSlider = new int[2];
        try
        {
            ret = (DIJOYSTATE2ENGINES)Marshal.PtrToStructure(LogiGetStateENGINES(index), typeof(DIJOYSTATE2ENGINES));
        }
        catch (ArgumentException)
        {
            Debug.Write("Exception caught.");
        }
        return ret;
    }

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiGetDevicePath(int index, StringBuilder str, int size);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiGetFriendlyProductName(int index, StringBuilder str, int size);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiIsConnected(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiIsDeviceConnected(int index, int deviceType);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiIsManufacturerConnected(int index, int manufacturerName);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiIsModelConnected(int index, int modelName);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiButtonTriggered(int index, int buttonNbr);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiButtonReleased(int index, int buttonNbr);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiButtonIsPressed(int index, int buttonNbr);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiGenerateNonLinearValues(int index, int nonLinCoeff);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern int LogiGetNonLinearValue(int index, int inputValue);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiHasForceFeedback(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiIsPlaying(int index, int forceType);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlaySpringForce(int index, int offsetPercentage, int saturationPercentage, int coefficientPercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopSpringForce(int index);

    /// <summary>
    /// Plays a constant force during this update frame.
    /// <br/>
    /// <br/>
    /// A constant force works best when continously updated with a value tied to the physics engine. Tie the steering wheel/joystick
    /// to the car's physics engine via a vector force. This will create a centering spring effect, a sliding effect, a feeling for 
    /// the car's inertia, and depending on the physics engine it should also give side collisions (wheel/joystick jerks in the opposite way
    /// of the wall the car just touched). The vector force could for example be calculated from the lateral force measured at the front tires.
    /// This vector force should be 0 when at a stop or driving straight. When driving through a turn or when driving on a banked surface the vector
    /// force should have a magnitude that grows in a proportional way.
    /// </summary>
    /// <param name="index">Index of controller to apply force to.</param>
    /// <param name="magnitudePercentage">Specifies the magnitude of the constant force effect. A negative value reverses the direction
    /// of the force. Valid ranges are from -100 to 100. Any value outside of that range will be silently clamped.</param>
    /// <returns>True if successful.</returns>
    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayConstantForce(int index, int magnitudePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopConstantForce(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayDamperForce(int index, int coefficientPercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopDamperForce(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlaySideCollisionForce(int index, int magnitudePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayFrontalCollisionForce(int index, int magnitudePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayDirtRoadEffect(int index, int magnitudePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopDirtRoadEffect(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayBumpyRoadEffect(int index, int magnitudePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopBumpyRoadEffect(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlaySlipperyRoadEffect(int index, int magnitudePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopSlipperyRoadEffect(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlaySurfaceEffect(int index, int type, int magnitudePercentage, int period);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopSurfaceEffect(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayCarAirborne(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopCarAirborne(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlaySoftstopForce(int index, int usableRangePercentage);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiStopSoftstopForce(int index);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiSetPreferredControllerProperties(LogiControllerPropertiesData properties);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiGetCurrentControllerProperties(int index, ref LogiControllerPropertiesData properties);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern int LogiGetShifterMode(int index);

    /// <summary>
    /// Sets the operating range of the controller within the range parameter.
    /// </summary>
    /// <param name="index">Index of the game controller to set operating range of.</param>
    /// <param name="range">Range in degrees of controller (360 degrees means -180 to 180)</param>
    /// <returns></returns>
    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiSetOperatingRange(int index, int range);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiGetOperatingRange(int index, ref int range);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern bool LogiPlayLeds(int index, float currentRPM, float rpmFirstLedTurnsOn, float rpmRedLine);

    [DllImport("LogitechSteeringWheelEnginesWrapper", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
    public static extern void LogiSteeringShutdown();

    #endregion
}
