using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveForceDanmakuParam : ILiveParamConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveForceDanmakuParam? FbInstance;

	protected new ILiveForceDanmakuParam_SetValue? PocoInterface;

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

	public virtual ELiveForceDanmakuState State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return ELiveForceDanmakuState.Force;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private ILiveForceDanmakuParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveForceDanmakuParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveForceDanmakuParam_SetValue());
	}

	public static ILiveForceDanmakuParam Create(Aki.TDConfigMgr.Action.Fb.ILiveForceDanmakuParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveForceDanmakuParam
		{
			FbInstance = instance
		};
	}

	public static ILiveForceDanmakuParam CreateFromSetValue(ILiveForceDanmakuParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveForceDanmakuParam
		{
			PocoInterface = value
		};
	}

	public new ILiveForceDanmakuParam_SetValue ToSetValue()
	{
		return new ILiveForceDanmakuParam_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
