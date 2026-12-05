using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEffectSplineEquidistantPointMode : IEffectSplineCreationMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IEffectSplineEquidistantPointMode? FbInstance;

	protected new IEffectSplineEquidistantPointMode_SetValue? PocoInterface;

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

	public virtual int Space
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Space;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Space;
		}
		set
		{
			GetOrCreatePoco().Space = value;
		}
	}

	private IEffectSplineEquidistantPointMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEffectSplineEquidistantPointMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEffectSplineEquidistantPointMode_SetValue());
	}

	public static IEffectSplineEquidistantPointMode Create(Aki.TDConfigMgr.Component.Fb.IEffectSplineEquidistantPointMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEffectSplineEquidistantPointMode
		{
			FbInstance = instance
		};
	}

	public static IEffectSplineEquidistantPointMode CreateFromSetValue(IEffectSplineEquidistantPointMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEffectSplineEquidistantPointMode
		{
			PocoInterface = value
		};
	}

	public new IEffectSplineEquidistantPointMode_SetValue ToSetValue()
	{
		return new IEffectSplineEquidistantPointMode_SetValue
		{
			Type = Type,
			Space = Space
		};
	}
}
