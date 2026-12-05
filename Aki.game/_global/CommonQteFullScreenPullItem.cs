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

public class CommonQteFullScreenPullItem : CommonQteItemBase<CommonQteDragContext>
{
	private enum EChildType
	{
		Prefab,
		Drag,
		HotKey
	}

	private enum EDragAxis
	{
		X,
		Y
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteFullScreenPullItem _003C_003E4__this;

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
			CommonQteFullScreenPullItem commonQteFullScreenPullItem = _003C_003E4__this;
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
				if (!commonQteFullScreenPullItem.IsMobile)
				{
					commonQteFullScreenPullItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteFullScreenPullItem.GetItem(2);
					if (item != null)
					{
						UniTask val2 = commonQteFullScreenPullItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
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

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private float DragLength;

	private float CacheLength;

	private float DerivedLength;

	private float LerpSpeed;

	private int DragDirection;

	private EDragAxis DragAxis = EDragAxis.Y;

	private Nullable StartDragPosition;

	private readonly Vector InputVector = Vector.Create();

	private bool HasInputTurn;

	private bool HasInputLookup;

	private bool IsDragging;

	private bool CheckByRealTimeInput;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIDraggableComponent));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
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
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (!Info.Instance.IsInGamepad())
		{
			InputVector.Reset();
			HasInputLookup = false;
			HasInputTurn = false;
		}
		DerivedLength = 0f;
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		SCommonQte_Drag sCommonQte_Drag = uiConfig as SCommonQte_Drag;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null)
		{
			DragLength = sCommonQte_Drag.SlideLength;
			DragAxis = EDragAxis.Y;
			DragDirection = 1;
			if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.全屏下拉界面) || sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗下滑界面))
			{
				DragDirection = -1;
			}
			else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.全屏上拉界面))
			{
				DragDirection = 1;
			}
			else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.穗穗右滑界面))
			{
				DragAxis = EDragAxis.X;
				DragDirection = 1;
			}
			else if (sCommonQte_Drag.ViewType == TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.莉莉左滑界面))
			{
				DragAxis = EDragAxis.X;
				DragDirection = -1;
			}
			LerpSpeed = sCommonQte_Drag.LerpSpeed / 1000f;
			CheckByRealTimeInput = sCommonQte_Drag.CheckByRealTimeInput;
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_Drag sCommonQte_Drag = CommonQteContext.GetUiConfig() as SCommonQte_Drag;
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null && sCommonQte_Drag.ViewType != TEnumAsByte<ECommonQteViewType_Drag>.op_Implicit(ECommonQteViewType_Drag.莉莉左滑界面))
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
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnInputTurn(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			InputVector.X = value;
			HasInputTurn = value != 0f;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnInputLookup(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			InputVector.Y = 0f - value;
			HasInputLookup = value != 0f;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnPointerDownCallBack(ULGUIPointerEventData? eventData)
	{
		DerivedLength = CacheLength;
	}

	private void OnPointerUpCallBack(ULGUIPointerEventData? eventData)
	{
		DerivedLength = 0f;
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
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				StartDragPosition = null;
			}
			else if (StartDragPosition.HasValue)
			{
				FVector localPointInPlane = eventData.GetLocalPointInPlane();
				InputVector.Y = localPointInPlane.Y - StartDragPosition.Value.Y;
				InputVector.X = localPointInPlane.X - StartDragPosition.Value.X;
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (IsValidInput() && HasBindAction)
		{
			DerivedLength = 0f;
			StartDragPosition = null;
			InputVector.Reset();
			SetIsDragging(isDragging: false);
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
		float angle = (float)InputVector.HeadingAngle();
		float dragInput = GetDragInput();
		float num;
		if (Info.Instance.IsInGamepad())
		{
			if (LerpSpeed < 0f)
			{
				num = (CacheLength = dragInput * 1.43f * (float)DragDirection * DragLength);
			}
			else
			{
				float num2 = dragInput * (float)DragDirection;
				if ((double)num2 <= 1E-08)
				{
					CacheLength = MathUtils.Instance.InterpConstantTo(CacheLength, 0f, delta, LerpSpeed);
				}
				else
				{
					CacheLength = MathUtils.Instance.InterpConstantTo(CacheLength, DragLength, delta, LerpSpeed * num2);
				}
				num = CacheLength;
			}
		}
		else
		{
			num = dragInput * (float)DragDirection + DerivedLength;
			if (LerpSpeed > 0f)
			{
				CacheLength = MathUtils.Instance.InterpConstantTo(CacheLength, num, delta, LerpSpeed);
			}
			else
			{
				CacheLength = num;
			}
		}
		CacheLength = MathUtils.Instance.Clamp(CacheLength, 0f, DragLength);
		CommonQteContext.SetDraggingInfo(CacheLength, angle);
		if (CheckByRealTimeInput && CommonQteContext.CheckDragComplete(num, angle))
		{
			CommonQteContext.SetPreResult(isSuccess: true);
		}
	}

	private float GetDragInput()
	{
		return (float)((DragAxis == EDragAxis.X) ? InputVector.X : InputVector.Y);
	}
}
