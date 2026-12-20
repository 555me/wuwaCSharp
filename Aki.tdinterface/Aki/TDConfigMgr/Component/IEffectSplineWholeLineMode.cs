using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEffectSplineWholeLineMode : IEffectSplineCreationMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IEffectSplineWholeLineMode? FbInstance;

	protected new IEffectSplineWholeLineMode_SetValue? PocoInterface;

	public override EEffectSplineCreateMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEffectSplineCreateMode.WholeLine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEffectSplineWholeLineMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IEffectSplineWholeLineMode_SetValue());
	}

	public static IEffectSplineWholeLineMode Create(Aki.TDConfigMgr.Component.Fb.IEffectSplineWholeLineMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEffectSplineWholeLineMode
		{
			FbInstance = instance
		};
	}

	public static IEffectSplineWholeLineMode CreateFromSetValue(IEffectSplineWholeLineMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEffectSplineWholeLineMode
		{
			PocoInterface = value
		};
	}

	public new IEffectSplineWholeLineMode_SetValue ToSetValue()
	{
		return new IEffectSplineWholeLineMode_SetValue
		{
			Type = Type
		};
	}
}
