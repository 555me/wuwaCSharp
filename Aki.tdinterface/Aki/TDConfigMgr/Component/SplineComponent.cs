using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SplineComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SplineComponent? FbInstance;

	protected new SplineComponent_SetValue? PocoInterface;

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

	public virtual ISplineType Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
		}
	}

	private SplineComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SplineComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SplineComponent_SetValue());
	}

	public static SplineComponent Create(Aki.TDConfigMgr.Component.Fb.SplineComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SplineComponent
		{
			FbInstance = instance
		};
	}

	public static SplineComponent CreateFromSetValue(SplineComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SplineComponent
		{
			PocoInterface = value
		};
	}

	public new SplineComponent_SetValue ToSetValue()
	{
		return new SplineComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Option = Option
		};
	}
}
