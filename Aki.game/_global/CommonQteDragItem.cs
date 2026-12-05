using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteDragItem : CommonQteItemBase<CommonQteDragContext>
{
	private enum EChildType
	{
		Offset,
		Drag,
		Dot,
		Description,
		DurationPanel,
		DurationBar,
		AnimItem,
		HotKey
	}

	private class InputHandle
	{
		public Vector Vector = Vector.Create();

		public bool IsValid;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteDragItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteDragItem commonQteDragItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0097;
				}
				if (!commonQteDragItem.IsMobile)
				{
					commonQteDragItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteDragItem.GetItem(7);
					if (item != null)
					{
						UniTask val2 = commonQteDragItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0097;
					}
				}
				goto end_IL_000e;
				IL_0097:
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

	private const float GAMEPAD_ENHANCE_RATE = 1.43f;

	private UUIItem? Dot;

	private UUISliderComponent? DurationBar;

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private float DragLength;

	private bool HasResetDot;

	private float Direction;

	private readonly InputHandle Input = new InputHandle();

	private bool HasInputTurn;

	private bool HasInputLookup;

	private bool IsDragging;

	private Nullable StartDragPosition;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISliderComponent));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((6, typeof(UUIItem)));
			ComponentRegisterInfos.Add((7, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		UActorComponent componentByClass = ((UActorComponent)GetButton(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		Dot = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
		DurationBar = GetSlider(5);
		UUISliderComponent? durationBar = DurationBar;
		if (durationBar != null)
		{
			durationBar.SetValue(1f, true);
		}
		UUISliderComponent? durationBar2 = DurationBar;
		if (durationBar2 != null)
		{
			((UUISelectableComponent)durationBar2).SetSelfInteractive(false);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (Info.Instance.IsInTouch())
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		}
		else
		{
			UUIItem item2 = GetItem(6);
			LevelSequencePlayer = new LevelSequencePlayer(item2);
			SetAttachRootItem(item2);
		}
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		UUIDraggableComponent? draggable = GetDraggable(1);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
		UUIButtonComponent? button = GetButton(2);
		button.OnPointDownCallBack.Bind((Action)OnButtonDown);
		button.OnPointUpCallBack.Bind((Action)OnButtonUp);
		SetUiActive(visibility: false);
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		return context is CommonQteDragContext;
	}

	protected override void OnRefreshActionUi(string action)
	{
		KeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
		{
			ActionOrAxisName = action
		});
		KeyItem?.Show();
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = uiConfig as SCommonQte_Drag;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null)
		{
			DragLength = sCommonQte_Drag.SlideLength;
			Direction = sCommonQte_Drag.Direction;
		}
		string text = sCommonQte_Drag?.UIConfig.TextId;
		UUIText text2 = GetText(3);
		if (!string.IsNullOrEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(text2, text);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(CommonQteContext != null && !CommonQteContext.IsPermanent);
		}
		UUIItem? item2 = GetItem(0);
		FRotator val = new FRotator(0f, Direction + 180f, 0f);
		item2.SetUIRelativeRotation(ref val);
		Direction *= (float)Math.PI / 180f;
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			if (!IsQteEnd)
			{
				IsQteStart = true;
				IsQteInteractive = true;
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
				if (!IsMobile)
				{
					KeyItem?.Show();
				}
			}
		}
		else if (sequenceName == "Close")
		{
			Destroy();
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		if (IsQteInteractive && !IsMobile)
		{
			KeyItem?.Show();
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_Drag sCommonQte_Drag = CommonQteContext.GetUiConfig() as SCommonQte_Drag;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null)
		{
			SCommonQteButton uIConfig = sCommonQte_Drag.UIConfig;
			RootItem.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
			RootItem.SetAnchorOffset(uIConfig.AnchorOffset);
			if (IsAttaching)
			{
				Reattach(CommonQteContext);
			}
		}
	}

	protected override void OnQtePause()
	{
		base.OnQtePause();
		Input.IsValid = false;
	}

	protected override bool IsUseBaseAction()
	{
		return false;
	}

	protected override void OnBindAction()
	{
		InputDistributeController.Instance.BindAxisIgnoreLimit("UiTurn", OnInputTurn);
		InputDistributeController.Instance.BindAxisIgnoreLimit("UiLookUp", OnInputLookup);
	}

	protected override void OnUnbindAction()
	{
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiTurn", OnInputTurn);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiLookUp", OnInputLookup);
	}

	protected override void OnHandleQteEnd()
	{
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnInputTurn(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			Input.IsValid = true;
			Input.Vector.X = value * DragLength * 1.43f;
			HasInputTurn = value != 0f;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnInputLookup(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			Input.IsValid = true;
			Input.Vector.Y = (0f - value) * DragLength * 1.43f;
			HasInputLookup = value != 0f;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction)
		{
			StartDragPosition = eventData.GetLocalPointInPlane();
			SetIsDragging(isDragging: true);
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				StartDragPosition = null;
				Input.IsValid = false;
			}
			else
			{
				FVector localPointInPlane = eventData.GetLocalPointInPlane();
				Input.Vector.Y = localPointInPlane.Y - StartDragPosition.Value.Y;
				Input.Vector.X = localPointInPlane.X - StartDragPosition.Value.X;
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (IsValidInput() && HasBindAction)
		{
			StartDragPosition = null;
			Input.IsValid = false;
			Input.Vector.Reset();
			SetIsDragging(isDragging: false);
		}
	}

	private void OnButtonDown()
	{
		Input.IsValid = true;
	}

	private void OnButtonUp()
	{
		Input.IsValid = false;
		Input.Vector.Reset();
	}

	private void SetIsDragging(bool isDragging)
	{
		if (isDragging != IsDragging)
		{
			IsDragging = isDragging;
			if (isDragging)
			{
				CommonQteContext?.Response();
			}
			else
			{
				CommonQteContext?.ResponseEnd();
			}
		}
	}

	protected override void OnTickQteItem(float delta)
	{
		if (!CommonQteContext.IsPermanent)
		{
			UUISliderComponent? durationBar = DurationBar;
			if (durationBar != null)
			{
				durationBar.SetValue(CommonQteContext?.GetRemainingTimeProgress() ?? 1f, true);
			}
		}
		if (!Input.IsValid)
		{
			if (!HasResetDot)
			{
				Input.Vector.Reset();
				HasResetDot = true;
				Dot.SetAnchorOffsetX(0f);
				Dot.SetAnchorOffsetY(0f);
			}
			return;
		}
		HasResetDot = false;
		float num = (float)Input.Vector.Size2D();
		float angle = (float)Input.Vector.HeadingAngle();
		if (num < DragLength)
		{
			Dot.SetAnchorOffsetX((float)Input.Vector.X);
			Dot.SetAnchorOffsetY((float)Input.Vector.Y);
		}
		else
		{
			float num2 = DragLength / num;
			Dot.SetAnchorOffsetX((float)(Input.Vector.X * (double)num2));
			Dot.SetAnchorOffsetY((float)(Input.Vector.Y * (double)num2));
		}
		CommonQteContext.SetDraggingInfo(num, angle);
	}
}
