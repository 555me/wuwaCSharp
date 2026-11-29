using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSubViewButton_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookMainView roadBookMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					(ERoadBookSubType, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents)[] array = new (ERoadBookSubType, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents)[3]
					{
						(ERoadBookSubType.TravelTask, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents.ItemBtn1),
						(ERoadBookSubType.PhantomCollect, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents.ItemBtn2),
						(ERoadBookSubType.MotorChallenge, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents.ItemBtn3)
					};
					List<UniTask> list = new List<UniTask>();
					(ERoadBookSubType, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents)[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						(ERoadBookSubType, _003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents) tuple = array2[i];
						ERoadBookSubType item = tuple.Item1;
						_003CRoadBookMainView_003EF68831DFC90258A4DD552B78A6F9BB06654C00A1C2F9A9111279D0BC3F6F2A4F0__ERoadBookMainComponents item2 = tuple.Item2;
						RoadBookSubViewButton roadBookSubViewButton = new RoadBookSubViewButton(item);
						list.Add(roadBookSubViewButton.CreateThenShowByActorAsync(((UActorComponent)roadBookMainView.GetItem((int)item2)).GetOwner()));
						roadBookMainView.SubViewButtonMap[item] = roadBookSubViewButton;
						roadBookSubViewButton.SetFunction(roadBookMainView.OnOpenSubView);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubViewButton_003Ed__18>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoadBookMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoadBookMainView roadBookMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f4;
				}
				roadBookMainView.ActivityBaseData = roadBookMainView.OpenParam as ActivityRoadBookData;
				if (roadBookMainView.ActivityBaseData != null)
				{
					List<UniTask> list = new List<UniTask>();
					roadBookMainView.CaptionComponent = new PopupCaptionItem();
					list.Add(roadBookMainView.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)roadBookMainView.GetItem(0)).GetOwner()));
					roadBookMainView.CaptionComponent.SetCloseCallBack(roadBookMainView.CloseButtonClicked);
					roadBookMainView.CaptionComponent.SetHelpCallBack(roadBookMainView.HelpButtonClicked);
					roadBookMainView.LevelUpButton = new ActivityButtonItem();
					list.Add(roadBookMainView.LevelUpButton.CreateByActorAsync(((UActorComponent)roadBookMainView.GetItem(11)).GetOwner()));
					roadBookMainView.LevelUpButton.SetFunction(roadBookMainView.OnClickedLevelUpButton);
					roadBookMainView.LevelUpButton.SetUiActive(visibility: true);
					list.Add(roadBookMainView.CreateSubViewButton());
					roadBookMainView.BtnLeft = new ButtonWithRedDot();
					roadBookMainView.BtnLeft.SetFunction(roadBookMainView.OnClickedPreLevelButton);
					list.Add(roadBookMainView.BtnLeft.CreateThenShowByActorAsync(((UActorComponent)roadBookMainView.GetItem(6)).GetOwner()));
					roadBookMainView.BtnRight = new ButtonWithRedDot();
					roadBookMainView.BtnRight.SetFunction(roadBookMainView.OnClickedNextLevelButton);
					list.Add(roadBookMainView.BtnRight.CreateThenShowByActorAsync(((UActorComponent)roadBookMainView.GetItem(5)).GetOwner()));
					roadBookMainView.LevelRewardLayout = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(roadBookMainView.GetScrollViewWithScrollbar(10), () => new ActivitySmallItemGrid());
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01f4;
				}
				goto end_IL_000e;
				IL_01f4:
				val.GetResult();
				end_IL_000e:;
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

	private PopupCaptionItem? CaptionComponent;

	protected ActivityRoadBookData ActivityBaseData;

	private int SelectedLevel = -1;

	private ActivityButtonItem? LevelUpButton;

	private readonly Dictionary<ERoadBookSubType, RoadBookSubViewButton> SubViewButtonMap = new Dictionary<ERoadBookSubType, RoadBookSubViewButton>();

	private bool NeedLevelUp;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? LevelRewardLayout;

	private readonly ERoadBookSubType SelectedViewType;

	private ButtonWithRedDot BtnRight;

	private ButtonWithRedDot BtnLeft;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUITexture)),
			(14, typeof(UUITexture)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIText)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SelectedLevel = ActivityBaseData.TravelLevel;
	}

	protected override void OnBeforeShow()
	{
		RefreshExpComponent(SelectedLevel);
		RefreshSubViewButton();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnRewardViewClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnRewardViewClose);
	}

	protected override void OnBeforeDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CCreateSubViewButton_003Ed__18))]
	private UniTask CreateSubViewButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSubViewButton_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSubViewButton_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void OnOpenSubView(ERoadBookSubType type)
	{
		switch (type)
		{
		case ERoadBookSubType.TravelTask:
			UiManager.Instance.OpenView(EUiViewName.RoadBookTravelTaskView, ActivityBaseData);
			break;
		case ERoadBookSubType.MotorChallenge:
			UiManager.Instance.OpenView(EUiViewName.RoadBookVehicleTaskView, ActivityBaseData);
			break;
		case ERoadBookSubType.PhantomCollect:
			UiManager.Instance.OpenView(EUiViewName.RoadBookPhantomTaskView, ActivityBaseData);
			break;
		case ERoadBookSubType.PhantomQuest:
			break;
		}
	}

	private void OnClickedLevelUpButton()
	{
		ActivityRoadBookController.Instance.RequestRoadBookLevelUp((bool success) =>
		{
			NeedLevelUp = success;
			LevelUp();
		});
	}

	private void LevelUp()
	{
		if (NeedLevelUp)
		{
			UiViewSequence.PlaySequence("LevelUp");
			if (SelectedLevel < ActivityBaseData.MaxTravelLevel)
			{
				SelectedLevel++;
			}
			RefreshExpComponent(SelectedLevel);
			RefreshSubViewButton();
			NeedLevelUp = false;
		}
	}

	private void OnRewardViewClose(EUiViewName viewName, int viewId)
	{
		if (SelectedViewType == ERoadBookSubType.Main)
		{
			if (viewName == EUiViewName.CommonRewardView)
			{
				LevelUp();
			}
			if (viewName == EUiViewName.RoleLevelUpSuccessAttributeView)
			{
				LevelUp();
			}
		}
	}

	private void RefreshExpComponent(int level)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		bool hasClaimed = level < ActivityBaseData.TravelLevel;
		if (level < ActivityBaseData.TravelLevel)
		{
			SetPerformanceFinishedLevel(level);
		}
		else if (level == ActivityBaseData.TravelLevel)
		{
			SetPerformanceCurrentLevel(level);
		}
		else
		{
			SetPerformanceUnFinishedLevel(level);
		}
		if (ActivityBaseData.CanTravelLevelUp())
		{
			BtnLeft.SetRedDotVisible(level > ActivityBaseData.TravelLevel);
			BtnRight.SetRedDotVisible(level < ActivityBaseData.TravelLevel);
		}
		else
		{
			BtnLeft.SetRedDotVisible(bVisible: false);
			BtnRight.SetRedDotVisible(bVisible: false);
		}
		ActivityBaseData.TravelLevelData.TryGetValue(level, out IRoadBookLevelData value);
		if (value == null)
		{
			return;
		}
		RoadBookLevelExp value2 = ActivityRoadBookConfig.Instance.GetLevelExpConfig(value.Id).Value;
		GetArtText(2).SetText(level.ToString());
		GetArtText(3).SetText(level.ToString());
		List<TItem> obj = ((value2.RewardDropId > 0) ? RewardConfig.Instance.GetDropPackagePreviewItemList(value2.RewardDropId) : new List<TItem>());
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem item2 in obj)
		{
			ItemGridData item = new ItemGridData
			{
				Item = item2,
				HasClaimed = hasClaimed
			};
			list.Add(item);
		}
		LevelRewardLayout.RefreshByData(list);
		UUIText? text = GetText(12);
		if (text != null)
		{
			text.SetText($"Lv.{level + 1}", true);
		}
		GetItem(6).SetUIActive(level > 0);
		GetItem(5).SetUIActive(level < ActivityBaseData.MaxTravelLevel);
	}

	private void RefreshSubViewButton()
	{
		foreach (KeyValuePair<ERoadBookSubType, RoadBookSubViewButton> item3 in SubViewButtonMap)
		{
			ERoadBookSubType key = item3.Key;
			RoadBookSubViewButton value = item3.Value;
			(int current, int total) typeProgress = ActivityBaseData.GetTypeProgress(key);
			int item = typeProgress.current;
			int item2 = typeProgress.total;
			int value2 = (int)Math.Ceiling((double)item / (double)item2 * 100.0);
			value.SetProgressText($"{value2}%");
			bool typeRedDotState = ActivityBaseData.GetTypeRedDotState(key);
			bool typeNewState = ActivityBaseData.GetTypeNewState(key);
			value.RefreshRedDot(typeRedDotState | typeNewState);
		}
	}

	private void SetLevelProgress(int current, int target)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoadBookExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { current, target }));
		((UUIItem)GetText(4)).SetUIActive(true);
	}

	private void SetPerformanceFinishedLevel(int level)
	{
		GetItem(17).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		GetItem(15).SetUIActive(true);
		GetItem(16).SetUIActive(false);
		if (level != ActivityBaseData.TravelLevel)
		{
			LevelUpButton.SetEnableClick(state: false);
			LevelUpButton.SetRedDotVisible(bVisible: false);
			LevelUpButton.SetShowText("RoadBookClaimed_Text");
		}
		else
		{
			LevelUpButton.SetShowText("RoadBookLevelUp_Text");
			LevelUpButton.SetRedDotVisible(bVisible: false);
			LevelUpButton.SetEnableClick(state: false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoadBookLevelMax_Text");
	}

	private void SetPerformanceCurrentLevel(int level)
	{
		bool flag = ActivityBaseData.MaxTravelLevel == level;
		bool flag2 = !flag && ActivityBaseData.CanTravelLevelUp();
		int currentExp = ActivityBaseData.GetCurrentExp();
		int currentTargetExp = ActivityBaseData.GetCurrentTargetExp();
		GetItem(17).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		if (flag)
		{
			GetItem(15).SetUIActive(true);
			GetItem(16).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(18), "PrefabTextItem_2612260890_Text");
			GetItem(20).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoadBookLevelMax_Text");
			((UUIItem)GetText(4)).SetUIActive(true);
		}
		else
		{
			SetLevelProgress(currentExp, currentTargetExp);
			GetItem(15).SetUIActive(false);
			GetItem(16).SetUIActive(false);
		}
		if (flag2)
		{
			UiViewSequence.PlaySequence("PreLevelUp");
			LevelUpButton.SetShowText("RoadBookLevelUp_Text");
			LevelUpButton.SetRedDotVisible(bVisible: true);
			LevelUpButton.SetEnableClick(state: true);
		}
		else
		{
			LevelUpButton.SetShowText("RoadBookExpNotEnough_Text");
			LevelUpButton.SetRedDotVisible(bVisible: false);
			LevelUpButton.SetEnableClick(state: false);
		}
	}

	private void SetPerformanceUnFinishedLevel(int level)
	{
		ActivityBaseData.TravelLevelData.TryGetValue(level, out IRoadBookLevelData value);
		bool flag = ActivityBaseData.MaxTravelLevel == level;
		int current = 0;
		int target = (flag ? value.AccumulateExp : value.TargetExp);
		GetItem(17).SetUIActive(true);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoadBookLevelMax_Text");
			LguiUtil.Instance.SetLocalTextNew(GetText(18), "RoadBookLevelNotReach_Text");
			GetItem(19).SetUIActive(false);
			GetItem(16).SetUIActive(true);
			GetItem(20).SetUIActive(false);
		}
		else
		{
			SetLevelProgress(current, target);
			GetItem(19).SetUIActive(true);
			GetItem(16).SetUIActive(false);
			GetItem(20).SetUIActive(true);
		}
		LevelUpButton.SetShowText("RoadBookLevelNotReach_Text");
		LevelUpButton.SetRedDotVisible(bVisible: false);
		LevelUpButton.SetEnableClick(state: false);
	}

	private void OnClickedPreLevelButton()
	{
		SelectedLevel--;
		RefreshExpComponent(SelectedLevel);
		UiViewSequence.PlaySequence("Switch", blockClick: true);
	}

	private void OnClickedNextLevelButton()
	{
		SelectedLevel++;
		RefreshExpComponent(SelectedLevel);
		UiViewSequence.PlaySequence("Switch", blockClick: true);
	}

	private void CloseButtonClicked()
	{
		CloseMe();
	}

	private void HelpButtonClicked()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HelpController instance = HelpController.Instance;
		Activity value = ActivityBaseData.LocalConfig.Value;
		instance.OpenHelpById(value.HelpId);
	}
}
