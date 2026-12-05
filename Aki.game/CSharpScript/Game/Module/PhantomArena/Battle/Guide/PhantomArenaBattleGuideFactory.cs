using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Guide;

public class PhantomArenaBattleGuideFactory
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EBvbPlayerOperationType, Func<EBvbPlayerOperationType, BvbPlayerOperationConstraint, IPhantomArenaTabViewModelBase>> GuideDataMap = new Dictionary<EBvbPlayerOperationType, Func<EBvbPlayerOperationType, BvbPlayerOperationConstraint, IPhantomArenaTabViewModelBase>>
	{
		{
			(EBvbPlayerOperationType)0,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideSettingCard(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)1,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideEvolveCard(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)2,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideMagicUseCardFromHand(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)3,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideMagicUseCardFromMonster(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)4,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideRecycleCardFromHand(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)5,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideRecycleCardFromMonster(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)6,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideEndTime(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)7,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideUseItemCardSkill(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)8,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideUseFieldCardSkill(type, data);
			}
		},
		{
			(EBvbPlayerOperationType)9,
			(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return new PhantomArenaBattleGuideSelectCard(type, data);
			}
		}
	};

	public static IPhantomArenaTabViewModelBase GetGuideData(EBvbPlayerOperationType type, BvbPlayerOperationConstraint data)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!GuideDataMap.TryGetValue(type, out Func<EBvbPlayerOperationType, BvbPlayerOperationConstraint, IPhantomArenaTabViewModelBase> value))
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)10, "声骸竞技场定制引导类型不存在!代码未进行注册", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			throw new Exception($"未注册的声骸竞技场定制类型: {type}");
		}
		return value(type, data);
	}
}
