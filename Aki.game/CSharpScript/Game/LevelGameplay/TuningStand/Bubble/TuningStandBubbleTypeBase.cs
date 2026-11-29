using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Bubble;

public class TuningStandBubbleTypeBase
{
	protected bool CanInterruptBySelf;

	protected PlayFlow? PlayFlow;

	protected ETuningStandBubbleTriggerType BubbleType;

	protected List<ITuningStandBubbleData> TalkList = new List<ITuningStandBubbleData>();

	protected TimerHandle? TimerHandle;

	protected int CurIndex;

	protected float RemainTime = 2f;

	public bool GetCanInterruptBySelf()
	{
		return CanInterruptBySelf;
	}

	public virtual bool TryStartBubble(bool canPlay)
	{
		return false;
	}

	public void Init(PlayFlow playFlow)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		PlayFlow = playFlow;
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(playFlow.FlowListName, playFlow.FlowId, playFlow.StateId);
		if (flowStateActions == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FlowListName", playFlow.FlowListName);
			buffer[1] = ("FlowId", playFlow.FlowId);
			buffer[2] = ("StateId", playFlow.StateId);
			instance.Error((ELogModule)109, (ELogAuthor)78, "找不到对应的剧本配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		foreach (ActionInfo item in flowStateActions)
		{
			if ((int)item.Name != 86)
			{
				continue;
			}
			ActionParams val = item.Params;
			ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			foreach (ITalkItem talkItem in val2.TalkItems)
			{
				ITuningStandBubbleData tuningStandBubbleData = CreateBubbleData(talkItem);
				if (tuningStandBubbleData != null)
				{
					TalkList.Add(tuningStandBubbleData);
				}
			}
		}
		if (TalkList.Count == 0)
		{
			PlayFlow = null;
		}
	}

	public void Interrupted()
	{
		if (TimerHandle != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
			{
				TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			}
			TimerHandle = null;
		}
	}

	protected void OnBubbleEnd()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit<ETuningStandBubbleTriggerType>(EEventName.TuningStandBubbleEnd, BubbleType);
	}

	public void Destroy()
	{
		Interrupted();
		PlayFlow = null;
	}

	protected ITuningStandBubbleData? CreateBubbleData(ITalkItem talkData)
	{
		TuningStandBubbleData tuningStandBubbleData = new TuningStandBubbleData
		{
			WaitTime = 0f
		};
		if (talkData.WaitTime.HasValue && talkData.WaitTime.Value > 0f)
		{
			tuningStandBubbleData.WaitTime = talkData.WaitTime.Value;
		}
		var (flag, flag2, text) = GetTalkData(talkData);
		if (!flag)
		{
			return null;
		}
		if (flag2)
		{
			tuningStandBubbleData.MainRoleTex = text;
			tuningStandBubbleData.MainRoleTalk = talkData.TidTalk;
		}
		else
		{
			tuningStandBubbleData.FloroTex = text;
			tuningStandBubbleData.FloroTalk = talkData.TidTalk;
		}
		if (tuningStandBubbleData.WaitTime == 0f)
		{
			tuningStandBubbleData.WaitTime = RemainTime;
		}
		return tuningStandBubbleData;
	}

	protected (bool, bool, string) GetTalkData(ITalkItem talkData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpeakerById.GetConfig(talkData.WhoId ?? (-1), true);
		if (!config.HasValue)
		{
			return (false, false, "");
		}
		bool flag = talkData.Name != "FLL";
		Speaker value = config.Value;
		string headIconAsset = value.HeadIconAsset;
		if (flag)
		{
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			if ((playerGender == EPlayerGender.Female && talkData.Name == "M") || (playerGender == EPlayerGender.Male && talkData.Name == "F"))
			{
				return (false, false, "");
			}
		}
		return (true, flag, headIconAsset);
	}

	protected void UpdateBubble()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (CurIndex >= TalkList.Count)
		{
			OnBubbleEnd();
			return;
		}
		ITuningStandBubbleData tuningStandBubbleData = TalkList[CurIndex];
		CurIndex++;
		EventSystem.Instance.Emit(EEventName.TuningStandBubbleUpdate, tuningStandBubbleData);
		TimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UpdateBubble();
		}), (float)(long)(tuningStandBubbleData.WaitTime * 1000f), (Stat)null, (string)null, true, 1f);
	}
}
