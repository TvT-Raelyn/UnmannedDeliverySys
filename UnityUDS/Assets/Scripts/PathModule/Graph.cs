using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graph
{
    private Dictionary<int, MapNode> nodes = new Dictionary<int, MapNode>();
    private Dictionary<int, List<MapEdge>> adjacency = new Dictionary<int, List<MapEdge>>();

    /// <summary>
    /// 初始化图，传入节点列表和边列表
    /// </summary>
    public void Init(List<MapNode> nodeList, List<MapEdge> edgeList)
    {
        // 清空旧数据
        nodes.Clear();
        adjacency.Clear();

        // 存节点：用 Id 做 key，方便快速查找
        foreach (MapNode node in nodeList)
        {
            nodes[node.Id] = node;
        }

        // 存边：按起点分组，方便 A* 算法取邻居
        foreach (MapEdge edge in edgeList)
        {
            if (!adjacency.ContainsKey(edge.FromId))
            {
                adjacency[edge.FromId] = new List<MapEdge>();
            }
            adjacency[edge.FromId].Add(edge);
        }
    }

    /// <summary>
    /// 根据节点编号获取节点信息
    /// </summary>
    public MapNode GetNode(int nodeId)
    {
        if (nodes.ContainsKey(nodeId))
        {
            return nodes[nodeId];
        }
        return null;
    }

    /// <summary>
    /// 获取从某节点出发的所有道路边
    /// </summary>
    public List<MapEdge> GetEdges(int fromNodeId)
    {
        if (adjacency.ContainsKey(fromNodeId))
        {
            return adjacency[fromNodeId];
        }
        return new List<MapEdge>(); // 没有边就返回空列表，不要返回 null
    }

    /// <summary>
    /// 更新某条边的拥堵系数
    /// </summary>
    public void UpdateCongestion(int fromId, int toId, float newFactor)
    {
        // 遍历从 fromId 出发的所有边，找到 toId 的那条
        if (adjacency.ContainsKey(fromId))
        {
            foreach (MapEdge edge in adjacency[fromId])
            {
                if (edge.ToId == toId)
                {
                    edge.CongestionFactor = newFactor;
                    return;
                }
            }
        }
    }

    /// <summary>
    /// 封闭或开放某条边
    /// </summary>
    public void SetEdgeClosed(int fromId, int toId, bool isClosed)
    {
        if (adjacency.ContainsKey(fromId))
        {
            foreach (MapEdge edge in adjacency[fromId])
            {
                if (edge.ToId == toId)
                {
                    edge.IsClosed = isClosed;
                    return;
                }
            }
        }
    }
}