using System.Collections.Generic;
using System.Text;

// 临时定义，等 A 上传正式的 CommonData.cs 后删掉这个类
public class WeightConfig
{
    public float TimeWeight = 0.5f;
    public float EnergyWeight = 0.5f;
}

public class AStarPlanner
{
    // LRU 缓存：key 是起终点+权重字符串，value 是路径列表
    private Dictionary<string, List<int>> cache = new Dictionary<string, List<int>>();
    private LinkedList<string> lruList = new LinkedList<string>(); // 记录使用顺序
    private int cacheMaxSize = 50; // 和 GlobalConfig.LruCacheSize 一致

    /// <summary>
    /// A* 路径规划，综合考虑距离、拥堵系数、能耗、优先级
    /// </summary>
    public List<int> FindPath(Graph graph, int startNodeId, int endNodeId, WeightConfig weights)
    {
        // 生成缓存 key
        string key = MakeKey(startNodeId, endNodeId, weights);

        // 检查缓存
        if (cache.ContainsKey(key))
        {
            // 命中缓存，更新 LRU 顺序
            MoveToRecent(key);
            return cache[key];
        }

        // 缓存未命中，执行 A* 算法
        List<int> path = RunAStar(graph, startNodeId, endNodeId, weights);

        // 存入缓存
        if (path != null && path.Count > 0)
        {
            AddToCache(key, path);
        }

        return path ?? new List<int>();
    }

    /// <summary>
    /// A* 核心算法（用 List 模拟优先队列）
    /// </summary>
    private List<int> RunAStar(Graph graph, int startNodeId, int endNodeId, WeightConfig weights)
    {
        // 用 List 模拟优先队列
        List<int> openSet = new List<int>();
        List<float> openSetCosts = new List<float>();

        Dictionary<int, int> cameFrom = new Dictionary<int, int>();
        Dictionary<int, float> gScore = new Dictionary<int, float>();
        Dictionary<int, float> fScore = new Dictionary<int, float>();

        // 初始化
        openSet.Add(startNodeId);
        openSetCosts.Add(0);
        gScore[startNodeId] = 0;
        fScore[startNodeId] = Heuristic(graph, startNodeId, endNodeId);

        while (openSet.Count > 0)
        {
            // 找到 fScore 最小的节点（模拟优先队列出队）
            int minIndex = 0;
            for (int i = 1; i < openSet.Count; i++)
            {
                int node = openSet[i];
                if (fScore.ContainsKey(node) && fScore[node] < fScore[openSet[minIndex]])
                {
                    minIndex = i;
                }
            }

            int current = openSet[minIndex];
            openSet.RemoveAt(minIndex);
            openSetCosts.RemoveAt(minIndex);

            if (current == endNodeId)
            {
                return ReconstructPath(cameFrom, current);
            }

            List<MapEdge> edges = graph.GetEdges(current);
            foreach (MapEdge edge in edges)
            {
                if (edge.IsClosed) continue;

                int neighbor = edge.ToId;
                float edgeCost = CalculateEdgeCost(edge, weights);
                float tentativeG = gScore[current] + edgeCost;

                if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + Heuristic(graph, neighbor, endNodeId);
                    openSet.Add(neighbor);
                    openSetCosts.Add(fScore[neighbor]);
                }
            }
        }

        return new List<int>();
    }

    /// <summary>
    /// 计算一条边的代价：距离 + 拥堵 + 能耗
    /// </summary>
    private float CalculateEdgeCost(MapEdge edge, WeightConfig weights)
    {
        // 距离代价：距离越短越好
        float distanceCost = edge.Distance * weights.TimeWeight;

        // 拥堵代价：拥堵系数越高，代价越大
        float congestionCost = edge.CongestionFactor * 50f * weights.TimeWeight;

        // 能耗代价：距离 * 拥堵系数（堵车更耗电）
        float energyCost = edge.Distance * (1 + edge.CongestionFactor) * 0.1f * weights.EnergyWeight;

        return distanceCost + congestionCost + energyCost;
    }

    /// <summary>
    /// 启发式函数：欧几里得距离
    /// </summary>
    private float Heuristic(Graph graph, int fromId, int toId)
    {
        MapNode fromNode = graph.GetNode(fromId);
        MapNode toNode = graph.GetNode(toId);

        if (fromNode == null || toNode == null)
        {
            return 0;
        }

        float dx = fromNode.X - toNode.X;
        float dy = fromNode.Y - toNode.Y;
        return (float)System.Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>
    /// 从 cameFrom 字典重建路径
    /// </summary>
    private List<int> ReconstructPath(Dictionary<int, int> cameFrom, int current)
    {
        List<int> path = new List<int>();
        path.Add(current);

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, current);
        }

        return path;
    }

    /// <summary>
    /// 生成 LRU 缓存的 key
    /// </summary>
    private string MakeKey(int startId, int endId, WeightConfig weights)
    {
        return startId + "_" + endId + "_" + weights.TimeWeight.ToString("F2") + "_" + weights.EnergyWeight.ToString("F2");
    }

    /// <summary>
    /// 把某条缓存标记为最近使用
    /// </summary>
    private void MoveToRecent(string key)
    {
        lruList.Remove(key);
        lruList.AddLast(key);
    }

    /// <summary>
    /// 加入缓存，如果满了就淘汰最久没用过的
    /// </summary>
    private void AddToCache(string key, List<int> path)
    {
        // 如果缓存已满，删掉最久没用过的（链表头部）
        if (cache.Count >= cacheMaxSize)
        {
            string oldest = lruList.First.Value;
            lruList.RemoveFirst();
            cache.Remove(oldest);
        }

        cache[key] = path;
        lruList.AddLast(key);
    }
}