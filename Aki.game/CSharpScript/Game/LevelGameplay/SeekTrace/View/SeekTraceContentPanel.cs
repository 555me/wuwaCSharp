using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace.View;

public class SeekTraceContentPanel : UiPanelBase
{
	public enum EComponentType
	{
		BackgroundGridLayout,
		BackgroundItem,
		StateGridLayout,
		StateGridItem,
		ContentItem,
		ContentSphereNiagara,
		ContentIconNiagara,
		DragComponent,
		DragItem,
		DragSphereNiagara,
		DragIconNiagara,
		SelectFrameItem,
		StartNiagara,
		ResetNiagara,
		SucceedNiagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SeekTraceContentPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SeekTraceContentPanel seekTraceContentPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_019e;
					}
					int panelWidth = SeekTraceModel.Instance.PanelWidth;
					int num2 = panelWidth * panelWidth;
					for (int i = 0; i < num2; i++)
					{
						seekTraceContentPanel.ContentEffectList.Add(0);
						seekTraceContentPanel.ContentEffectStateList.Add(0);
					}
					seekTraceContentPanel.RefreshContentData();
					UUIGridLayout? gridLayout = seekTraceContentPanel.GetGridLayout(0);
					Func<SeekTraceGridBackgroundView> gridProxyCreateFunction = seekTraceContentPanel.InitBackgroundItem;
					AActor owner = ((UActorComponent)seekTraceContentPanel.GetItem(1)).GetOwner();
					seekTraceContentPanel.BackgroundLayout = new GenericLayout<SeekTraceGridBackgroundView, bool>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					val2 = seekTraceContentPanel.BackgroundLayout.RefreshByDataAsync(SeekTraceModel.Instance.EnableGridList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUIGridLayout? gridLayout2 = seekTraceContentPanel.GetGridLayout(2);
				Func<SeekTraceGridStateView> gridProxyCreateFunction2 = seekTraceContentPanel.InitStateItem;
				AActor owner2 = ((UActorComponent)seekTraceContentPanel.GetItem(3)).GetOwner();
				seekTraceContentPanel.StateLayout = new GenericLayout<SeekTraceGridStateView, ESeekTraceGridStateViewType>((UUILayoutBase)(object)gridLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
				val2 = seekTraceContentPanel.StateLayout.RefreshByDataAsync(seekTraceContentPanel.ContentGridStateList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val, ref this);
					return;
				}
				goto IL_019e;
				IL_019e:
				val.GetResult();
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

	public const int DEFAULT_GRID_SIZE = 5;

	public const int NIAGARA_DURATION = 400;

	private readonly List<ESeekTraceGridStateViewType> ContentGridStateList = new List<ESeekTraceGridStateViewType>();

	private readonly TArray<int> ContentEffectList = new TArray<int>();

	private readonly TArray<int> ContentEffectStateList = new TArray<int>();

	private readonly TArray<int> DragEffectList = new TArray<int>();

	private readonly TArray<int> EffectEmptyList = new TArray<int>();

	private readonly FName GridArrayName = new FName("GridArray");

	private readonly FName StateArrayName = new FName("StateArray");

	private GenericLayout<SeekTraceGridBackgroundView, bool>? BackgroundLayout;

	private GenericLayout<SeekTraceGridStateView, ESeekTraceGridStateViewType>? StateLayout;

	private readonly int[] ContentNiagaraKeys = new int[2] { 5, 6 };

	private readonly int[] DragNiagaraKeys = new int[2] { 9, 10 };

	private readonly int[] InitNiagaraKeys = new int[4] { 5, 6, 9, 10 };

	private bool IsInteractEnable;

	private double PositionOffset = 1.0;

	private double TopLeftToCenterOffset;

	private double CellSize = 1.0;

	private bool IsOpenSelectFrame;

	private int[] LastFramePosition = new int[2] { -1, -1 };

	private UiSequencePlayer? FrameSequencePlayer;

	private readonly Vector2D TempVector2D = Vector2D.Create();

	private readonly int[] TempPosition = new int[2];

	private readonly int[] SelectPositionOffset = new int[2];

	private readonly int[] ClickStartPosition = new int[2];

	private readonly int[] GamePadPosition = new int[2];

	private readonly Vector2D SelectUiOffset = Vector2D.Create();

	private Action? OnSelectedItem;

	private Action? OnPlacedItem;

	public void SetItemCallback(Action onSelectedItem, Action onPlacedItem)
	{
		OnSelectedItem = onSelectedItem;
		OnPlacedItem = onPlacedItem;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIGridLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUINiagara)),
			(6, typeof(UUINiagara)),
			(7, typeof(UUIDraggableComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUINiagara)),
			(10, typeof(UUINiagara)),
			(11, typeof(UUIItem)),
			(12, typeof(UUINiagara)),
			(13, typeof(UUINiagara)),
			(14, typeof(UUINiagara))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__32))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int panelWidth = SeekTraceModel.Instance.PanelWidth;
		if (panelWidth == 0)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)49, "SeekTrace初始化时面板大小为0", default(ReadOnlySpan<(string, object)>));
			return;
		}
		double num = ((ULGUIBehaviour)GetGridLayout(0)).RootUIComp.Get().Width;
		CellSize = num / (double)panelWidth;
		PositionOffset = (double)panelWidth / 2.0 - 1.0;
		TopLeftToCenterOffset = PositionOffset + 0.5;
		UUIDraggableComponent? draggable = GetDraggable(7);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBegin);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEnd);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBegin);
		draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEnd);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEnd);
		GetItem(4).SetUIActive(true);
		GetItem(8).SetUIActive(true);
		InitSelectFrame();
		StartInitNiagara();
	}

	private void StartInitNiagara()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying)
		{
			return;
		}
		Dictionary<int, ULGUINiagaraComponent> dictionary = new Dictionary<int, ULGUINiagaraComponent>();
		int[] initNiagaraKeys = InitNiagaraKeys;
		foreach (int num in initNiagaraKeys)
		{
			ULGUINiagaraComponent niagaraComponent = GetUiNiagara(num).NiagaraComponent;
			if (niagaraComponent == null)
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					StartInitNiagara();
				}), (Stat)null, (string)null);
				return;
			}
			dictionary[num] = niagaraComponent;
		}
		int panelWidth = SeekTraceModel.Instance.PanelWidth;
		int num2 = ((panelWidth != 5) ? 1 : 0);
		FName val = new FName("NiagaraType");
		FName val2 = new FName("XSize");
		FName val3 = new FName("YSize");
		TArray<int> val4 = new TArray<int>();
		int num3 = panelWidth * panelWidth;
		for (int num4 = 0; num4 < num3; num4++)
		{
			DragEffectList.Add(0);
			EffectEmptyList.Add(0);
			val4.Add(3);
		}
		foreach (KeyValuePair<int, ULGUINiagaraComponent> item in dictionary)
		{
			int key = item.Key;
			UUINiagara? uiNiagara = GetUiNiagara(key);
			uiNiagara.bResetNiagara = false;
			uiNiagara.ActivateSystem(false);
			ULGUINiagaraComponent value = item.Value;
			((UFXSystemComponent)value).SetIntParameter(val, num2);
			((UFXSystemComponent)value).SetIntParameter(val2, panelWidth);
			((UFXSystemComponent)value).SetIntParameter(val3, panelWidth);
			switch (key)
			{
			case 5:
			case 6:
				UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)value, GridArrayName, ref ContentEffectList);
				UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)value, StateArrayName, ref ContentEffectStateList);
				break;
			case 9:
			case 10:
				UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)value, GridArrayName, ref EffectEmptyList);
				UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)value, StateArrayName, ref val4);
				break;
			}
		}
	}

	protected override void OnBeforeShow()
	{
		PlayOnceNiagara(12, 400);
	}

	protected override void OnBeforeDestroy()
	{
		UUIDraggableComponent? draggable = GetDraggable(7);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerCancelCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
	}

	public void SetInteractEnable(bool enable)
	{
		IsInteractEnable = enable;
	}

	public void ResetView()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		RefreshDragView(enable: false);
		PlayOnceNiagara(13, 400, () =>
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			int[] contentNiagaraKeys = ContentNiagaraKeys;
			foreach (int name in contentNiagaraKeys)
			{
				UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)GetUiNiagara(name).NiagaraComponent, GridArrayName, ref EffectEmptyList);
			}
		}, (float _) =>
		{
			RefreshContentView();
			PlayOnceNiagara(12, 400);
		});
	}

	public void OnInputControllerChange()
	{
		if (SeekTraceModel.Instance.SelectedItem != null)
		{
			PlaceItem(resetToStart: true, Info.Instance.IsInGamepad());
		}
		InitSelectFrame();
	}

	public void OnSeekTraceSucceed()
	{
		PlayOnceNiagara(14, 400);
	}

	private void InitSelectFrame()
	{
		bool flag = Info.Instance.IsInTouch();
		bool uIActive = (IsOpenSelectFrame = !flag);
		UUIItem item = GetItem(11);
		item.SetUIActive(uIActive);
		if (flag)
		{
			FrameSequencePlayer?.Clear();
			FrameSequencePlayer = null;
			return;
		}
		if (FrameSequencePlayer == null)
		{
			FrameSequencePlayer = new UiSequencePlayer(item);
			FrameSequencePlayer.BindOnEndSequenceEvent(OnFrameSequenceEnd);
		}
		GamePadPosition[0] = 0;
		GamePadPosition[1] = 0;
		UpdateSelectFrameByPosition(0, 0);
	}

	public void UpdateKeyBoardSelectFrame()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInKeyBoard())
		{
			return;
		}
		SeekTraceModel instance = SeekTraceModel.Instance;
		if (instance.SelectedItem != null)
		{
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		Vector2D cursorPosition = characterController.GetCursorPosition();
		if (cursorPosition != null)
		{
			Vector2D tempVector2D = TempVector2D;
			LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(cursorPosition.ToUeVector2D(false), tempVector2D);
			int num = (int)Math.Ceiling(tempVector2D.X / CellSize + PositionOffset);
			int num2 = (int)Math.Ceiling((0.0 - tempVector2D.Y) / CellSize + PositionOffset);
			int panelWidth = instance.PanelWidth;
			int panelHeight = instance.PanelHeight;
			if (num >= 0 && num < panelWidth && num2 >= 0 && num2 < panelHeight)
			{
				UpdateSelectFrameByPosition(num, num2);
			}
		}
	}

	private void UpdateSelectFrameByPosition(int positionX, int positionY)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (positionX != LastFramePosition[0] || positionY != LastFramePosition[1])
		{
			FrameSequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
			FrameSequencePlayer?.PlaySequencePurely("Float");
			LastFramePosition[0] = positionX;
			LastFramePosition[1] = positionY;
			Vector2D tempVector2D = TempVector2D;
			tempVector2D.X = ((double)positionX - TopLeftToCenterOffset) * CellSize;
			tempVector2D.Y = (0.0 - ((double)positionY - TopLeftToCenterOffset)) * CellSize;
			GetItem(11).SetAnchorOffset(tempVector2D.ToUeVector2D(false));
		}
	}

	private void ResetSelectFrame()
	{
		if (IsOpenSelectFrame && SeekTraceModel.Instance.SelectedItem == null)
		{
			FrameSequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			FrameSequencePlayer.PlaySequencePurely("Move");
		}
	}

	private void OnFrameSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Move")
		{
			InitSelectFrame();
		}
	}

	private void OnPointerBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null)
		{
			return;
		}
		SeekTraceModel instance = SeekTraceModel.Instance;
		if (instance.SelectedItem == null && IsInteractEnable)
		{
			Vector2D tempVector2D = TempVector2D;
			LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(eventData.pointerPosition, tempVector2D);
			double num = tempVector2D.X / CellSize + PositionOffset;
			double num2 = (0.0 - tempVector2D.Y) / CellSize + PositionOffset;
			int[] tempPosition = TempPosition;
			tempPosition[0] = (int)Math.Ceiling(num);
			tempPosition[1] = (int)Math.Ceiling(num2);
			if (SeekTraceController.SelectItem(tempPosition))
			{
				int num3 = tempPosition[0];
				int num4 = tempPosition[1];
				ClickStartPosition[0] = num3;
				ClickStartPosition[1] = num4;
				int[] basePosition = instance.SelectedItem.BasePosition;
				SelectPositionOffset[0] = num3 - basePosition[0];
				SelectPositionOffset[1] = num4 - basePosition[1];
				SelectUiOffset.X = (0.0 - (num - (double)tempPosition[0] + 0.5)) * CellSize;
				SelectUiOffset.Y = (num2 - (double)tempPosition[1] + 0.5) * CellSize;
				RefreshDragView(enable: true);
				RefreshDragPositionByPointer(tempVector2D, playSelectSequence: true);
				OnSelectedItem?.Invoke();
			}
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && SeekTraceModel.Instance.SelectedItem != null)
		{
			Vector2D tempVector2D = TempVector2D;
			LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(eventData.pointerPosition, tempVector2D);
			int[] tempPosition = TempPosition;
			tempPosition[0] = (int)Math.Ceiling(tempVector2D.X / CellSize + PositionOffset) - SelectPositionOffset[0];
			tempPosition[1] = (int)Math.Ceiling((0.0 - tempVector2D.Y) / CellSize + PositionOffset) - SelectPositionOffset[1];
			SeekTraceController.MoveSelectedItem(tempPosition);
			RefreshContentView();
			RefreshDragPositionByPointer(tempVector2D, playSelectSequence: false);
		}
	}

	private void OnPointerEnd(ULGUIPointerEventData? eventData)
	{
		PlaceItem(resetToStart: false, isGamePad: false);
	}

	public void GamePadMovePosition(int offsetX, int offsetY)
	{
		SeekTraceModel instance = SeekTraceModel.Instance;
		int[] gamePadPosition = GamePadPosition;
		int positionX = (gamePadPosition[0] + offsetX + instance.PanelWidth) % instance.PanelWidth;
		int positionY = (gamePadPosition[1] + offsetY + instance.PanelHeight) % instance.PanelHeight;
		UpdateGamePadPosition(positionX, positionY);
	}

	private void UpdateGamePadPosition(int positionX, int positionY)
	{
		int[] gamePadPosition = GamePadPosition;
		gamePadPosition[0] = positionX;
		gamePadPosition[1] = positionY;
		UpdateSelectFrameByPosition(positionX, positionY);
		if (SeekTraceModel.Instance.SelectedItem != null)
		{
			MoveGamePadSelectedItem();
		}
	}

	private void MoveGamePadSelectedItem()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (SeekTraceModel.Instance.SelectedItem != null)
		{
			int num = GamePadPosition[0];
			int num2 = GamePadPosition[1];
			Vector2D tempVector2D = TempVector2D;
			tempVector2D.X = ((double)num - TopLeftToCenterOffset - (double)ClickStartPosition[0]) * CellSize;
			tempVector2D.Y = (0.0 - ((double)num2 - TopLeftToCenterOffset - (double)ClickStartPosition[1])) * CellSize;
			GetItem(8).SetAnchorOffset(tempVector2D.ToUeVector2D(false));
			int[] tempPosition = TempPosition;
			tempPosition[0] = num - SelectPositionOffset[0];
			tempPosition[1] = num2 - SelectPositionOffset[1];
			SeekTraceController.MoveSelectedItem(tempPosition);
			RefreshContentView();
		}
	}

	public void GamePadSelectItem()
	{
		if (IsInteractEnable)
		{
			SeekTraceModel instance = SeekTraceModel.Instance;
			if (instance.SelectedItem != null)
			{
				PlaceItem(resetToStart: false, isGamePad: true);
			}
			else if (SeekTraceController.SelectItem(GamePadPosition))
			{
				int[] gamePadPosition = GamePadPosition;
				int[] basePosition = instance.SelectedItem.BasePosition;
				int num = gamePadPosition[0];
				int num2 = gamePadPosition[1];
				ClickStartPosition[0] = num;
				ClickStartPosition[1] = num2;
				SelectPositionOffset[0] = num - basePosition[0];
				SelectPositionOffset[1] = num2 - basePosition[1];
				MoveGamePadSelectedItem();
				RefreshDragView(enable: true);
				FrameSequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
				FrameSequencePlayer.PlaySequencePurely("Sle");
				OnSelectedItem?.Invoke();
			}
		}
	}

	public void GamePadResetItem()
	{
		PlaceItem(resetToStart: true, isGamePad: true);
	}

	private void PlaceItem(bool resetToStart, bool isGamePad)
	{
		SeekTraceItemData selectedItem = SeekTraceModel.Instance.SelectedItem;
		if (selectedItem == null)
		{
			return;
		}
		int count = selectedItem.FilledIndexSet.Count;
		ESeekTracePlaceResultType? eSeekTracePlaceResultType = (resetToStart ? ((ESeekTracePlaceResultType?)null) : new ESeekTracePlaceResultType?(SeekTraceController.PlaceSelectedItem()));
		if (eSeekTracePlaceResultType == ESeekTracePlaceResultType.Succeed)
		{
			HashSet<int> filledIndexSet = selectedItem.FilledIndexSet;
			if (count != filledIndexSet.Count)
			{
				int itemType = (int)selectedItem.ItemType;
				int num = ContentEffectList.Num();
				for (int i = 0; i < num; i++)
				{
					TArray<int> contentEffectList = ContentEffectList;
					int num2 = i;
					int num3 = (filledIndexSet.Contains(i) ? itemType : 0);
					contentEffectList.Set(num2, ref num3);
				}
				PlayOnceNiagara(12, 400);
				AudioSystem.Instance.PostEvent("play_ui_seektrace_gem_moved");
			}
		}
		else
		{
			SeekTraceController.MoveSelectedItem(SeekTraceModel.Instance.SelectedStartPosition);
			SeekTraceController.PlaceSelectedItem();
			if (eSeekTracePlaceResultType == ESeekTracePlaceResultType.OutOfRange)
			{
				ResetSelectFrame();
			}
			if (isGamePad)
			{
				UpdateGamePadPosition(ClickStartPosition[0], ClickStartPosition[1]);
			}
		}
		int[] lastFramePosition = LastFramePosition;
		lastFramePosition[0] = -1;
		lastFramePosition[1] = -1;
		RefreshContentView();
		RefreshDragView(enable: false);
		OnPlacedItem?.Invoke();
	}

	private void RefreshDragView(bool enable)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (enable)
		{
			SeekTraceItemData? selectedItem = SeekTraceModel.Instance.SelectedItem;
			int itemType = (int)selectedItem.ItemType;
			HashSet<int> filledIndexSet = selectedItem.FilledIndexSet;
			for (int i = 0; i < DragEffectList.Num(); i++)
			{
				int num = (filledIndexSet.Contains(i) ? itemType : 0);
				DragEffectList.Set(i, ref num);
			}
		}
		TArray<int> val = (enable ? DragEffectList : EffectEmptyList);
		int[] dragNiagaraKeys = DragNiagaraKeys;
		foreach (int name in dragNiagaraKeys)
		{
			UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)GetUiNiagara(name).NiagaraComponent, GridArrayName, ref val);
		}
	}

	private void RefreshDragPositionByPointer(Vector2D pointerPosition, bool playSelectSequence)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		pointerPosition.AdditionEqual(SelectUiOffset);
		double num = ((double)UiLayer.Instance.UiRootItem.GetWidth() - CellSize) / 2.0;
		double num2 = ((double)UiLayer.Instance.UiRootItem.GetHeight() - CellSize) / 2.0;
		double num3 = (double)ClickStartPosition[0] * CellSize;
		double num4 = (double)ClickStartPosition[1] * CellSize;
		pointerPosition.X = MathUtils.Instance.Clamp(pointerPosition.X, 0.0 - num, num);
		pointerPosition.Y = MathUtils.Instance.Clamp(pointerPosition.Y, 0.0 - num2, num2);
		if (IsOpenSelectFrame)
		{
			GetItem(11).SetAnchorOffset(pointerPosition.ToUeVector2D(false));
			if (playSelectSequence)
			{
				FrameSequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
				FrameSequencePlayer.PlaySequencePurely("Sle");
			}
		}
		pointerPosition.X -= num3;
		pointerPosition.Y += num4;
		GetItem(8).SetAnchorOffset(pointerPosition.ToUeVector2D(false));
	}

	private void RefreshContentView()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		RefreshContentData();
		int[] contentNiagaraKeys = ContentNiagaraKeys;
		foreach (int name in contentNiagaraKeys)
		{
			ULGUINiagaraComponent niagaraComponent = GetUiNiagara(name).NiagaraComponent;
			UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)niagaraComponent, GridArrayName, ref ContentEffectList);
			UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)niagaraComponent, StateArrayName, ref ContentEffectStateList);
		}
		StateLayout?.RefreshByData(ContentGridStateList);
	}

	private void RefreshContentData()
	{
		List<ESeekTraceGridStateViewType> contentGridStateList = ContentGridStateList;
		TArray<int> contentEffectList = ContentEffectList;
		TArray<int> contentEffectStateList = ContentEffectStateList;
		HashSet<int> hashSet = new HashSet<int>();
		SeekTraceModel instance = SeekTraceModel.Instance;
		Dictionary<int, SeekTraceItemData> mainItemMap = instance.MainItemMap;
		SeekTraceItemData selectedItem = instance.SelectedItem;
		foreach (SeekTraceItemData itemData in instance.ItemDataList)
		{
			if (!itemData.IsValid || itemData == selectedItem)
			{
				continue;
			}
			int itemType = (int)itemData.ItemType;
			mainItemMap.TryGetValue(itemType, out var value);
			ESeekTraceGridStateViewType value2 = ESeekTraceGridStateViewType.None;
			int num = itemType;
			ESeekTraceItemEffectStateType eSeekTraceItemEffectStateType = ((value == null) ? ESeekTraceItemEffectStateType.Normal : ((value != itemData) ? ESeekTraceItemEffectStateType.Dim : ESeekTraceItemEffectStateType.Normal));
			foreach (int item in itemData.FilledIndexSet)
			{
				if (item < contentGridStateList.Count)
				{
					contentGridStateList[item] = value2;
				}
				else
				{
					while (contentGridStateList.Count <= item)
					{
						contentGridStateList.Add(ESeekTraceGridStateViewType.None);
					}
					contentGridStateList[item] = value2;
				}
				contentEffectList.Set(item, ref num);
				int num2 = (int)eSeekTraceItemEffectStateType;
				contentEffectStateList.Set(item, ref num2);
				hashSet.Add(item);
			}
		}
		List<bool> enableGridList = instance.EnableGridList;
		if (selectedItem != null)
		{
			HashSet<int> selectedStartFilledIndexSet = instance.SelectedStartFilledIndexSet;
			foreach (int item2 in selectedStartFilledIndexSet)
			{
				if (item2 < contentGridStateList.Count)
				{
					contentGridStateList[item2] = ESeekTraceGridStateViewType.None;
				}
				else
				{
					while (contentGridStateList.Count <= item2)
					{
						contentGridStateList.Add(ESeekTraceGridStateViewType.None);
					}
					contentGridStateList[item2] = ESeekTraceGridStateViewType.None;
				}
				int num2 = (int)selectedItem.ItemType;
				contentEffectList.Set(item2, ref num2);
				num2 = 0;
				contentEffectStateList.Set(item2, ref num2);
				hashSet.Add(item2);
			}
			int[] basePosition = selectedItem.BasePosition;
			int[] selectedStartPosition = instance.SelectedStartPosition;
			if (basePosition[0] != selectedStartPosition[0] || basePosition[1] != selectedStartPosition[1])
			{
				ESeekTraceGridStateViewType eSeekTraceGridStateViewType = ESeekTraceGridStateViewType.None;
				bool flag = SeekTraceController.CheckCanPlaceSelectedItem() == ESeekTracePlaceResultType.Succeed;
				eSeekTraceGridStateViewType = ((!flag) ? ESeekTraceGridStateViewType.Red : ESeekTraceGridStateViewType.LightGreen);
				int panelWidth = instance.PanelWidth;
				int panelHeight = instance.PanelHeight;
				Dictionary<int, SeekTraceItemData> indexToItemMap = instance.IndexToItemMap;
				Dictionary<int, HashSet<SeekTraceItemData>> preSelectedIndexToItemsMap = instance.PreSelectedIndexToItemsMap;
				int itemType2 = (int)selectedItem.ItemType;
				HashSet<SeekTraceItemData> hashSet2 = new HashSet<SeekTraceItemData>();
				foreach (int item3 in selectedItem.FilledIndexSet)
				{
					int num3 = item3 % panelWidth;
					int num4 = (int)Math.Floor((double)item3 / (double)panelWidth);
					if (num3 < 0 || num3 >= panelWidth || num4 < 0 || num4 >= panelHeight)
					{
						continue;
					}
					indexToItemMap.TryGetValue(item3, out var value3);
					if (value3 != null)
					{
						if (item3 < contentGridStateList.Count)
						{
							contentGridStateList[item3] = ESeekTraceGridStateViewType.Red;
						}
						else
						{
							while (contentGridStateList.Count <= item3)
							{
								contentGridStateList.Add(ESeekTraceGridStateViewType.None);
							}
							contentGridStateList[item3] = ESeekTraceGridStateViewType.Red;
						}
					}
					else if (selectedStartFilledIndexSet.Contains(item3))
					{
						if (item3 < contentGridStateList.Count)
						{
							contentGridStateList[item3] = eSeekTraceGridStateViewType;
						}
						else
						{
							while (contentGridStateList.Count <= item3)
							{
								contentGridStateList.Add(ESeekTraceGridStateViewType.None);
							}
							contentGridStateList[item3] = eSeekTraceGridStateViewType;
						}
					}
					else
					{
						if (item3 < contentGridStateList.Count)
						{
							contentGridStateList[item3] = (enableGridList[item3] ? eSeekTraceGridStateViewType : ESeekTraceGridStateViewType.None);
						}
						else
						{
							while (contentGridStateList.Count <= item3)
							{
								contentGridStateList.Add(ESeekTraceGridStateViewType.None);
							}
							contentGridStateList[item3] = (enableGridList[item3] ? eSeekTraceGridStateViewType : ESeekTraceGridStateViewType.None);
						}
						int num2 = 0;
						contentEffectList.Set(item3, ref num2);
						num2 = 2;
						contentEffectStateList.Set(item3, ref num2);
						hashSet.Add(item3);
					}
					if (!flag)
					{
						continue;
					}
					preSelectedIndexToItemsMap.TryGetValue(item3, out var value4);
					if (value4 == null)
					{
						continue;
					}
					foreach (SeekTraceItemData item4 in value4)
					{
						if (item4 != selectedItem && item4.IsValid && item4.ItemType == (ESeekTraceItemEffectType)itemType2)
						{
							hashSet2.Add(item4);
						}
					}
				}
				foreach (SeekTraceItemData item5 in hashSet2)
				{
					foreach (int item6 in item5.FilledIndexSet)
					{
						int num2 = 3;
						contentEffectStateList.Set(item6, ref num2);
					}
				}
			}
		}
		for (int i = 0; i < enableGridList.Count; i++)
		{
			if (hashSet.Contains(i))
			{
				continue;
			}
			if (i < contentGridStateList.Count)
			{
				contentGridStateList[i] = ESeekTraceGridStateViewType.None;
			}
			else
			{
				while (contentGridStateList.Count <= i)
				{
					contentGridStateList.Add(ESeekTraceGridStateViewType.None);
				}
				contentGridStateList[i] = ESeekTraceGridStateViewType.None;
			}
			int num5 = i;
			int num2 = 0;
			contentEffectList.Set(num5, ref num2);
			int num6 = i;
			num2 = 2;
			contentEffectStateList.Set(num6, ref num2);
		}
	}

	private SeekTraceGridStateView InitStateItem()
	{
		return new SeekTraceGridStateView();
	}

	private SeekTraceGridBackgroundView InitBackgroundItem()
	{
		return new SeekTraceGridBackgroundView();
	}

	private void PlayOnceNiagara(int type, int duration, Action? onStart = null, TTimerAction? onFinish = null)
	{
		((UUIItem)GetUiNiagara(type)).SetUIActive(true);
		StartOnceNiagara(type, () =>
		{
			onStart?.Invoke();
			if (onFinish != null)
			{
				TimerSystem.Instance.Delay(onFinish, (float)duration, (Stat)null, (string)null, true, 1f);
			}
		});
	}

	private void StartOnceNiagara(int type, Action onStart)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (IsDestroyOrDestroying || IsHideOrHiding)
		{
			return;
		}
		if (type != 12 && type != 13 && type != 14)
		{
			onStart();
			return;
		}
		UUINiagara uiNiagara = GetUiNiagara(type);
		ULGUINiagaraComponent niagaraComponent = uiNiagara.NiagaraComponent;
		if (niagaraComponent == null || !((UUIItem)uiNiagara).IsUIActiveInHierarchy())
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				StartOnceNiagara(type, onStart);
			}), (Stat)null, (string)null);
			return;
		}
		uiNiagara.ActivateSystem(true);
		int panelWidth = SeekTraceModel.Instance.PanelWidth;
		int num = ((panelWidth != 5) ? 1 : 0);
		FName val = new FName("NiagaraType");
		FName val2 = new FName("XSize");
		FName val3 = new FName("YSize");
		((UFXSystemComponent)niagaraComponent).SetIntParameter(val, num);
		((UFXSystemComponent)niagaraComponent).SetIntParameter(val2, panelWidth);
		((UFXSystemComponent)niagaraComponent).SetIntParameter(val3, panelWidth);
		UNiagaraDataInterfaceArrayFunctionLibrary.SetNiagaraArrayInt32((UNiagaraComponent)(object)niagaraComponent, GridArrayName, ref ContentEffectList);
		onStart();
	}

	public SeekTraceContentPanel()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
	}
}
