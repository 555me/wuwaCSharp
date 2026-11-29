using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RollBlockItemComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RollBlockItemComponent? FbInstance;

	protected new RollBlockItemComponent_SetValue? PocoInterface;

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

	private RollBlockItemComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RollBlockItemComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RollBlockItemComponent_SetValue());
	}

	public static RollBlockItemComponent Create(Aki.TDConfigMgr.Component.Fb.RollBlockItemComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RollBlockItemComponent
		{
			FbInstance = instance
		};
	}

	public static RollBlockItemComponent CreateFromSetValue(RollBlockItemComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RollBlockItemComponent
		{
			PocoInterface = value
		};
	}

	public new RollBlockItemComponent_SetValue ToSetValue()
	{
		return new RollBlockItemComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
