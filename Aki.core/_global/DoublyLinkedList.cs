using System;
using System.Collections.Generic;

public class DoublyLinkedList<T>
{
	private DoublyLinkedNode<T>? Head;

	private DoublyLinkedNode<T>? Tail;

	private int Length;

	public int CountWithHead => Length - 1;

	public static DoublyLinkedList<T> From(T[] array)
	{
		int num = array.Length;
		T element = default;
		List<T> list = new List<T>();
		if (num > 0)
		{
			element = array[0];
			for (int i = 1; i < num; i++)
			{
				list.Add(array[i]);
			}
		}
		DoublyLinkedList<T> doublyLinkedList = new DoublyLinkedList<T>(element);
		doublyLinkedList.Length = num;
		DoublyLinkedNode<T> doublyLinkedNode = doublyLinkedList.Head;
		foreach (T item in list)
		{
			if (doublyLinkedNode != null)
			{
				doublyLinkedNode.Next = new DoublyLinkedNode<T>(item);
				doublyLinkedNode.Next.Pre = doublyLinkedNode;
				doublyLinkedNode = doublyLinkedNode.Next;
			}
			else
			{
				doublyLinkedNode = null;
			}
		}
		return doublyLinkedList;
	}

	public DoublyLinkedList(T? element = default(T?))
	{
		Head = new DoublyLinkedNode<T>(element);
		Head.Next = Head;
		Head.Pre = Head;
		Tail = Head;
		Length = 1;
	}

	public DoublyLinkedNode<T>? Find(Func<DoublyLinkedNode<T>, bool> cb)
	{
		int num = 0;
		DoublyLinkedNode<T> doublyLinkedNode = Head;
		if (doublyLinkedNode != null)
		{
			for (num = 0; num < Length; num++)
			{
				if (cb(doublyLinkedNode))
				{
					break;
				}
				doublyLinkedNode = doublyLinkedNode.Next;
			}
			if (num == Length)
			{
				return null;
			}
			return doublyLinkedNode;
		}
		return null;
	}

	public DoublyLinkedNode<T> Insert(T newElement, DoublyLinkedNode<T> node)
	{
		DoublyLinkedNode<T> doublyLinkedNode = new DoublyLinkedNode<T>(newElement);
		DoublyLinkedNode<T> doublyLinkedNode2 = Find((DoublyLinkedNode<T> n) => n == node);
		if (doublyLinkedNode2 != null)
		{
			DoublyLinkedNode<T> next = doublyLinkedNode2.Next;
			doublyLinkedNode2.Next = doublyLinkedNode;
			doublyLinkedNode.Pre = doublyLinkedNode2;
			doublyLinkedNode.Next = next;
			if (next != null)
			{
				next.Pre = doublyLinkedNode;
			}
			Length++;
		}
		if (doublyLinkedNode.Next == null)
		{
			Tail = doublyLinkedNode;
		}
		return doublyLinkedNode;
	}

	public void Remove(DoublyLinkedNode<T> node)
	{
		DoublyLinkedNode<T> doublyLinkedNode = Find((DoublyLinkedNode<T> n) => n == node);
		if (doublyLinkedNode != null)
		{
			if (Head == doublyLinkedNode)
			{
				Head = doublyLinkedNode.Next;
			}
			if (doublyLinkedNode == Tail)
			{
				Tail = doublyLinkedNode?.Pre;
			}
			if (doublyLinkedNode.Pre != null)
			{
				doublyLinkedNode.Pre.Next = doublyLinkedNode.Next;
			}
			if (doublyLinkedNode.Next != null)
			{
				doublyLinkedNode.Next.Pre = doublyLinkedNode.Pre;
			}
			Length--;
		}
	}

	public void RemoveThis(DoublyLinkedNode<T> node)
	{
		if (Head != node)
		{
			if (node == Tail)
			{
				Tail = node.Pre;
			}
			if (node.Pre != null)
			{
				node.Pre.Next = node.Next;
			}
			if (node.Next != null)
			{
				node.Next.Pre = node.Pre;
			}
			Length--;
		}
	}

	public DoublyLinkedNode<T> AddTail(T newElement)
	{
		DoublyLinkedNode<T> doublyLinkedNode = new DoublyLinkedNode<T>(newElement);
		DoublyLinkedNode<T> doublyLinkedNode2 = Head?.Pre;
		DoublyLinkedNode<T> doublyLinkedNode3 = doublyLinkedNode2?.Next;
		if (doublyLinkedNode2 != null)
		{
			doublyLinkedNode2.Next = doublyLinkedNode;
		}
		doublyLinkedNode.Pre = doublyLinkedNode2;
		doublyLinkedNode.Next = doublyLinkedNode3;
		if (doublyLinkedNode3 != null)
		{
			doublyLinkedNode3.Pre = doublyLinkedNode;
		}
		Length++;
		Tail = doublyLinkedNode;
		return doublyLinkedNode;
	}

	public DoublyLinkedNode<T>? GetHeadNode()
	{
		return Head;
	}

	public DoublyLinkedNode<T>? GetTailNode()
	{
		return Tail;
	}

	public void RemoveAllNodeWithoutHead()
	{
		if (Head != null)
		{
			Head.Next = Head;
			Head.Pre = Head;
			Tail = Head;
			Length = 1;
		}
	}
}
