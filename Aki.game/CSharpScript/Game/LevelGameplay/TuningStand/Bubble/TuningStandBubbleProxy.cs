using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleProxy
{
	private readonly Dictionary<ETuningStandBubbleTriggerType, TuningStandBubbleTypeBase> BubbleClassMap = new Dictionary<ETuningStandBubbleTriggerType, TuningStandBubbleTypeBase>();

	private Nullable CurPlayingType;

	public TuningStandBubbleProxy(IList<ITuningStandBubbleConfig> bubbleDataList)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		BubbleClassMap[(ETuningStandBubbleTriggerType)0] = new TuningStandBubbleTypeEnter();
		BubbleClassMap[(ETuningStandBubbleTriggerType)1] = new TuningStandBubbleTypeStartLink();
		BubbleClassMap[(ETuningStandBubbleTriggerType)2] = new TuningStandBubbleTypeInValidLink();
		BubbleClassMap[(ETuningStandBubbleTriggerType)3] = new TuningStandBubbleTypeLinkUp();
		BubbleClassMap[(ETuningStandBubbleTriggerType)4] = new TuningStandBubbleTypeLinkMiss();
		BubbleClassMap[(ETuningStandBubbleTriggerType)5] = new TuningStandBubbleTypeLinkComplete();
		BubbleClassMap[(ETuningStandBubbleTriggerType)6] = new TuningStandBubbleTypeReset();
		BubbleClassMap[(ETuningStandBubbleTriggerType)7] = new TuningStandBubbleTypeTooLong();
		foreach (ITuningStandBubbleConfig bubbleData in bubbleDataList)
		{
			BubbleClassMap[bubbleData.TriggerType].Init(bubbleData.Flow);
		}
		EventSystem.Instance.Add<ETuningStandBubbleTriggerType>(EEventName.TuningStandBubbleEnd, OnBubbleEnd);
	}

	public bool TryStartBubbleFlow(ETuningStandBubbleTriggerType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!BubbleClassMap.TryGetValue(type, out TuningStandBubbleTypeBase value))
		{
			return false;
		}
		if (CurPlayingType == (Nullable)type && !value.GetCanInterruptBySelf())
		{
			return false;
		}
		if (value.TryStartBubble(CurPlayingType != (Nullable)0))
		{
			if (CurPlayingType.HasValue)
			{
				BubbleClassMap[CurPlayingType.Value]?.Interrupted();
			}
			CurPlayingType = type;
			return true;
		}
		return false;
	}

	private void OnBubbleEnd(ETuningStandBubbleTriggerType _)
	{
		CurPlayingType = null;
	}

	public void Destroy()
	{
		foreach (KeyValuePair<ETuningStandBubbleTriggerType, TuningStandBubbleTypeBase> item in BubbleClassMap)
		{
			item.Value.Destroy();
		}
		EventSystem.Instance.Remove(EEventName.TuningStandBubbleEnd, (Delegate)new Action<ETuningStandBubbleTriggerType>(OnBubbleEnd));
		BubbleClassMap.Clear();
	}
}
