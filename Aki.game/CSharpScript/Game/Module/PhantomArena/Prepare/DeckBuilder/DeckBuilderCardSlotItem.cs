using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardSlotItem : GridProxyAbstract<IDeckBuilderCardSlotItemData>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int CardSlotTexture = 1;

		public const int NameText = 2;

		public const int CostText = 3;

		public const int CountText = 4;

		public const int ElementItem = 5;

		public const int LockItem = 6;

		public const int RedDotItem = 7;

		public const int LineItem = 8;

		public const int BgSprite = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderCardSlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderCardSlotItem deckBuilderCardSlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderCardSlotItem.ElementItem = new CardElementItem();
					UniTask val = UniTask.WhenAll(new UniTask[1] { deckBuilderCardSlotItem.ElementItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardSlotItem.GetItem(5)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				UUIExtendToggle? extendToggle = deckBuilderCardSlotItem.GetExtendToggle(0);
				extendToggle.CanExecuteChange.Bind((Func<bool>)deckBuilderCardSlotItem.CanToggleExecuteChangeInternal);
				extendToggle.OnPointDownCallBack.Bind((Action<EToggleState>)deckBuilderCardSlotItem.OnItemTogglePointDownCallBack);
				extendToggle.OnStateChange.Add((Action<EToggleState>)deckBuilderCardSlotItem.OnToggleStateChangeInternal);
				extendToggle.OnPointUpCallBackWithEventData.Bind((Action<EToggleState, ULGUIPointerEventData>)deckBuilderCardSlotItem.OnItemTogglePointUpCallBackWithEventData);
				extendToggle.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)deckBuilderCardSlotItem.OnItemTogglePointerBeginDragCallBack);
				extendToggle.OnPointEnterCallBack.Bind((Action<EToggleState>)deckBuilderCardSlotItem.OnPointEnter);
				extendToggle.OnPointExitCallBack.Bind((Action<EToggleState>)deckBuilderCardSlotItem.OnPointExit);
				deckBuilderCardSlotItem.SequencePlayer = new LevelSequencePlayer(deckBuilderCardSlotItem.GetRootItem());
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

	protected IDeckBuilderCardSlotItemData? Data;

	private CardElementItem? ElementItem;

	private LevelSequencePlayer? SequencePlayer;

	private float HoldTime;

	private int TickHandleId = -1;

	public float LongPressStartTime;

	public float LongPressEndTime;

	public Func<DeckBuilderCardSlotItem, bool>? CanToggleChange;

	public Action<DeckBuilderCardSlotItem, float>? LongPressCallback;

	public Action? LongPressEndCallback;

	public Action<DeckBuilderCardSlotItem>? ShortClickCallback;

	public Action<DeckBuilderCardSlotItem, EToggleState>? OnToggleStateChange;

	public Action<int>? OnPointEnterCallback;

	public Action? OnPointExitCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(IDeckBuilderCardSlotItemData data, bool isSelected, int gridIndex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		DeckCardSlotInfo slotInfo = data.SlotInfo;
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(slotInfo.CardId);
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		RefreshLockState();
		RefreshRedDot();
		GetText(3).SetText(phantomBattleCardConfig.Cost.ToString(), true);
		GetText(4).SetText($"×{slotInfo.Count}", true);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), phantomBattleCardConfig.Name);
		SetTextureByPath(phantomBattleCardConfig.DeckFaceTexture, GetTexture(1));
		RefreshElement(slotInfo.Element);
		RefreshOutlookState();
		if (data.NeedPlayAddAnim)
		{
			data.NeedPlayAddAnim = false;
			SequencePlayer.PlayOrReplaySequenceByName("Start");
		}
	}

	public void RefreshLockState()
	{
		GetItem(6).SetUIActive(Data.Locked);
	}

	public void RefreshOutlookState()
	{
		string path = (Data.OutlookUnlocked ? "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_IconOutsideTeamListGold.SP_IconOutsideTeamListGold" : "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity24/SoundRemnantArena/Outside/SP_IconOutsideTeamListNor.SP_IconOutsideTeamListNor");
		SetSpriteByPath(path, GetSprite(9), setSize: false);
	}

	public void RefreshRedDot()
	{
		GetItem(7).SetUIActive(Data.RedDotState);
	}

	private void RefreshElement(int elementId)
	{
		ElementItem.Refresh((ECardElement)elementId, isSelected: false, 0);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private bool CanToggleExecuteChangeInternal()
	{
		if (CanToggleChange != null)
		{
			return CanToggleChange(this);
		}
		return true;
	}

	private void OnItemTogglePointDownCallBack(EToggleState _)
	{
		if (TickHandleId != -1)
		{
			TickSystem.Instance.Remove(TickHandleId);
			TickHandleId = -1;
		}
		HoldTime = 0f;
		TickHandleId = TickSystem.Instance.Add((Action<float>)PressTick, "DeckBuilderCardSlotItem", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
	}

	private void OnItemTogglePointUpCallBackWithEventData(EToggleState state, ULGUIPointerEventData? eventData)
	{
		USceneComponent val = ((eventData != null) ? eventData.dragComponent : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			if (TickHandleId != -1)
			{
				LongPressEndCallback?.Invoke();
				TickSystem.Instance.Remove(TickHandleId);
				TickHandleId = -1;
			}
			TickHandleId = -1;
			if (HoldTime < LongPressStartTime)
			{
				ShortClickCallback?.Invoke(this);
			}
			HoldTime = 0f;
		}
	}

	private void OnToggleStateChangeInternal(EToggleState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		OnToggleStateChange?.Invoke(this, state);
	}

	private void PressTick(float deltaTime)
	{
		HoldTime += deltaTime;
		if (HoldTime >= LongPressStartTime)
		{
			float arg = (HoldTime - LongPressStartTime) / (LongPressEndTime - LongPressStartTime);
			LongPressCallback?.Invoke(this, arg);
		}
		if (HoldTime > LongPressEndTime)
		{
			LongPressEndCallback?.Invoke();
			if (TickHandleId != -1)
			{
				TickSystem.Instance.Remove(TickHandleId);
				TickHandleId = -1;
			}
		}
	}

	private bool OnItemTogglePointerBeginDragCallBack(ULGUIPointerEventData? _)
	{
		LongPressEndCallback?.Invoke();
		if (TickHandleId != -1)
		{
			TickSystem.Instance.Remove(TickHandleId);
			TickHandleId = -1;
		}
		return true;
	}

	private void OnPointEnter(EToggleState _)
	{
		if (!Info.Instance.IsInTouch())
		{
			OnPointEnterCallback?.Invoke(Data.SlotInfo.CardId);
		}
	}

	private void OnPointExit(EToggleState _)
	{
		if (!Info.Instance.IsInTouch())
		{
			OnPointExitCallback?.Invoke();
		}
	}

	public DeckCardSlotInfo? GetData()
	{
		return Data?.SlotInfo;
	}

	public void TriggerLongPress()
	{
		LongPressCallback?.Invoke(this, -1f);
	}
}
