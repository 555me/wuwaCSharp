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

public class CommonQteSuisuiSlideItem : CommonQteItemBase<CommonQteDragContext>
{
	private enum EChildType
	{
		Perfab,
		Drag,
		HotKey
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteSuisuiSlideItem _003C_003E4__this;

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
			CommonQteSuisuiSlideItem commonQteSuisuiSlideItem = _003C_003E4__this;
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
				if (!commonQteSuisuiSlideItem.IsMobile)
				{
					UUIItem item = commonQteSuisuiSlideItem.GetItem(2);
					if (item != null)
					{
						commonQteSuisuiSlideItem.KeyItem = new InputMultiKeyItem();
						UniTask val2 = commonQteSuisuiSlideItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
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

	private const float CENTER_PROGRESS = 0.5f;

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private float LeftSlideLength;

	private float RightSlideLength;

	private float LerpSpeed;

	private float RewardSpeed;

	private float CacheOffset;

	private float DerivedOffset;

	private float InputX;

	private bool HasInputTurn;

	private bool IsDragging;

	private bool CheckByRealTimeInput;

	private bool BackwardWhenFail;

	private bool IsBackingToCenter;

	private Nullable StartDragPosition;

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
		SCommonQte_Drag sCommonQte_Drag = uiConfig as SCommonQte_Drag;
		if (!((UnrealScriptStructProxy)(object)sCommonQte_Drag == (UnrealScriptStructProxy)null))
		{
			LeftSlideLength = Math.Max(0f, sCommonQte_Drag.LeftSlideLength);
			RightSlideLength = Math.Max(0f, sCommonQte_Drag.RightSlideLength);
			LerpSpeed = sCommonQte_Drag.LerpSpeed / 1000f;
			RewardSpeed = ((sCommonQte_Drag.RewardSpeed > 0f) ? (sCommonQte_Drag.RewardSpeed / 1000f) : LerpSpeed);
			CheckByRealTimeInput = sCommonQte_Drag.CheckByRealTimeInput;
			BackwardWhenFail = sCommonQte_Drag.BackwardWhenFail;
			IsBackingToCenter = false;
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext == null)
		{
			return;
		}
		SCommonQte_Drag sCommonQte_Drag = CommonQteContext.GetUiConfig() as SCommonQte_Drag;
		if (!((UnrealScriptStructProxy)(object)sCommonQte_Drag == (UnrealScriptStructProxy)null))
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
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnUnbindAction()
	{
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiScroll2", OnInputTurn);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnHandleQteEnd()
	{
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (!Info.Instance.IsInGamepad())
		{
			InputX = 0f;
			HasInputTurn = false;
		}
		DerivedOffset = 0f;
		SetIsDragging(isDragging: false);
	}

	private void OnInputTurn(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidSlideInput() && Info.Instance.IsInGamepad())
		{
			InputX = value;
			HasInputTurn = value != 0f;
			SetIsDragging(HasInputTurn);
		}
	}

	private void OnPointerDownCallBack(ULGUIPointerEventData? eventData)
	{
		if (!IsBackingToCenter)
		{
			DerivedOffset = CacheOffset;
		}
	}

	private void OnPointerUpCallBack(ULGUIPointerEventData? eventData)
	{
		if (!IsBackingToCenter)
		{
			DerivedOffset = 0f;
		}
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidSlideInput())
		{
			StartDragPosition = eventData.GetLocalPointInPlane();
			SetIsDragging(isDragging: true);
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidSlideInput())
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				StartDragPosition = null;
			}
			else if (StartDragPosition.HasValue)
			{
				FVector localPointInPlane = eventData.GetLocalPointInPlane();
				InputX = localPointInPlane.X - StartDragPosition.Value.X;
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (IsValidSlideInput())
		{
			DerivedOffset = 0f;
			StartDragPosition = null;
			InputX = 0f;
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

	private bool IsValidSlideInput()
	{
		if (!IsBackingToCenter && IsValidInput())
		{
			return HasBindAction;
		}
		return false;
	}

	protected override void OnTickQteItem(float delta)
	{
		if (IsBackingToCenter)
		{
			UpdateBackingToCenter(delta);
			return;
		}
		bool flag = !IsDragging && (double)Math.Abs(CacheOffset) > 1E-08;
		float num2;
		if (Info.Instance.IsInGamepad())
		{
			float num = ((InputX >= 0f) ? RightSlideLength : (0f - LeftSlideLength));
			if (LerpSpeed > 0f)
			{
				if ((double)Math.Abs(InputX) <= 1E-08)
				{
					CacheOffset = MathUtils.Instance.InterpConstantTo(CacheOffset, 0f, delta, LerpSpeed);
				}
				else
				{
					CacheOffset = MathUtils.Instance.InterpConstantTo(CacheOffset, num, delta, LerpSpeed * Math.Abs(InputX));
				}
			}
			else
			{
				CacheOffset = num;
			}
			num2 = CacheOffset;
		}
		else
		{
			num2 = InputX + DerivedOffset;
			if (LerpSpeed > 0f)
			{
				CacheOffset = MathUtils.Instance.InterpConstantTo(CacheOffset, num2, delta, LerpSpeed);
			}
			else
			{
				CacheOffset = num2;
			}
		}
		CacheOffset = ClampOffset(CacheOffset);
		float num3 = OffsetToProgress(CacheOffset);
		CommonQteContext.SetDraggingInfo(num3, 0f);
		float num4 = OffsetToProgress(num2);
		float length = (CheckByRealTimeInput ? num4 : num3);
		float progress = ((CheckByRealTimeInput && !BackwardWhenFail) ? num4 : num3);
		CommonQteDragContext commonQteContext = CommonQteContext;
		if (!commonQteContext.IsPending())
		{
			return;
		}
		if (flag && (double)Math.Abs(CacheOffset) <= 1E-08)
		{
			CacheOffset = 0f;
			commonQteContext.SetDraggingInfo(0.5f, 0f);
			commonQteContext.StopMoveAudioAndSyncProgress();
		}
		bool flag2 = commonQteContext.CheckDragComplete(length, 0f);
		if (!flag2 && !commonQteContext.CheckDragFail(progress))
		{
			return;
		}
		if (!flag2)
		{
			if (BackwardWhenFail)
			{
				StartBackingToCenter();
				return;
			}
			if (CheckByRealTimeInput)
			{
				commonQteContext.SetPreResult(isSuccess: false);
			}
			commonQteContext.QteFail();
		}
		else
		{
			if (CheckByRealTimeInput)
			{
				commonQteContext.SetPreResult(isSuccess: true);
			}
			commonQteContext.CheckQteConditionAndDoSuccess();
		}
	}

	private float ClampOffset(float offset)
	{
		float num = ((LeftSlideLength > 0f) ? (0f - LeftSlideLength) : 0f);
		float num2 = ((RightSlideLength > 0f) ? RightSlideLength : 0f);
		return MathUtils.Instance.Clamp(offset, num, num2);
	}

	private float OffsetToProgress(float offset)
	{
		float num = ClampOffset(offset);
		if (num < 0f)
		{
			if (LeftSlideLength <= 0f)
			{
				return 0.5f;
			}
			return MathUtils.Instance.Clamp(0.5f + num / (2f * LeftSlideLength), 0f, 0.5f);
		}
		if (RightSlideLength <= 0f)
		{
			return 0.5f;
		}
		return MathUtils.Instance.Clamp(0.5f + num / (2f * RightSlideLength), 0.5f, 1f);
	}

	private float ProgressToOffset(float progress)
	{
		float num = MathUtils.Instance.Clamp(progress, 0f, 1f);
		if (num < 0.5f)
		{
			return (num - 0.5f) * 2f * LeftSlideLength;
		}
		return (num - 0.5f) * 2f * RightSlideLength;
	}

	private void StartBackingToCenter()
	{
		IsBackingToCenter = true;
		InputX = 0f;
		HasInputTurn = false;
		DerivedOffset = 0f;
		StartDragPosition = null;
		SetIsDragging(isDragging: false);
	}

	private void UpdateBackingToCenter(float delta)
	{
		float num = OffsetToProgress(CacheOffset);
		float num2 = ((num < 0.5f) ? LeftSlideLength : RightSlideLength);
		float num3 = ((num2 > 0f) ? (RewardSpeed * 0.5f / num2) : 0f);
		float num4 = 0.5f;
		num4 = ((!(RewardSpeed > 0f) || !(num2 > 0f)) ? 0.5f : MathUtils.Instance.InterpConstantTo(num, 0.5f, delta, num3));
		CacheOffset = ProgressToOffset(num4);
		CommonQteContext?.SetDraggingInfo(num4, 0f);
		if ((double)Math.Abs(num4 - 0.5f) <= 1E-08)
		{
			CacheOffset = 0f;
			IsBackingToCenter = false;
			CommonQteContext?.SetDraggingInfo(0.5f, 0f);
			CommonQteContext?.StopMoveAudioAndSyncProgress();
		}
	}
}
