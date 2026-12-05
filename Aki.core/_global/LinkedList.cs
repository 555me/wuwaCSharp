public class LinkedList<T>
{
	private readonly LinkedNode<T>? Head;

	private LinkedNode<T>? Tail;

	private int Length;

	public int Count => Length - 1;

	public LinkedNode<T>? TailNode => Tail;

	public LinkedList(T element)
	{
		Head = new LinkedNode<T>(element);
		Tail = Head;
		Length = 1;
	}

	public LinkedNode<T> AddTail(T newElement)
	{
		LinkedNode<T> linkedNode = new LinkedNode<T>(newElement);
		Tail.Next = linkedNode;
		Tail = linkedNode;
		Length++;
		return linkedNode;
	}

	public void RemoveNodesBeforeThis(LinkedNode<T> removeNode, bool includeThis)
	{
		if (removeNode == Head)
		{
			return;
		}
		if (Tail == removeNode)
		{
			if (includeThis)
			{
				Head.Next = null;
				Tail = Head;
				Length = 1;
				return;
			}
			LinkedNode<T> next = Head.Next;
			int num = 0;
			while (next != null && next != removeNode)
			{
				num++;
				next = next.Next;
			}
			Head.Next = removeNode;
			Length -= num;
			return;
		}
		LinkedNode<T> next2 = Head.Next;
		int num2 = 1;
		while (next2 != removeNode && next2 != null)
		{
			next2 = next2.Next;
			num2++;
		}
		if (next2 != null)
		{
			if (includeThis)
			{
				Head.Next = removeNode.Next;
				Length -= num2;
			}
			else
			{
				Head.Next = removeNode;
				Length -= num2 - 1;
			}
		}
	}

	public void RemoveNode(LinkedNode<T> removeNode)
	{
		if (removeNode == Head)
		{
			return;
		}
		LinkedNode<T> linkedNode = Head;
		while (linkedNode.Next != removeNode && linkedNode != Tail)
		{
			linkedNode = linkedNode.Next;
		}
		if (linkedNode.Next == removeNode)
		{
			linkedNode.Next = removeNode.Next;
			if (removeNode == Tail)
			{
				Tail = linkedNode;
			}
			Length--;
		}
	}

	public LinkedNode<T>? GetHeadNextNode()
	{
		return Head.Next;
	}

	public void RemoveAllNodeWithoutHead()
	{
		Head.Next = null;
		Tail = Head;
		Length = 1;
	}
}
