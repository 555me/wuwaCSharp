using System.Collections.Generic;

public class Tree<T>
{
	public T Element;

	public Tree<T>? Parent;

	private Dictionary<T, Tree<T>>? ChildMapInternal;

	public Dictionary<T, Tree<T>> ChildMap
	{
		get
		{
			if (ChildMapInternal == null)
			{
				ChildMapInternal = new Dictionary<T, Tree<T>>();
			}
			return ChildMapInternal;
		}
	}

	public Tree(T element, Tree<T>? parent = null)
	{
		Element = element;
		Parent = parent;
	}

	public void AddChild(Tree<T> child)
	{
		T element = child.Element;
		if (ChildMap.ContainsKey(element))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)16, "重复添加子节点！", ("element", (object)element));
			return;
		}
		child.Parent = this;
		ChildMap[element] = child;
	}

	public void AddChildElement(T element)
	{
		if (ChildMap.ContainsKey(element))
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)16, "重复添加子节点！", ("element", (object)element));
			return;
		}
		Tree<T> tree = new Tree<T>(element, this);
		tree.Parent = this;
		ChildMap[element] = tree;
	}

	public void AddParent(Tree<T> parent)
	{
		if (Parent != null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)16, "该节点已存在父节点！", ("element", (object)Element));
			return;
		}
		Parent = parent;
		parent.ChildMap[Element] = this;
	}

	public void AddParentElement(T element)
	{
		if (Parent != null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)16, "该节点已存在父节点！", ("element", (object)Element));
			return;
		}
		Parent = new Tree<T>(element);
		Parent.ChildMap[Element] = this;
	}

	public Tree<T> GetRoot()
	{
		if (Parent == null)
		{
			return this;
		}
		return Parent.GetRoot();
	}

	public bool IsRoot()
	{
		return Parent == null;
	}

	public bool IsLeaf()
	{
		return ChildMap.Count <= 0;
	}
}
