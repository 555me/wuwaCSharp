using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICompleteMessageQuestCondition : IPhoneMessageProgressTypeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICompleteMessageQuestCondition? FbInstance;

	protected new ICompleteMessageQuestCondition_SetValue? PocoInterface;

	public override EPhoneMessageProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhoneMessageProgressType.CompleteMessage;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICompleteMessageQuestCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICompleteMessageQuestCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICompleteMessageQuestCondition_SetValue());
	}

	public static ICompleteMessageQuestCondition Create(Aki.TDConfigMgr.Quest.Fb.ICompleteMessageQuestCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICompleteMessageQuestCondition
		{
			FbInstance = instance
		};
	}

	public static ICompleteMessageQuestCondition CreateFromSetValue(ICompleteMessageQuestCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICompleteMessageQuestCondition
		{
			PocoInterface = value
		};
	}

	public new ICompleteMessageQuestCondition_SetValue ToSetValue()
	{
		return new ICompleteMessageQuestCondition_SetValue
		{
			Type = Type
		};
	}
}
