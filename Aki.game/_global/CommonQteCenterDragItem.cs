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

public class CommonQteCenterDragItem : CommonQteItemBase<CommonQteDragContext>
{
	private enum EChildType
	{
		DragButton,
		DragCenter,
		TipsText,
		HotKey
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteCenterDragItem _003C_003E4__this;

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
			CommonQteCenterDragItem commonQteCenterDragItem = _003C_003E4__this;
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
				if (!commonQteCenterDragItem.IsMobile)
				{
					commonQteCenterDragItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteCenterDragItem.GetItem(3);
					if (item != null)
					{
						UniTask val2 = commonQteCenterDragItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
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

	private const string DRAG_SEQUENCE = "Drag";

	private const string REST_SEQUENCE = "Reset";

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUIDraggableComponent? DragButton;

	private UUIItem? DragCenter;

	private Nullable StartDragPosition;

	private UUIText? TipsText;

	private readonly Vector InputVector = Vector.Create();

	private float SlideLength;

	private float CacheLength;

	private float CacheAngle;

	private float Direction;

	private float LerpSpeed;

	private bool CheckByRealTimeInput;

	private bool HasInputTurn;

	private bool HasInputLookup;

	private bool IsDragging;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((3, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		SetUiActive(visibility: false);
		DragButton = GetDraggable(0);
		DragCenter = GetItem(1);
		TipsText = GetText(2);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		DragButton.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
		DragButton.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
		DragButton.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UUIDraggableComponent? dragButton = DragButton;
		if (dragButton != null)
		{
			((FScriptDelegate)dragButton.OnPointerBeginDragCallBack).Unbind();
		}
		UUIDraggableComponent? dragButton2 = DragButton;
		if (dragButton2 != null)
		{
			((FScriptDelegate)dragButton2.OnPointerDragCallBack).Unbind();
		}
		UUIDraggableComponent? dragButton3 = DragButton;
		if (dragButton3 != null)
		{
			((FScriptDelegate)dragButton3.OnPointerEndDragCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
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
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (uiConfig is SCommonQte_Drag sCommonQte_Drag)
		{
			SlideLength = sCommonQte_Drag.SlideLength;
			CacheLength = 0f;
			CacheAngle = 0f;
			Direction = (float)sCommonQte_Drag.Direction * ((float)Math.PI / 180f);
			LerpSpeed = sCommonQte_Drag.LerpSpeed / 1000f;
			CheckByRealTimeInput = sCommonQte_Drag.CheckByRealTimeInput;
			UUIItem? dragCenter = DragCenter;
			if (dragCenter != null)
			{
				dragCenter.SetAnchorOffset(sCommonQte_Drag.DragCenterPivot);
			}
			UUIItem? dragCenter2 = DragCenter;
			if (dragCenter2 != null)
			{
				FRotator val = new FRotator(0f, (float)(sCommonQte_Drag.Direction - 90), 0f);
				dragCenter2.SetUIRelativeRotation(ref val);
			}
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

	private void OnSequenceEndEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			if (!IsQteEnd)
			{
				IsQteStart = true;
				IsQteInteractive = true;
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

	protected override void OnHandleQteEnd()
	{
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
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

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		UUIText? tipsText = TipsText;
		if (tipsText != null)
		{
			tipsText.SetGameRichText(false);
		}
		UUIText? tipsText2 = TipsText;
		if (tipsText2 != null)
		{
			tipsText2.SetGameRichText(true);
		}
		StartDragPosition = null;
		InputVector.Reset();
		HasInputTurn = false;
		HasInputLookup = false;
		SetIsDragging(isDragging: false);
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

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction && eventData != null)
		{
			StartDragPosition = eventData.GetLocalPointInPlane();
			InputVector.Reset();
			SetIsDragging(isDragging: true);
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction && eventData != null && StartDragPosition.HasValue)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				ResetPointerInput();
				return;
			}
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			InputVector.X = localPointInPlane.X - StartDragPosition.Value.X;
			InputVector.Y = localPointInPlane.Y - StartDragPosition.Value.Y;
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		ResetPointerInput();
	}

	private void ResetPointerInput()
	{
		StartDragPosition = null;
		InputVector.Reset();
		SetIsDragging(isDragging: false);
	}

	private void SetIsDragging(bool isDragging)
	{
		if (isDragging != IsDragging)
		{
			IsDragging = isDragging;
			if (isDragging)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Drag");
				CommonQteContext?.Response();
			}
			else
			{
				LevelSequencePlayer?.StopSequenceByKey("Drag");
				LevelSequencePlayer?.PlayLevelSequenceByName("Reset");
				CommonQteContext?.ResponseEnd();
			}
		}
	}

	protected override void OnTickQteItem(float delta)
	{
		if (CommonQteContext != null)
		{
			float num = (IsDragging ? ((float)InputVector.Size2D()) : 0f);
			if ((double)num > 1E-08)
			{
				CacheAngle = (float)InputVector.HeadingAngle();
			}
			float num2 = num * (float)Math.Cos(CacheAngle - Direction);
			float num4;
			if (Info.Instance.IsInGamepad() && LerpSpeed > 0f)
			{
				float num3 = num2;
				bool flag = (double)num3 > 1E-08;
				CacheLength = MathUtils.Instance.InterpConstantTo(CacheLength, flag ? SlideLength : 0f, delta, flag ? (LerpSpeed * num3) : LerpSpeed);
				num4 = CacheLength;
			}
			else
			{
				num4 = (Info.Instance.IsInGamepad() ? (num2 * SlideLength * 1.43f) : num2);
				float num5 = MathUtils.Instance.Clamp(num4, 0f, SlideLength);
				CacheLength = ((LerpSpeed > 0f) ? MathUtils.Instance.InterpConstantTo(CacheLength, num5, delta, LerpSpeed) : num5);
			}
			CacheLength = MathUtils.Instance.Clamp(CacheLength, 0f, SlideLength);
			if (IsDragging && CheckByRealTimeInput && CommonQteContext.CheckDragComplete(num4, CacheAngle))
			{
				CommonQteContext.SetPreResult(isSuccess: true);
			}
			CommonQteContext.SetDraggingInfo(CacheLength, CacheAngle);
		}
	}
}
