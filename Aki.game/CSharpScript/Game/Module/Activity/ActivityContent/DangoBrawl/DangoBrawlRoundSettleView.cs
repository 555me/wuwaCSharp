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

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRoundSettleView : UiViewBase
{
	protected enum EDangoBrawlRoundSettleState
	{
		None,
		NormalRound,
		NormalRoundFinal,
		AddRound
	}

	private enum EComponent
	{
		TipsTxtRound,
		TxtRound,
		PnlStateA,
		NormalLayout,
		NormalItem,
		AddNode,
		AddLayout,
		AddItem,
		NormalLayoutWithAdd,
		NormalItemWithAdd,
		RetryItemLayout,
		RetryItem,
		BtnHide,
		PnlBonusBtn,
		BtnLeave,
		BtnAdditional,
		PnlCloseBtn,
		BtnMask,
		BtnExit,
		PnlHideArea,
		PnlNextArea,
		BtnRecover,
		BtnNextRoundInHide,
		BtnLeaveInHide,
		TxtAddRoundNum
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlRoundSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoundSettleView dangoBrawlRoundSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlRoundSettleView.NormalBrawlProgressItemLayout = new GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)dangoBrawlRoundSettleView.GetHorizontalLayout(3), dangoBrawlRoundSettleView.CreateBrawlProgressItem);
					dangoBrawlRoundSettleView.AddBrawlProgressItemLayout = new GenericLayout<DangoBrawlRoundAddProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)dangoBrawlRoundSettleView.GetHorizontalLayout(6), dangoBrawlRoundSettleView.CreateRoundAddProgressItem);
					dangoBrawlRoundSettleView.NormalBrawlWithAddProgressItemLayout = new GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)dangoBrawlRoundSettleView.GetHorizontalLayout(8), dangoBrawlRoundSettleView.CreateBrawlProgressItem);
					dangoBrawlRoundSettleView.RetryItemLayout = new GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>((UUILayoutBase)(object)dangoBrawlRoundSettleView.GetHorizontalLayout(10), dangoBrawlRoundSettleView.CreateRetryCountItem);
					dangoBrawlRoundSettleView.InitUiBlur();
					EventSystem.Instance.Add(EEventName.OnDangoBrawlRoundSettleRecover, (Action)dangoBrawlRoundSettleView.OnRoundSettleRecover);
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003CRequestFightOver_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool needDirectEnterSettle;

		public bool isAdditionalRound;

		public DangoBrawlRoundSettleView _003C_003E4__this;

		private DangoBrawlBattleManager _003Cmanager_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlRoundSettleView dangoBrawlRoundSettleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003Cmanager_003E5__2 = DangoBrawlModel.Instance.GetBattleManager();
					if (needDirectEnterSettle)
					{
						_003Cmanager_003E5__2?.SetForceEnterFinalState(force: true);
					}
					val = ActivityDangoBrawlController.Instance.RequestFightOver(isAdditionalRound).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestFightOver_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					_003Cmanager_003E5__2?.SetForceEnterFinalState(force: false);
				}
				else
				{
					dangoBrawlRoundSettleView.CloseMe();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmanager_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmanager_003E5__2 = null;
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

	private DangoBrawlBattleManager Manager;

	private EDangoBrawlRoundSettleState CurrentState;

	private bool CanEnterAdditional;

	private bool IsLastRoundWin;

	private GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>? NormalBrawlProgressItemLayout;

	private GenericLayout<DangoBrawlRoundAddProgressItem, DangoBrawlProgressItemData>? AddBrawlProgressItemLayout;

	private GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>? NormalBrawlWithAddProgressItemLayout;

	private GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>? RetryItemLayout;

	private TsUiBlur? UiBlur;

	private const string SeqEventTrophyStart = "Trophy_Start";

	private const string SeqEventLose = "Lose";

	public DangoBrawlRoundSettleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (24, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickBtnHide));
		num++;
		span2[num] = (14, new Action(OnClickBtnLeave));
		num++;
		span2[num] = (15, new Action(ShowConfirmBoxToAdditional));
		num++;
		span2[num] = (17, new Action(OnClickBtnMask));
		num++;
		span2[num] = (18, new Action(ShowConfirmBoxToFinalSettle));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DangoBrawlProgressItem CreateBrawlProgressItem()
	{
		return new DangoBrawlProgressItem();
	}

	private DangoBrawlRoundAddProgressItem CreateRoundAddProgressItem()
	{
		return new DangoBrawlRoundAddProgressItem();
	}

	private DangoBrawlRetryCountItem CreateRetryCountItem()
	{
		return new DangoBrawlRetryCountItem();
	}

	protected override void OnStart()
	{
		Manager = DangoBrawlModel.Instance.GetBattleManager();
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnStartSequenceEvent);
		}
		RefreshView();
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlRoundSettleStateChanged, p1: true);
		SetUiBlurEnabled(enabled: true);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlRoundSettleStateChanged, p1: false);
		SetUiBlurEnabled(enabled: false);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlRoundSettleRecover, (Action)OnRoundSettleRecover);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlRoundSettleClosed);
	}

	private void OnStartSequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Trophy_Start")
		{
			PlayProgressTrophyAnim();
		}
		if (eventName == "Lose")
		{
			PlayRetryLoseAnim();
		}
	}

	private void PlayProgressTrophyAnim()
	{
		if (CurrentState == EDangoBrawlRoundSettleState.AddRound)
		{
			if (NormalBrawlWithAddProgressItemLayout != null)
			{
				foreach (DangoBrawlProgressItem layoutItem in NormalBrawlWithAddProgressItemLayout.GetLayoutItemList())
				{
					layoutItem.PlayAnim();
				}
			}
			if (AddBrawlProgressItemLayout == null)
			{
				return;
			}
			{
				foreach (DangoBrawlRoundAddProgressItem layoutItem2 in AddBrawlProgressItemLayout.GetLayoutItemList())
				{
					layoutItem2.PlayAnim();
				}
				return;
			}
		}
		if (NormalBrawlProgressItemLayout == null)
		{
			return;
		}
		foreach (DangoBrawlProgressItem layoutItem3 in NormalBrawlProgressItemLayout.GetLayoutItemList())
		{
			layoutItem3.PlayAnim();
		}
	}

	private void PlayRetryLoseAnim()
	{
		if (RetryItemLayout == null)
		{
			return;
		}
		foreach (DangoBrawlRetryCountItem layoutItem in RetryItemLayout.GetLayoutItemList())
		{
			layoutItem.PlayAnim();
		}
	}

	private void RefreshView()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlInstBaseNotify? instBase = ActivityDangoBrawlController.Instance.MyActivityData.InstBase;
		int id = ((instBase != null) ? instBase.ChallengeId : 0);
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(id);
		bool valueOrDefault = Manager.IsWin == true;
		int num = ((instBase != null) ? instBase.WinCount : 0);
		int num2 = ((instBase != null) ? instBase.LoseCount : 0);
		int num3 = num;
		int num4 = num2;
		int num5;
		DangoBrawlChallenge valueOrDefault2;
		if (!challengeConfigById.HasValue)
		{
			num5 = 0;
		}
		else
		{
			valueOrDefault2 = challengeConfigById.GetValueOrDefault();
			num5 = valueOrDefault2.AdditionRound;
		}
		int num6 = num5;
		int num7;
		if (!challengeConfigById.HasValue)
		{
			num7 = 0;
		}
		else
		{
			valueOrDefault2 = challengeConfigById.GetValueOrDefault();
			num7 = valueOrDefault2.HpCount;
		}
		int maxHp = num7;
		int num8;
		if (!challengeConfigById.HasValue)
		{
			num8 = 0;
		}
		else
		{
			valueOrDefault2 = challengeConfigById.GetValueOrDefault();
			num8 = valueOrDefault2.WinCount;
		}
		int num9 = num8;
		if (valueOrDefault)
		{
			num3 = num + 1;
		}
		else
		{
			num4 = num2 + 1;
		}
		int num10 = num3 + num4;
		RetryItemLayout?.RefreshByData(DangoBrawlUtil.BuildRetryHeartList(maxHp, num4, !valueOrDefault));
		if (num3 >= num9)
		{
			bool flag = num >= num9 && num6 > 0;
			CurrentState = (flag ? EDangoBrawlRoundSettleState.AddRound : EDangoBrawlRoundSettleState.NormalRoundFinal);
		}
		else
		{
			CurrentState = EDangoBrawlRoundSettleState.NormalRound;
		}
		bool flag2 = CurrentState == EDangoBrawlRoundSettleState.AddRound;
		bool flag3 = CurrentState == EDangoBrawlRoundSettleState.NormalRound;
		bool flag4 = CurrentState == EDangoBrawlRoundSettleState.NormalRoundFinal;
		bool num11 = flag3 | flag4;
		CanEnterAdditional = (num6 > 0) & flag4;
		IsLastRoundWin = valueOrDefault && num3 >= num9 + num6;
		GetItem(2).SetUIActive(!flag2);
		GetItem(5).SetUIActive(flag2);
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(flag2);
		GetItem(13).SetUIActive(CanEnterAdditional);
		GetItem(16).SetUIActive(!CanEnterAdditional);
		string textStringId = "";
		if (num11)
		{
			textStringId = "DangoBrawlGeneral_1018";
			List<DangoBrawlProgressItemData> data = BuildBrawlProgressItemDataList(num9, num3, isAdd: false, valueOrDefault);
			NormalBrawlProgressItemLayout?.RefreshByData(data);
		}
		else if (flag2)
		{
			textStringId = "DangoBrawlGeneral_1019";
			int currentCount = num3 - num9;
			List<DangoBrawlProgressItemData> data2 = BuildBrawlProgressItemDataList(num9, num3);
			List<DangoBrawlProgressItemData> data3 = BuildBrawlProgressItemDataList(num6, currentCount, isAdd: true, valueOrDefault);
			NormalBrawlWithAddProgressItemLayout?.RefreshByData(data2);
			AddBrawlProgressItemLayout?.RefreshByData(data3);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(num10));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(num10));
		LguiUtil.Instance.SetLocalTextNew(GetText(24), "DangoBrawlBattleUIText_054", new _003C_003Ez__ReadOnlySingleElementList<object>(num6));
	}

	public List<DangoBrawlProgressItemData> BuildBrawlProgressItemDataList(int totalCount, int currentCount, bool isAdd = false, bool markNewestWin = false)
	{
		List<DangoBrawlProgressItemData> list = new List<DangoBrawlProgressItemData>(totalCount);
		for (int i = 0; i < totalCount; i++)
		{
			DangoBrawlProgressItemData dangoBrawlProgressItemData = new DangoBrawlProgressItemData(i);
			if (i < currentCount)
			{
				dangoBrawlProgressItemData.IsWin = true;
			}
			if (!isAdd && i == totalCount - 1)
			{
				dangoBrawlProgressItemData.IsLast = true;
			}
			dangoBrawlProgressItemData.NeedAnim = markNewestWin && dangoBrawlProgressItemData.IsWin && i == currentCount - 1;
			list.Add(dangoBrawlProgressItemData);
		}
		return list;
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
	}

	private void SetUiBlurEnabled(bool enabled)
	{
		if (UiBlur != null)
		{
			UiBlur.EnableUiBlur = enabled;
			RefreshUiBlurBehaviour();
		}
	}

	private void OnClickBtnHide()
	{
		Hide();
	}

	private void OnClickBtnLeave()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RequestFightOver());
	}

	private void OnRoundSettleRecover()
	{
		Show();
	}

	private void ShowConfirmBoxToAdditional()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlEnterAdditionalConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RequestFightOver(isAdditionalRound: true));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void ShowConfirmBoxToFinalSettle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (IsLastRoundWin)
		{
			UniTaskExtensions.Forget(RequestFightOver());
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlEnterFinalSettleConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(RequestFightOver(isAdditionalRound: false, needDirectEnterSettle: true));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBtnMask()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RequestFightOver());
	}

	[AsyncStateMachine(typeof(_003CRequestFightOver_003Ed__36))]
	private UniTask RequestFightOver(bool isAdditionalRound = false, bool needDirectEnterSettle = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestFightOver_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isAdditionalRound = isAdditionalRound;
		obj.needDirectEnterSettle = needDirectEnterSettle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestFightOver_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
