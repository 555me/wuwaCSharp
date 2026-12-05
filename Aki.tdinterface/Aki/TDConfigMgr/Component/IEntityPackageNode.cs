using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityPackageNode
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityPackageNode? FbInstance;

	protected IEntityPackageNode_SetValue? PocoInterface;

	private List<IEntityPackageNode>? _ChildrenCache;

	private bool _ChildrenInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual List<IEntityPackageNode>? Children
	{
		get
		{
			if (_ChildrenInited)
			{
				return _ChildrenCache;
			}
			_ChildrenInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityPackageNode> children = FbInstance.Children;
				if (children != null)
				{
					_ChildrenCache = new List<IEntityPackageNode>(children.Count);
					for (int i = 0; i < children.Count; i++)
					{
						_ChildrenCache.Add(Create(children[i]));
					}
				}
			}
			else
			{
				_ChildrenCache = PocoInterface?.Children;
			}
			return _ChildrenCache;
		}
		set
		{
			GetOrCreatePoco().Children = value;
			_ChildrenInited = false;
		}
	}

	private IEntityPackageNode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityPackageNode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityPackageNode_SetValue());
	}

	public static IEntityPackageNode Create(Aki.TDConfigMgr.Component.Fb.IEntityPackageNode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityPackageNode
		{
			FbInstance = instance
		};
	}

	public static IEntityPackageNode CreateFromSetValue(IEntityPackageNode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityPackageNode
		{
			PocoInterface = value
		};
	}

	public IEntityPackageNode_SetValue ToSetValue()
	{
		return new IEntityPackageNode_SetValue
		{
			EntityId = EntityId,
			Children = Children
		};
	}
}
