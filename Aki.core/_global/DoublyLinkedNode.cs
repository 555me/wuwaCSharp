public class DoublyLinkedNode<T>
{
	public T? Element;

	public DoublyLinkedNode<T>? Pre;

	public DoublyLinkedNode<T>? Next;

	public DoublyLinkedNode(T? element)
	{
		Element = element;
	}
}
