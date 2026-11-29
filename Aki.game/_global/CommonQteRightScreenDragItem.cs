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

public class CommonQteRightScreenDragItem : CommonQteItemBase<CommonQteDragContext>
{
	private enum EChildType
	{
		Prefab,
		Drag,
		HotKey
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public CommonQteRightScreenDragItem _003C_003E4__this;

		public CustomPromise promise;

		internal void _003COnBeforeStartAsync_003Eb__0(UCurveFloat? asset, string p)
		{
			_003C_003E4__this.MoveCurve = asset;
			promise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteRightScreenDragItem _003C_003E4__this;

		private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteRightScreenDragItem commonQteRightScreenDragItem = _003C_003E4__this;
			try
			{
				UniTask val;
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass20_0();
						_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
						if (!commonQteRightScreenDragItem.IsMobile)
						{
							commonQteRightScreenDragItem.KeyItem = new InputMultiKeyItem();
							UUIItem item = commonQteRightScreenDragItem.GetItem(2);
							if (item != null)
							{
								val = commonQteRightScreenDragItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
								val2 = val.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
									return;
								}
								goto IL_00c0;
							}
						}
						goto IL_00c7;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015e;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00c0;
				IL_00c7:
				_003C_003E8__1.promise = new CustomPromise();
				ResourceSystem.Instance.LoadAsync<UCurveFloat>("/Game/Aki/UI/UIResources/UiFight/Curve/PlotQTE/PlotQteDragRT1.PlotQteDragRT1", (Action<UCurveFloat, string>)((UCurveFloat? asset, string p) =>
				{
					_003C_003E8__1._003C_003E4__this.MoveCurve = asset;
					_003C_003E8__1.promise.SetResult();
				}), (EResourceLoadPriority)100, "js_undefined");
				val = _003C_003E8__1.promise.Promise;
				val2 = val.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
					return;
				}
				goto IL_015e;
				IL_015e:
				val2.GetResult();
				goto end_IL_000e;
				IL_00c0:
				val2.GetResult();
				goto IL_00c7;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private const string CURVE_PATH = "/Game/Aki/UI/UIResources/UiFight/Curve/PlotQTE/PlotQteDragRT1.PlotQteDragRT1";

	private InputMultiKeyItem? KeyItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private UCurveFloat? MoveCurve;

	private bool HasInputTurn;

	private bool HasInputLookup;

	private bool IsDragging;

	private bool DragValid;

	private float CurrentProgress;

	private float DerivedProgress;

	private float CacheProgress;

	private float LerpSpeed;

	private float Bounds;

	private float Length;

	private readonly Vector2D StartDrag = Vector2D.Create();

	private readonly Vector2D CurDrag = Vector2D.Create();

	private readonly Vector2D GamepadOffset = Vector2D.Create();

	private bool CheckByRealTimeInput;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIDraggableComponent))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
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
		if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null)
		{
			Bounds = sCommonQte_Drag.DragBounds;
			Length = sCommonQte_Drag.DragLength;
			LerpSpeed = sCommonQte_Drag.LerpSpeed / Length / 1000f;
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
		InputDistributeController.Instance.BindAxisIgnoreLimit("UiTurn", OnInputTurn);
		InputDistributeController.Instance.BindAxisIgnoreLimit("UiLookUp", OnInputLookup);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnUnbindAction()
	{
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiTurn", OnInputTurn);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("UiLookUp", OnInputLookup);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (!Info.Instance.IsInGamepad())
		{
			GamepadOffset.Reset();
			HasInputLookup = false;
			HasInputTurn = false;
		}
		else
		{
			DerivedProgress = 0f;
			DragValid = false;
			CurDrag.Reset();
		}
		SetIsDragging(isDragging: false);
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
			HasInputTurn = value != 0f;
			GamepadOffset.X = value;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnInputLookup(string name, float value, InputIdentification inputIdentification)
	{
		if (IsValidInput() && Info.Instance.IsInGamepad())
		{
			HasInputLookup = value != 0f;
			GamepadOffset.Y = 0f - value;
			SetIsDragging(HasInputTurn || HasInputLookup);
		}
	}

	private void OnPointerDownCallBack(ULGUIPointerEventData? eventData)
	{
		DerivedProgress = CacheProgress;
	}

	private void OnPointerUpCallBack(ULGUIPointerEventData? eventData)
	{
		DerivedProgress = 0f;
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction && eventData != null)
		{
			SetIsDragging(isDragging: true);
			FVector pointerPosition = eventData.pointerPosition;
			LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition, StartDrag);
			CurDrag.DeepCopy(StartDrag);
			DragValid = true;
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidInput() && HasBindAction && IsDragging && eventData != null)
		{
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				SetIsDragging(isDragging: false);
				DragValid = false;
			}
			else if (DragValid)
			{
				FVector pointerPosition = eventData.pointerPosition;
				LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition, CurDrag);
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (IsValidInput() && HasBindAction)
		{
			CurDrag.Reset();
			StartDrag.Reset();
			DragValid = false;
			CurrentProgress = 0f;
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
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInGamepad())
		{
			if (MathUtils.Instance.IsNearlyZero(GamepadOffset.Size(), (double?)null))
			{
				CurrentProgress -= delta * LerpSpeed;
			}
			else
			{
				FVector2D val = new FVector2D();
				val.X = MathUtils.Instance.Clamp(delta * LerpSpeed, 0f, 1f);
				val.Y = MoveCurve.GetFloatValue(CurrentProgress + val.X);
				float num = val.Size();
				if (num == 0f)
				{
					return;
				}
				float num2 = (float)GamepadOffset.DotProduct(ref val) / num;
				CurrentProgress += num2 * val.X;
			}
		}
		else if (DragValid)
		{
			CurrentProgress = (float)(CurDrag.X - StartDrag.X) / Length + DerivedProgress;
			float num3 = (float)(CurDrag.Y - StartDrag.Y) / Length;
			if (Math.Abs(MoveCurve.GetFloatValue(MathUtils.Instance.Clamp(CurrentProgress, 0f, 1f)) - num3) * Length > Bounds)
			{
				CurDrag.Reset();
				StartDrag.Reset();
				DragValid = false;
				SetIsDragging(isDragging: false);
			}
		}
		else
		{
			CurrentProgress = DerivedProgress;
		}
		CurrentProgress = MathUtils.Instance.Clamp(CurrentProgress, 0f, 1f);
		CacheProgress = MathUtils.Instance.InterpConstantTo(CacheProgress, CurrentProgress, delta, LerpSpeed);
		CommonQteContext.SetDraggingInfo(CacheProgress, 0f);
		if (CheckByRealTimeInput && CommonQteContext.CheckDragComplete(CurrentProgress, 0f))
		{
			CommonQteContext.SetPreResult(isSuccess: true);
		}
	}
}
