using System.Collections.Generic;

public class DStarLite
{
    private Graph graph;
    private int startNodeId;
    private int goalNodeId;

    // 算法核心数据
    private Dictionary<int, float> gScore = new Dictionary<int, float>();
    private Dictionary<int, float> rhsScore = new Dictionary<int, float>();
    private Dictionary<int, float> heuristicCache = new Dictionary<int, float>();

    // 优先队列（用 List 模拟）
    private List<int> openSet = new List<int>();
    private List<float> openSetKeys = new List<float>(); // 存储对应的 key 值

    /// <summary>
    /// 初始化动态规划器
    /// </summary>
    public void Init(Graph graph, int startNodeId, int endNodeId)
    {
        this.graph = graph;
        this.startNodeId = startNodeId;
        this.goalNodeId = endNodeId;

        gScore.Clear();
        rhsScore.Clear();
        heuristicCache.Clear();
        openSet.Clear();
        openSetKeys.Clear();

        // 初始化所有节点的 rhs 为无穷大
        // 注意：这里不遍历所有节点，按需初始化
        rhsScore[goalNodeId] = 0;
        gScore[goalNodeId] = float.MaxValue;

        // 将终点加入优先队列
        float key = CalculateKey(goalNodeId);
        openSet.Add(goalNodeId);
        openSetKeys.Add(key);
    }

    /// <summary>
    /// 路况变化后重新规划
    /// </summary>
    public List<int> Replan(int currentNodeId)
    {
        this.startNodeId = currentNodeId;

        // 如果起点变了，更新启发式缓存
        heuristicCache.Clear();

        // 主循环
        while (true)
        {
            // 如果优先队列为空，说明没有路径
            if (openSet.Count == 0)
            {
                return new List<int>();
            }

            // 找到最小的 key
            int minIndex = 0;
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSetKeys[i] < openSetKeys[minIndex])
                {
                    minIndex = i;
                }
            }

            float minKey = openSetKeys[minIndex];

            // 检查当前节点是否需要重新计算
            float currentRhs = GetRhs(startNodeId);
            float currentG = GetG(startNodeId);
            float currentKey = CalculateKey(startNodeId);

            // 如果起点已经是最优，结束
            if (minKey >= currentKey && currentG == currentRhs)
            {
                break;
            }

            // 取出最小节点
            int u = openSet[minIndex];
            openSet.RemoveAt(minIndex);
            openSetKeys.RemoveAt(minIndex);

            float uRhs = GetRhs(u);
            float uG = GetG(u);

            if (uG > uRhs)
            {
                // 过时状态，更新 g
                gScore[u] = uRhs;
                UpdateVertex(u);
            }
            else
            {
                // g <= rhs，需要重新计算
                gScore[u] = float.MaxValue;
                UpdateVertex(u);

                // 更新所有前驱节点
                List<int> predecessors = GetPredecessors(u);
                foreach (int pred in predecessors)
                {
                    UpdateVertex(pred);
                }
            }
        }

        // 重建路径
        return ReconstructPath();
    }

    /// <summary>
    /// 更新一个节点的 rhs 值并重新加入队列
    /// </summary>
    private void UpdateVertex(int u)
    {
        if (u != goalNodeId)
        {
            float minRhs = float.MaxValue;
            List<MapEdge> edges = graph.GetEdges(u);
            foreach (MapEdge edge in edges)
            {
                if (edge.IsClosed) continue;
                int v = edge.ToId;
                float edgeCost = edge.Distance * (1 + edge.CongestionFactor * 0.5f);
                float candidate = GetG(v) + edgeCost;
                if (candidate < minRhs)
                {
                    minRhs = candidate;
                }
            }
            rhsScore[u] = minRhs;
        }

        // 如果 u 在队列中，先移除
        RemoveFromOpenSet(u);

        // 如果 g[u] != rhs[u]，加入队列
        if (GetG(u) != GetRhs(u))
        {
            float key = CalculateKey(u);
            openSet.Add(u);
            openSetKeys.Add(key);
        }
    }

    /// <summary>
    /// 计算节点的 key 值 (k1, k2)
    /// </summary>
    private float CalculateKey(int u)
    {
        float g = GetG(u);
        float rhs = GetRhs(u);
        float h = Heuristic(u, startNodeId);

        // k1 = min(g, rhs) + h
        float k1 = System.Math.Min(g, rhs) + h;
        // k2 = min(g, rhs)
        float k2 = System.Math.Min(g, rhs);

        // 返回组合值（优先比较 k1，再比较 k2）
        return k1 * 10000f + k2;
    }

    /// <summary>
    /// 获取 g 值，不存在则返回无穷大
    /// </summary>
    private float GetG(int u)
    {
        if (gScore.ContainsKey(u))
            return gScore[u];
        return float.MaxValue;
    }

    /// <summary>
    /// 获取 rhs 值，不存在则返回无穷大
    /// </summary>
    private float GetRhs(int u)
    {
        if (rhsScore.ContainsKey(u))
            return rhsScore[u];
        return float.MaxValue;
    }

    /// <summary>
    /// 从优先队列中移除节点
    /// </summary>
    private void RemoveFromOpenSet(int u)
    {
        for (int i = openSet.Count - 1; i >= 0; i--)
        {
            if (openSet[i] == u)
            {
                openSet.RemoveAt(i);
                openSetKeys.RemoveAt(i);
                return;
            }
        }
    }

    /// <summary>
    /// 获取某个节点的前驱节点（指向该节点的边）
    /// </summary>
    private List<int> GetPredecessors(int nodeId)
    {
        List<int> predecessors = new List<int>();

        // 遍历所有节点，检查是否有边指向 nodeId
        // 注意：这里假设节点数量不大，实际项目中可以用逆邻接表优化
        if (graph == null) return predecessors;

        // 获取所有节点（通过 Graph 的 nodes 字典）
        // 由于 Graph 的 nodes 是 private，我们用变通方法：
        // 遍历所有可能的节点 ID（从 0 到 100，假设节点数不超过 100）
        // 实际项目中应该由 Graph 提供 GetNodes() 或 GetPredecessors() 方法
        for (int i = 0; i < 100; i++)
        {
            MapNode node = graph.GetNode(i);
            if (node == null) continue;

            List<MapEdge> edges = graph.GetEdges(i);
            foreach (MapEdge edge in edges)
            {
                if (edge.ToId == nodeId && !edge.IsClosed)
                {
                    predecessors.Add(i);
                    break;
                }
            }
        }

        return predecessors;
    }

    /// <summary>
    /// 启发式函数：欧几里得距离
    /// </summary>
    private float Heuristic(int fromId, int toId)
    {
        // 缓存启发式值
        int key = fromId * 1000 + toId;
        if (heuristicCache.ContainsKey(key))
            return heuristicCache[key];

        MapNode fromNode = graph.GetNode(fromId);
        MapNode toNode = graph.GetNode(toId);

        if (fromNode == null || toNode == null)
            return 0;

        float dx = fromNode.X - toNode.X;
        float dy = fromNode.Y - toNode.Y;
        float h = (float)System.Math.Sqrt(dx * dx + dy * dy);

        heuristicCache[key] = h;
        return h;
    }

    /// <summary>
    /// 从当前起点重建路径到终点
    /// </summary>
    private List<int> ReconstructPath()
    {
        List<int> path = new List<int>();
        int current = startNodeId;

        path.Add(current);

        // 最多走 100 步，防止死循环
        int maxSteps = 100;
        while (current != goalNodeId && maxSteps > 0)
        {
            maxSteps--;

            // 找邻居中 g 值最小的
            List<MapEdge> edges = graph.GetEdges(current);
            float bestG = float.MaxValue;
            int bestNext = -1;

            foreach (MapEdge edge in edges)
            {
                if (edge.IsClosed) continue;
                int next = edge.ToId;
                float nextG = GetG(next);
                if (nextG < bestG)
                {
                    bestG = nextG;
                    bestNext = next;
                }
            }

            if (bestNext == -1 || bestNext == current)
            {
                // 找不到路径
                return new List<int>();
            }

            current = bestNext;
            path.Add(current);
        }

        if (current != goalNodeId)
        {
            return new List<int>(); // 没到终点
        }

        return path;
    }
}