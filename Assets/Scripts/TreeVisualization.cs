using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TreeVisualization : MonoBehaviour
{
    public GameObject nodePrefab;
    public int nodeCount = 10;

    public float horizontalSpacing = 3.0f;
    public float verticalSpacing = 3.0f;

    private readonly Dictionary<object, Vector3> nodePositions = new();
    private BinarySearchTree<int, int> bst;

    private void Start()
    {
        bst = new AVLTree<int, int>();

        // 모든 노드의 좌표 미리 계산 (InOrder 방식 선택)
        int xIndex = 0;
        AssignPositionsInOrder(bst.root, 0, ref xIndex);

        // 트리 생성 및 연결
        if (bst.root != null)
            InstantiateSubtree(bst.root, null);
    }

    private void TreeUpdate()
    {
        GameObject[] nodes = GameObject.FindGameObjectsWithTag("Node");

        foreach (var node in nodes)
        {
            Destroy(node);
        }

        bst.Clear();
        nodePositions.Clear();

        List<int> keys = new List<int>();
        for (int i = 0; i < nodeCount; i++)
        {
            keys.Add(i);
        }

        for (int i = 0; i < keys.Count; i++)
        {
            int temp = keys[i];
            int randomIndex = Random.Range(i, keys.Count);
            keys[i] = keys[randomIndex];
            keys[randomIndex] = temp;
        }

        foreach (int key in keys)
        {
            bst.Add(key, Random.Range(1, 1000));
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            TreeUpdate();

            AssignPositionsPow(bst.root, Vector3.zero, bst.root.Height);
            InstantiateSubtree(bst.root, null);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            TreeUpdate();

            AssignPositionsLevelOrder(bst.root);
            InstantiateSubtree(bst.root, null);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            TreeUpdate();

            int xIndex = 0;
            AssignPositionsInOrder(bst.root, 0, ref xIndex);
            InstantiateSubtree(bst.root, null);
        }
    }

    private void AssignPositionsPow<TKey, TValue>(TreeNode<TKey, TValue> node, Vector3 position, int height)
    {
        if (node == null) return;

        nodePositions[node] = position;

        // TODO: 이번 레벨에서 자식을 좌우로 얼마나 벌릴지 계산
        //   힌트: horizontalSpacing * 0.5f * Mathf.Pow(2, ???)
        // 리프 노드는 높이가 1임. 자식을 가진 노드들부터 기준으로 0.5씩 떨어뜨리려면 최초로 자식을 가지는 노드의 높이가 2이므로 height - 2 임. 
        float offset = horizontalSpacing * 0.5f * Mathf.Pow(2, height - 2);

        Vector3 childBase = position + Vector3.down * verticalSpacing;

        AssignPositionsPow(node.Left, childBase + Vector3.left * offset, height - 1);
        AssignPositionsPow(node.Right, childBase + Vector3.right * offset, height - 1);
    }

    private void AssignPositionsLevelOrder<TKey, TValue>(TreeNode<TKey, TValue> root)
    {
        var levels = new List<List<TreeNode<TKey, TValue>>>();
        var queue = new Queue<(TreeNode<TKey, TValue> node, int depth)>();

        queue.Enqueue((root, 0));

        while (queue.Count > 0)
        {
            var (node, depth) = queue.Dequeue();

            // TODO: levels 리스트 크기가 depth보다 작으면 빈 List를 추가해 늘려준다
            while (levels.Count <= depth) { levels.Add(new List<TreeNode<TKey, TValue>>()); }

            levels[depth].Add(node);

            // TODO: 좌/우 자식을 depth + 1로 큐에 넣기
            if (node.Left != null)
                queue.Enqueue((node.Left, depth + 1));
           
            if (node.Right != null)
                queue.Enqueue((node.Right, depth + 1));
        }

        for (int depth = 0; depth < levels.Count; depth++)
        {
            float y = -depth * verticalSpacing;
            var row = levels[depth];

            for (int i = 0; i < row.Count; i++)
            {
                // TODO: i번째 노드의 x좌표는?
                nodePositions[row[i]] = new Vector3(i * horizontalSpacing, y, 0f);
            }
        }
    }

    private void AssignPositionsInOrder<TKey, TValue>(TreeNode<TKey, TValue> node, int depth, ref int xIndex)
    {
        if (node == null) return;

        // TODO: 왼쪽 서브트리 먼저 방문 (depth + 1)
        AssignPositionsInOrder(node.Left, depth + 1, ref xIndex);

        // TODO: 자신의 좌표 기록 — x는 xIndex 기반, y는 depth 기반
        nodePositions[node] = new Vector3(xIndex * horizontalSpacing, -depth * verticalSpacing, 0f);
        xIndex++;

        // TODO: 오른쪽 서브트리 방문 (depth + 1)
        AssignPositionsInOrder(node.Right, depth + 1, ref xIndex);
    }

    private void InstantiateSubtree<TKey, TValue>(TreeNode<TKey, TValue> node, TreeNode<TKey, TValue> parent)
    {
        // 재귀 종료 조건
        if (node == null) return;

        // 저장된 포지션을 통해 프리팹 생성
        Vector3 currentPos = nodePositions[node];
        GameObject nodeObj = Instantiate(nodePrefab, currentPos, Quaternion.identity);

        // 노드의 텍스트 갱신
        var tmp = nodeObj.GetComponentInChildren<TextMeshPro>();
        if (tmp != null) tmp.text = node.Key.ToString();

        // 연결선 그리기 (자식이 부모한테 선을 연결하는 방식)
        if (parent != null)
        {
            LineRenderer lr = nodeObj.GetComponent<LineRenderer>();
            if (lr != null)
            {
                lr.positionCount = 2;

                // 시작점을 현재 노드
                lr.SetPosition(0, currentPos);      
                // 끝점을 부모 노드
                lr.SetPosition(1, nodePositions[parent]);
            }
        }

        // 재귀 호출
        InstantiateSubtree(node.Left, node);
        InstantiateSubtree(node.Right, node);
    }
}