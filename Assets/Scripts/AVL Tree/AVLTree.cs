using System;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class AVLTree<TKey, Tvalue> : BinarySearchTree<TKey, Tvalue> where TKey : IComparable<TKey>
{
    public AVLTree() : base()
    {

    }

    protected override TreeNode<TKey, Tvalue> Add(TreeNode<TKey, Tvalue> node, TKey key, Tvalue value)
    {
        node = base.Add(node, key, value);
        return Balance(node);
    }

    protected override TreeNode<TKey, Tvalue> AddOrUpdate(TreeNode<TKey, Tvalue> node, TKey key, Tvalue value)
    {
        node = base.AddOrUpdate(node, key, value);
        return Balance(node);
    }

    protected override TreeNode<TKey, Tvalue> Remove(TreeNode<TKey, Tvalue> node, TKey key)
    {
        node = base.Remove(node, key);
        if (node == null)
            return node;

        return Balance(node);
    }


    protected int BalanceFactor(TreeNode<TKey, Tvalue> node)
    {
        return node == null ? 0 : Height(node.Left) - Height(node.Right);
    }

    protected TreeNode<TKey, Tvalue> RotateRight(TreeNode<TKey, Tvalue> node)
    {
        var leftChild = node.Left;
        var rightSubtreeOfLeftChild = leftChild.Right;

        leftChild.Right = node;
        node.Left = rightSubtreeOfLeftChild;

        UpdateHeight(node);
        UpdateHeight(leftChild);
        return leftChild;
    }

    protected TreeNode<TKey, Tvalue> RotateLeft(TreeNode<TKey, Tvalue> node)
    {
        var rightChild = node.Right;
        var leftSubtreeOfRightChild = rightChild.Left;

        rightChild.Left = node;
        node.Right = leftSubtreeOfRightChild;

        UpdateHeight(node);
        UpdateHeight(rightChild);
        return rightChild;
    }

    protected TreeNode<TKey, Tvalue> Balance(TreeNode<TKey, Tvalue> node)
    {
        int bf = BalanceFactor(node);

        if (bf > 1)
        {
            // LR
            if (BalanceFactor(node.Left) < 0)
            {
                node.Left = RotateLeft(node.Left);
            }
            // LL
            return RotateRight(node);
        }
        else if (bf < -1)
        {
            // RL
            if (BalanceFactor(node.Right) > 0)
            {
                node.Right = RotateRight(node.Right);
            }
            // RR
            return RotateLeft(node);
        }
        return node;
    }

    public bool IsBalanced()
    {
        return IsBalanced(root);
    }

    public bool IsBalanced(TreeNode<TKey, Tvalue> node)
    {
        if (node == null)
            return true;
        
        int bf = BalanceFactor(node);
        if (Mathf.Abs(bf) > 1)
            return false;

        return IsBalanced(node.Left) && IsBalanced(node.Right);
    }
}
