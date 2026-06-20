public static class GlobalConfig
{
    public static float LowBatteryThreshold = 20f;  // 低电量阈值
    public static int VehicleCount = 5;             // 默认车辆数
    public static int CongestionWindowSize = 10;    // 滑动窗口大小
    public static float SchedulerTickInterval = 0.5f; // 调度间隔（秒）

    public static float TimeWeight = 0.5f;    // 时间权重（多目标优化用）
    public static float EnergyWeight = 0.5f;  // 能耗权重（多目标优化用）
}