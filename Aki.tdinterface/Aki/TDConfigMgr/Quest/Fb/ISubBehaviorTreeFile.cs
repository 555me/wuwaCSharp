using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISubBehaviorTreeFile
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISubBehaviorTreeFile Instance;

	private IBehaviorTree? _TreeCache;

	private bool _TreeInited;

	private List<string>? _ChildrenCache;

	private bool _ChildrenInited;

	private List<string>? _ReferenceCache;

	private bool _ReferenceInited;

	private List<string>? _WeakReferenceCache;

	private bool _WeakReferenceInited;

	public virtual int Id => Instance.Id;

	public virtual string ParentUid => Instance.ParentUid;

	public virtual IBehaviorTree Tree
	{
		get
		{
			if (_TreeInited)
			{
				return _TreeCache;
			}
			_TreeInited = true;
			_TreeCache = IBehaviorTree.Create(Instance.Tree);
			return _TreeCache;
		}
	}

	public virtual List<string>? Children
	{
		get
		{
			if (_ChildrenInited)
			{
				return _ChildrenCache;
			}
			_ChildrenInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int childrenLength = Instance.ChildrenLength;
			_ChildrenCache = new List<string>(childrenLength);
			for (int i = 0; i < childrenLength; i++)
			{
				_ChildrenCache.Add(Instance.Children(i));
			}
			return _ChildrenCache;
		}
	}

	public virtual List<string>? Reference
	{
		get
		{
			if (_ReferenceInited)
			{
				return _ReferenceCache;
			}
			_ReferenceInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int referenceLength = Instance.ReferenceLength;
			_ReferenceCache = new List<string>(referenceLength);
			for (int i = 0; i < referenceLength; i++)
			{
				_ReferenceCache.Add(Instance.Reference(i));
			}
			return _ReferenceCache;
		}
	}

	public virtual List<string>? WeakReference
	{
		get
		{
			if (_WeakReferenceInited)
			{
				return _WeakReferenceCache;
			}
			_WeakReferenceInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int weakReferenceLength = Instance.WeakReferenceLength;
			_WeakReferenceCache = new List<string>(weakReferenceLength);
			for (int i = 0; i < weakReferenceLength; i++)
			{
				_WeakReferenceCache.Add(Instance.WeakReference(i));
			}
			return _WeakReferenceCache;
		}
	}

	public virtual string _Name => Instance._Name;

	public virtual string _Path => Instance._Path;

	public virtual List<string>? EdTextRef => null;

	public static ISubBehaviorTreeFile Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISubBehaviorTreeFile? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubBehaviorTreeFile
		{
			Instance = instance.Value
		};
	}
}
