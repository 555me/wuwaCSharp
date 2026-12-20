using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteHuntBulbsItem : CommonQteItemBase<CommonQteContextBase>
{
	private enum EChildType
	{
		BtnClick,
		TexRing,
		PnlRotation,
		PnlDrag,
		PnlNorArrow,
		PnlCenter,
		PnlRing,
		PnlOffset,
		PnlFull,
		HotKey
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteHuntBulbsItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteHuntBulbsItem commonQteHuntBulbsItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (!commonQteHuntBulbsItem.IsMobile)
				{
					commonQteHuntBulbsItem.HotKeyPanel = commonQteHuntBulbsItem.GetItem(9);
					if (commonQteHuntBulbsItem.HotKeyPanel != null)
					{
						commonQteHuntBulbsItem.KeyItem = new InputMultiKeyItem();
						UniTask val2 = commonQteHuntBulbsItem.KeyItem.CreateByActorAsync(((UActorComponent)commonQteHuntBulbsItem.HotKeyPanel).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_00a6;
					}
				}
				goto end_IL_000e;
				IL_00a6:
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

	private const string FAIL_SEQUENCE = "Error";

	private const string UP_SEQUENCE = "Up";

	private UUIButtonComponent? BtnClick;

	private UUIDraggableComponent DaggableComponent;

	private UUIItem? OffsetItem;

	private UUIItem? RotationPanel;

	private UUIItem? DragPanel;

	private UUITexture? RingTexture;

	private UUIItem? HotKeyPanel;

	private UUIItem? RingItem;

	private UUIItem? FullItem;

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? PnlFullItemSequencePlayer;

	private readonly Vector InputVector = Vector.Create();

	private Nullable StartDragPosition;

	private float SlideLength;

	private float Direction;

	private float LerpSpeed;

	private float CacheLength;

	private float CacheAngle;

	private float FailRange;

	private bool CheckByRealTimeInput;

	private bool IsDragMode;

	private bool IsDragging;

	private bool IsPressed;

	private bool IsHuntBulbsDestroying;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!IsMobile)
		{
			ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		BtnClick = GetButton(0);
		RotationPanel = GetItem(2);
		DragPanel = GetItem(3);
		RingTexture = GetTexture(1);
		UActorComponent componentByClass = ((UActorComponent)((ULGUIBehaviour)BtnClick).RootUIComp.Get()).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		DaggableComponent = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		RingItem = GetItem(6);
		FullItem = GetItem(8);
		OffsetItem = GetItem(7);
		SetAttachRootItem(OffsetItem);
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			btnClick.OnPointDownCallBack.Bind((Action)OnButtonDown);
		}
		UUIButtonComponent? btnClick2 = BtnClick;
		if (btnClick2 != null)
		{
			btnClick2.OnPointUpCallBack.Bind((Action)OnButtonUp);
		}
		UUIButtonComponent? btnClick3 = BtnClick;
		if (btnClick3 != null)
		{
			btnClick3.OnPointCancelCallBack.Bind((Action)OnButtonUp);
		}
		UUIDraggableComponent daggableComponent = DaggableComponent;
		if (daggableComponent != null)
		{
			daggableComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDrag);
		}
		UUIDraggableComponent daggableComponent2 = DaggableComponent;
		if (daggableComponent2 != null)
		{
			daggableComponent2.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
		}
		UUIDraggableComponent daggableComponent3 = DaggableComponent;
		if (daggableComponent3 != null)
		{
			daggableComponent3.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDrag);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		PnlFullItemSequencePlayer = new LevelSequencePlayer(FullItem);
		KeyItem?.Hide();
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		IsHuntBulbsDestroying = true;
		ResetInput();
		UUIButtonComponent? btnClick = BtnClick;
		if (btnClick != null)
		{
			((FScriptDelegate)btnClick.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? btnClick2 = BtnClick;
		if (btnClick2 != null)
		{
			((FScriptDelegate)btnClick2.OnPointUpCallBack).Unbind();
		}
		UUIButtonComponent? btnClick3 = BtnClick;
		if (btnClick3 != null)
		{
			((FScriptDelegate)btnClick3.OnPointCancelCallBack).Unbind();
		}
		UUIDraggableComponent daggableComponent = DaggableComponent;
		if (daggableComponent != null)
		{
			((FScriptDelegate)daggableComponent.OnPointerBeginDragCallBack).Unbind();
		}
		UUIDraggableComponent daggableComponent2 = DaggableComponent;
		if (daggableComponent2 != null)
		{
			((FScriptDelegate)daggableComponent2.OnPointerDragCallBack).Unbind();
		}
		UUIDraggableComponent daggableComponent3 = DaggableComponent;
		if (daggableComponent3 != null)
		{
			((FScriptDelegate)daggableComponent3.OnPointerEndDragCallBack).Unbind();
		}
		LevelSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		PnlFullItemSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		PnlFullItemSequencePlayer?.Clear();
		PnlFullItemSequencePlayer = null;
		KeyItem?.Destroy();
		KeyItem = null;
		base.OnBeforeDestroy();
	}

	protected override bool IsContextMatched(CommonQteContextBase context)
	{
		if (context is CommonQteSingleClickContext || context is CommonQteDragContext)
		{
			return true;
		}
		return false;
	}

	protected override void TryApplyQteUiConfig(object? uiConfig)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		ResetInput();
		IsDragMode = uiConfig is SCommonQte_Drag;
		if (uiConfig is SCommonQte_SingleClick sCommonQte_SingleClick)
		{
			FailRange = sCommonQte_SingleClick.FailRange;
			IsQteInteractive = sCommonQte_SingleClick.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
		}
		else if (uiConfig is SCommonQte_Drag sCommonQte_Drag)
		{
			FailRange = sCommonQte_Drag.FailRange;
			SlideLength = Math.Max(0f, sCommonQte_Drag.SlideLength);
			Direction = (float)sCommonQte_Drag.Direction * ((float)Math.PI / 180f);
			LerpSpeed = sCommonQte_Drag.LerpSpeed / 1000f;
			CheckByRealTimeInput = sCommonQte_Drag.CheckByRealTimeInput;
			IsQteInteractive = sCommonQte_Drag.InteractiveTiming == TEnumAsByte<ECommonQteInteractiveTiming>.op_Implicit(ECommonQteInteractiveTiming.始终);
			UUIItem? rotationPanel = RotationPanel;
			if (rotationPanel != null)
			{
				FRotator val = new FRotator(0f, Direction, 0f);
				rotationPanel.SetUIRelativeRotation(ref val);
			}
		}
		UUIItem? rotationPanel2 = RotationPanel;
		if (rotationPanel2 != null)
		{
			rotationPanel2.SetUIActive(IsDragMode);
		}
		UUITexture? ringTexture = RingTexture;
		if (ringTexture != null)
		{
			((UUIBatchGeometryRenderable)ringTexture).SetCustomMaterialScalarParameter(FName.op_Implicit("RadiusScale"), 1f);
		}
		float num = FailRange * 2.5f;
		UUIItem? ringItem = RingItem;
		if (ringItem != null)
		{
			((USceneComponent)ringItem).SetWorldScale3D(new FVector(num));
		}
		RefreshHotKeyPosition();
		RefreshKeyVisibility();
	}

	protected override void OnRefreshActionUi(string action)
	{
		KeyItem?.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
		{
			ActionOrAxisName = action
		});
		RefreshKeyVisibility();
	}

	private void RefreshKeyVisibility()
	{
		if (!IsMobile && !IsQteEnd && !IsQtePause && IsQteInteractive)
		{
			KeyItem?.Show();
		}
		else
		{
			KeyItem?.Hide();
		}
	}

	private void RefreshHotKeyPosition()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (IsDragMode && HotKeyPanel != null && DragPanel != null)
		{
			UUIItem? hotKeyPanel = HotKeyPanel;
			FVector uIWorldPosition = DragPanel.GetUIWorldPosition();
			hotKeyPanel.SetUIWorldLocation(ref uIWorldPosition);
		}
	}

	protected override void OnPlayQteStart()
	{
		SetUiActive(visibility: true);
		if (!TryPlaySequence("Start"))
		{
			CompleteStart();
		}
		RefreshKeyVisibility();
	}

	private bool TryPlaySequence(string sequenceName, float? playRate = null)
	{
		if (LevelSequencePlayer?.GetSequencePlayContext(sequenceName) != null)
		{
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName, blockClick: false, playRate);
			return true;
		}
		if (PnlFullItemSequencePlayer?.GetSequencePlayContext(sequenceName) != null)
		{
			PnlFullItemSequencePlayer.PlayLevelSequenceByName(sequenceName, blockClick: false, playRate);
			return true;
		}
		return false;
	}

	private void CompleteStart()
	{
		if (!IsQteEnd && !IsHuntBulbsDestroying)
		{
			IsQteStart = true;
			IsQteInteractive = true;
			UUIItem? rotationPanel = RotationPanel;
			if (rotationPanel != null)
			{
				rotationPanel.SetUIActive(IsDragMode);
			}
			TryPlaySequence("Loop");
			CommonQteContextBase? commonQteContext = CommonQteContext;
			if (commonQteContext != null && commonQteContext.Duration > 0f)
			{
				TryPlaySequence("Up", (float)TimeUtil.Instance.InverseMillisecond / CommonQteContext.Duration);
			}
			RefreshHotKeyPosition();
			RefreshKeyVisibility();
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (!IsHuntBulbsDestroying)
		{
			if (sequenceName == "Start")
			{
				CompleteStart();
			}
			else if (IsQteEnd && (sequenceName == "Success" || sequenceName == "Error"))
			{
				Destroy();
			}
		}
	}

	protected override void OnHandleQteEnd()
	{
		ResetInput();
		KeyItem?.Hide();
		LevelSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		PnlFullItemSequencePlayer?.StopPlayingSequence(needEvent: false, toLastFrame: false);
		if (!IsHuntBulbsDestroying)
		{
			CommonQteContextBase? commonQteContext = CommonQteContext;
			string sequenceName = ((commonQteContext != null && commonQteContext.IsSuccess()) ? "Success" : "Error");
			if (!TryPlaySequence(sequenceName))
			{
				Destroy();
			}
		}
	}

	private void OnButtonDown()
	{
		if (!IsDragMode)
		{
			OnInputCallback(QteAction, InputDistributeDefine.EActionType.Press, null);
		}
	}

	private void OnButtonUp()
	{
		IsPressed = false;
	}

	protected override void OnInputPress()
	{
		if (IsDragMode || IsPressed)
		{
			return;
		}
		CommonQteContextBase? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsResponsible())
		{
			IsPressed = true;
			if (CommonQteContext.Duration <= 0f)
			{
				CommonQteContext.Response();
			}
			else if (1f - CommonQteContext.PassTime / CommonQteContext.Duration >= FailRange)
			{
				CommonQteContext.Response();
			}
			else
			{
				CommonQteContext.QteFail();
			}
		}
	}

	protected override void OnInputRelease()
	{
		IsPressed = false;
	}

	protected override bool IsUseBaseAction()
	{
		return !IsDragMode;
	}

	protected override void OnBindAction()
	{
		if (IsDragMode)
		{
			InputDistributeController.Instance.BindAxisIgnoreLimit("UiScroll2", OnInputTurn);
			InputDistributeController.Instance.BindAxisIgnoreLimit("UiScroll1", OnInputLookup);
		}
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnUnbindAction()
	{
		if (IsDragMode)
		{
			InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiScroll2", OnInputTurn);
			InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiScroll1", OnInputLookup);
		}
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		ResetInput();
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		ResetInput();
		RefreshKeyVisibility();
	}

	private bool CanDrag()
	{
		if (IsDragMode && IsValidInput() && HasBindAction)
		{
			return CommonQteContext?.IsResponsible() ?? false;
		}
		return false;
	}

	private void OnInputTurn(string name, float value, InputIdentification inputIdentification)
	{
		if (CanDrag() && Info.Instance.IsInGamepad())
		{
			InputVector.X = value;
			SetIsDragging(InputVector.X != 0.0 || InputVector.Y != 0.0);
		}
	}

	private void OnInputLookup(string name, float value, InputIdentification inputIdentification)
	{
		if (CanDrag() && Info.Instance.IsInGamepad())
		{
			InputVector.Y = 0f - value;
			SetIsDragging(InputVector.X != 0.0 || InputVector.Y != 0.0);
		}
	}

	private FVector GetPointerPosition(ULGUIPointerEventData eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FTransform val = ((USceneComponent)RootItem).K2_GetComponentToWorld();
		FVector worldPointInPlane = eventData.GetWorldPointInPlane();
		return val.InverseTransformPosition(ref worldPointInPlane);
	}

	private void OnPointerBeginDrag(ULGUIPointerEventData eventData)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (CanDrag() && eventData != null && TouchFingerManager.Instance.GetTouchFingerCount() <= 1)
		{
			ResetInput();
			StartDragPosition = GetPointerPosition(eventData);
			SetIsDragging(isDragging: true);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData eventData)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (CanDrag() && eventData != null && StartDragPosition.HasValue)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				ResetInput();
				return;
			}
			FVector pointerPosition = GetPointerPosition(eventData);
			InputVector.X = pointerPosition.X - StartDragPosition.Value.X;
			InputVector.Y = pointerPosition.Y - StartDragPosition.Value.Y;
		}
	}

	private void OnPointerEndDrag(ULGUIPointerEventData eventData)
	{
		OnPointerDrag(eventData);
		ResetInput();
	}

	private void SetIsDragging(bool isDragging)
	{
		if (IsDragging != isDragging)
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

	private void ResetInput()
	{
		IsPressed = false;
		StartDragPosition = null;
		InputVector.Reset();
		CacheLength = 0f;
		CacheAngle = 0f;
		SetIsDragging(isDragging: false);
	}

	protected override void OnTickQteItem(float delta)
	{
		if (!IsQteEnd && !IsHuntBulbsDestroying)
		{
			UpdateDrag(delta);
			UpdateDuration();
			RefreshHotKeyPosition();
		}
	}

	private void UpdateDuration()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CommonQteContextBase commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.Duration > 0f)
		{
			float num = 1f - commonQteContext.PassTime / commonQteContext.Duration;
			UUITexture? ringTexture = RingTexture;
			if (ringTexture != null)
			{
				((UUIBatchGeometryRenderable)ringTexture).SetCustomMaterialScalarParameter(FName.op_Implicit("RadiusScale"), num);
			}
			if (num < FailRange && commonQteContext.IsResponsible() && !commonQteContext.CheckQteConditionMatch() && commonQteContext.LeastDuration < commonQteContext.PassTime)
			{
				commonQteContext.QteFail();
			}
		}
	}

	private void UpdateDrag(float delta)
	{
		if (!CanDrag() || !(CommonQteContext is CommonQteDragContext commonQteDragContext))
		{
			return;
		}
		float num = (IsDragging ? ((float)InputVector.Size2D()) : 0f);
		if ((double)num > 1E-08)
		{
			CacheAngle = (float)InputVector.HeadingAngle();
		}
		float num2 = num * (float)Math.Cos(CacheAngle - Direction);
		float num3;
		if (Info.Instance.IsInGamepad())
		{
			bool flag = (double)num2 > 1E-08;
			if (LerpSpeed > 0f)
			{
				CacheLength = MathUtils.Instance.InterpConstantTo(CacheLength, flag ? SlideLength : 0f, delta, flag ? (LerpSpeed * num2) : LerpSpeed);
			}
			else
			{
				CacheLength = (flag ? (num2 * SlideLength * 1.43f) : 0f);
			}
			num3 = CacheLength;
		}
		else
		{
			num3 = num2;
			float num4 = MathUtils.Instance.Clamp(num3, 0f, SlideLength);
			CacheLength = ((LerpSpeed > 0f) ? MathUtils.Instance.InterpConstantTo(CacheLength, num4, delta, LerpSpeed) : num4);
		}
		CacheLength = MathUtils.Instance.Clamp(CacheLength, 0f, SlideLength);
		UUIItem? dragPanel = DragPanel;
		if (dragPanel != null)
		{
			dragPanel.SetAnchorOffsetX(CacheLength);
		}
		RefreshHotKeyPosition();
		if (IsDragging && !((double)num <= 1E-08))
		{
			if (CheckByRealTimeInput && commonQteDragContext.CheckDragComplete(num3, CacheAngle))
			{
				commonQteDragContext.SetPreResult(isSuccess: true);
			}
			commonQteDragContext.SetDraggingInfo(CacheLength, CacheAngle);
		}
	}

	protected override void OnQtePause()
	{
		ResetInput();
		KeyItem?.Hide();
		LevelSequencePlayer?.PauseSequence();
		PnlFullItemSequencePlayer?.PauseSequence();
		base.OnQtePause();
	}

	protected override void OnQteResume()
	{
		ResetInput();
		LevelSequencePlayer?.ResumeSequence();
		PnlFullItemSequencePlayer?.ResumeSequence();
		base.OnQteResume();
		RefreshKeyVisibility();
	}

	protected override void RefreshUiOffset()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		object obj = CommonQteContext?.GetUiConfig();
		SCommonQteButton sCommonQteButton;
		if (obj is SCommonQte_SingleClick sCommonQte_SingleClick)
		{
			sCommonQteButton = sCommonQte_SingleClick.UIConfig;
		}
		else
		{
			sCommonQteButton = ((!(obj is SCommonQte_Drag sCommonQte_Drag)) ? null : sCommonQte_Drag.UIConfig);
		}
		SCommonQteButton sCommonQteButton2 = sCommonQteButton;
		if (!((UnrealScriptStructProxy)(object)sCommonQteButton2 == (UnrealScriptStructProxy)null))
		{
			UUIItem? offsetItem = OffsetItem;
			if (offsetItem != null)
			{
				offsetItem.SetAnchorAlign(sCommonQteButton2.AnchorHAlign, sCommonQteButton2.AnchorVAlign);
			}
			UUIItem? offsetItem2 = OffsetItem;
			if (offsetItem2 != null)
			{
				offsetItem2.SetAnchorOffset(sCommonQteButton2.AnchorOffset);
			}
			UUIItem? offsetItem3 = OffsetItem;
			if (offsetItem3 != null)
			{
				FRotator anchorRotation = sCommonQteButton2.AnchorRotation;
				offsetItem3.SetUIRelativeRotation(ref anchorRotation);
			}
			if (IsAttaching && CommonQteContext != null)
			{
				Reattach(CommonQteContext);
			}
		}
	}
}
