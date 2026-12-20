using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DeadRevive;

public class TowerDefenceReviveView : UiTickViewBase
{
	private class ETowerDefenceReviveViewComponent
	{
		public const int TextTips = 0;

		public const int QuitButton = 1;

		public const int AgainButton = 2;

		public const int TeamPlayerStateItem = 3;

		public const int RealQuitBtn = 7;

		public const int RealQuitText = 8;

		public const int ReviveAtLocationBtn = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenceReviveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenceReviveView towerDefenceReviveView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = new TowerDefenceReviveItem().CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)towerDefenceReviveView.GetButton(7)).RootUIComp.Get()).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private const string TIPS_TEXT_ID = "TowerDefence_dead1";

	private const string TIPS_TEXT_ID_NEW = "ReviveCountdownTime";

	private const string TIPS_UNDER_BUTTON_TEXT_ID = "TowerDefence_dead2";

	private int? ConfirmBoxViewIdCache;

	public TowerDefenceReviveView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickQuitBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
		GetItem(3).SetUIActive(false);
	}

	protected override void OnStart()
	{
		RefreshCountDown();
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "TowerDefence_dead2");
	}

	protected override void OnBeforeDestroy()
	{
		TowerDefenseModel.Instance.SelfReviveTargetTimestampForUi = null;
		if (ConfirmBoxViewIdCache.HasValue)
		{
			ConfirmBoxController.Instance.CloseNetWorkConfirmBoxView(ConfirmBoxViewIdCache.Value);
		}
		ConfirmBoxViewIdCache = null;
	}

	protected override void OnTick(float delta)
	{
		RefreshCountDown();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TowerDefenseOnTowerDefenseBattleEndNotify, (Action)HandleOnTowerDefenceBattleEndNotify);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TowerDefenseOnTowerDefenseBattleEndNotify, (Action)HandleOnTowerDefenceBattleEndNotify);
	}

	private void RefreshCountDown()
	{
		long? selfReviveTargetTimestampForUi = TowerDefenseModel.Instance.SelfReviveTargetTimestampForUi;
		if (!selfReviveTargetTimestampForUi.HasValue)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "TowerDefence_dead1");
			return;
		}
		double serverStopTimeStamp = TimeUtil.Instance.GetServerStopTimeStamp();
		if (serverStopTimeStamp > (double)selfReviveTargetTimestampForUi.Value)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(0.5 + TimeUtil.Instance.Millisecond * ((double)selfReviveTargetTimestampForUi.Value - serverStopTimeStamp));
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "ReviveCountdownTime", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
	}

	private void OnClickQuitBtn()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.OnlineQuitInstance);
		confirmBoxDataNew.FunctionMap[1] = CancelCallback;
		confirmBoxDataNew.FunctionMap[2] = ConfirmCallback;
		confirmBoxDataNew.SetCloseFunction(CloseCallback);
		confirmBoxDataNew.FinishOpenFunction = FinishOpenCallback;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void CancelCallback()
	{
	}

	private void ConfirmCallback()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
	}

	private void FinishOpenCallback(bool success, int viewId)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenceReviveView) & success)
		{
			ConfirmBoxViewIdCache = viewId;
		}
		else
		{
			ConfirmBoxController.Instance.CloseNetWorkConfirmBoxView(viewId);
		}
	}

	private void CloseCallback()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.TowerDefenceReviveView))
		{
			ConfirmBoxViewIdCache = null;
		}
	}

	private void HandleOnTowerDefenceBattleEndNotify()
	{
		CloseMe();
	}
}
