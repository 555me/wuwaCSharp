using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEffectSplineCreationMode
{
	protected Aki.TDConfigMgr.Component.Fb.IEffectSplineCreationMode? FbInstance;

	protected IEffectSplineCreationMode_SetValue? PocoInterface;

	public virtual EEffectSplineCreateMode Type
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

	private IEffectSplineCreationMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEffectSplineCreationMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEffectSplineCreationMode_SetValue());
	}

	public static IEffectSplineCreationMode Create(Aki.TDConfigMgr.Component.Fb.IEffectSplineCreationMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEffectSplineCreationMode
		{
			FbInstance = instance
		};
	}

	public static IEffectSplineCreationMode CreateFromSetValue(IEffectSplineCreationMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEffectSplineCreationMode
		{
			PocoInterface = value
		};
	}

	public IEffectSplineCreationMode_SetValue ToSetValue()
	{
		return new IEffectSplineCreationMode_SetValue
		{
			Type = Type
		};
	}
}
