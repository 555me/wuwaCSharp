using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerCoverRecordPopupView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerCoverRecordPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerCoverRecordPopupView wheelTowerCoverRecordPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerCoverRecordPopupView.OldItem = new WheelTowerCoverRecordItem();
					wheelTowerCoverRecordPopupView.NewItem = new WheelTowerCoverRecordItem();
					wheelTowerCoverRecordPopupView.ResetScoreItem = new WheelTowerCoverRecordResetScoreItem();
					wheelTowerCoverRecordPopupView.ResetBossItem = new WheelTowerCoverRecordResetBossItem();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						wheelTowerCoverRecordPopupView.OldItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerCoverRecordPopupView.GetItem(1)).GetOwner()),
						wheelTowerCoverRecordPopupView.NewItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerCoverRecordPopupView.GetItem(2)).GetOwner()),
						wheelTowerCoverRecordPopupView.ResetScoreItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerCoverRecordPopupView.GetItem(3)).GetOwner()),
						wheelTowerCoverRecordPopupView.ResetBossItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerCoverRecordPopupView.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private WheelTowerCoverRecordItem? OldItem;

	private WheelTowerCoverRecordItem? NewItem;

	private WheelTowerCoverRecordResetScoreItem? ResetScoreItem;

	private WheelTowerCoverRecordResetBossItem? ResetBossItem;

	private Action? ConfirmCallback;

	private Action? CancelCallback;

	public WheelTowerCoverRecordPopupView(UiViewInfo viewInfo)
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
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickCancel));
		num++;
		span2[num] = (6, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (OpenParam is IWheelTowerCoverRecordViewData wheelTowerCoverRecordViewData)
		{
			ConfirmCallback = wheelTowerCoverRecordViewData.OnClickConfirm;
			CancelCallback = wheelTowerCoverRecordViewData.OnClickCancel;
			string text = (wheelTowerCoverRecordViewData.IsEndless ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "WheelTowerRecordPopup_Title", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				ConfigMultiTextLang.GetLocalTextNew(text, (string)null),
				wheelTowerCoverRecordViewData.TeamNum.ToString()
			}));
			OldItem?.Refresh(wheelTowerCoverRecordViewData.BeforeData);
			NewItem?.Refresh(wheelTowerCoverRecordViewData.AfterData);
			ResetScoreItem?.Refresh(wheelTowerCoverRecordViewData.BeforeData, wheelTowerCoverRecordViewData.AfterData);
			ResetBossItem?.Refresh(wheelTowerCoverRecordViewData.BeforeData, wheelTowerCoverRecordViewData.AfterData);
			WheelTowerModel.Instance.BlockEndlessUnlockTips = false;
		}
	}

	private void OnClickCancel()
	{
		CancelCallback?.Invoke();
		CloseMe();
	}

	private void OnClickConfirm()
	{
		ConfirmCallback?.Invoke();
		CloseMe();
	}
}
