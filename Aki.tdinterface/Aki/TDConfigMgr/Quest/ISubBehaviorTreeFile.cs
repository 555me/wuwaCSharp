using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISubBehaviorTreeFile
{
	protected Aki.TDConfigMgr.Quest.Fb.ISubBehaviorTreeFile? FbInstance;

	protected ISubBehaviorTreeFile_SetValue? PocoInterface;

	private IBehaviorTree _TreeCache;

	private bool _TreeInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual string ParentUid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ParentUid;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ParentUid;
		}
		set
		{
			GetOrCreatePoco().ParentUid = value;
		}
	}

	public virtual IBehaviorTree Tree
	{
		get
		{
			if (_TreeInited)
			{
				return _TreeCache;
			}
			_TreeInited = true;
			if (FbInstance != null)
			{
				_TreeCache = IBehaviorTree.Create(FbInstance.Tree);
			}
			else
			{
				_TreeCache = PocoInterface?.Tree;
			}
			return _TreeCache;
		}
		set
		{
			GetOrCreatePoco().Tree = value;
			_TreeInited = false;
		}
	}

	public virtual List<string>? Children
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Children;
			}
			return PocoInterface?.Children;
		}
		set
		{
			GetOrCreatePoco().Children = value;
		}
	}

	public virtual List<string>? Reference
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Reference;
			}
			return PocoInterface?.Reference;
		}
		set
		{
			GetOrCreatePoco().Reference = value;
		}
	}

	public virtual List<string>? WeakReference
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WeakReference;
			}
			return PocoInterface?.WeakReference;
		}
		set
		{
			GetOrCreatePoco().WeakReference = value;
		}
	}

	public virtual string _Name
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Name;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface._name;
		}
		set
		{
			GetOrCreatePoco()._name = value;
		}
	}

	public virtual string _Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface._path;
		}
		set
		{
			GetOrCreatePoco()._path = value;
		}
	}

	public virtual List<string>? EdTextRef
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTextRef;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTextRef = value;
		}
	}

	private ISubBehaviorTreeFile_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubBehaviorTreeFile 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubBehaviorTreeFile_SetValue());
	}

	public static ISubBehaviorTreeFile Create(Aki.TDConfigMgr.Quest.Fb.ISubBehaviorTreeFile? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubBehaviorTreeFile
		{
			FbInstance = instance
		};
	}

	public static ISubBehaviorTreeFile CreateFromSetValue(ISubBehaviorTreeFile_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubBehaviorTreeFile
		{
			PocoInterface = value
		};
	}

	public ISubBehaviorTreeFile_SetValue ToSetValue()
	{
		return new ISubBehaviorTreeFile_SetValue
		{
			Id = Id,
			ParentUid = ParentUid,
			Tree = Tree,
			Children = Children,
			Reference = Reference,
			WeakReference = WeakReference,
			_name = _Name,
			_path = _Path,
			EdTextRef = EdTextRef
		};
	}
}
