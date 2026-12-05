using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISwordIntentTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISwordIntentTip? FbInstance;

	protected new ISwordIntentTip_SetValue? PocoInterface;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISwordIntentTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISwordIntentTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISwordIntentTip_SetValue());
	}

	public static ISwordIntentTip Create(Aki.TDConfigMgr.Action.Fb.ISwordIntentTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISwordIntentTip
		{
			FbInstance = instance
		};
	}

	public static ISwordIntentTip CreateFromSetValue(ISwordIntentTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISwordIntentTip
		{
			PocoInterface = value
		};
	}

	public new ISwordIntentTip_SetValue ToSetValue()
	{
		return new ISwordIntentTip_SetValue
		{
			Type = Type
		};
	}
}
