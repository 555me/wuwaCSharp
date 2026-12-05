using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AirPassageComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AirPassageComponent? FbInstance;

	protected new AirPassageComponent_SetValue? PocoInterface;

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

	private AirPassageComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AirPassageComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AirPassageComponent_SetValue());
	}

	public static AirPassageComponent Create(Aki.TDConfigMgr.Component.Fb.AirPassageComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AirPassageComponent
		{
			FbInstance = instance
		};
	}

	public static AirPassageComponent CreateFromSetValue(AirPassageComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AirPassageComponent
		{
			PocoInterface = value
		};
	}

	public new AirPassageComponent_SetValue ToSetValue()
	{
		return new AirPassageComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
