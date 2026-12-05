using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.EditorObject.Fb;

namespace Aki.TDConfigMgr.EditorObject;

public class IEditorObject
{
	protected Aki.TDConfigMgr.EditorObject.Fb.IEditorObject? FbInstance;

	protected IEditorObject_SetValue? PocoInterface;

	public virtual TEditorObjectType ObjType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ObjType;
			}
			if (PocoInterface == null)
			{
				return TEditorObjectType.BehaviorTreeFragment;
			}
			return PocoInterface.ObjType;
		}
		set
		{
			GetOrCreatePoco().ObjType = value;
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

	public virtual string? EdPlannedBranch
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlannedBranch;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlannedBranch = value;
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

	public virtual List<string>? _children
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface._children;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco()._children = value;
		}
	}

	public virtual List<string>? _reference
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface._reference;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco()._reference = value;
		}
	}

	private IEditorObject_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEditorObject 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEditorObject_SetValue());
	}

	public static IEditorObject Create(Aki.TDConfigMgr.EditorObject.Fb.IEditorObject? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEditorObject
		{
			FbInstance = instance
		};
	}

	public static IEditorObject CreateFromSetValue(IEditorObject_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEditorObject
		{
			PocoInterface = value
		};
	}

	public IEditorObject_SetValue ToSetValue()
	{
		return new IEditorObject_SetValue
		{
			ObjType = ObjType,
			Children = Children,
			Reference = Reference,
			WeakReference = WeakReference,
			EdPlannedBranch = EdPlannedBranch,
			EdTextRef = EdTextRef,
			_children = _children,
			_reference = _reference
		};
	}
}
