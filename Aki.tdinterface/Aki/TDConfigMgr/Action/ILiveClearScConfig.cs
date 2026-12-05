using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveClearScConfig : ILiveScOperation
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveClearScConfig? FbInstance;

	protected new ILiveClearScConfig_SetValue? PocoInterface;

	public override ELiveScOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveScOperationType.Send;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveClearScConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveClearScConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveClearScConfig_SetValue());
	}

	public static ILiveClearScConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveClearScConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveClearScConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveClearScConfig CreateFromSetValue(ILiveClearScConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveClearScConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveClearScConfig_SetValue ToSetValue()
	{
		return new ILiveClearScConfig_SetValue
		{
			Type = Type
		};
	}
}
