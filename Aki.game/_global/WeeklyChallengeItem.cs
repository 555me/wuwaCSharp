using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyChallengeItem : GridProxyAbstract<WeeklyChallengeTaskData>
{
	private enum EComponents
	{
		ClickButton,
		IconTexture,
		NameText,
		HelpButton,
		TagHorizontalLayout,
		TagItem,
		ScoreText,
		TimeText,
		GoToItem,
		GoToText,
		LockPanel,
		LockItem,
		InfoPanel,
		EmptyPanel,
		ArchiveItem,
		ColorSprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyChallengeItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyChallengeItem weeklyChallengeItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weeklyChallengeItem.PanelLock = new FunctionalPanelConditionLock();
					UniTask val = weeklyChallengeItem.PanelLock.CreateThenShowByActorAsync(((UActorComponent)weeklyChallengeItem.GetItem(11)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				weeklyChallengeItem.PanelLock.ButtonCallBack = weeklyChallengeItem.OnClickLockButton;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Nullable ConfigData;

	private GenericLayout<WeeklyChallengeTagItem, string>? TagItemLayout;

	private FunctionalPanelConditionLock? PanelLock;

	private bool IsUnlocked;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickGoToButton));
		num++;
		span2[num] = (3, new Action(OnClickHelpButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TagItemLayout = new GenericLayout<WeeklyChallengeTagItem, string>((UUILayoutBase)(object)GetHorizontalLayout(4), CreateTagItem);
	}

	private WeeklyChallengeTagItem CreateTagItem()
	{
		return new WeeklyChallengeTagItem();
	}

	public override void Refresh(WeeklyChallengeTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		int configId = data.ConfigId;
		if (configId == 0)
		{
			GetItem(13).SetUIActive(true);
			GetItem(12).SetUIActive(false);
			return;
		}
		Nullable playConfigById = WeeklyChallengeConfig.Instance.GetPlayConfigById(configId);
		if (!playConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)79, "WeeklyChallengeItem Config not found", new ReadOnlySpan<(string, object)>(("ConfigId", (object)data.ConfigId)));
			return;
		}
		ConfigData = playConfigById.Value;
		IsUnlocked = data.IsUnlocked;
		UUIText? text = GetText(2);
		WeeklyFrameHelp value = ConfigData.Value;
		text.ShowTextNew(value.Name);
		UUIText? text2 = GetText(6);
		value = ConfigData.Value;
		text2.SetText(value.Score.ToString(), true);
		UUIText? text3 = GetText(7);
		value = ConfigData.Value;
		text3.ShowTextNew(value.Time);
		value = ConfigData.Value;
		SetTextureByPath(value.BgPic, GetTexture(1));
		value = ConfigData.Value;
		string[] array = value.Tag();
		if (array != null && array.Length != 0)
		{
			TagItemLayout.RefreshByData(new List<string>(array));
		}
		GetItem(10).SetUIActive(!data.IsUnlocked);
		if (!data.IsUnlocked)
		{
			value = ConfigData.Value;
			int unlockCondition = value.UnlockCondition;
			Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(unlockCondition);
			if (!conditionGroupConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)338, (ELogAuthor)79, "WeeklyChallengeItem ConditionInfo not found", new ReadOnlySpan<(string, object)>(("ConditionId", (object)unlockCondition)));
			}
			else
			{
				FunctionalPanelConditionLock? panelLock = PanelLock;
				if (panelLock != null)
				{
					ConditionGroup value2 = conditionGroupConfig.Value;
					panelLock.SetTextByTextId(value2.HintText);
				}
			}
		}
		PanelLock?.SetUiActive(!data.IsUnlocked);
		bool uIActive = WeeklyChallengeModel.Instance.GetWeeklyPlayData(configId)?.HasRecord ?? false;
		GetItem(14).SetUIActive(uIActive);
		value = ConfigData.Value;
		FColor color = FColor.FromHex(value.ItemColor);
		((UUIItem)GetSprite(15)).SetColor(color);
		GetItem(12).SetUIActive(true);
		GetItem(13).SetUIActive(false);
	}

	private void OnClickLockButton()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (!ConfigData.HasValue)
		{
			return;
		}
		ReportRedClearEvent();
		DailyActivityModel.Instance.MarkWeeklyPlayOpened();
		WeeklyFrameHelp value = ConfigData.Value;
		int unlockCondition = value.UnlockCondition;
		Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(unlockCondition);
		int accessType = -1;
		Condition val;
		if (conditionConfig.HasValue)
		{
			val = conditionConfig.GetValueOrDefault();
			if (val.AccessId > 0)
			{
				GetWayConfig instance = GetWayConfig.Instance;
				val = conditionConfig.Value;
				AccessPath value2 = instance.GetConfigById(val.AccessId).Value;
				accessType = value2.SkipName;
			}
		}
		bool isFinished = LevelGeneralController.Instance.CheckCondition(unlockCondition.ToString(), null, false);
		ActivityConditionData activityConditionData = new ActivityConditionData
		{
			ConditionId = unlockCondition
		};
		object conditionTextId;
		if (!conditionConfig.HasValue)
		{
			conditionTextId = null;
		}
		else
		{
			val = conditionConfig.GetValueOrDefault();
			conditionTextId = val.Description;
		}
		activityConditionData.ConditionTextId = (string)conditionTextId;
		activityConditionData.IsFinished = isFinished;
		int accessId;
		if (!conditionConfig.HasValue)
		{
			accessId = 0;
		}
		else
		{
			val = conditionConfig.GetValueOrDefault();
			accessId = val.AccessId;
		}
		activityConditionData.AccessId = accessId;
		activityConditionData.AccessType = accessType;
		ActivityConditionData item = activityConditionData;
		List<IActivityConditionData> dataList = new List<IActivityConditionData> { item };
		ConditionGroupData param = new ConditionGroupData(unlockCondition, dataList);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private void OnClickHelpButton()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigData.HasValue)
		{
			HelpController instance = HelpController.Instance;
			WeeklyFrameHelp value = ConfigData.Value;
			instance.OpenHelpById(value.HelpId);
		}
	}

	private void OnClickGoToButton()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigData.HasValue)
		{
			ReportRedClearEvent();
			DailyActivityModel.Instance.MarkWeeklyPlayOpened();
			if (GameModeController.Instance.IsInInstance())
			{
				GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
				return;
			}
			WeeklyChallengeGoToClickLogData weeklyChallengeGoToClickLogData = new WeeklyChallengeGoToClickLogData();
			WeeklyFrameHelp value = ConfigData.Value;
			weeklyChallengeGoToClickLogData.i_activity_id = value.Id;
			value = ConfigData.Value;
			weeklyChallengeGoToClickLogData.i_activity_type = value.ActivityType;
			weeklyChallengeGoToClickLogData.i_unlock = (IsUnlocked ? 1 : 0);
			LogReportController.Instance.LogReport(weeklyChallengeGoToClickLogData);
			value = ConfigData.Value;
			SkipTaskManager.RunByConfigId(value.AccessPathId);
		}
	}

	private void ReportRedClearEvent()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = DailyActivityModel.Instance.GetFirstOpenTabTime(DailyActivityDefine.EDailyActivityMainTab.Weekly).GetValueOrDefault();
		if ((int)WeeklyChallengeModel.Instance.WeeklyEndTime != valueOrDefault)
		{
			WeeklyChallengeRedClearLogEvent weeklyChallengeRedClearLogEvent = new WeeklyChallengeRedClearLogEvent();
			weeklyChallengeRedClearLogEvent.i_season_id = WeeklyChallengeModel.Instance.WeeklyConfigId;
			WeeklyFrameHelp value = ConfigData.Value;
			weeklyChallengeRedClearLogEvent.i_type = value.Id;
			LogReportController.Instance.LogReport(weeklyChallengeRedClearLogEvent);
		}
	}
}
