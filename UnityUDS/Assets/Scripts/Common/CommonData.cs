using System.Collections.Generic;

public class MapNode
{
    public int Id;
    public NodeType Type;
    public float X, Y;
}

public class MapEdge
{
    public int FromId, ToId;
    public float Distance;
    public float SpeedLimit;
    public float CongestionFactor;
    public bool IsClosed;
}

public class Order
{
    public int OrderId;
    public int StartNodeId;
    public int EndNodeId;
    public bool IsUrgent;
    public float CreateTime;
}

public class Vehicle
{
    public int VehicleId;
    public int CurrentNodeId;
    public float Battery;
    public bool IsAvailable;
}