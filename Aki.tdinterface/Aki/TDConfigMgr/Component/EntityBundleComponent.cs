using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityBundleComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityBundleComponent? FbInstance;

	protected new EntityBundleComponent_SetValue? PocoInterface;

	private List<IEntityBundleChildInfo> _ChildInfosCache;

	private bool _ChildInfosInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int BundleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BundleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BundleId;
		}
		set
		{
			GetOrCreatePoco().BundleId = value;
		}
	}

	public virtual List<IEntityBundleChildInfo> ChildInfos
	{
		get
		{
			if (_ChildInfosInited)
			{
				return _ChildInfosCache;
			}
			_ChildInfosInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityBundleChildInfo> childInfos = FbInstance.ChildInfos;
				if (childInfos != null)
				{
					_ChildInfosCache = new List<IEntityBundleChildInfo>(childInfos.Count);
					for (int i = 0; i < childInfos.Count; i++)
					{
						_ChildInfosCache.Add(IEntityBundleChildInfo.Create(childInfos[i]));
					}
				}
			}
			else
			{
				_ChildInfosCache = PocoInterface?.ChildInfos;
			}
			return _ChildInfosCache;
		}
		set
		{
			GetOrCreatePoco().ChildInfos = value;
			_ChildInfosInited = false;
		}
	}

	private EntityBundleComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityBundleComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityBundleComponent_SetValue());
	}

	public static EntityBundleComponent Create(Aki.TDConfigMgr.Component.Fb.EntityBundleComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityBundleComponent
		{
			FbInstance = instance
		};
	}

	public static EntityBundleComponent CreateFromSetValue(EntityBundleComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityBundleComponent
		{
			PocoInterface = value
		};
	}

	public new EntityBundleComponent_SetValue ToSetValue()
	{
		return new EntityBundleComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			BundleId = BundleId,
			ChildInfos = ChildInfos
		};
	}
}
