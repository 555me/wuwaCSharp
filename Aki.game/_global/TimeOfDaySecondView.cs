using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TimeOfDaySecondView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	public enum ETimeOfDayComponent
	{
		TimeImg,
		CurrentTimeText,
		BackBtn,
		ConfirmBtn,
		Effect,
		ScrollerItem,
		DragView,
		DragViewContent,
		HorizontalLayout,
		ToggleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TimeOfDaySecondView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Expected Obj, but got Unknown
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TimeOfDaySecondView timeOfDaySecondView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					timeOfDaySecondView.GenericLayout = new GenericLayout<TimeOfDaySecondToggleItem, DaySelectPreset>((UUILayoutBase)(object)timeOfDaySecondView.GetHorizontalLayout(8), timeOfDaySecondView.CreateToggleItem);
					IReadOnlyList<DaySelectPreset> dayTimeChangePresets = TimeOfDayConfig.Instance.GetDayTimeChangePresets();
					List<UniTask> list = new List<UniTask> { timeOfDaySecondView.GenericLayout.RefreshByDataAsync(dayTimeChangePresets) };
					timeOfDaySecondView.GenericLayout.SelectGridProxy(0);
					string stringConfig = ConfigCommonParamById.GetStringConfig("TimeOfDaySecondMiddleOffsetCurve");
					if (!string.IsNullOrEmpty(stringConfig))
					{
						UniTaskCompletionSource tcs = new UniTaskCompletionSource();
						ResourceSystem.Instance.LoadAsync<UCurveFloat>(stringConfig, (Action<UCurveFloat, string>)((UCurveFloat? curveObj, string _) =>
						{
							TimeOfDaySecondCircleAttachItem.MiddleOffsetCurve = curveObj;
							tcs.TrySetResult();
						}), 100, "js_undefined");
						list.Add(tcs.Task);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private int TIMEGAP = 1000;

	private TimerHandle? TimerId;

	private NoCircleAttachView<TimeOfDaySecondItemSt, TimeOfDaySecondCircleAttachItem>? NoCircleAttachView;

	private TimeOfDaySecondItemSt[]? CurrentShowItem;

	private GenericLayout<TimeOfDaySecondToggleItem, DaySelectPreset>? GenericLayout;

	private TimerHandle? RefreshTimeHandle;

	private Action? CurrentAdjustFinishCallback;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBackBtn));
		num++;
		span2[num] = (3, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		UUIItem item = GetItem(6);
		UUIItem item2 = GetItem(7);
		((UUIItem)GetUiNiagara(4)).SetUIActive(false);
		AActor owner = ((UActorComponent)item).GetOwner();
		NoCircleAttachView = new NoCircleAttachView<TimeOfDaySecondItemSt, TimeOfDaySecondCircleAttachItem>((owner is AUIBaseActor) ? owner : null);
		NoCircleAttachView?.SetControllerItem(item2);
		NoCircleAttachView?.SetIfNeedFakeItem(state: true);
		NoCircleAttachView<TimeOfDaySecondItemSt, TimeOfDaySecondCircleAttachItem>? noCircleAttachView = NoCircleAttachView;
		AActor owner2 = ((UActorComponent)GetItem(5)).GetOwner();
		noCircleAttachView.CreateItems((owner2 is AUIBaseActor) ? owner2 : null, 0f, CreateNoCircleAttachItem);
		GetItem(5).SetUIActive(false);
		RefreshTimerText();
		ReloadScrollView();
		TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimer, (float)TIMEGAP, 1f, (Stat)null, (string)null, true);
	}

	private TimeOfDaySecondToggleItem CreateToggleItem()
	{
		return new TimeOfDaySecondToggleItem();
	}

	private TimeOfDaySecondCircleAttachItem CreateNoCircleAttachItem(AActor actor, int index, int showNum)
	{
		return new TimeOfDaySecondCircleAttachItem(actor);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<TimeOfDaySecondCircleAttachItem>(EEventName.ClickTimeItem, OnClickTimeItem);
		EventSystem.Instance.Add<double, double, Action>(EEventName.AdjustTimeInAnim, OnAdjustTimeInAnim);
		EventSystem.Instance.Add(EEventName.OnSelectTimeItem, (Action)OnSelectTimeItem);
		EventSystem.Instance.Add<int>(EEventName.OnSelectTimePreset, OnSelectChange);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<TimeOfDaySecondCircleAttachItem>(EEventName.ClickTimeItem, OnClickTimeItem);
		EventSystem.Instance.Remove<double, double, Action>(EEventName.AdjustTimeInAnim, OnAdjustTimeInAnim);
		EventSystem.Instance.Remove(EEventName.OnSelectTimeItem, (Action)OnSelectTimeItem);
		EventSystem.Instance.Remove<int>(EEventName.OnSelectTimePreset, OnSelectChange);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnAfterShow()
	{
		if (OpenParam != null)
		{
			ITimeOfDaySecondViewParam timeOfDaySecondViewParam = (ITimeOfDaySecondViewParam)OpenParam;
			OnAdjustTimeInAnim(TimeOfDayModel.Instance.GameTime.Second, timeOfDaySecondViewParam.SetTime);
		}
	}

	private void OnClickTimeItem(TimeOfDaySecondCircleAttachItem item)
	{
		if (!NoCircleAttachView.IsVelocityMoveState())
		{
			NoCircleAttachView.AttachToIndex(item.GetCurrentShowItemIndex());
		}
	}

	private void OnSelectTimeItem()
	{
		RefreshDropComponent();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.TimeOfDayLoadingView)
		{
			TimeOfDayController.Instance.SetUiAnimFlag(value: false);
			UUINiagara? uiNiagara = GetUiNiagara(4);
			if (uiNiagara != null)
			{
				uiNiagara.ActivateSystem(true);
			}
			EventSystem.Instance.Emit(EEventName.DestroyAllUiCameraAnimationHandles);
			if (CurrentAdjustFinishCallback != null)
			{
				CurrentAdjustFinishCallback();
				CurrentAdjustFinishCallback = null;
			}
		}
	}

	private void OnSelectChange(int inSelectIndex)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (inSelectIndex < 0)
		{
			return;
		}
		TimeOfDaySecondItemSt? currentSelectTimeItemSt = TimeOfDayModel.Instance.CurrentSelectTimeItemSt;
		if (currentSelectTimeItemSt != null && currentSelectTimeItemSt.ChangeDayIndex == inSelectIndex)
		{
			return;
		}
		GenericLayout.SelectGridProxy(inSelectIndex);
		int num = 43200;
		for (int i = 0; i < CurrentShowItem.Length; i++)
		{
			TimeOfDaySecondItemSt timeOfDaySecondItemSt = CurrentShowItem[i];
			if (timeOfDaySecondItemSt.ChangeDayIndex == inSelectIndex && (inSelectIndex == 0 || timeOfDaySecondItemSt.SetTime == num))
			{
				TimeOfDayModel.Instance.CurrentSelectTimeItemSt = timeOfDaySecondItemSt;
				break;
			}
		}
		NoCircleAttachView.AttachToIndex(TimeOfDayModel.Instance.CurrentSelectTimeItemSt.Id, force: true);
		for (int j = -3; j < 3; j++)
		{
			TimeOfDaySecondCircleAttachItem? itemByShowIndex = NoCircleAttachView.GetItemByShowIndex(j);
			if (itemByShowIndex != null)
			{
				itemByShowIndex.GetRootItem().SetHierarchyIndex(j + 3);
			}
		}
		UActorComponent componentByClass = ((UActorComponent)GetItem(7)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		((UUIInturnAnimController)((componentByClass is UUIInturnAnimController) ? componentByClass : null)).Play("", -1, false);
	}

	private void RefreshDropComponent()
	{
		TimeOfDaySecondItemSt currentSelectTimeItemSt = TimeOfDayModel.Instance.CurrentSelectTimeItemSt;
		GenericLayout.SelectGridProxy(currentSelectTimeItemSt.ChangeDayIndex);
	}

	private void ReloadScrollView()
	{
		CurrentShowItem = TimeOfDayModel.Instance.GetTimeOfDayShowData();
		TimeOfDaySecondItemSt[] currentShowItem = CurrentShowItem;
		NoCircleAttachView.ReloadView(currentShowItem.Length, currentShowItem);
		for (int i = -3; i < 3; i++)
		{
			TimeOfDaySecondCircleAttachItem? itemByShowIndex = NoCircleAttachView.GetItemByShowIndex(i);
			if (itemByShowIndex != null)
			{
				itemByShowIndex.GetRootItem().SetHierarchyIndex(i + 3);
			}
		}
	}

	private void OnTimer(float deltaTime)
	{
		RefreshTimerText();
	}

	protected override void OnTick(float deltaTime)
	{
		ShowEffectByExhibitionViewMoveState();
	}

	private void ShowEffectByExhibitionViewMoveState()
	{
		UUINiagara uiNiagara = GetUiNiagara(4);
		if (NoCircleAttachView != null)
		{
			if (!NoCircleAttachView.MovingState())
			{
				if (!((UUIItem)uiNiagara).IsUIActiveSelf())
				{
					((UUIItem)GetUiNiagara(4)).SetUIActive(true);
				}
			}
			else if (((UUIItem)uiNiagara).IsUIActiveSelf())
			{
				((UUIItem)GetUiNiagara(4)).SetUIActive(false);
			}
		}
		else if (((UUIItem)uiNiagara).IsUIActiveSelf())
		{
			((UUIItem)GetUiNiagara(4)).SetUIActive(false);
		}
	}

	private void RefreshTimerText()
	{
		string hourMinuteString = TimeOfDayModel.Instance.GameTime.HourMinuteString;
		GetText(1).SetText(hourMinuteString, true);
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
		if (TimerSystem.GameplayTimeInstance.Has(RefreshTimeHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimeHandle);
		}
		TimeOfDayAnimController.CallBack = () =>
		{
		};
		TimeOfDayController.Instance.SetUiAnimFlag(value: false);
		UiLayer.Instance.SetShowNormalMaskLayer(show: false);
		TimeOfDayController.Instance.ResumeTimeScale();
		if (CurrentAdjustFinishCallback != null)
		{
			CurrentAdjustFinishCallback();
			CurrentAdjustFinishCallback = null;
		}
		TimeOfDaySecondCircleAttachItem.MiddleOffsetCurve = null;
		NoCircleAttachView.Clear();
		GenericLayout?.ClearChildren();
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickConfirmBtn()
	{
		OnAdjustTimeInAnim(TimeOfDayModel.Instance.GameTime.Second, TimeOfDayModel.Instance.CurrentSelectTimeItemSt.SetTime);
	}

	private void OnAdjustTimeInAnim(double startSecond, double setSecond, Action? callback = null)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		double setSecond2 = ((setSecond - startSecond < 1800.0) ? (setSecond + 86400.0) : setSecond);
		CurrentAdjustFinishCallback = callback;
		uint changeDayNum = GetChangeDayNum();
		TimeOfDayController.Instance.SetUiAnimFlag(value: true);
		TimeOfDayController.Instance.AdjustTime(setSecond, (SceneDateUpdateReason)2, changeDayNum);
		RefreshTimeHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ReloadScrollView();
			RefreshTimeHandle = null;
		}), 1000f, (Stat)null, (string)null, true, 1f);
		PlayAnimation(startSecond, setSecond2, () =>
		{
		});
	}

	private uint GetChangeDayNum()
	{
		return (uint)TimeOfDayModel.Instance.CurrentSelectTimeItemSt.ChangeDayIndex;
	}

	private void PlayAnimation(double startSecond, double setSecond, Action callback)
	{
		TimeOfDayAnimController.PlayTimeAnimation(startSecond, setSecond, callback);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		double num = Convert.ToDouble(configParams[0]);
		if (num != 0.0)
		{
			int? num2 = null;
			for (int i = 0; i < (CurrentShowItem?.Length ?? 0); i++)
			{
				if ((double)CurrentShowItem[i].SetTime == num)
				{
					num2 = i;
					break;
				}
			}
			if (num2.HasValue && num2.Value >= 0)
			{
				NoCircleAttachView?.AttachToIndex(num2.Value, force: true);
				UUIItem val = NoCircleAttachView?.GetItemByShowIndex(num2.Value)?.GetRootItem();
				if (val != null)
				{
					return new UUIItem[2] { val, val };
				}
			}
		}
		return null;
	}
}
