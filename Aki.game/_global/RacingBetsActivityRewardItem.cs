using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsActivityRewardItem : GridProxyAbstract<RacingBetsRewardData>
{
	private enum EComponent
	{
		DescText,
		ProgressText,
		JumpBtn,
		ReceiveBtn,
		DoingText,
		ReceivedSprite,
		RewardLayout,
		RewardItem,
		JumpBtnText,
		ReceiveBtnText,
		RedDotItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsActivityRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsActivityRewardItem racingBetsActivityRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ed;
					}
					val2 = ((UiPanelBase)racingBetsActivityRewardItem).OnBeforeShowAsyncImplement();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				racingBetsActivityRewardItem.RewardIconItem = new CommonItemSmallItemGrid();
				CommonItemSmallItemGrid? rewardIconItem = racingBetsActivityRewardItem.RewardIconItem;
				UUIItem? item = racingBetsActivityRewardItem.GetItem(7);
				val2 = rewardIconItem.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_00ed;
				IL_00ed:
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

	private RacingBetsRewardData RewardData;

	private CommonItemSmallItemGrid? RewardIconItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickJump)),
			(3, new Action(OnClickGetButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__4))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(RacingBetsRewardData data, bool isSelected, int gridIndex)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		RewardData = data;
		List<TItem> rewardList = RewardData.GetRewardList();
		if (rewardList.Count > 0)
		{
			RewardIconItem?.Refresh(rewardList[0]);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(RewardData.GetRewardName());
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(RewardData.GetProgressText(), true);
		}
		ConditionTaskStatus taskStatus = RewardData.GetTaskStatus();
		RefreshState(taskStatus);
		UUIText? text3 = GetText(8);
		if (text3 != null)
		{
			text3.ShowTextNew("Dango_CurrencyPage_Status_1");
		}
		UUIText? text4 = GetText(4);
		if (text4 != null)
		{
			text4.ShowTextNew("Dango_CurrencyPage_Status_2");
		}
		UUIText? text5 = GetText(9);
		if (text5 != null)
		{
			text5.ShowTextNew("Dango_CurrencyPage_Status_3");
		}
	}

	public void RefreshState(ConditionTaskStatus rewardStatus)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive((int)rewardStatus == 1);
			}
		}
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive((int)rewardStatus == 0);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive((int)rewardStatus == 2);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive((int)rewardStatus == 1);
		}
	}

	private void OnClickJump()
	{
	}

	private void OnClickGetButton()
	{
		RacingBetsController.Instance.RacingBetsTaskRewardRequest(RewardData.Id);
	}
}
