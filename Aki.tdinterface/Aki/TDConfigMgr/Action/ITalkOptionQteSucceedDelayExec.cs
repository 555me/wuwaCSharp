using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionQteSucceedDelayExec : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionQteSucceedDelayExec? FbInstance;

	protected new ITalkOptionQteSucceedDelayExec_SetValue? PocoInterface;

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

	private ITalkOptionQteSucceedDelayExec_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionQteSucceedDelayExec 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionQteSucceedDelayExec_SetValue());
	}

	public static ITalkOptionQteSucceedDelayExec Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionQteSucceedDelayExec? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionQteSucceedDelayExec
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionQteSucceedDelayExec CreateFromSetValue(ITalkOptionQteSucceedDelayExec_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionQteSucceedDelayExec
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionQteSucceedDelayExec_SetValue ToSetValue()
	{
		return new ITalkOptionQteSucceedDelayExec_SetValue
		{
			Type = Type
		};
	}
}
