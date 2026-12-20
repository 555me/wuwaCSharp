using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Util;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public abstract class DangoBrawlViewItemBase : DangoBrawlItemViewBase, IDangoBrawlDraggableView
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlViewItemBase _003C_003E4__this;

		private void MoveNext()
		{
			DangoBrawlViewItemBase dangoBrawlViewItemBase = _003C_003E4__this;
			try
			{
				dangoBrawlViewItemBase.RefreshView();
				dangoBrawlViewItemBase.BindEventListeners();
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
	private struct _003CPlayFlyToGoldAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlViewItemBase _003C_003E4__this;

		public string seqKey;

		public float duration;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Expected Obj, but got Unknown
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlViewItemBase dangoBrawlViewItemBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ad;
				}
				DangoBrawlViewItemBase dangoBrawlViewItemBase2 = _003C_003E4__this;
				UUIItem val2 = DangoBrawlModel.Instance.GetViewRegistry()?.GetBackpackView()?.GetShopGoldItem();
				UUIItem sell = dangoBrawlViewItemBase.GetItem(8);
				UUIItem val3 = sell;
				UUIItem val4 = ((val3 != null) ? val3.GetParentAsUIItem() : null);
				if (sell != null && ((UnrealObject)sell).IsValid() && val2 != null && ((UnrealObject)val2).IsValid() && val4 != null && ((UnrealObject)val4).IsValid())
				{
					dangoBrawlViewItemBase.Touch?.GetContext().ClearSelectionIfMatch(dangoBrawlViewItemBase.SourceKind, dangoBrawlViewItemBase.Uid);
					FVector lGUISpaceAbsolutePosition = val4.GetLGUISpaceAbsolutePosition();
					UUIItem? rootItem = dangoBrawlViewItemBase.RootItem;
					FVector val5 = ((rootItem != null) ? rootItem.GetLGUISpaceAbsolutePosition() : lGUISpaceAbsolutePosition);
					float x = val5.X;
					UUIItem? rootItem2 = dangoBrawlViewItemBase.RootItem;
					float startRelX = x + ((rootItem2 != null) ? rootItem2.GetWidth() : 0f) * 0.5f - lGUISpaceAbsolutePosition.X;
					float y = val5.Y;
					UUIItem? rootItem3 = dangoBrawlViewItemBase.RootItem;
					float startRelY = y - ((rootItem3 != null) ? rootItem3.GetHeight() : 0f) * 0.5f - lGUISpaceAbsolutePosition.Y;
					FVector lGUISpaceAbsolutePosition2 = val2.GetLGUISpaceAbsolutePosition();
					float endRelX = lGUISpaceAbsolutePosition2.X - lGUISpaceAbsolutePosition.X;
					float endRelY = lGUISpaceAbsolutePosition2.Y - lGUISpaceAbsolutePosition.Y;
					sell.SetUIRelativeLocation(new FVector(startRelX, startRelY, 0f));
					sell.SetUIActive(true);
					dangoBrawlViewItemBase.SequencePlayer?.PlaySequence(seqKey);
					UniTaskCompletionSource? flyToGoldTcs = dangoBrawlViewItemBase.FlyToGoldTcs;
					if (flyToGoldTcs != null)
					{
						flyToGoldTcs.TrySetResult();
					}
					dangoBrawlViewItemBase.FlyToGoldTween?.Destroy();
					dangoBrawlViewItemBase.FlyToGoldTween = new LguiFloatTween();
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					dangoBrawlViewItemBase.FlyToGoldTcs = tcs;
					dangoBrawlViewItemBase.FlyToGoldTween.BindUpdateTween((float t) =>
					{
						//IL_0049: Unknown result type (might be due to invalid IL or missing references)
						if (((UnrealObject)sell).IsValid())
						{
							float num2 = startRelX + (endRelX - startRelX) * t;
							float num3 = startRelY + (endRelY - startRelY) * t;
							sell.SetUIRelativeLocation(new FVector(num2, num3, 0f));
						}
					});
					dangoBrawlViewItemBase.FlyToGoldTween.BindCompleteTween(() =>
					{
						dangoBrawlViewItemBase2.FlyToGoldTcs = null;
						tcs.TrySetResult();
					});
					dangoBrawlViewItemBase.FlyToGoldTween.PlayTween(0f, 1f, duration);
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFlyToGoldAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_02ad;
				}
				goto end_IL_000e;
				IL_02ad:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayGiveCoinFxAndFinish_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlViewItemBase _003C_003E4__this;

		public int coinDelta;

		private DangoBrawlBackpackView _003CbackpackView_003E5__2;

		private int _003Ctoken_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlViewItemBase dangoBrawlViewItemBase = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CbackpackView_003E5__2 = dangoBrawlViewItemBase.Registry?.GetBackpackView();
					_003Ctoken_003E5__3 = _003CbackpackView_003E5__2?.BeginGiveCoinHold() ?? 0;
				}
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0209;
					}
					Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(dangoBrawlViewItemBase.ActData.Id);
					int num2;
					if (!activityConfigById.HasValue)
					{
						num2 = 0;
					}
					else
					{
						DangoBrawlActivity valueOrDefault = activityConfigById.GetValueOrDefault();
						num2 = valueOrDefault.CoinText;
					}
					int num3 = num2;
					Nullable damageShowConfig = DangoBrawlConfig.Instance.GetDamageShowConfig(num3);
					int num4;
					if (!damageShowConfig.HasValue)
					{
						num4 = 0;
					}
					else
					{
						DangoBrawlDamageShow valueOrDefault2 = damageShowConfig.GetValueOrDefault();
						num4 = valueOrDefault2.UIDamageConfig;
					}
					int num5 = num4;
					if (num5 <= 0)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("uid", dangoBrawlViewItemBase.MyUid);
						buffer[1] = ("coinText", num3);
						buffer[2] = ("damageTextId", num5);
						instance.Warn((ELogModule)348, (ELogAuthor)107, "[ViewItemBase.PlayGiveCoinFx] 金币飘字 id 未解析到(<=0)，跳过飘字", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						if (dangoBrawlViewItemBase.RootItem != null && ((UnrealObject)dangoBrawlViewItemBase.RootItem).IsValid())
						{
							DangoBrawlBattleUtil.ShowUiDamageText(num5, dangoBrawlViewItemBase.RootItem, isSelf: true, coinDelta, isCrit: false, isCure: false);
							UniTask val2 = dangoBrawlViewItemBase.PlayFlyToGoldAsync(1.3f, "GiveCoin");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayGiveCoinFxAndFinish_003Ed__36>(ref val, ref this);
								return;
							}
							goto IL_0209;
						}
						Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, "[ViewItemBase.PlayGiveCoinFx] RootItem 无效，跳过飘字", new ReadOnlySpan<(string, object)>(("uid", (object)dangoBrawlViewItemBase.MyUid)));
					}
					goto end_IL_0042;
					IL_0209:
					val.GetResult();
					end_IL_0042:;
				}
				finally
				{
					if (num < 0)
					{
						_003CbackpackView_003E5__2?.FlushCoinHold(_003Ctoken_003E5__3);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbackpackView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbackpackView_003E5__2 = null;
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
	private struct _003CPlaySellFlyAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlViewItemBase _003C_003E4__this;

		public float during;

		public string seqKey;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlViewItemBase dangoBrawlViewItemBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlViewItemBase.OnDragSourceEnd();
					UniTask val = dangoBrawlViewItemBase.PlayFlyToGoldAsync(during, seqKey);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySellFlyAsync_003Ed__35>(ref val2, ref this);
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

	protected bool IsSelected;

	protected bool IsDragging;

	protected EDragSourceKind SourceKind;

	protected EItemVisualState VisualState;

	protected LguiFloatTween? FlyToGoldTween;

	private UniTaskCompletionSource? FlyToGoldTcs;

	protected DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	protected InteractionStateMachine? Fsm => DangoBrawlModel.Instance.GetTouchController()?.GetInteractionFsm();

	protected DangoBrawlOperationDispatcher? Operations => DangoBrawlModel.Instance.GetOperationDispatcher();

	protected DangoBrawlItemViewRegistry? Registry => DangoBrawlModel.Instance.GetViewRegistry();

	public int MyUid => Uid;

	public int MyConfigId => ConfigId;

	public EDangoBrawlTemplateType MyType => ItemData.MyTemplateType;

	public DangoBrawlItemBase? MyItemData => ItemData;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		Touch?.GetContext().ClearHoveredItemIfMatch(SourceKind, Uid);
		UniTaskCompletionSource? flyToGoldTcs = FlyToGoldTcs;
		if (flyToGoldTcs != null)
		{
			flyToGoldTcs.TrySetResult();
		}
		FlyToGoldTween?.Destroy();
		FlyToGoldTween = null;
		FlyToGoldTcs = null;
		UnbindEventListeners();
	}

	private void BindEventListeners()
	{
		EventSystem.Instance.Add(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnDangoBrawlLayerModeChanged));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlRoundStartEffectsReady, (Action)OnDangoBrawlRoundStartEffectsReady);
		UUIDraggableComponent draggable = GetDraggable(1);
		if (draggable != null)
		{
			draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnBeginDrag);
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
			draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnEndDrag);
		}
	}

	private void UnbindEventListeners()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlLayerModeChanged, (Delegate)new Action<bool>(OnDangoBrawlLayerModeChanged));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlRoundStartEffectsReady, (Action)OnDangoBrawlRoundStartEffectsReady);
		UUIDraggableComponent draggable = GetDraggable(1);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		}
	}

	public virtual void RefreshView()
	{
		EDangoBrawlRotate boundRotate = GetBoundRotate();
		RefreshIcon();
		RefreshBoundSize(boundRotate);
		RefreshShadow(boundRotate);
		bool selectedVisualState = Touch?.GetContext().IsSelected(SourceKind, Uid) ?? false;
		SetSelectedVisualState(selectedVisualState);
		int num;
		if (Touch?.DraggingUid != Uid)
		{
			InteractionStateMachine? fsm = Fsm;
			if (fsm == null || !fsm.CheckIsInState(Uid, EInteractionState.Sticky))
			{
				num = ((Fsm?.CheckIsInState(Uid, EInteractionState.Holding) ?? false) ? 1 : 0);
				goto IL_00b6;
			}
		}
		num = 1;
		goto IL_00b6;
		IL_00b6:
		bool draggingVisualState = (byte)num != 0;
		SetDraggingVisualState(draggingVisualState);
	}

	public void SetSourceKind(EDragSourceKind kind)
	{
		SourceKind = kind;
	}

	public EDragSourceKind GetDragSourceKind()
	{
		return SourceKind;
	}

	public void Migrate(UUIItem newContainer, EDragSourceKind newSourceKind, DangoBrawlItemBase newItemData, int newGridSize)
	{
		if (RootItem != null && ((UnrealObject)RootItem).IsValid())
		{
			DangoBrawlUtil.ReparentMoveKeepWorld(RootItem, newContainer);
		}
		SetSourceKind(newSourceKind);
		SetFloatingVisualState(val: false);
		ItemData = newItemData;
		GridSize = newGridSize;
		RefreshView();
	}

	public virtual void SetDragOtherVisualState(bool val)
	{
		SetVisual(EItemVisualState.DragOther, val, forceUpdate: true);
	}

	public virtual void SetDraggingVisualState(bool val)
	{
		SetVisual(EItemVisualState.Dragging, val);
	}

	public virtual void SetFloatingVisualState(bool val)
	{
		SetVisual(EItemVisualState.Floating, val);
	}

	public virtual void SetInLayerModeVisualState(bool val)
	{
		SetVisual(EItemVisualState.InLayerMode, val);
	}

	public virtual void SetHoveredVisualState(bool val)
	{
		SetVisual(EItemVisualState.Hovered, val);
	}

	public virtual void SetSelectedVisualState(bool val)
	{
		SetVisual(EItemVisualState.Selected, val, forceUpdate: true);
		IsSelected = val;
	}

	protected void SetVisual(EItemVisualState flag, bool on, bool forceUpdate = false)
	{
		EItemVisualState eItemVisualState = (on ? (VisualState | flag) : (VisualState & ~flag));
		if (eItemVisualState != VisualState || forceUpdate)
		{
			EItemVisualState visualState = VisualState;
			VisualState = eItemVisualState;
			PresentVisual(visualState);
		}
	}

	protected bool HasVisual(EItemVisualState flag)
	{
		return (VisualState & flag) != 0;
	}

	private void PresentVisual(EItemVisualState prev = EItemVisualState.None)
	{
		bool flag = (prev & EItemVisualState.InLayerMode) != 0;
		bool flag2 = HasVisual(EItemVisualState.InLayerMode);
		if (!flag & flag2)
		{
			PlayLayerModeSequence(isIn: true);
		}
		else if (flag && !flag2)
		{
			PlayLayerModeSequence(isIn: false);
		}
		bool flag3 = (prev & EItemVisualState.Selected) != 0;
		if (HasVisual(EItemVisualState.Selected))
		{
			if (!flag3)
			{
				SequencePlayer?.PlaySequencePurely("Drop");
			}
			if (ItemData.MyTemplateType != EDangoBrawlTemplateType.Bag)
			{
				UUIItem? rootItem = RootItem;
				if (rootItem != null)
				{
					rootItem.SetAsLastHierarchy();
				}
			}
		}
		else if (IsSelected && !IsDragging)
		{
			SequencePlayer?.PlaySequencePurely("Unselected");
		}
		bool flag4 = (prev & EItemVisualState.DragOther) != 0;
		bool flag5 = HasVisual(EItemVisualState.DragOther);
		if (!flag4 & flag5)
		{
			PlayDragOtherSequence(isIn: true);
		}
		else if (flag4 && !flag5)
		{
			PlayDragOtherSequence(isIn: false);
		}
		bool flag6 = (prev & EItemVisualState.Dragging) != 0;
		bool flag7 = HasVisual(EItemVisualState.Dragging);
		if (!flag6 & flag7)
		{
			SequencePlayer?.PlaySequencePurely("Grab");
		}
		else if (flag6 && !flag7)
		{
			SequencePlayer?.PlaySequencePurely("PutIn");
		}
		bool flag8 = (prev & EItemVisualState.Hovered) != 0;
		bool flag9 = HasVisual(EItemVisualState.Hovered);
		if (!flag8 & flag9)
		{
			SequencePlayer?.PlaySequencePurely("FloatIn");
		}
		else if (flag8 && !flag9)
		{
			SequencePlayer?.PlaySequencePurely("FloatOut");
		}
	}

	protected virtual void PlayLayerModeSequence(bool isIn)
	{
		string text = SourceKind switch
		{
			EDragSourceKind.Bag => isIn ? "BLayerIn" : "BLayerOut", 
			EDragSourceKind.Bench => isIn ? "BLayerIn02" : "BLayerOut02", 
			_ => null, 
		};
		if (text != null)
		{
			SequencePlayer?.PlaySequencePurely(text);
		}
	}

	protected virtual void PlayDragOtherSequence(bool isIn)
	{
		string text = SourceKind switch
		{
			EDragSourceKind.Bag => isIn ? "ALayerIn" : "ALayerOut", 
			EDragSourceKind.Bench => isIn ? "BLayerIn02" : "BLayerOut02", 
			_ => null, 
		};
		if (text != null)
		{
			SequencePlayer?.PlaySequencePurely(text);
		}
	}

	public void PlayEnterSequence(string seqKey)
	{
		if (!string.IsNullOrEmpty(seqKey))
		{
			SequencePlayer?.PlaySequence(seqKey);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayFlyToGoldAsync_003Ed__34))]
	public UniTask PlayFlyToGoldAsync(float duration, string seqKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFlyToGoldAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.duration = duration;
		obj.seqKey = seqKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFlyToGoldAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySellFlyAsync_003Ed__35))]
	public UniTask PlaySellFlyAsync(float during, string seqKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySellFlyAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.during = during;
		obj.seqKey = seqKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySellFlyAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayGiveCoinFxAndFinish_003Ed__36))]
	private UniTask PlayGiveCoinFxAndFinish(int coinDelta)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayGiveCoinFxAndFinish_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.coinDelta = coinDelta;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayGiveCoinFxAndFinish_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool ShouldLayoutInGrid()
	{
		if (!HasVisual(EItemVisualState.Floating))
		{
			return SourceKind == EDragSourceKind.Bag;
		}
		return false;
	}

	protected virtual void RefreshPosFromRotate(EDangoBrawlRotate val)
	{
		ApplyRotationToPnlRotate(val);
	}

	protected virtual EDangoBrawlRotate GetBoundRotate()
	{
		return EDangoBrawlRotate.Direction0;
	}

	protected virtual void RefreshRotation(EDangoBrawlRotate val)
	{
	}

	protected virtual void OnDangoBrawlLayerModeChanged(bool isLayerMode)
	{
		bool inLayerModeVisualState = isLayerMode && (SourceKind == EDragSourceKind.Bag || SourceKind == EDragSourceKind.Bench);
		SetInLayerModeVisualState(inLayerModeVisualState);
	}

	protected virtual void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && !IsDragging)
		{
			OnLeftClick(eventData);
			DangoBrawlTouchController? touch = Touch;
			if (touch != null)
			{
				UniTaskExtensions.Forget(touch.OnPointerClick(SourceKind, this, eventData.pointerPosition));
			}
		}
	}

	protected virtual void OnBeginDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && DangoBrawlUtil.IsValidDragInput(eventData) && !DangoBrawlViewManager.TryBlockIfThreeChoose())
		{
			IsDragging = true;
			DangoBrawlTouchController? touch = Touch;
			if (touch != null)
			{
				UniTaskExtensions.Forget(touch.OnPointerBeginDrag(SourceKind, this, eventData.pointerPosition));
			}
		}
	}

	protected virtual void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && DangoBrawlUtil.IsValidDragInput(eventData) && IsDragging)
		{
			Touch?.OnPointerDrag(eventData.pointerPosition);
		}
	}

	protected virtual void OnEndDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IsDragging = false;
		if (eventData != null && DangoBrawlUtil.IsValidDragInput(eventData))
		{
			DangoBrawlTouchController? touch = Touch;
			if (touch != null)
			{
				UniTaskExtensions.Forget(touch.OnPointerEndDrag(eventData.pointerPosition));
			}
		}
	}

	protected override void OnPointerEnter(EToggleState _)
	{
		SetHoveredVisualState(val: true);
		Touch?.GetContext().SetHoveredItem(SourceKind, Uid);
	}

	protected override void OnPointerExit(EToggleState _)
	{
		SetHoveredVisualState(val: false);
		Touch?.GetContext().ClearHoveredItemIfMatch(SourceKind, Uid);
	}

	private void OnDangoBrawlRoundStartEffectsReady()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int num = ActData.ConsumeRoundGiveCoinDelta(MyUid);
		if (num > 0)
		{
			UniTaskExtensions.Forget(PlayGiveCoinFxAndFinish(num));
		}
	}

	protected void OnLeftClick(ULGUIPointerEventData? eventData)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlTouchController? touch = Touch;
		if (touch != null && !touch.CurrentMode.AllowInteract(ItemData.MyConfigId))
		{
			return;
		}
		bool flag = false;
		switch (Touch?.GetInputPlatform())
		{
		case EInputPlatform.Pc:
			flag = eventData != null && (int)eventData.mouseButtonType == 0;
			break;
		case EInputPlatform.Mobile:
			flag = eventData != null && eventData.pointerID == 0;
			break;
		}
		if (!flag)
		{
			return;
		}
		InteractionStateMachine? fsm = Fsm;
		if (fsm != null && fsm.IsHolding())
		{
			if (!DangoBrawlViewManager.TryBlockIfHolding(Uid))
			{
				DangoBrawlOperationDispatcher operationDispatcher = DangoBrawlModel.Instance.GetOperationDispatcher();
				if (operationDispatcher != null && operationDispatcher.CanExecute(EDangoBrawlOptionType.Confim))
				{
					UniTaskExtensions.Forget<bool>(operationDispatcher.Execute(EDangoBrawlOptionType.Confim));
				}
			}
		}
		else
		{
			InteractionStateMachine? fsm2 = Fsm;
			if (fsm2 != null && fsm2.IsIdle())
			{
				Touch?.GetContext().ToggleSelection(SourceKind, Uid);
			}
		}
	}

	public UUIItem GetDraggableRootItem()
	{
		return RootItem;
	}

	public void SetDraggableActive(bool val)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(val);
		}
	}

	public void SetDraggableRotation(EDangoBrawlRotate rotate)
	{
		RefreshBoundSize(rotate);
		RefreshRotation(rotate);
		RefreshShadow(rotate);
	}

	public virtual void OnMoving()
	{
	}

	public virtual void OnDragSourceBegin()
	{
		SetDraggingVisualState(val: true);
	}

	public virtual void OnDragSourceEnd()
	{
		SetDraggingVisualState(val: false);
	}
}
