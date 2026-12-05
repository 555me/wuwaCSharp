using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopBottomInfoItem : UiPanelBase
{
	private class EDefine
	{
		public const int Toggle = 0;

		public const int PanelMove = 1;

		public const int SpriteEmpty = 2;

		public const int DragItem = 3;

		public const int PanelLockState = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopBottomInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopBottomInfoItem trapDefenseBuildingDevelopBottomInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseBuildingDevelopBottomInfoItem.DragItem = new TrapDefenseBuildingDevelopBottomDragItem();
					UniTask val = trapDefenseBuildingDevelopBottomInfoItem.DragItem.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopBottomInfoItem.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	protected TrapDefenseBuildingDevelopBottomDragItem DragItem;

	protected TrapDefenseBuildingSlotData SlotData;

	private LevelSequencePlayer LevelSequencePlayer;

	public Action<TrapDefenseBuildingSlotData> OnClickCb;

	public Func<TrapDefenseBuildingSlotData, bool> CanExecuteChangeCb;

	private bool IsOverlaying;

	protected CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> DragLogic;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp));
		BindEvent();
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEvent();
	}

	protected void BindEvent()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	protected void UnbindEvent()
	{
		((FScriptDelegate)GetExtendToggle(0).CanExecuteChange).Unbind();
	}

	public void Refresh(TrapDefenseBuildingSlotData data)
	{
		SlotData = data;
		TrapDefenseBuildingDevelopItemData slotData = data.GetSlotData();
		DragItem.Refresh(slotData);
		DragItem.SetUiActive(visibility: true);
		((UUIItem)GetSprite(2)).SetUIActive(slotData == null);
		bool uIActive = data.GetSlotData() != null && data.GetSlotData().GetLockInBattle();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		DragLogic?.Refresh(slotData);
	}

	private bool CanExecuteChange()
	{
		return false;
	}

	public void OnClickedItem()
	{
		if (OnClickCb != null)
		{
			OnClickCb(SlotData);
		}
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	public UUIDraggableComponent GetDragComp()
	{
		return DragItem.GetDraggableComp();
	}

	public void ResetPosition()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		bool uIActive = (SlotData?.GetSlotData())?.GetLockInBattle() ?? false;
		GetItem(4).SetUIActive(uIActive);
		((UUIItem)GetSprite(2)).SetUIActive(SlotData.GetSlotData() == null);
		DragItem.OnEndDrag();
		if (IsOverlaying)
		{
			IsOverlaying = false;
			LevelSequencePlayer.StopPlayingSequence();
			LevelSequencePlayer.PlaySequencePurely("Normal");
		}
	}

	public void OnItemOverlay(int _)
	{
		LevelSequencePlayer.StopPlayingSequence();
		LevelSequencePlayer.PlayLevelSequenceByName("HighLight");
		IsOverlaying = true;
	}

	public void OnItemUnOverlay(int _)
	{
		IsOverlaying = false;
		LevelSequencePlayer.StopPlayingSequence();
		LevelSequencePlayer.PlayLevelSequenceByName("Normal");
	}

	public void OnScrollToScrollViewEvent(int _)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		((UUIItem)GetSprite(2)).SetUIActive(false);
	}

	public void OnRemoveFromScrollViewEvent(int _)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		((UUIItem)GetSprite(2)).SetUIActive(true);
	}

	public void OnDragBegin(int _)
	{
		((UUIItem)GetSprite(2)).SetUIActive(true);
		GetItem(4).SetUIActive(false);
		DragItem.OnStartDrag();
	}

	public void OnDragEnd(int _)
	{
		TrapDefenseBuildingDevelopItemData slotData = SlotData.GetSlotData();
		DragItem.OnEndDrag();
		((UUIItem)GetSprite(2)).SetUIActive(slotData == null);
	}

	public void SetDragLogic(CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> logic)
	{
		DragLogic = logic;
		DragLogic.Refresh(SlotData?.GetSlotData());
	}
}
