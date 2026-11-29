using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipMissionCompleteNew : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonTipMissionCompleteNew? FbInstance;

	protected new ICommonTipMissionCompleteNew_SetValue? PocoInterface;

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

	public virtual EQuestCommonTipType QuestType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuestType;
			}
			if (PocoInterface == null)
			{
				return EQuestCommonTipType.Branch;
			}
			return PocoInterface.QuestType;
		}
		set
		{
			GetOrCreatePoco().QuestType = value;
		}
	}

	public virtual string TipTextKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TipTextKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TipTextKey;
		}
		set
		{
			GetOrCreatePoco().TipTextKey = value;
		}
	}

	private ICommonTipMissionCompleteNew_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipMissionCompleteNew 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipMissionCompleteNew_SetValue());
	}

	public static ICommonTipMissionCompleteNew Create(Aki.TDConfigMgr.Action.Fb.ICommonTipMissionCompleteNew? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipMissionCompleteNew
		{
			FbInstance = instance
		};
	}

	public static ICommonTipMissionCompleteNew CreateFromSetValue(ICommonTipMissionCompleteNew_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipMissionCompleteNew
		{
			PocoInterface = value
		};
	}

	public new ICommonTipMissionCompleteNew_SetValue ToSetValue()
	{
		return new ICommonTipMissionCompleteNew_SetValue
		{
			Type = Type,
			QuestType = QuestType,
			TipTextKey = TipTextKey
		};
	}
}
