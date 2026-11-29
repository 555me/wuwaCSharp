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

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSubViewButton_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArchipelagoMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArchipelagoMainView archipelagoMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					(EArchipelagoSubType, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents)[] array = new (EArchipelagoSubType, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents)[3]
					{
						(EArchipelagoSubType.TravelTask, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents.ItemBtn1),
						(EArchipelagoSubType.PhantomCollect, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents.ItemBtn2),
						(EArchipelagoSubType.MotorChallenge, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents.ItemBtn3)
					};
					List<UniTask> list = new List<UniTask>();
					(EArchipelagoSubType, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents)[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						(EArchipelagoSubType, _003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents) tuple = array2[i];
						EArchipelagoSubType item = tuple.Item1;
						_003CArchipelagoMainView_003EFCF78BA2AE5024C3AB75EA6E963A98600D38D2AD85E52E5B9F5D441CD04F18890__EMainComponents item2 = tuple.Item2;
						ArchipelagoSubViewButton archipelagoSubViewButton = new ArchipelagoSubViewButton(item);
						list.Add(archipelagoSubViewButton.CreateThenShowByActorAsync(((UActorComponent)archipelagoMainView.GetItem((int)item2)).GetOwner()));
						archipelagoMainView.SubViewButtonMap[item] = archipelagoSubViewButton;
						archipelagoSubViewButton.SetFunction(archipelagoMainView.OnOpenSubView);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubViewButton_003Ed__17>(ref val2, ref this);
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

		public ArchipelagoMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArchipelagoMainView archipelagoMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f2;
				}
				archipelagoMainView.ActivityBaseData = archipelagoMainView.OpenParam as ActivityArchipelagoData;
				if (archipelagoMainView.ActivityBaseData != null)
				{
					List<UniTask> list = new List<UniTask>();
					archipelagoMainView.CaptionComponent = new PopupCaptionItem();
					list.Add(archipelagoMainView.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)archipelagoMainView.GetItem(0)).GetOwner()));
					archipelagoMainView.CaptionComponent.SetCloseCallBack(archipelagoMainView.CloseButtonClicked);
					archipelagoMainView.CaptionComponent.SetHelpCallBack(archipelagoMainView.HelpButtonClicked);
					archipelagoMainView.LevelUpButton = new ActivityButtonItem();
					list.Add(archipelagoMainView.LevelUpButton.CreateByActorAsync(((UActorComponent)archipelagoMainView.GetItem(7)).GetOwner()));
					archipelagoMainView.LevelUpButton.SetFunction(archipelagoMainView.OnClickedLevelUpButton);
					archipelagoMainView.LevelUpButton.SetUiActive(visibility: true);
					list.Add(archipelagoMainView.CreateSubViewButton());
					archipelagoMainView.BtnLeft = new ArchipelagoButtonWithRedDot();
					archipelagoMainView.BtnLeft.SetFunction(archipelagoMainView.OnClickedPreLevelButton);
					list.Add(archipelagoMainView.BtnLeft.CreateThenShowByActorAsync(((UActorComponent)archipelagoMainView.GetItem(3)).GetOwner()));
					archipelagoMainView.BtnRight = new ArchipelagoButtonWithRedDot();
					archipelagoMainView.BtnRight.SetFunction(archipelagoMainView.OnClickedNextLevelButton);
					list.Add(archipelagoMainView.BtnRight.CreateThenShowByActorAsync(((UActorComponent)archipelagoMainView.GetItem(4)).GetOwner()));
					archipelagoMainView.LevelRewardLayout = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(archipelagoMainView.GetScrollViewWithScrollbar(6), () => new ActivitySmallItemGrid());
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01f2;
				}
				goto end_IL_000e;
				IL_01f2:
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

	protected ActivityArchipelagoData ActivityBaseData;

	private int SelectedLevel = -1;

	private ActivityButtonItem? LevelUpButton;

	private readonly Dictionary<EArchipelagoSubType, ArchipelagoSubViewButton> SubViewButtonMap = new Dictionary<EArchipelagoSubType, ArchipelagoSubViewButton>();

	private bool NeedLevelUp;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? LevelRewardLayout;

	private readonly EArchipelagoSubType SelectedViewType;

	private ArchipelagoButtonWithRedDot BtnRight;

	private ArchipelagoButtonWithRedDot BtnLeft;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(15, typeof(UUISprite))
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

	[AsyncStateMachine(typeof(_003CCreateSubViewButton_003Ed__17))]
	private UniTask CreateSubViewButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSubViewButton_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSubViewButton_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void OnOpenSubView(EArchipelagoSubType type)
	{
		switch (type)
		{
		case EArchipelagoSubType.TravelTask:
			UiManager.Instance.OpenView(EUiViewName.ArchipelagoTravelTaskView, ActivityBaseData);
			break;
		case EArchipelagoSubType.MotorChallenge:
			UiManager.Instance.OpenView(EUiViewName.ArchipelagoVehicleTaskView, ActivityBaseData);
			break;
		case EArchipelagoSubType.PhantomCollect:
			UiManager.Instance.OpenView(EUiViewName.ArchipelagoPhantomTaskView, ActivityBaseData);
			break;
		}
	}

	private void OnClickedLevelUpButton()
	{
		ActivityArchipelagoController.Instance.RequestArchipelagoLevelUp((bool success) =>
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
		if (SelectedViewType == EArchipelagoSubType.Main && (viewName == EUiViewName.CommonRewardView || viewName == EUiViewName.RoleLevelUpSuccessAttributeView))
		{
			LevelUp();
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
		ActivityBaseData.TravelLevelData.TryGetValue(level, out IArchipelagoLevelData value);
		if (value == null)
		{
			return;
		}
		ArchipelagoLevelExp value2 = ActivityArchipelagoConfig.Instance.GetLevelExpConfig(value.Id).Value;
		string text = ((level > 0 && level < 10) ? $"0{level}" : level.ToString());
		GetArtText(1).SetText(text);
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
		GetItem(3).SetUIActive(level > 0);
		GetItem(4).SetUIActive(level < ActivityBaseData.MaxTravelLevel);
	}

	private void SetProgressFill(int current, int target, bool isMax)
	{
		float fillAmount = 0f;
		if (isMax)
		{
			fillAmount = 1f;
		}
		else if (target > 0)
		{
			fillAmount = MathUtils.Instance.Clamp((float)current / (float)target, 0f, 1f);
		}
		GetSprite(15).SetFillAmount(fillAmount);
	}

	private void RefreshSubViewButton()
	{
		foreach (KeyValuePair<EArchipelagoSubType, ArchipelagoSubViewButton> item3 in SubViewButtonMap)
		{
			EArchipelagoSubType key = item3.Key;
			ArchipelagoSubViewButton value = item3.Value;
			(int current, int total) typeProgress = ActivityBaseData.GetTypeProgress(key);
			int item = typeProgress.current;
			int item2 = typeProgress.total;
			int num = ((item2 > 0) ? ((int)Math.Ceiling((double)item / (double)item2 * 100.0)) : 0);
			value.SetProgressText($"{num}%");
			value.SetFinishState(num >= 100);
			bool typeRedDotState = ActivityBaseData.GetTypeRedDotState(key);
			bool typeNewState = ActivityBaseData.GetTypeNewState(key);
			value.RefreshRedDot(typeRedDotState | typeNewState);
		}
	}

	private void SetPerformanceFinishedLevel(int level)
	{
		ActivityBaseData.TravelLevelData.TryGetValue(level, out IArchipelagoLevelData value);
		GetItem(5).SetUIActive(true);
		GetItem(7).SetUIActive(false);
		GetItem(8).SetUIActive(true);
		GetItem(9).SetUIActive(false);
		UUIText text = GetText(2);
		((UUIItem)text).SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(text, "NewFederationExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { value.TargetExp, value.TargetExp }));
		SetProgressFill(value.TargetExp, value.TargetExp, isMax: false);
	}

	private void SetPerformanceCurrentLevel(int level)
	{
		ActivityArchipelagoData activityBaseData = ActivityBaseData;
		bool flag = activityBaseData.MaxTravelLevel == level;
		bool flag2 = !flag && activityBaseData.CanTravelLevelUp();
		activityBaseData.TravelLevelData.TryGetValue(level, out IArchipelagoLevelData value);
		GetItem(5).SetUIActive(!flag);
		GetItem(7).SetUIActive(true);
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(flag);
		GetText(11).ShowTextNew("NewFederationLevelMaxBtn_Text");
		((UUIItem)GetText(2)).SetUIActive(true);
		UUIText text = GetText(2);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "NewFederationLevelMax_Text");
			SetProgressFill(0, 0, isMax: true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, "NewFederationExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				activityBaseData.GetCurrentExp(),
				value.TargetExp
			}));
			SetProgressFill(activityBaseData.GetCurrentExp(), value.TargetExp, isMax: false);
		}
		if (flag2)
		{
			UiViewSequence.PlaySequence("PreLevelUp");
			LevelUpButton.SetShowText("NewFederationLevelUp_Text");
			LevelUpButton.SetRedDotVisible(bVisible: true);
			LevelUpButton.SetEnableClick(state: true);
		}
		else
		{
			LevelUpButton.SetShowText("NewFederationExpNotEnough_Text");
			LevelUpButton.SetRedDotVisible(bVisible: false);
			LevelUpButton.SetEnableClick(state: false);
		}
	}

	private void SetPerformanceUnFinishedLevel(int level)
	{
		bool flag = ActivityBaseData.MaxTravelLevel == level;
		GetItem(5).SetUIActive(!flag);
		LevelUpButton.SetShowText("NewFederationLevelNotReach_Text");
		LevelUpButton.SetRedDotVisible(bVisible: false);
		LevelUpButton.SetEnableClick(state: false);
		GetItem(9).SetUIActive(flag);
		GetText(11).ShowTextNew("NewFederationLevelNotReach_Text");
		((UUIItem)GetSprite(10)).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		SetProgressFill(0, 0, isMax: false);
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
