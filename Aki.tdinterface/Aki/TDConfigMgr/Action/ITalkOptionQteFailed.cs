using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionQteFailed : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionQteFailed? FbInstance;

	protected new ITalkOptionQteFailed_SetValue? PocoInterface;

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

	private ITalkOptionQteFailed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionQteFailed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionQteFailed_SetValue());
	}

	public static ITalkOptionQteFailed Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionQteFailed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionQteFailed
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionQteFailed CreateFromSetValue(ITalkOptionQteFailed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionQteFailed
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionQteFailed_SetValue ToSetValue()
	{
		return new ITalkOptionQteFailed_SetValue
		{
			Type = Type
		};
	}
}
