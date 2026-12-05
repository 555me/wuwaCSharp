using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionRogueRandomEvent : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionRogueRandomEvent? FbInstance;

	protected new ITalkOptionRogueRandomEvent_SetValue? PocoInterface;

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

	public virtual int? OptionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OptionId;
			}
			return PocoInterface?.OptionId;
		}
		set
		{
			GetOrCreatePoco().OptionId = value;
		}
	}

	private ITalkOptionRogueRandomEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionRogueRandomEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionRogueRandomEvent_SetValue());
	}

	public static ITalkOptionRogueRandomEvent Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionRogueRandomEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionRogueRandomEvent
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionRogueRandomEvent CreateFromSetValue(ITalkOptionRogueRandomEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionRogueRandomEvent
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionRogueRandomEvent_SetValue ToSetValue()
	{
		return new ITalkOptionRogueRandomEvent_SetValue
		{
			Type = Type,
			OptionId = OptionId
		};
	}
}
