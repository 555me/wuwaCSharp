using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionQteSucceed : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionQteSucceed? FbInstance;

	protected new ITalkOptionQteSucceed_SetValue? PocoInterface;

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

	private ITalkOptionQteSucceed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionQteSucceed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionQteSucceed_SetValue());
	}

	public static ITalkOptionQteSucceed Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionQteSucceed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionQteSucceed
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionQteSucceed CreateFromSetValue(ITalkOptionQteSucceed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionQteSucceed
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionQteSucceed_SetValue ToSetValue()
	{
		return new ITalkOptionQteSucceed_SetValue
		{
			Type = Type
		};
	}
}
