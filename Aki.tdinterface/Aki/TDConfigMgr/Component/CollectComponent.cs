using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class CollectComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.CollectComponent? FbInstance;

	protected new CollectComponent_SetValue? PocoInterface;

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

	public virtual bool? IsDisableOneClickCollection
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableOneClickCollection;
			}
			return PocoInterface?.IsDisableOneClickCollection;
		}
		set
		{
			GetOrCreatePoco().IsDisableOneClickCollection = value;
		}
	}

	private CollectComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CollectComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CollectComponent_SetValue());
	}

	public static CollectComponent Create(Aki.TDConfigMgr.Component.Fb.CollectComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CollectComponent
		{
			FbInstance = instance
		};
	}

	public static CollectComponent CreateFromSetValue(CollectComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CollectComponent
		{
			PocoInterface = value
		};
	}

	public new CollectComponent_SetValue ToSetValue()
	{
		return new CollectComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			IsDisableOneClickCollection = IsDisableOneClickCollection
		};
	}
}
