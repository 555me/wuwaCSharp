using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMainPanel : SolarSchoolChildViewBase
{
	private static class EComponents
	{
		public const int ScorePanel = 0;

		public const int BtnOverView = 1;

		public const int BtnBackpack = 2;

		public const int BtnSchedule = 3;

		public const int BtnGoingOut = 4;

		public const int TogLayout = 5;

		public const int TogItem = 6;

		public const int QuestInfoItem = 7;

		public const int PnlDoubleCheck = 8;

		public const int DoubleCheckItem = 9;

		public const int ScheduleTipItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMainPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMainPanel solarSchoolMainPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					solarSchoolMainPanel.ScorePanel = new SolarSchoolAttrPanel();
					val2 = solarSchoolMainPanel.ScorePanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019d;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0219;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0295;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0311;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0295:
					val.GetResult();
					solarSchoolMainPanel.QuestInfoItem = new SolarSchoolQuestInfoItem();
					val2 = solarSchoolMainPanel.QuestInfoItem.CreateByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0311;
					IL_00a5:
					val.GetResult();
					solarSchoolMainPanel.OverViewBtn = new SolarSchoolBtnItem();
					val2 = solarSchoolMainPanel.OverViewBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0121;
					IL_0219:
					val.GetResult();
					solarSchoolMainPanel.GoingOutBtn = new SolarSchoolBtnItem();
					val2 = solarSchoolMainPanel.GoingOutBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0295;
					IL_0121:
					val.GetResult();
					solarSchoolMainPanel.BackpackBtn = new SolarSchoolBtnItem();
					val2 = solarSchoolMainPanel.BackpackBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_019d;
					IL_0311:
					val.GetResult();
					solarSchoolMainPanel.AddChild(solarSchoolMainPanel.QuestInfoItem);
					solarSchoolMainPanel.DoubleCheck = new SolarSchoolDoubleCheckItem();
					val2 = solarSchoolMainPanel.DoubleCheck.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					break;
					IL_019d:
					val.GetResult();
					solarSchoolMainPanel.ScheduleBtn = new SolarSchoolBtnItem();
					val2 = solarSchoolMainPanel.ScheduleBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMainPanel.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0219;
				}
				val.GetResult();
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

	private const string OptionsStartSequence = "Gift_Start";

	private SolarSchoolAttrPanel? ScorePanel;

	private SolarSchoolBtnItem? OverViewBtn;

	private SolarSchoolBtnItem? BackpackBtn;

	private SolarSchoolBtnItem? ScheduleBtn;

	private SolarSchoolBtnItem? GoingOutBtn;

	private SolarSchoolQuestInfoItem? QuestInfoItem;

	private SolarSchoolDoubleCheckItem? DoubleCheck;

	private GenericLayout<SolarSchoolTogItem, SolarSchoolTogItemData>? TogLayout;

	private UUIItem? DoubleCheckMask;

	private bool BackgroundRefreshEnabled;

	private bool IsOptionsVisible;

	private readonly EEventName[] RefreshEvents = new EEventName[7]
	{
		EEventName.SolarSchoolAttrChanged,
		EEventName.SolarSchoolFavorChanged,
		EEventName.SolarSchoolItemChanged,
		EEventName.SolarSchoolBehaviorSettled,
		EEventName.SolarSchoolSpecialStateChanged,
		EEventName.SolarSchoolExamScoreChanged,
		EEventName.SolarSchoolAvgParamChanged
	};

	private ESolarSchoolMainPanelMode Mode => (OpenParam as ESolarSchoolMainPanelMode?).GetValueOrDefault();

	private int HomeLocationId => SolarSchoolViewModel.CurLocationId;

	protected override SolarSchoolRootUiParams CreateRootUiParams()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		return new SolarSchoolRootUiParams
		{
			Caption = new SolarSchoolCaptionParams
			{
				SetVisible = true,
				TipCostVisible = true,
				HelpGroupId = 732
			},
			FestivalTips = (instance.IsFestivalInstance ? new SolarSchoolFestivalTipsParams(instance.FestivalName) : null),
			InvitationTagVisible = instance.ShouldShowInvitationTag()
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnDoubleCheckMaskClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		Func<SolarSchoolTogItem> gridProxyCreateFunction = CreateSolarSchoolTogItem;
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		TogLayout = new GenericLayout<SolarSchoolTogItem, SolarSchoolTogItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		OverViewBtn?.SetClickCallback(OnOverViewClick);
		GoingOutBtn?.SetClickCallback(OnGoingOutClick);
		ScheduleBtn?.SetClickCallback(OnScheduleClick);
		BackpackBtn?.SetClickCallback(OnBackpackClick);
		UUIButtonComponent? button = GetButton(8);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)button).GetOwner();
			obj = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		DoubleCheckMask = (UUIItem?)((obj is UUIItem) ? obj : null);
	}

	protected override void OnBeforeShow()
	{
		BackgroundRefreshEnabled = true;
		RefreshAll();
	}

	public override void OnReopen()
	{
		BackgroundRefreshEnabled = true;
		RefreshAll();
	}

	protected override void OnBeforeHide()
	{
		BackgroundRefreshEnabled = false;
		SolarSchoolViewModel.SetBackgroundSpine(null);
		SetDoubleCheckVisible(visible: false);
	}

	private void RefreshAll()
	{
		ApplyBackground();
		ApplyBackgroundSpine();
		SolarSchoolViewModel.RefreshDate?.Invoke();
		SetDoubleCheckVisible(visible: false);
		ScorePanel?.RefreshAttr();
		RefreshGoingOutBtn();
		RefreshConditionStates();
		SolarSchoolViewModel.RefreshLocationRole();
		SolarSchoolViewModel.RefreshInvitationTag();
		SolarSchoolViewModel.RefreshFestivalTips();
	}

	protected override void OnAddEventListener()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
		EEventName[] refreshEvents = RefreshEvents;
		foreach (EEventName name in refreshEvents)
		{
			EventSystem.Instance.Add(name, OnConditionRelatedEventChanged);
		}
	}

	protected override void OnRemoveEventListener()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
		EEventName[] refreshEvents = RefreshEvents;
		foreach (EEventName name in refreshEvents)
		{
			EventSystem.Instance.Remove(name, OnConditionRelatedEventChanged);
		}
	}

	private void OnTimeChanged()
	{
		if (BackgroundRefreshEnabled && RootView is SolarSchoolRootView { CurrentChildViewName: var currentChildViewName } solarSchoolRootView && currentChildViewName == ECommonChildViewName.SolarSchoolMain && solarSchoolRootView.VisualNovelContext == null)
		{
			ApplyBackgroundSpine();
			RefreshConditionStates();
			SolarSchoolViewModel.RefreshInvitationTag();
			SolarSchoolViewModel.RefreshFestivalTips();
		}
	}

	private void OnConditionRelatedEventChanged(params object[] args)
	{
		RefreshConditionStates();
	}

	private void RefreshConditionStates()
	{
		RefreshFunctionUnlock();
		RefreshScheduleBtn();
		RefreshScheduleTip();
		RefreshOptions();
	}

	private SolarSchoolTogItem CreateSolarSchoolTogItem()
	{
		return new SolarSchoolTogItem
		{
			ClickCallback = OnOptionClick
		};
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "QuestInfoEntry" || !int.TryParse(configParams[1], out var result) || result <= 0)
		{
			return null;
		}
		UUIItem val = QuestInfoItem?.GetGuideEntryItem(result);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	private void RefreshOptions()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		if (Mode != ESolarSchoolMainPanelMode.Home)
		{
			SetOptionsVisible(visible: false);
			return;
		}
		bool flag = SolarSchoolGamePlayModel.Instance.CanPlayerFreeChoose();
		int homeLocationId = HomeLocationId;
		List<SolarSchoolTogItemData> list = new List<SolarSchoolTogItemData>();
		foreach (SolarSchoolOptionInfo locationOption in SolarSchoolGamePlayModel.Instance.MapData.GetLocationOptions(homeLocationId))
		{
			SolarSchoolTogItemData solarSchoolTogItemData = new SolarSchoolTogItemData();
			SolarSchoolOptions row = locationOption.Row;
			solarSchoolTogItemData.OptionId = row.Id;
			row = locationOption.Row;
			solarSchoolTogItemData.Text = SolarSchoolUtils.GetTextWithPlaceholder(row.TextKey);
			row = locationOption.Row;
			solarSchoolTogItemData.IconPath = row.OptionIcon;
			solarSchoolTogItemData.CanClick = locationOption.CanClick & flag;
			string lockHint;
			if (!locationOption.CanClick)
			{
				row = locationOption.Row;
				lockHint = SolarSchoolUtils.GetConditionHintText(row.ConditionId);
			}
			else
			{
				lockHint = string.Empty;
			}
			solarSchoolTogItemData.LockHint = lockHint;
			list.Add(solarSchoolTogItemData);
		}
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		foreach (int locationBehavior in SolarSchoolGamePlayModel.Instance.GetLocationBehaviors(homeLocationId))
		{
			Nullable currentLevelRow = playerData.GetCurrentLevelRow(locationBehavior);
			SolarSchoolTogItemData solarSchoolTogItemData2 = new SolarSchoolTogItemData
			{
				BehaviorId = locationBehavior,
				Text = playerData.GetBehaviorName(locationBehavior)
			};
			object iconPath;
			SolarSchoolBehavior valueOrDefault;
			if (!currentLevelRow.HasValue)
			{
				iconPath = null;
			}
			else
			{
				valueOrDefault = currentLevelRow.GetValueOrDefault();
				iconPath = valueOrDefault.OptionIcon;
			}
			solarSchoolTogItemData2.IconPath = (string?)iconPath;
			solarSchoolTogItemData2.CanClick = flag;
			int level;
			if (!currentLevelRow.HasValue)
			{
				level = 0;
			}
			else
			{
				valueOrDefault = currentLevelRow.GetValueOrDefault();
				level = valueOrDefault.Level;
			}
			solarSchoolTogItemData2.Level = level;
			solarSchoolTogItemData2.OccupySlot = SolarSchoolGamePlayModel.Instance.GetBehaviorOccupySlot(currentLevelRow);
			list.Add(solarSchoolTogItemData2);
		}
		if (list.Count > 0)
		{
			TogLayout?.RefreshByData(list);
		}
		SetOptionsVisible(list.Count > 0);
	}

	private void SetOptionsVisible(bool visible)
	{
		TogLayout?.SetActive(visible);
		if (visible && !IsOptionsVisible)
		{
			SequencePlayer.PlayOrReplaySequenceByName("Gift_Start");
		}
		IsOptionsVisible = visible;
	}

	private void SetDoubleCheckVisible(bool visible)
	{
		UUIItem? doubleCheckMask = DoubleCheckMask;
		if (doubleCheckMask != null)
		{
			doubleCheckMask.SetUIActive(visible);
		}
		if (!visible)
		{
			SolarSchoolViewModel.ClearFatiguePreview();
			ScorePanel?.ClearBehaviorPreview();
			TogLayout?.DeselectCurrentGridProxy();
		}
	}

	private void OnDoubleCheckMaskClick()
	{
		SetDoubleCheckVisible(visible: false);
		DoubleCheck?.CancelCheck();
	}

	private void OnOptionClick(SolarSchoolTogItemData data)
	{
		if (!data.CanClick)
		{
			return;
		}
		if (data.BehaviorId == 0)
		{
			SolarSchoolGamePlayModel.Instance.PlayerChooseOption(HomeLocationId, data.OptionId);
			RefreshOptions();
			return;
		}
		SetDoubleCheckVisible(visible: true);
		SolarSchoolViewModel.SetFatiguePreview(SolarSchoolGamePlayModel.Instance.GetFatigueAfterBehavior(data.BehaviorId));
		ScorePanel?.SetBehaviorPreview(data.BehaviorId);
		TogLayout?.GetSelectedProxy()?.SetAboveMask(above: true);
		DoubleCheck?.ShowBehaviorCheck(data.BehaviorId, () =>
		{
			SetDoubleCheckVisible(visible: false);
			if (SolarSchoolGamePlayModel.Instance.CanPlayerFreeChoose())
			{
				SolarSchoolViewModel.HoldFatigueUntilSettled(SolarSchoolGamePlayModel.Instance.GetFatigueAfterBehavior(data.BehaviorId));
				SolarSchoolGamePlayModel.Instance.PlayerChooseBehavior(data.BehaviorId);
			}
			RefreshOptions();
		});
	}

	private void ApplyBackground()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Mode == ESolarSchoolMainPanelMode.Home)
		{
			SolarSchoolViewModel.SetBackgroundByLocationId(HomeLocationId);
			return;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.InstanceType != ESolarSchoolInstanceType.Normal)
		{
			Nullable activityHomeLocation = SolarSchoolConfig.Instance.GetActivityHomeLocation(instance.ActivityId);
			if (activityHomeLocation.HasValue)
			{
				SolarSchoolRootViewModel solarSchoolViewModel = SolarSchoolViewModel;
				SolarSchoolLocation value = activityHomeLocation.Value;
				solarSchoolViewModel.SetBackgroundByLocationId(value.Id);
				return;
			}
		}
		bool flag = instance.TimeData.DayOfWeek == DayOfWeek.Monday;
		SolarSchoolViewModel.SetBackgroundByBackgroundId(flag ? 700020 : 700021);
	}

	private void ApplyBackgroundSpine()
	{
		SolarSchoolViewModel.SetBackgroundSpine(GetBackgroundSpineResourceIds());
	}

	private (string AtlasResourceId, string SkeletonDataResourceId)? GetBackgroundSpineResourceIds()
	{
		if (Mode == ESolarSchoolMainPanelMode.Home)
		{
			return GetHomeBackgroundSpineResourceIds();
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.TimeData.DayOfWeek != DayOfWeek.Monday || (instance.InstanceType != ESolarSchoolInstanceType.Normal && SolarSchoolConfig.Instance.GetActivityHomeLocation(instance.ActivityId).HasValue))
		{
			return GetHomeBackgroundSpineResourceIds();
		}
		if (instance.TimeData.DisplaySlot != ESolarSchoolTimeSlot.Morning)
		{
			return null;
		}
		return (instance.GetPlayerGender() == EPlayerGender.Female) ? ("SolarSchoolClassroomMorningSpineFemaleAtlas", "SolarSchoolClassroomMorningSpineFemaleData") : ("SolarSchoolClassroomMorningSpineMaleAtlas", "SolarSchoolClassroomMorningSpineMaleData");
	}

	private (string AtlasResourceId, string SkeletonDataResourceId) GetHomeBackgroundSpineResourceIds()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		bool flag = instance.GetPlayerGender() == EPlayerGender.Female;
		if (instance.TimeData.DisplayMapTimePhase == ESolarSchoolMapTimePhase.Dusk)
		{
			if (!flag)
			{
				return (AtlasResourceId: "SolarSchoolHomeDuskSpineMaleAtlas", SkeletonDataResourceId: "SolarSchoolHomeDuskSpineMaleData");
			}
			return (AtlasResourceId: "SolarSchoolHomeDuskSpineFemaleAtlas", SkeletonDataResourceId: "SolarSchoolHomeDuskSpineFemaleData");
		}
		if (!flag)
		{
			return (AtlasResourceId: "SolarSchoolHomeMorningSpineMaleAtlas", SkeletonDataResourceId: "SolarSchoolHomeMorningSpineMaleData");
		}
		return (AtlasResourceId: "SolarSchoolHomeMorningSpineFemaleAtlas", SkeletonDataResourceId: "SolarSchoolHomeMorningSpineFemaleData");
	}

	private void RefreshFunctionUnlock()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		bool flag = instance.IsFunctionUnlocked(ESolarSchoolFunction.RoleInfo);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		OverViewBtn?.SetRedDotVisible(flag && instance.HasAnyFavorLevelUpPending());
	}

	private void RefreshGoingOutBtn()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable val = ((instance.InstanceId == 0) ? ((Nullable)null) : SolarSchoolConfig.Instance.GetInstance(instance.ActivityId, instance.InstanceId));
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolInstance valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.OutBtnText;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string text = (string)obj;
		GoingOutBtn?.SetTextByTextId(string.IsNullOrEmpty(text) ? "SolarSchool_GoOutButton_Default" : text);
	}

	private void RefreshScheduleBtn()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		bool flag = instance.IsFunctionUnlocked(ESolarSchoolFunction.Schedule);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			ScheduleBtn?.SetEnable(instance.CanUseSchedule);
		}
	}

	private void RefreshScheduleTip()
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(SolarSchoolGamePlayModel.Instance.ShouldRemindSchedule());
		}
	}

	private void OnOverViewClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolInfoOverviewView);
	}

	private void OnGoingOutClick()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable instance2 = SolarSchoolConfig.Instance.GetInstance(instance.ActivityId, instance.InstanceId);
		int num;
		if (!instance2.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolInstance valueOrDefault = instance2.GetValueOrDefault();
			num = valueOrDefault.OutFrameId;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			instance.OnClickGoOut();
			return;
		}
		Nullable confirmBoxConfig = ConfirmBoxConfig.Instance.GetConfirmBoxConfig(num2);
		int num3;
		if (!confirmBoxConfig.HasValue)
		{
			num3 = 0;
		}
		else
		{
			ConfirmBox valueOrDefault2 = confirmBoxConfig.GetValueOrDefault();
			num3 = valueOrDefault2.ButtonTextLength;
		}
		int num4 = num3;
		if (num4 < 1 || num4 > 2)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", num2);
			buffer[1] = ("buttonCount", num4);
			instance3.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 外出确认框按钮配置无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!ConfirmBoxController.Instance.GetUiViewName(num2).HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 外出确认框未配置弹窗类型", new ReadOnlySpan<(string, object)>(("configId", (object)num2)));
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)num2);
			confirmBoxDataNew.FunctionMap[2] = instance.OnClickGoOut;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnScheduleClick()
	{
		SolarSchoolGamePlayModel.Instance.TryOpenScheduleView();
	}

	private void OnBackpackClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolBagView);
	}
}
