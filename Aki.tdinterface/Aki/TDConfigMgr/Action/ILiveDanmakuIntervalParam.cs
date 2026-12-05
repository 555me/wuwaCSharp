using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveDanmakuIntervalParam : ILiveParamConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveDanmakuIntervalParam? FbInstance;

	protected new ILiveDanmakuIntervalParam_SetValue? PocoInterface;

	public override ELiveParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveParamType.Heat;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float SendInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SendInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.SendInterval;
		}
		set
		{
			GetOrCreatePoco().SendInterval = value;
		}
	}

	private ILiveDanmakuIntervalParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveDanmakuIntervalParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveDanmakuIntervalParam_SetValue());
	}

	public static ILiveDanmakuIntervalParam Create(Aki.TDConfigMgr.Action.Fb.ILiveDanmakuIntervalParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveDanmakuIntervalParam
		{
			FbInstance = instance
		};
	}

	public static ILiveDanmakuIntervalParam CreateFromSetValue(ILiveDanmakuIntervalParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveDanmakuIntervalParam
		{
			PocoInterface = value
		};
	}

	public new ILiveDanmakuIntervalParam_SetValue ToSetValue()
	{
		return new ILiveDanmakuIntervalParam_SetValue
		{
			Type = Type,
			SendInterval = SendInterval
		};
	}
}
