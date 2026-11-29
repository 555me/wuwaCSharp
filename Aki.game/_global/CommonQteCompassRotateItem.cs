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

public class CommonQteCompassRotateItem : CommonQteItemBase<CommonQteDragContext>
{
	private enum EChildType
	{
		Prefab,
		Drag,
		Pointer,
		HotKey
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteCompassRotateItem _003C_003E4__this;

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
			CommonQteCompassRotateItem commonQteCompassRotateItem = _003C_003E4__this;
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
				if (!commonQteCompassRotateItem.IsMobile)
				{
					commonQteCompassRotateItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteCompassRotateItem.GetItem(3);
					if (item != null)
					{
						UniTask val2 = commonQteCompassRotateItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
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

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool HasInputTurn;

	private bool HasInputLookup;

	private bool IsDragging;

	private UUIItem? Pointer;

	private FRotator PointerRotator = new FRotator();

	private Nullable AnchorLocation;

	private Number StartAngle = Number.op_Implicit(0);

	private Number DragOffset = Number.op_Implicit(0);

	private Number CurrentAngle = Number.op_Implicit(0);

	private Number CacheAngle = Number.op_Implicit(90);

	private readonly Vector2D GamepadOffset = Vector2D.Create();

	private Number RotateSpeed = Number.op_Implicit(0);

	private Number RelativeAngle = Number.op_Implicit(90);

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIDraggableComponent)),
			(2, typeof(UUIItem))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad())
		{
			GamepadOffset.Reset();
			HasInputLookup = false;
			HasInputTurn = false;
		}
		else
		{
			RelativeAngle = Number.op_Implicit(90);
			StartAngle = Number.op_Implicit(0);
			DragOffset = Number.op_Implicit(0);
		}
		SetIsDragging(isDragging: false);
	}

	protected override void OnStart()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		SetUiActive(visibility: false);
		UUIItem item = GetItem(0);
		LevelSequencePlayer = new LevelSequencePlayer(item);
		SetAttachRootItem(item);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		UUIDraggableComponent? draggable = GetDraggable(1);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDownCallBack);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUpCallBack);
		Pointer = GetItem(2);
		PointerRotator.Pitch = 0f;
		PointerRotator.Roll = 0f;
		PointerRotator.Yaw = 0f;
		CurrentAngle = Number.op_Implicit(90);
		AnchorLocation = GetItem(2).GetUIWorldPosition();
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = uiConfig as SCommonQte_Drag;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null)
		{
			RotateSpeed = Number.op_Implicit(sCommonQte_Drag.CompassSpeed / 1000f);
		}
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

	protected override bool IsUseBaseAction()
	{
		return false;
	}

	protected override void OnBindAction()
	{
		InputDistributeController.Instance.BindAxisIgnoreLimit("UiScroll2", OnInputTurn);
		InputDistributeController.Instance.BindAxisIgnoreLimit("UiScroll1", OnInputLookup);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnUnbindAction()
	{
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiScroll2", OnInputTurn);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiScroll1", OnInputLookup);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnHandleQteEnd()
	{
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnInputTurn(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			GamepadOffset.X = value;
			HasInputTurn = value != 0f;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnInputLookup(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			GamepadOffset.Y = 0f - value;
			HasInputLookup = value != 0f;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnPointerDownCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RelativeAngle = CacheAngle;
	}

	private void OnPointerUpCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RelativeAngle = Number.op_Implicit(90);
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction && eventData != null)
		{
			SetIsDragging(isDragging: true);
			FVector pointerPosition = eventData.pointerPosition;
			Vector2D val = Vector2D.Create();
			LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition, val);
			StartAngle = Number.op_Implicit(Rotator.ClampAxis((float)(Math.Atan2(val.Y - (double)AnchorLocation.Value.Y, val.X - (double)AnchorLocation.Value.X) * 57.295780181884766)));
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction && IsDragging && eventData != null)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				SetIsDragging(isDragging: false);
				DragOffset = Number.op_Implicit(0);
				StartAngle = Number.op_Implicit(0);
			}
			else
			{
				FVector pointerPosition = eventData.pointerPosition;
				Vector2D val = Vector2D.Create();
				LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition, val);
				float num = Rotator.ClampAxis((float)(Math.Atan2(val.Y - (double)AnchorLocation.Value.Y, val.X - (double)AnchorLocation.Value.X) * 57.295780181884766));
				DragOffset = Number.op_Implicit(num - Number.op_Implicit(StartAngle));
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction)
		{
			SetIsDragging(isDragging: false);
			DragOffset = Number.op_Implicit(0);
			StartAngle = Number.op_Implicit(0);
			RelativeAngle = Number.op_Implicit(90);
		}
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
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad())
		{
			if (MathUtils.Instance.IsNearlyZero(GamepadOffset.Size(), (double?)null))
			{
				CurrentAngle = RelativeAngle;
			}
			else
			{
				CurrentAngle = Number.op_Implicit(Math.Atan2(GamepadOffset.Y, GamepadOffset.X) * 57.295780181884766);
			}
		}
		else
		{
			CurrentAngle = RelativeAngle + DragOffset;
		}
		CurrentAngle = Number.op_Implicit(MathUtils.Instance.ClampAngle((double)Number.op_Implicit(CurrentAngle), 0.0, 90.0));
		CacheAngle = Number.op_Implicit(MathUtils.Instance.InterpConstantTo(Number.op_Implicit(CacheAngle), Number.op_Implicit(CurrentAngle), delta, Number.op_Implicit(RotateSpeed)));
		CommonQteContext.SetDraggingInfo(0f, Number.op_Implicit((Number.op_Implicit(90) - CacheAngle) * Number.op_Implicit((float)Math.PI / 180f)));
		PointerRotator.Yaw = Number.op_Implicit(CacheAngle);
		Pointer.SetUIRelativeRotation(ref PointerRotator);
	}

	public CommonQteCompassRotateItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
	}
}
