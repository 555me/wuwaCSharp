using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePopularEntryDesc : GridProxyAbstract<int>
{
	private class EComponent
	{
		public const int ItemSelf = 0;

		public const int TxtDesc = 1;
	}

	public int OverviewId;

	private string CacheDescText = "";

	private LevelSequencePlayer? LevelSequencePlayer;

	private ULTweener? HeightTweener;

	private FLTweenFloatSetterDynamic DelegateTweener;

	public bool ShowState = true;

	private bool IsTween;

	private readonly float TweenMaxTime = ConfigCommonParamById.GetFloatConfig("RoguelikeEntryDescTweenTime") ?? 0.1f;

	private float DefaultHeight;

	private TimerHandle? DelayTimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISizeControlByOther));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		DelegateTweener = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(TweenerUpdate));
	}

	protected override void OnBeforeDestroy()
	{
		KillTweener();
		KillDelayTimer();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(TweenerUpdate));
	}

	private void TweenerUpdate(float value)
	{
		SetProgress(MathUtils.Instance.Clamp(value, 0f, 1f), ShowState);
	}

	private void SetProgress(float progress, bool isShow)
	{
		float height = DefaultHeight * (isShow ? progress : (1f - progress));
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetHeight(height);
		}
	}

	private void StartTween()
	{
		((ULGUIBehaviour)GetUiSizeControlByOther(0)).SetEnable(false);
		KillTweener();
		HeightTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, DelegateTweener, 0f, 1f, TweenMaxTime, 0f, (LTweenEase)5);
		if (HeightTweener != null)
		{
			HeightTweener.SetEase((LTweenEase)14);
			HeightTweener.OnCompleteCallBack.Bind((Action)OnTweenerEnd);
		}
		IsTween = true;
	}

	private void OnTweenerEnd()
	{
		if (IsTween)
		{
			EndTween();
			if (ShowState)
			{
				LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
			}
		}
	}

	private void EndTween()
	{
		IsTween = false;
		RootItem.SetAlpha(1f);
		SetProgress(1f, ShowState);
		((ULGUIBehaviour)GetUiSizeControlByOther(0)).SetEnable(true);
		SetUiActive(ShowState);
	}

	private void KillTweener()
	{
		if (HeightTweener != null)
		{
			HeightTweener.Kill(false);
			HeightTweener = null;
		}
	}

	public override void Refresh(int overviewId, bool isSelected, int gridIndex)
	{
		OverviewId = overviewId;
		RoguelikeEntranceViewModel entranceViewModel = RoguelikeModel.Instance.GetEntranceViewModel();
		ShowState = entranceViewModel.GetOverviewIdActiveState(OverviewId);
		Update(withAnim: false);
		SetUiActive(ShowState);
	}

	private void Update(bool withAnim)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeEntranceViewModel entranceViewModel = RoguelikeModel.Instance.GetEntranceViewModel();
		Nullable val = RoguelikeConfig.Instance?.GetRogueHotEntryOverviewConfig(OverviewId);
		if (!val.HasValue)
		{
			return;
		}
		string text = "";
		RogueHotEntryOverview value = val.Value;
		switch (value.Type)
		{
		case 1:
		{
			value = val.Value;
			string text3;
			if (value.DescLength <= 0)
			{
				text3 = "";
			}
			else
			{
				value = val.Value;
				text3 = value.Desc(0);
			}
			text = text3;
			break;
		}
		case 2:
		{
			int entriesOverviewIdCount = entranceViewModel.GetEntriesOverviewIdCount(OverviewId);
			value = val.Value;
			string text2;
			if (value.DescLength <= entriesOverviewIdCount - 1)
			{
				text2 = "";
			}
			else
			{
				value = val.Value;
				text2 = value.Desc(Math.Max(0, entriesOverviewIdCount - 1));
			}
			text = text2;
			break;
		}
		}
		List<string> list = new List<string>();
		List<int> entriesOverviewIdParam = entranceViewModel.GetEntriesOverviewIdParam(OverviewId);
		value = val.Value;
		bool[] array = value.ParamShowPercent();
		for (int i = 0; i < entriesOverviewIdParam.Count; i++)
		{
			float num = (float)entriesOverviewIdParam[i] / 10000f;
			if (array.Length <= i || array[i])
			{
				list.Add((num * 100f).ToString());
			}
			else
			{
				list.Add(num.ToString());
			}
		}
		if (StringUtils.IsEmpty(text))
		{
			return;
		}
		string text4 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(text, (string)null), list.ToArray());
		if (!(text4 == CacheDescText))
		{
			CacheDescText = text4;
			GetText(1).SetText(text4, true);
			if (withAnim)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Start");
			}
			DefaultHeight = GetRootItem().GetHeight();
		}
	}

	private void ChangeState(bool showState, bool tween)
	{
		ShowState = showState;
		if (showState)
		{
			Update(withAnim: false);
			if (!tween)
			{
				SetUiActive(visibility: true);
				LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
				return;
			}
			RootItem.SetAlpha(0f);
			SetUiActive(visibility: true);
		}
		else
		{
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Close");
		}
		StartTween();
	}

	private void UpdateState(bool tween)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (!tween)
		{
			Update(withAnim: true);
			return;
		}
		DelayTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			if (ShowState)
			{
				Update(withAnim: true);
			}
		}), TweenMaxTime * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void KillDelayTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(DelayTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTimerHandle);
			DelayTimerHandle = null;
		}
	}

	public void RefreshState(bool state, bool delayEmit)
	{
		if (state != ShowState)
		{
			ChangeState(state, delayEmit);
		}
		else if (state)
		{
			UpdateState(delayEmit);
		}
	}

	public void Reset()
	{
		OnTweenerEnd();
		KillDelayTimer();
	}
}
