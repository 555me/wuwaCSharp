using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetGlobalTimeScale : ITimeScaleType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetGlobalTimeScale? FbInstance;

	protected new ISetGlobalTimeScale_SetValue? PocoInterface;

	public override ETimeScaleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETimeScaleType.Global;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ISetGlobalTimeScaleType Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private ISetGlobalTimeScale_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetGlobalTimeScale 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetGlobalTimeScale_SetValue());
	}

	public static ISetGlobalTimeScale Create(Aki.TDConfigMgr.Action.Fb.ISetGlobalTimeScale? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetGlobalTimeScale
		{
			FbInstance = instance
		};
	}

	public static ISetGlobalTimeScale CreateFromSetValue(ISetGlobalTimeScale_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetGlobalTimeScale
		{
			PocoInterface = value
		};
	}

	public new ISetGlobalTimeScale_SetValue ToSetValue()
	{
		return new ISetGlobalTimeScale_SetValue
		{
			Type = Type,
			Config = Config
		};
	}
}
