using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RollBlockFloorComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RollBlockFloorComponent? FbInstance;

	protected new RollBlockFloorComponent_SetValue? PocoInterface;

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

	private RollBlockFloorComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RollBlockFloorComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RollBlockFloorComponent_SetValue());
	}

	public static RollBlockFloorComponent Create(Aki.TDConfigMgr.Component.Fb.RollBlockFloorComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RollBlockFloorComponent
		{
			FbInstance = instance
		};
	}

	public static RollBlockFloorComponent CreateFromSetValue(RollBlockFloorComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RollBlockFloorComponent
		{
			PocoInterface = value
		};
	}

	public new RollBlockFloorComponent_SetValue ToSetValue()
	{
		return new RollBlockFloorComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
