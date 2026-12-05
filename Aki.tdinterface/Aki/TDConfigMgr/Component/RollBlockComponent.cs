using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RollBlockComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RollBlockComponent? FbInstance;

	protected new RollBlockComponent_SetValue? PocoInterface;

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

	private RollBlockComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RollBlockComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RollBlockComponent_SetValue());
	}

	public static RollBlockComponent Create(Aki.TDConfigMgr.Component.Fb.RollBlockComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RollBlockComponent
		{
			FbInstance = instance
		};
	}

	public static RollBlockComponent CreateFromSetValue(RollBlockComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RollBlockComponent
		{
			PocoInterface = value
		};
	}

	public new RollBlockComponent_SetValue ToSetValue()
	{
		return new RollBlockComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
