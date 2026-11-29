using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionParamType
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOptionParamType? FbInstance;

	protected ITalkOptionParamType_SetValue? PocoInterface;

	public virtual ETalkOptionParamType Type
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

	private ITalkOptionParamType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionParamType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionParamType_SetValue());
	}

	public static ITalkOptionParamType Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionParamType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionParamType
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionParamType CreateFromSetValue(ITalkOptionParamType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionParamType
		{
			PocoInterface = value
		};
	}

	public ITalkOptionParamType_SetValue ToSetValue()
	{
		return new ITalkOptionParamType_SetValue
		{
			Type = Type
		};
	}
}
