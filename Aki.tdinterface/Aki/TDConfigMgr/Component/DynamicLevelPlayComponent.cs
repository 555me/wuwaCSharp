using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicLevelPlayComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicLevelPlayComponent? FbInstance;

	protected new DynamicLevelPlayComponent_SetValue? PocoInterface;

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

	public virtual int DynamicLevelPlayId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DynamicLevelPlayId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DynamicLevelPlayId;
		}
		set
		{
			GetOrCreatePoco().DynamicLevelPlayId = value;
		}
	}

	private DynamicLevelPlayComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicLevelPlayComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicLevelPlayComponent_SetValue());
	}

	public static DynamicLevelPlayComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicLevelPlayComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicLevelPlayComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicLevelPlayComponent CreateFromSetValue(DynamicLevelPlayComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicLevelPlayComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicLevelPlayComponent_SetValue ToSetValue()
	{
		return new DynamicLevelPlayComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DynamicLevelPlayId = DynamicLevelPlayId
		};
	}
}
