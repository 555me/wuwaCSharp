using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class LevelPlayComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.LevelPlayComponent? FbInstance;

	protected new LevelPlayComponent_SetValue? PocoInterface;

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

	public virtual int LevelPlayId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelPlayId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LevelPlayId;
		}
		set
		{
			GetOrCreatePoco().LevelPlayId = value;
		}
	}

	private LevelPlayComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LevelPlayComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LevelPlayComponent_SetValue());
	}

	public static LevelPlayComponent Create(Aki.TDConfigMgr.Component.Fb.LevelPlayComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LevelPlayComponent
		{
			FbInstance = instance
		};
	}

	public static LevelPlayComponent CreateFromSetValue(LevelPlayComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LevelPlayComponent
		{
			PocoInterface = value
		};
	}

	public new LevelPlayComponent_SetValue ToSetValue()
	{
		return new LevelPlayComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			LevelPlayId = LevelPlayId
		};
	}
}
