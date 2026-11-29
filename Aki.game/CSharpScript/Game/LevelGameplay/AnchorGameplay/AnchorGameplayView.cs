using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Qte.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.AnchorGameplay;

public class AnchorGameplayView(UiViewInfo viewInfo) : CommonQteViewBase<CommonQteDragContext>(viewInfo)
{
	private class EComponentDefine
	{
		public const int DraggableArea = 0;

		public const int MoveItem = 1;

		public const int KeyItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AnchorGameplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AnchorGameplayView anchorGameplayView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				if (!anchorGameplayView.IsMobile)
				{
					anchorGameplayView.InputKeyItem = new InputMultiKeyItem();
					UUIItem item = anchorGameplayView.GetItem(2);
					if (item != null)
					{
						UniTask val2 = anchorGameplayView.InputKeyItem?.CreateByActorAsync(((UActorComponent)item).GetOwner()) ?? UniTask.CompletedTask;
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00a2;
					}
				}
				goto end_IL_000e;
				IL_00a2:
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

	private UUIItem? BgItem;

	private UUIDraggableComponent? DraggableComponent;

	private UUIItem? MoveItem;

	private UUIButtonComponent? MoveItemBtnComp;

	private InputMultiKeyItem? InputKeyItem;

	private bool ClickedBtn;

	private readonly Vector2D LastDragPos = Vector2D.Create();

	private float CurPercentage;

	private LevelSequencePlayer? LevelSequencePlayer;

	private int MoveDistance = 560;

	private UCurveVector? MoveCurve;

	private int DetachOffset = 100;

	private float GamepadMovementFactor = -0.05f;

	private int EndPerformTime = 500;

	private float EndPerformPercentagePerMs = -1f;

	private bool PlayingEndPerform;

	private Action? OnFinishEndPerformCallback;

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
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnAddEventListener()
	{
		OnInputControllerChange((EInputControllerType)0, (EInputControllerType)0);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	private void InitDrag()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		DraggableComponent = GetDraggable(0);
		DraggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
		DraggableComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDrag);
		DraggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)CheckFinish);
		AActor owner = ((UActorComponent)DraggableComponent).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		BgItem = (UUIItem?)(object)((obj is UUIItem) ? obj : null);
	}

	private void InitConfig()
	{
		MoveDistance = ConfigCommonParamById.GetIntConfig("AnchorBtnMoveDistance").Value;
		string stringConfig = ConfigCommonParamById.GetStringConfig("AnchorMovementCurve");
		MoveCurve = ResourceSystem.Instance.Load<UCurveVector>(stringConfig, "js_undefined");
		DetachOffset = ConfigCommonParamById.GetIntConfig("AnchorBtnDetachOffset").Value;
		GamepadMovementFactor = ConfigCommonParamById.GetFloatConfig("AnchorGamepadBtnMovementFactor").Value;
		EndPerformTime = ConfigCommonParamById.GetIntConfig("AnchorEndAnimTime").Value;
		EndPerformPercentagePerMs = 1f / (float)EndPerformTime;
	}

	protected override void OnStart()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		InitConfig();
		InitDrag();
		MoveItemBtnComp = GetButton(1);
		MoveItemBtnComp.OnPointDownCallBack.Bind((Action)OnPress);
		MoveItemBtnComp.OnPointUpCallBack.Bind((Action)OnRelease);
		AActor owner = ((UActorComponent)MoveItemBtnComp).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		MoveItem = (UUIItem?)(object)((obj is UUIItem) ? obj : null);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		CurPercentage = 0f;
		BgItem.SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		OnRemoveEventListener();
		LevelSequencePlayer?.Clear();
	}

	protected override void OnHandleQteEnd()
	{
		if (CurPercentage != 1f)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			PlayingEndPerform = true;
			OnFinishEndPerformCallback = () =>
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Success");
			};
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		if (IsQteEnd || IsQtePause || MoveCurve == null || !ClickedBtn)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("IsQteEnd", IsQteEnd);
			buffer[1] = ("IsQtePause", IsQtePause);
			buffer[2] = ("MoveCurve", MoveCurve);
			buffer[3] = ("ClickedBtn", ClickedBtn);
			instance.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView] OnPointerDrag", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		FVector pointerPosition = eventData.pointerPosition;
		Vector2D val = Vector2D.Create();
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, val);
		float num = (float)(val.Y - LastDragPos.Y) / (float)MoveDistance;
		CurPercentage += num * -1f;
		CurPercentage = MathUtils.Instance.Clamp(CurPercentage, 0f, 1f);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("deltaPercentage", num);
		buffer2[1] = ("CurPercentage", CurPercentage);
		instance2.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView] OnPointerDrag", (ReadOnlySpan<(string, object)>)buffer2);
		FVector vectorValue = MoveCurve.GetVectorValue(CurPercentage);
		MoveItem.SetUIRelativeLocation(vectorValue);
		Vector2D val2 = Vector2D.Create((IVector2D)(object)MoveItem.GetLGUISpaceAbsolutePosition());
		Vector2D val3 = Vector2D.Create((IVector2D)(object)val);
		if (Vector2D.Distance(val2, val3) > (double)DetachOffset || CurPercentage == 1f)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
			buffer3[0] = ("position", pointerPosition);
			buffer3[1] = ("itemPos", val2);
			buffer3[2] = ("pointerPos", val3);
			buffer3[3] = ("Dist", Vector2D.Distance(val2, val3));
			buffer3[4] = ("DetachOffset", DetachOffset);
			instance3.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView] OnPointerDrag Detach", (ReadOnlySpan<(string, object)>)buffer3);
			ClickedBtn = false;
			CheckFinish(null);
		}
		else
		{
			LastDragPos.DeepCopy(val);
		}
	}

	private void OnPointerBeginDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FVector pointerPosition = eventData.pointerPosition;
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, LastDragPos);
		Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView] OnPointerBeginDrag", default(ReadOnlySpan<(string, object)>));
	}

	private void CheckFinish(ULGUIPointerEventData data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CommonQteDragContext? commonQteContext = CommonQteContext;
		if (commonQteContext == null || commonQteContext.State != EQteState.Success)
		{
			if (CurPercentage != 1f)
			{
				FVector vectorValue = MoveCurve.GetVectorValue(0f);
				MoveItem.SetUIRelativeLocation(vectorValue);
				CurPercentage = 0f;
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Success");
				CommonQteContext.QteSuccess();
			}
		}
	}

	private void OnPress()
	{
		ClickedBtn = true;
		Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView]OnPress called", default(ReadOnlySpan<(string, object)>));
	}

	private void OnRelease()
	{
		ClickedBtn = false;
		Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView]OnRelease called", default(ReadOnlySpan<(string, object)>));
	}

	public override void SetQteContext(CommonQteContextBase context)
	{
		if (context is CommonQteDragContext commonQteDragContext)
		{
			QteHandle = context.HandleId;
			CommonQteContext = commonQteDragContext;
			InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = "UiLookUp"
			};
			InputKeyItem?.RefreshByActionOrAxis(actionOrAxisKeyItem);
			if (Info.Instance.IsInGamepad())
			{
				InputKeyItem?.Show();
			}
			else
			{
				InputKeyItem?.Hide();
			}
			RefreshUiOffset();
			SetQteActive(commonQteDragContext);
			PlayQteStart();
		}
	}

	protected override void OnTick(float delta)
	{
		if (PlayingEndPerform)
		{
			TickEndPerform(delta);
		}
		else
		{
			if (!IsQteStart || IsQteEnd || IsQtePause)
			{
				return;
			}
			if (CommonQteContext == null || CommonQteContext.IsInvalid())
			{
				Log instance = Log.Instance;
				(string, object) reference = ("State", CommonQteContext?.State);
				instance.Info((ELogModule)200, (ELogAuthor)32, "Qte界面Context已无效, 强制关闭界面", new ReadOnlySpan<(string, object)>(in reference));
				HandleQteEnd();
				return;
			}
			CommonQteContext.UpdateTime(delta);
			CommonQteModel instance2 = CommonQteModel.Instance;
			if (instance2 != null && instance2.IsRefreshMode)
			{
				RefreshUiOffset();
			}
		}
	}

	private void TickEndPerform(float delta)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		CurPercentage += delta * EndPerformPercentagePerMs;
		CurPercentage = MathUtils.Instance.Clamp(CurPercentage, 0f, 1f);
		FVector vectorValue = MoveCurve.GetVectorValue(CurPercentage);
		MoveItem.SetUIRelativeLocation(vectorValue);
		if (CurPercentage == 1f)
		{
			PlayingEndPerform = false;
			if (OnFinishEndPerformCallback != null)
			{
				OnFinishEndPerformCallback();
			}
		}
	}

	protected override void OnPlayQteStart()
	{
		BgItem.SetUIActive(true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
	}

	private void OnSequenceEndEvent(string name)
	{
		switch (name)
		{
		case "Start01":
			if (!IsQteEnd)
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Tips");
				IsQteStart = true;
				IsQteInteractive = true;
			}
			break;
		case "Close01":
		case "Success":
			UiManager.Instance.CloseView(EUiViewName.AnchorGameplayView);
			break;
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		CheckFinish(null);
		if (Info.Instance.IsInGamepad())
		{
			BindGamepadInput();
			InputKeyItem?.Show();
		}
		else
		{
			UnbindGamepadInput();
			InputKeyItem?.Hide();
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (Info.Instance.IsInGamepad())
		{
			UnbindGamepadInput();
		}
	}

	private void BindGamepadInput()
	{
		InputDistributeController.Instance.BindAxis("UiScroll1", OnGamepadInput);
	}

	private void UnbindGamepadInput()
	{
		InputDistributeController.Instance.UnBindAxis("UiScroll1", OnGamepadInput);
	}

	private void OnGamepadInput(string axisName, float value, InputIdentification inputIdentification)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (IsQteEnd || IsQtePause || MoveCurve == null)
		{
			return;
		}
		if (value <= 0f)
		{
			if (CurPercentage != 0f)
			{
				CheckFinish(null);
			}
			return;
		}
		Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[AnchorGameplayView]OnGamepadInput called", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		CurPercentage += value * GamepadMovementFactor;
		CurPercentage = MathUtils.Instance.Clamp(CurPercentage, 0f, 1f);
		FVector vectorValue = MoveCurve.GetVectorValue(CurPercentage);
		MoveItem.SetUIRelativeLocation(vectorValue);
		if (CurPercentage == 1f)
		{
			CheckFinish(null);
		}
	}

	protected override void RefreshUiOffset()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (CommonQteContext != null)
		{
			SCommonQte_Drag sCommonQte_Drag = CommonQteContext.GetUiConfig() as SCommonQte_Drag;
			if ((UnrealScriptStructProxy)(object)sCommonQte_Drag != (UnrealScriptStructProxy)null)
			{
				SCommonQteButton uIConfig = sCommonQte_Drag.UIConfig;
				RootItem.SetAnchorAlign(uIConfig.AnchorHAlign, uIConfig.AnchorVAlign);
				RootItem.SetAnchorOffset(uIConfig.AnchorOffset);
			}
		}
	}

	protected override bool IsUseBaseAction()
	{
		return false;
	}
}
