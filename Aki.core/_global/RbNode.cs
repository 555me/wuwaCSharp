using System;

internal class RbNode<T>
{
	public RbNode<T>? Parent;

	public RbNode<T>? Left;

	public RbNode<T>? Right;

	public T? Item;

	public bool IsRed;

	public void BreakChildLink(RbNode<T> node)
	{
		if (Left == node)
		{
			Left = null;
		}
		else if (Right == node)
		{
			Right = null;
		}
		else
		{
			Log.Instance.Error((ELogModule)8, (ELogAuthor)6, "待移除的节点并非其子节点", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Clear()
	{
		Parent = null;
		Left = null;
		Right = null;
		Item = default;
		IsRed = false;
	}
}
