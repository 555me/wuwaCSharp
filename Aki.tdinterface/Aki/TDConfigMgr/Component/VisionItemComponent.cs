using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class VisionItemComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.VisionItemComponent? FbInstance;

	protected new VisionItemComponent_SetValue? PocoInterface;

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

	private VisionItemComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VisionItemComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VisionItemComponent_SetValue());
	}

	public static VisionItemComponent Create(Aki.TDConfigMgr.Component.Fb.VisionItemComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VisionItemComponent
		{
			FbInstance = instance
		};
	}

	public static VisionItemComponent CreateFromSetValue(VisionItemComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VisionItemComponent
		{
			PocoInterface = value
		};
	}

	public new VisionItemComponent_SetValue ToSetValue()
	{
		return new VisionItemComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}
