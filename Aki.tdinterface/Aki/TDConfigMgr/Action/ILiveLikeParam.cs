using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveLikeParam : ILiveParamConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveLikeParam? FbInstance;

	protected new ILiveLikeParam_SetValue? PocoInterface;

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

	public virtual ELiveLikeState State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return ELiveLikeState.Enable;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private ILiveLikeParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveLikeParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveLikeParam_SetValue());
	}

	public static ILiveLikeParam Create(Aki.TDConfigMgr.Action.Fb.ILiveLikeParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveLikeParam
		{
			FbInstance = instance
		};
	}

	public static ILiveLikeParam CreateFromSetValue(ILiveLikeParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveLikeParam
		{
			PocoInterface = value
		};
	}

	public new ILiveLikeParam_SetValue ToSetValue()
	{
		return new ILiveLikeParam_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
