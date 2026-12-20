using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BattlePassBackgroundPanel : UiPanelBase
{
	private enum EReportOperation
	{
		BuyLevelBtn,
		BuyPassBtn
	}

	private enum EComponents
	{
		Panel,
		TxtLevel,
		ExpSlider,
		PicFull,
		TxtExp,
		TxtLimit,
		BtnBuyLevel,
		BtnReceive,
		BtnBuyPass,
		TxtBtnBuyPass,
		EffectGreen,
		EffectRed,
		PayButtonRedDotItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadGreenSprite_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassBackgroundPanel _003C_003E4__this;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassBackgroundPanel battlePassBackgroundPanel = _003C_003E4__this;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num != 0)
				{
					UniTaskCompletionSource<ULGUISpriteData_BaseObject?> promise = new UniTaskCompletionSource<ULGUISpriteData_BaseObject>();
					LguiSpriteManager.Instance.LoadAsync(UiResourceConfig.Instance.GetResourcePath("SP_BattlePassPointGreen"), (ULGUISpriteData_BaseObject? spriteData) =>
					{
						promise.TrySetResult(spriteData);
					}, 100, battlePassBackgroundPanel.MemoryTag);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CLoadGreenSprite_003Ed__12>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ULGUISpriteData_BaseObject result = val.GetResult();
				if (result != null && ((UnrealObject)result).IsValid())
				{
					battlePassBackgroundPanel.GreenSprite = result;
				}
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
	private struct _003CLoadRedSprite_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassBackgroundPanel _003C_003E4__this;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassBackgroundPanel battlePassBackgroundPanel = _003C_003E4__this;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num != 0)
				{
					UniTaskCompletionSource<ULGUISpriteData_BaseObject?> promise = new UniTaskCompletionSource<ULGUISpriteData_BaseObject>();
					LguiSpriteManager.Instance.LoadAsync(UiResourceConfig.Instance.GetResourcePath("SP_BattlePassPointRed"), (ULGUISpriteData_BaseObject? spriteData) =>
					{
						promise.TrySetResult(spriteData);
					}, 100, battlePassBackgroundPanel.MemoryTag);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CLoadRedSprite_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ULGUISpriteData_BaseObject result = val.GetResult();
				if (result != null && ((UnrealObject)result).IsValid())
				{
					battlePassBackgroundPanel.RedSprite = result;
				}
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
	private struct _003COnCreateAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassBackgroundPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattlePassBackgroundPanel battlePassBackgroundPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						battlePassBackgroundPanel.LoadRedSprite(),
						battlePassBackgroundPanel.LoadGreenSprite()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__10>(ref val2, ref this);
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

	private ButtonItem? BuyLevelBtn;

	private bool IsRewardPanel;

	private ULGUISpriteData_BaseObject? RedSprite;

	private ULGUISpriteData_BaseObject? GreenSprite;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISliderComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickReceiveBtn));
		num++;
		span2[num] = (8, new Action(OnClickBuyPassBtn));
		BtnBindInfo = list2;
	}

	private void OnClickBuyLevelBtn(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.BattlePassBuyLevelView);
		OnBattlePassOperationLogEvent onBattlePassOperationLogEvent = new OnBattlePassOperationLogEvent();
		onBattlePassOperationLogEvent.i_operation_type = 0;
		LogReportController.Instance.LogReport(onBattlePassOperationLogEvent);
	}

	private void OnClickBuyPassBtn()
	{
		BattlePassBackgroundPanelParam battlePassBackgroundPanelParam = (BattlePassBackgroundPanelParam)OpenParam;
		BattlePassModel.Instance.PayButtonRedDotState = false;
		UiManager.Instance.OpenView(EUiViewName.BattlePassPayView, battlePassBackgroundPanelParam.WeaponObservers);
		OnBattlePassOperationLogEvent onBattlePassOperationLogEvent = new OnBattlePassOperationLogEvent();
		onBattlePassOperationLogEvent.i_operation_type = 1;
		LogReportController.Instance.LogReport(onBattlePassOperationLogEvent);
	}

	private void OnClickReceiveBtn()
	{
		if (IsRewardPanel)
		{
			BattlePassController.Instance.RequestTakeAllRewardResponse();
		}
		else
		{
			BattlePassController.Instance.TryRequestTaskList(BattlePassModel.Instance.GetAllFinishedTask());
		}
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__10))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRedSprite_003Ed__11))]
	private UniTask LoadRedSprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRedSprite_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRedSprite_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadGreenSprite_003Ed__12))]
	private UniTask LoadGreenSprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadGreenSprite_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadGreenSprite_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int?>(EEventName.GetBattlePassRewardEvent, OnGetBattlePassRewardEvent);
		EventSystem.Instance.Add(EEventName.UpdateBattlePassTaskEvent, (Action)RefreshButton);
		EventSystem.Instance.Add(EEventName.ReceiveBattlePassDataEvent, (Action)RefreshMainView);
		EventSystem.Instance.Add(EEventName.NotifyBattlePassToBuyEvent, (Action)OnClickBuyPassBtn);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GetBattlePassRewardEvent, (Delegate)new Action<int?>(OnGetBattlePassRewardEvent));
		EventSystem.Instance.Remove(EEventName.UpdateBattlePassTaskEvent, (Action)RefreshButton);
		EventSystem.Instance.Remove(EEventName.ReceiveBattlePassDataEvent, (Action)RefreshMainView);
		EventSystem.Instance.Remove(EEventName.NotifyBattlePassToBuyEvent, (Action)OnClickBuyPassBtn);
	}

	protected override void OnStart()
	{
		BuyLevelBtn = new ButtonItem(GetItem(6));
		BuyLevelBtn.SetFunction(OnClickBuyLevelBtn);
		BattlePassBackgroundPanelParam battlePassBackgroundPanelParam = (BattlePassBackgroundPanelParam)OpenParam;
		IsRewardPanel = battlePassBackgroundPanelParam.IsRewardPanel;
		RefreshMainView();
		AddEventListener();
	}

	protected override void OnBeforeShow()
	{
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		RedDotController.Instance.BindRedDot(ERedDotName.BattlePassPayButton, GetItem(12));
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.BattlePassPayButton);
	}

	protected override void OnAfterShow()
	{
		AddChild(BuyLevelBtn);
	}

	private void OnGetBattlePassRewardEvent(int? _)
	{
		RefreshButton();
	}

	private void RefreshButton()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (IsRewardPanel)
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(BattlePassModel.Instance.CheckHasRewardWaitTake());
		}
		else
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(BattlePassModel.Instance.CheckHasTaskWaitTake());
		}
	}

	private void RefreshMainView()
	{
		int battlePassLevel = BattlePassModel.Instance.BattlePassLevel;
		int maxLevel = BattlePassModel.Instance.GetMaxLevel();
		GetText(1).SetText(battlePassLevel.ToString(), true);
		((UUISpriteBase)GetSprite(3)).SetSprite((maxLevel == battlePassLevel) ? RedSprite : GreenSprite, true);
		BuyLevelBtn.SetEnableClick(maxLevel > battlePassLevel);
		BuyLevelBtn.SetLocalTextNew((maxLevel > battlePassLevel) ? "Text_BattlePassLevelBuy_Text" : "Text_BattlePassLevelBuyMax_Text");
		UUIItem? item = GetItem((maxLevel == battlePassLevel) ? 11 : 10);
		item.SetUIActive(false);
		item.SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "Text_BattlePassWeekExp_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			BattlePassModel.Instance.WeekExp,
			BattlePassModel.Instance.GetMaxWeekExp()
		}));
		((UUIItem)GetText(5)).SetUIActive(maxLevel > battlePassLevel);
		int maxLevelExp = BattlePassModel.Instance.GetMaxLevelExp();
		int num = ((battlePassLevel != maxLevel) ? BattlePassModel.Instance.LevelExp : maxLevelExp);
		GetText(4).SetText(num + "/" + maxLevelExp, true);
		GetSlider(2).SetValue((float)num / (float)maxLevelExp, true);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), BattlePassModel.Instance.GetPassPayBtnKey());
		RefreshButton();
	}

	protected override void OnBeforeDestroy()
	{
		BuyLevelBtn = null;
		RemoveEventListener();
		RedSprite = null;
		GreenSprite = null;
	}
}
