using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseSpecialRewardItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemGrid = 0;

		public const int TextState = 1;

		public const int TextName = 2;

		public const int TextDesc = 3;

		public const int TextProgress = 4;

		public const int SpriteProgress = 5;

		public const int BtnWhite = 6;

		public const int ItemRedDot = 7;

		public const int ItemFinished = 8;

		public const int BtnBlack = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseSpecialRewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseSpecialRewardItem trapDefenseSpecialRewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseSpecialRewardItem.ItemGrid = new CommonItemSmallItemGrid();
					UniTask val = trapDefenseSpecialRewardItem.ItemGrid.CreateThenShowByActorAsync(((UActorComponent)trapDefenseSpecialRewardItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private TrapDefenseSpecialRewardData Data;

	private CommonItemSmallItemGrid ItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClaimClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(TrapDefenseSpecialRewardData data)
	{
		Data = data;
		if (Data != null)
		{
			((ULGUIBehaviour)GetButton(6)).GetRootComponent().SetUIActive(false);
			((ULGUIBehaviour)GetButton(9)).GetRootComponent().SetUIActive(data.State == ETrapDefenseRewardState.CanClaim);
			((UUIItem)GetText(1)).SetUIActive(data.State != ETrapDefenseRewardState.CanClaim && data.State != ETrapDefenseRewardState.Claimed);
			GetItem(8).SetUIActive(data.State == ETrapDefenseRewardState.Claimed);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), data.Desc);
			TItem tItem = data.ItemList[0];
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(tItem.ItemData.ItemId);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), itemConfigData?.Name ?? "");
			ItemGrid.Refresh(data.ItemList[0]);
			GetText(4).SetText($"{data.CurrentProgress}/{data.TotalProgress}", true);
			GetSprite(5).SetFillAmount((float)(data.CurrentProgress / ((data.TotalProgress <= 0) ? 1 : data.TotalProgress)));
			GetItem(7).SetUIActive(false);
		}
	}

	private void OnClaimClick()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseController.Instance.RequestTrapDefenseSpecialRewardClaim(Data.Id);
	}
}
