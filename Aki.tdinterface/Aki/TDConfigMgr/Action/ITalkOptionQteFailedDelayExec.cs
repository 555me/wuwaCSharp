using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionQteFailedDelayExec : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionQteFailedDelayExec? FbInstance;

	protected new ITalkOptionQteFailedDelayExec_SetValue? PocoInterface;

	public override ETalkOptionParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkOptionQteFailedDelayExec_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionQteFailedDelayExec 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionQteFailedDelayExec_SetValue());
	}

	public static ITalkOptionQteFailedDelayExec Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionQteFailedDelayExec? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionQteFailedDelayExec
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionQteFailedDelayExec CreateFromSetValue(ITalkOptionQteFailedDelayExec_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionQteFailedDelayExec
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionQteFailedDelayExec_SetValue ToSetValue()
	{
		return new ITalkOptionQteFailedDelayExec_SetValue
		{
			Type = Type
		};
	}
}
