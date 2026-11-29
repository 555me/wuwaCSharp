using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;

public class RbTree<T>
{
	private readonly List<RbNode<T>> NodePool = new List<RbNode<T>>();

	private readonly Dictionary<T, RbNode<T>> ItemNodeMap = new Dictionary<T, RbNode<T>>();

	private int Count;

	private RbNode<T>? Root;

	private RbNode<T>? ExtremelyLeftInternal;

	private readonly Comparison<T> Compare;

	public bool IsEmpty => Root == null;

	public int Size => Count;

	public T? ExtremelyLeft
	{
		get
		{
			if (ExtremelyLeftInternal == null)
			{
				return default;
			}
			return ExtremelyLeftInternal.Item;
		}
	}

	public RbTree(Comparison<T> compare)
	{
		Compare = compare;
	}

	public void Clear()
	{
		foreach (KeyValuePair<T, RbNode<T>> item in ItemNodeMap)
		{
			RbNode<T> value = item.Value;
			value.Clear();
			NodePool.Add(value);
		}
		ItemNodeMap.Clear();
		Count = 0;
		Root = null;
		ExtremelyLeftInternal = null;
	}

	public void RemoveExtremelyLeft()
	{
		RemoveInternal(ExtremelyLeftInternal);
	}

	public void Insert(T item)
	{
		if (ItemNodeMap.ContainsKey(item))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "Item已经在RbTree里面了", ("Item", (object)item));
			return;
		}
		RbNode<T> rbNode = null;
		if (NodePool.Count > 0)
		{
			rbNode = NodePool[NodePool.Count - 1];
			NodePool.RemoveAt(NodePool.Count - 1);
		}
		if (rbNode == null)
		{
			rbNode = new RbNode<T>();
		}
		rbNode.Item = item;
		rbNode.IsRed = true;
		InsertInternal(rbNode);
	}

	public void Remove(T item)
	{
		if (!ItemNodeMap.TryGetValue(item, out RbNode<T> value))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "Item不在RbTree里面", ("Item", (object)item));
		}
		else
		{
			RemoveInternal(value);
		}
	}

	private void InsertInternal(RbNode<T> newNode)
	{
		Count++;
		ItemNodeMap[newNode.Item] = newNode;
		if (Root == null)
		{
			Root = newNode;
			Root.IsRed = false;
			ExtremelyLeftInternal = newNode;
			return;
		}
		RbNode<T> rbNode = Root;
		while (true)
		{
			if (Compare(newNode.Item, rbNode.Item) < 0)
			{
				if (rbNode.Left == null)
				{
					rbNode.Left = newNode;
					newNode.Parent = rbNode;
					break;
				}
				rbNode = rbNode.Left;
			}
			else
			{
				if (rbNode.Right == null)
				{
					rbNode.Right = newNode;
					newNode.Parent = rbNode;
					break;
				}
				rbNode = rbNode.Right;
			}
		}
		FixUp(newNode);
		FindRootAndExtremelyLeft();
	}

	private void RemoveInternal(RbNode<T> deleteNode)
	{
		Count--;
		ItemNodeMap.Remove(deleteNode.Item);
		RbNode<T> rbNode = deleteNode;
		while (rbNode.Left != null || rbNode.Right != null)
		{
			int num = 0;
			RbNode<T> rbNode2 = rbNode.Left;
			if (rbNode2 != null)
			{
				num = 1;
				while (rbNode2.Right != null)
				{
					num++;
					rbNode2 = rbNode2.Right;
				}
			}
			int num2 = 0;
			RbNode<T> rbNode3 = rbNode.Right;
			if (rbNode3 != null)
			{
				num2 = 1;
				while (rbNode3.Left != null)
				{
					num2++;
					rbNode3 = rbNode3.Left;
				}
			}
			if (num >= num2)
			{
				rbNode.Item = rbNode2.Item;
				ItemNodeMap[rbNode.Item] = rbNode;
				rbNode = rbNode2;
			}
			else
			{
				rbNode.Item = rbNode3.Item;
				ItemNodeMap[rbNode.Item] = rbNode;
				rbNode = rbNode3;
			}
		}
		RbNode<T> parent = rbNode.Parent;
		if (parent == null)
		{
			Root = null;
			ExtremelyLeftInternal = null;
			rbNode.Clear();
			NodePool.Add(rbNode);
			return;
		}
		if (ExtremelyLeftInternal == rbNode)
		{
			ExtremelyLeftInternal = parent;
		}
		if (rbNode.IsRed)
		{
			parent.BreakChildLink(rbNode);
			rbNode.Clear();
			NodePool.Add(rbNode);
			return;
		}
		bool isLeftInput = parent.Left == rbNode;
		parent.BreakChildLink(rbNode);
		rbNode.Clear();
		NodePool.Add(rbNode);
		AfterRemove(parent, isLeftInput);
		FindRootAndExtremelyLeft();
	}

	private void FixUp(RbNode<T> node)
	{
		Root.IsRed = false;
		RbNode<T> rbNode = node;
		while (rbNode.IsRed && rbNode.Parent != null)
		{
			RbNode<T> parent = rbNode.Parent;
			if (!parent.IsRed)
			{
				RbNode<T>? left = parent.Left;
				if (left != null && left.IsRed)
				{
					RbNode<T>? right = parent.Right;
					if (right != null && right.IsRed)
					{
						parent.Left.IsRed = false;
						parent.Right.IsRed = false;
						parent.IsRed = true;
						rbNode = parent;
						continue;
					}
					break;
				}
				break;
			}
			RbNode<T> parent2 = parent.Parent;
			RbNode<T>? left2 = parent2.Left;
			if (left2 != null && left2.IsRed)
			{
				RbNode<T>? right2 = parent2.Right;
				if (right2 != null && right2.IsRed)
				{
					parent2.Left.IsRed = false;
					parent2.Right.IsRed = false;
					parent2.IsRed = true;
					rbNode = parent2;
					continue;
				}
			}
			if (rbNode == parent.Left)
			{
				if (parent2.Left == parent)
				{
					rbNode.IsRed = false;
					RotateL(parent2);
					rbNode = parent;
				}
				else
				{
					parent.IsRed = false;
					RotateL(parent);
					RotateR(parent2);
				}
			}
			else if (parent2.Left == parent)
			{
				parent.IsRed = false;
				RotateR(parent);
				RotateL(parent2);
			}
			else
			{
				rbNode.IsRed = false;
				RotateR(parent2);
				rbNode = parent;
			}
		}
	}

	private void AfterRemove(RbNode<T> node, bool isLeftInput)
	{
		bool flag = isLeftInput;
		RbNode<T> rbNode = node;
		while (rbNode != null)
		{
			if (rbNode.IsRed)
			{
				if (flag)
				{
					rbNode.IsRed = false;
					rbNode.Right.IsRed = true;
					RbNode<T>? left = rbNode.Right.Left;
					if (left != null && left.IsRed)
					{
						FixUp(rbNode.Right.Left);
						break;
					}
					RbNode<T>? right = rbNode.Right.Right;
					if (right != null && right.IsRed)
					{
						FixUp(rbNode.Right.Right);
					}
					break;
				}
				rbNode.IsRed = false;
				rbNode.Left.IsRed = true;
				RbNode<T>? left2 = rbNode.Left.Left;
				if (left2 != null && left2.IsRed)
				{
					FixUp(rbNode.Left.Left);
					break;
				}
				RbNode<T>? right2 = rbNode.Left.Right;
				if (right2 != null && right2.IsRed)
				{
					FixUp(rbNode.Left.Right);
				}
				break;
			}
			if (flag)
			{
				if (rbNode.Right.IsRed)
				{
					rbNode.Right.IsRed = false;
					RbNode<T> left3 = rbNode.Right.Left;
					left3.IsRed = true;
					RotateR(rbNode);
					RbNode<T>? left4 = left3.Left;
					if (left4 != null && left4.IsRed)
					{
						FixUp(left3.Left);
						break;
					}
					RbNode<T>? right3 = left3.Right;
					if (right3 != null && right3.IsRed)
					{
						FixUp(left3.Right);
					}
					break;
				}
				RbNode<T>? right4 = rbNode.Right.Right;
				if (right4 != null && right4.IsRed)
				{
					rbNode.Right.Right.IsRed = false;
					RotateR(rbNode);
					break;
				}
				RbNode<T>? left5 = rbNode.Right.Left;
				if (left5 != null && left5.IsRed)
				{
					rbNode.Right.Left.IsRed = false;
					RotateL(rbNode.Right);
					RotateR(rbNode);
					break;
				}
				rbNode.Right.IsRed = true;
			}
			else
			{
				if (rbNode.Left.IsRed)
				{
					rbNode.Left.IsRed = false;
					RbNode<T> right5 = rbNode.Left.Right;
					right5.IsRed = true;
					RotateL(rbNode);
					RbNode<T>? right6 = right5.Right;
					if (right6 != null && right6.IsRed)
					{
						FixUp(right5.Right);
						break;
					}
					RbNode<T>? left6 = right5.Left;
					if (left6 != null && left6.IsRed)
					{
						FixUp(right5.Left);
					}
					break;
				}
				RbNode<T>? left7 = rbNode.Left.Left;
				if (left7 != null && left7.IsRed)
				{
					rbNode.Left.Left.IsRed = false;
					RotateL(rbNode);
					break;
				}
				RbNode<T>? right7 = rbNode.Left.Right;
				if (right7 != null && right7.IsRed)
				{
					rbNode.Left.Right.IsRed = false;
					RotateR(rbNode.Left);
					RotateL(rbNode);
					break;
				}
				rbNode.Left.IsRed = true;
			}
			if (rbNode.Parent != null)
			{
				flag = rbNode.Parent.Left == rbNode;
				rbNode = rbNode.Parent;
				continue;
			}
			break;
		}
	}

	private void FindRootAndExtremelyLeft()
	{
		while (Root.Parent != null)
		{
			Root = Root.Parent;
		}
		Root.IsRed = false;
		while (ExtremelyLeftInternal.Parent?.Right == ExtremelyLeftInternal)
		{
			ExtremelyLeftInternal = ExtremelyLeftInternal.Parent;
		}
		while (ExtremelyLeftInternal.Left != null)
		{
			ExtremelyLeftInternal = ExtremelyLeftInternal.Left;
		}
	}

	private void RotateL(RbNode<T> node)
	{
		RbNode<T> parent = node.Parent;
		RbNode<T> left = node.Left;
		RbNode<T> right = left.Right;
		left.Parent = parent;
		left.Right = node;
		node.Parent = left;
		node.Left = right;
		if (right != null)
		{
			right.Parent = node;
		}
		if (parent != null)
		{
			if (parent.Left == node)
			{
				parent.Left = left;
			}
			else
			{
				parent.Right = left;
			}
		}
	}

	private void RotateR(RbNode<T> node)
	{
		RbNode<T> parent = node.Parent;
		RbNode<T> right = node.Right;
		RbNode<T> left = right.Left;
		right.Parent = parent;
		right.Left = node;
		node.Parent = right;
		node.Right = left;
		if (left != null)
		{
			left.Parent = node;
		}
		if (parent != null)
		{
			if (parent.Left == node)
			{
				parent.Left = right;
			}
			else
			{
				parent.Right = right;
			}
		}
	}

	public void ForEach(Func<T, bool> callback)
	{
		if (Root == null)
		{
			return;
		}
		RbNode<T> rbNode = ExtremelyLeftInternal;
		while (rbNode != null && callback(rbNode.Item))
		{
			if (rbNode.Right != null)
			{
				rbNode = rbNode.Right;
				while (rbNode.Left != null)
				{
					rbNode = rbNode.Left;
				}
				continue;
			}
			if (rbNode.Parent == null)
			{
				break;
			}
			while (rbNode.Parent != null)
			{
				if (rbNode == rbNode.Parent.Left)
				{
					rbNode = rbNode.Parent;
					break;
				}
				rbNode = rbNode.Parent;
				if (Root == rbNode)
				{
					return;
				}
			}
		}
	}

	public void ForEachReverse(Func<T, bool> callback)
	{
		if (Root == null)
		{
			return;
		}
		RbNode<T> rbNode = Root;
		while (rbNode.Right != null)
		{
			rbNode = rbNode.Right;
		}
		while (rbNode != null && callback(rbNode.Item))
		{
			if (rbNode.Left != null)
			{
				rbNode = rbNode.Left;
				while (rbNode.Right != null)
				{
					rbNode = rbNode.Right;
				}
				continue;
			}
			if (rbNode.Parent == null)
			{
				break;
			}
			while (rbNode.Parent != null)
			{
				if (rbNode == rbNode.Parent.Right)
				{
					rbNode = rbNode.Parent;
					break;
				}
				rbNode = rbNode.Parent;
				if (Root == rbNode)
				{
					return;
				}
			}
		}
	}

	public void ForEachFrom(T from, Func<T, bool> callback)
	{
		if (Root == null)
		{
			return;
		}
		if (!ItemNodeMap.TryGetValue(from, out RbNode<T> value))
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)104, "From不在RbTree里面", ("From", (object)from));
			return;
		}
		while (value != null && callback(value.Item))
		{
			if (value.Right != null)
			{
				value = value.Right;
				while (value.Left != null)
				{
					value = value.Left;
				}
				continue;
			}
			if (value.Parent == null)
			{
				break;
			}
			while (value.Parent != null)
			{
				if (value == value.Parent.Left)
				{
					value = value.Parent;
					break;
				}
				value = value.Parent;
				if (Root == value)
				{
					return;
				}
			}
		}
	}

	public bool CheckRbTree()
	{
		if (Root == null)
		{
			return true;
		}
		if (Root.Parent != null || Root.IsRed)
		{
			return false;
		}
		RbNode<T> rbNode = Root;
		while (rbNode.Left != null)
		{
			rbNode = rbNode.Left;
		}
		if (rbNode != ExtremelyLeftInternal)
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "Extremely Left Error.", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Queue<RbNode<T>> queue = new Queue<RbNode<T>>();
		queue.Push(Root);
		Queue<int> queue2 = new Queue<int>();
		queue2.Push(1);
		int num = -1;
		while (!queue.Empty)
		{
			RbNode<T> rbNode2 = queue.Pop();
			int num2 = queue2.Pop();
			if (rbNode2.Left == null || rbNode2.Right == null)
			{
				if (num < 0)
				{
					num = num2;
				}
				else if (num != num2)
				{
					return false;
				}
			}
			if (rbNode2.Left != null)
			{
				if (rbNode2.Left.IsRed && rbNode2.IsRed)
				{
					return false;
				}
				queue.Push(rbNode2.Left);
				queue2.Push(rbNode2.Left.IsRed ? num2 : (num2 + 1));
			}
			if (rbNode2.Right != null)
			{
				if (rbNode2.Right.IsRed && rbNode2.IsRed)
				{
					return false;
				}
				queue.Push(rbNode2.Right);
				queue2.Push(rbNode2.Right.IsRed ? num2 : (num2 + 1));
			}
		}
		return true;
	}

	public void PrintRbTree()
	{
		if (Root == null)
		{
			return;
		}
		Queue<RbNode<T>> queue = new Queue<RbNode<T>>();
		queue.Push(Root);
		int num = 1;
		Queue<RbNode<T>> queue2 = new Queue<RbNode<T>>();
		while (num > 0)
		{
			num = 0;
			string text = "";
			while (!queue.Empty)
			{
				RbNode<T> rbNode = queue.Pop();
				if (rbNode != null)
				{
					text = ((!rbNode.IsRed) ? (text + "\t\t" + Json.Encode(rbNode.Item)) : (text + "\t\t(" + Json.Encode(rbNode.Item) + ")"));
					queue2.Push(rbNode.Left);
					queue2.Push(rbNode.Right);
					if (rbNode.Left != null)
					{
						num++;
					}
					if (rbNode.Right != null)
					{
						num++;
					}
				}
				else
				{
					text += "\t\tNA";
					queue2.Push(null);
					queue2.Push(null);
				}
			}
			Queue<RbNode<T>> queue3 = queue;
			queue = queue2;
			queue2 = queue3;
		}
	}
}
