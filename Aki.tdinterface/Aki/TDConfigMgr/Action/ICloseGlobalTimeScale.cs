using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseGlobalTimeScale : ISetGlobalTimeScaleType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseGlobalTimeScale? FbInstance;

	protected new ICloseGlobalTimeScale_SetValue? PocoInterface;

	public override ESetTimeScaleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetTimeScaleType.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ETimeScaleCloseSource? TimeScaleCloseSource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeScaleCloseSource;
			}
			return PocoInterface?.TimeScaleCloseSource;
		}
		set
		{
			GetOrCreatePoco().TimeScaleCloseSource = value;
		}
	}

	private ICloseGlobalTimeScale_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseGlobalTimeScale 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseGlobalTimeScale_SetValue());
	}

	public static ICloseGlobalTimeScale Create(Aki.TDConfigMgr.Action.Fb.ICloseGlobalTimeScale? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseGlobalTimeScale
		{
			FbInstance = instance
		};
	}

	public static ICloseGlobalTimeScale CreateFromSetValue(ICloseGlobalTimeScale_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseGlobalTimeScale
		{
			PocoInterface = value
		};
	}

	public new ICloseGlobalTimeScale_SetValue ToSetValue()
	{
		return new ICloseGlobalTimeScale_SetValue
		{
			Type = Type,
			TimeScaleCloseSource = TimeScaleCloseSource
		};
	}
}
