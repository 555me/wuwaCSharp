using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Input;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisPlayView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IGridPoolManager, ITetrisDragHost
{
	private static class EComponents
	{
		public const int Caption = 0;

		public const int LeftMenu = 1;

		public const int ShapeContainerItem = 2;

		public const int ShapeItem1 = 3;

		public const int MapItem = 4;

		public const int MapGridItem = 5;

		public const int AttachFinish = 6;

		public const int Attach = 7;

		public const int DragShape = 8;

		public const int Count2 = 9;

		public const int Count3 = 10;

		public const int Count4 = 11;

		public const int BarList = 12;

		public const int ProgressItem = 13;

		public const int HighestScoreTxt = 14;

		public const int HighestScoreItem = 15;

		public const int ComboPanel = 16;

		public const int PnlRewardTip = 17;

		public const int BtnRotation = 18;

		public const int ShapeItem2 = 19;

		public const int ShapeItem3 = 20;

		public const int ShapeItem4 = 21;
	}

	private sealed class TetrisDragSession
	{
		public long SessionId { get; }

		public EInputControllerMainType InputMode
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
		}

		public int PointerId { get; }

		public int OriginSourceId { get; }

		public int OriginIndex { get; }

		public int CurrentHandIndex { get; set; }

		public BlockInstance CurrentShape { get; set; }

		public TetrisDragSession(long sessionId, TetrisPointerSnapshot pointer, BlockInstance shape)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			SessionId = sessionId;
			InputMode = pointer.InputMode;
			PointerId = pointer.PointerId;
			OriginSourceId = pointer.SourceId;
			OriginIndex = pointer.SourceIndex;
			CurrentHandIndex = pointer.SourceIndex;
			CurrentShape = shape;
			base._002Ector();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisPlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisPlayView tetrisPlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tetrisPlayView.Board = new TetrisBoardPanel();
					tetrisPlayView.DragItem = new TetrisDragItemPanel();
					tetrisPlayView.ScoreProgressItem = new TetrisScoreProgressPanel();
					tetrisPlayView.ComboPanel = new TetrisComboPanel();
					tetrisPlayView.RewardTipPanel = new TetrisRewardTipPanel();
					tetrisPlayView.RotationButton = new TetrisRotationButton();
					for (int i = 0; i < 4; i++)
					{
						tetrisPlayView.ShapeBagViews[i] = new TetrisShapeBagGridView
						{
							OnViewBeginDrag = tetrisPlayView.OnBeginDrag,
							OnViewDrag = tetrisPlayView.OnDrag,
							OnViewEndDrag = tetrisPlayView.OnEndDrag,
							OnViewCancelDrag = tetrisPlayView.OnCancelDrag,
							OnViewPointerDown = tetrisPlayView.OnPointerDown,
							OnViewPointerUp = tetrisPlayView.OnPointerUp
						};
						tetrisPlayView.ShapeBagViews[i].SetPoolManager(tetrisPlayView);
					}
					UniTask val = UniTask.WhenAll(new UniTask[10]
					{
						tetrisPlayView.Board.CreateThenShowByActorAsync(((UActorComponent)tetrisPlayView.GetItem(4)).GetOwner()),
						tetrisPlayView.DragItem.CreateByActorAsync(((UActorComponent)tetrisPlayView.GetItem(8)).GetOwner()),
						tetrisPlayView.ScoreProgressItem.CreateByActorAsync(((UActorComponent)tetrisPlayView.GetItem(13)).GetOwner()),
						tetrisPlayView.ComboPanel.CreateByActorAsync(((UActorComponent)tetrisPlayView.GetItem(16)).GetOwner()),
						tetrisPlayView.RewardTipPanel.CreateByActorAsync(((UActorComponent)tetrisPlayView.GetItem(17)).GetOwner()),
						tetrisPlayView.RotationButton.CreateByActorAsync(((UActorComponent)tetrisPlayView.GetButton(18)).GetOwner()),
						tetrisPlayView.ShapeBagViews[0].CreateByActorAsync(((UActorComponent)tetrisPlayView.GetButton(3)).GetOwner()),
						tetrisPlayView.ShapeBagViews[1].CreateByActorAsync(((UActorComponent)tetrisPlayView.GetButton(19)).GetOwner()),
						tetrisPlayView.ShapeBagViews[2].CreateByActorAsync(((UActorComponent)tetrisPlayView.GetButton(20)).GetOwner()),
						tetrisPlayView.ShapeBagViews[3].CreateByActorAsync(((UActorComponent)tetrisPlayView.GetButton(21)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__38>(ref val2, ref this);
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
				tetrisPlayView.DragItem.OnRotationFinished = tetrisPlayView.OnRotationFinished;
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

	private PopupCaptionItem CaptionItem;

	private GenericLayout<TetrisGemProgressGrid, TetrisGemProgressData> GemProgressList;

	private TetrisDragItemPanel DragItem;

	private TetrisBoardPanel Board;

	private TetrisComboPanel ComboPanel;

	private TetrisScoreProgressPanel ScoreProgressItem;

	private TetrisRewardTipPanel RewardTipPanel;

	private TetrisRotationButton RotationButton;

	private (float Width, float Height) CellSize;

	private TetrisPlayController TetrisPlayController;

	private int Param;

	private bool IsFirstShow = true;

	private bool CachedEnableMouseSmoothing = true;

	private TetrisDragSession? DragSession;

	private long NextDragSessionId;

	private TetrisInputController? DragInputController;

	private FVector2D CurrentDragPosition = new FVector2D(float.NaN, float.NaN);

	private bool LastIsRotating;

	private ETetrisRotation LastDragRotation;

	private (int Row, int Column)? LastDragHighlightRowColumn;

	private bool IsRotateActionEnabled;

	private bool IsGamepadDragging;

	private readonly TetrisShapeBagGridView[] ShapeBagViews = new TetrisShapeBagGridView[4];

	private int BlockNum;

	private readonly List<TetrisGridPanel> GridPool = new List<TetrisGridPanel>();

	private UUIItem? PoolContainer;

	private int CurrentDragIndex => DragSession?.CurrentHandIndex ?? (-1);

	private BlockInstance? CurrentDragShape => DragSession?.CurrentShape;

	private bool IsAnimating => TetrisPlayController.IsAnimating;

	private bool ShouldShowCloseButton
	{
		get
		{
			if (!IsGamepadDragging)
			{
				return !(TetrisPlayController?.IsSettlingScore ?? false);
			}
			return false;
		}
	}

	long? ITetrisDragHost.ActiveDragSessionId => DragSession?.SessionId;

	int ITetrisDragHost.CurrentDragHandIndex => CurrentDragIndex;

	bool ITetrisDragHost.CanHandleDragInput => CanHandleDrag();

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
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
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (18, new Action(OnClickRotationButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__38))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Add(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Add(EEventName.TetrisRotate, (Action)OnTetrisRotate);
		EventSystem.Instance.Add(EEventName.TetrisPickShape, (Delegate)new Action<int>(OnTetrisPickShape));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Remove(EEventName.TetrisRotate, (Action)OnTetrisRotate);
		EventSystem.Instance.Remove(EEventName.TetrisPickShape, (Delegate)new Action<int>(OnTetrisPickShape));
	}

	protected override void OnStart()
	{
		Param = (int)OpenParam;
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedCloseButton);
		CaptionItem.SetHelpCallBack(OnClickHelpBtn);
		PoolContainer = GetItem(2);
		GemProgressList = new GenericLayout<TetrisGemProgressGrid, TetrisGemProgressData>((UUILayoutBase)(object)GetVerticalLayout(12), UpdateProgressItem);
		UUIItem item = GetItem(5);
		CellSize.Width = item.GetWidth();
		CellSize.Height = item.GetHeight();
		TetrisPlayController = new TetrisPlayController
		{
			OnAnimatingChanged = OnAnimatingChanged,
			OnScoreSettlementChanged = OnScoreSettlementChanged,
			OnBeforeOpenPopup = OnBeforeOpenPopup,
			OnDataUpdate = OnLogicUpdate,
			OnCombo = OnCombo,
			OnRefillHandShapes = OnRefillHandShapes,
			OnHandShapesCleared = OnHandShapesCleared,
			OnPlaceAnimation = OnPlaceAnimation,
			OnRemoveAnimation = OnRemoveAnimation,
			OnCleanAnimation = OnCleanAnimation,
			OnLoseBoardAnimation = OnLoseBoardAnimation
		};
		TetrisPlayController.InitLevel(Param);
		TetrisPlayController.RefillHandShapes();
		DragInputController = new TetrisInputController(GetViewId(), this, GetDragNavigationHandle);
		if (TetrisPlayController.IsActivityLevel())
		{
			ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
			if (tetrisData != null)
			{
				CaptionItem.SetTitleLocalText(tetrisData.GetTitleTextId());
			}
		}
		RefreshTouchRotationButton();
		RefreshCloseBtn();
		ApplyCommandSwitcher("r.PSO.IgnoreCreationHints", 1);
		ApplyCommandSwitcher("r.PSO.CompilationMode", 1);
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		if (inputSettings != null && ((UnrealObject)inputSettings).IsValid())
		{
			CachedEnableMouseSmoothing = inputSettings.bEnableMouseSmoothing;
			inputSettings.bEnableMouseSmoothing = false;
		}
	}

	protected override void OnAfterShow()
	{
		DragInputController?.Start();
		RefreshTouchRotationButton();
	}

	private void RefreshTouchRotationButton()
	{
		bool flag = Info.Instance.IsInTouch();
		RotationButton.SetUiActive(flag && TetrisPlayController.IsRotationEnabled());
		RotationButton.SetEnabled(flag && DragSession != null && IsRotateActionEnabled);
	}

	private void OnPlaceAnimation(IReadOnlyList<(int Row, int Column)> positions, Action? onComplete = null)
	{
		Board.PlayPlaceAnimation(positions, onComplete);
	}

	private void OnRemoveAnimation(TetrisClearInfo clearInfo, Action? onNext = null, Action? onComplete = null)
	{
		Board.PlayRemoveAnimation(clearInfo, onNext, onComplete);
	}

	private void OnCleanAnimation(bool isReset, Action? onComplete = null)
	{
		Board.PlayCleanAnimation(isReset, onComplete);
	}

	private void OnLoseBoardAnimation(Action? onComplete)
	{
		Board.PlayLoseRefreshAnimation(TetrisPlayController.GetGridModel(), onComplete);
	}

	private void OnCombo(ComboData data)
	{
		if (data.ClearInfo.Lines > 0)
		{
			AdjustComboPanelPosition(data.ClearInfo.ClearedRows, data.ClearInfo.ClearedCols);
		}
		else if (data.ClearInfo.IsBombExplosion)
		{
			AdjustComboPanelPositionByBombs(data.ClearInfo.Bombs, data.ClearInfo.SuperBombs);
		}
		ComboPanel.Refresh(data);
	}

	private void AdjustComboPanelPosition(int[] clearedRows, int[] clearedCols)
	{
		float anchorOffsetX = 0f;
		float anchorOffsetY = 0f;
		if (clearedRows.Length != 0)
		{
			List<int> list = new List<int>(clearedRows);
			list.Sort();
			int num = list[list.Count / 2];
			anchorOffsetX = 0f;
			float num2 = (0f - ((float)num - 3.5f)) * CellSize.Height;
			float num3 = (TetrisPlayController.GetRandomFloat() - 0.5f) * 2f * CellSize.Height;
			anchorOffsetY = num2 + num3;
		}
		else if (clearedCols.Length != 0)
		{
			List<int> list2 = new List<int>(clearedCols);
			list2.Sort();
			int num4 = list2[list2.Count / 2];
			anchorOffsetY = 0f;
			float num5 = ((float)num4 - 3.5f) * CellSize.Width;
			float num6 = (TetrisPlayController.GetRandomFloat() - 0.5f) * 2f * CellSize.Width;
			anchorOffsetX = num5 + num6;
		}
		UUIItem? rootItem = ComboPanel.GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAnchorOffsetX(anchorOffsetX);
		}
		UUIItem? rootItem2 = ComboPanel.GetRootItem();
		if (rootItem2 != null)
		{
			rootItem2.SetAnchorOffsetY(anchorOffsetY);
		}
	}

	private void AdjustComboPanelPositionByBombs((int Row, int Column, int ColorId)[] bombs, (int Row, int Column, int ColorId)[] superBombs)
	{
		UUIItem rootItem = ComboPanel.GetRootItem();
		if (rootItem == null || bombs.Length + superBombs.Length == 0)
		{
			return;
		}
		List<(float, float, int, float)> list = new List<(float, float, int, float)>();
		(int, int, int)[] array = bombs;
		for (int i = 0; i < array.Length; i++)
		{
			(int, int, int) tuple = array[i];
			list.Add((tuple.Item1, tuple.Item2, 1, 1f));
		}
		array = superBombs;
		for (int i = 0; i < array.Length; i++)
		{
			(int, int, int) tuple2 = array[i];
			list.Add((tuple2.Item1, tuple2.Item2, 2, 2f));
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		foreach (var item in list)
		{
			num += item.Item1 * item.Item4;
			num2 += item.Item2 * item.Item4;
			num3 += item.Item4;
		}
		num /= num3;
		num2 /= num3;
		float value = rootItem.GetWidth() / CellSize.Width / 2f + 0.25f;
		float value2 = rootItem.GetHeight() / CellSize.Height / 2f + 0.25f;
		value = Math.Clamp(value, 0.5f, 4f);
		value2 = Math.Clamp(value2, 0.5f, 4f);
		float num4 = -0.5f + value;
		float num5 = 7.5f - value;
		float num6 = -0.5f + value2;
		float num7 = 7.5f - value2;
		float num8 = 3.5f;
		float num9 = 3.5f;
		float num10 = float.MaxValue;
		float num11 = float.MaxValue;
		for (float num12 = num6; num12 <= num7 + 0.0001f; num12 += 0.5f)
		{
			for (float num13 = num4; num13 <= num5 + 0.0001f; num13 += 0.5f)
			{
				float val = num12 - value2;
				float val2 = num12 + value2;
				float val3 = num13 - value;
				float val4 = num13 + value;
				float num14 = 0f;
				foreach (var item2 in list)
				{
					float num15 = (float)item2.Item3 + 0.5f;
					float val5 = Math.Max(item2.Item1 - num15, -0.5f);
					float val6 = Math.Min(item2.Item1 + num15, 7.5f);
					float val7 = Math.Max(item2.Item2 - num15, -0.5f);
					float val8 = Math.Min(item2.Item2 + num15, 7.5f);
					float num16 = Math.Max(0f, Math.Min(val2, val6) - Math.Max(val, val5));
					float num17 = Math.Max(0f, Math.Min(val4, val8) - Math.Max(val3, val7));
					num14 += num17 * num16 * item2.Item4;
				}
				float num18 = num12 - num;
				float num19 = num13 - num2;
				float num20 = num18 * num18 + num19 * num19;
				if (num14 < num10 - 0.0001f || (Math.Abs(num14 - num10) <= 0.0001f && num20 < num11))
				{
					num10 = num14;
					num11 = num20;
					num8 = num12;
					num9 = num13;
				}
			}
		}
		float anchorOffsetX = (num9 - 3.5f) * CellSize.Width;
		float anchorOffsetY = (0f - (num8 - 3.5f)) * CellSize.Height;
		rootItem.SetAnchorOffsetX(anchorOffsetX);
		rootItem.SetAnchorOffsetY(anchorOffsetY);
	}

	private void OnRefillHandShapes()
	{
		if (DragSession != null)
		{
			DragInputController?.CancelDrag(ETetrisDragCancelReason.InvalidHandShape);
		}
		for (int i = 0; i < BlockNum; i++)
		{
			ShapeBagViews[i].PlayRefreshAnimation();
		}
	}

	private void OnHandShapesCleared()
	{
		RefreshScroller(new BlockInstance[BlockNum]);
	}

	protected override void OnBeforeShow()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (!IsFirstShow)
		{
			return;
		}
		RefreshCount();
		OnBeforeOpenPopup();
		if (TetrisPlayController.GetGameMode() != EGameMode.Infinite)
		{
			UiManager.Instance.OpenView(EUiViewName.TetrisTipsTargetView, TetrisPlayController.GetCurrentTarget());
		}
		else if (TetrisPlayController.IsActivityLevel())
		{
			UiManager.Instance.OpenView(EUiViewName.TetrisTipsEndLessStartView, true);
		}
		Nullable config = TetrisPlayController.GetCurrentConfig();
		ref Nullable reference = ref config;
		int num;
		Tetris val;
		if (!reference.HasValue)
		{
			num = 0;
		}
		else
		{
			val = reference.GetValueOrDefault();
			num = val.FlowIdLength;
		}
		int num2 = num;
		List<string> list = new List<string>();
		for (int i = 0; i < num2; i++)
		{
			val = config.Value;
			list.Add(val.FlowId(i));
		}
		bool flag = list.Count > 0;
		TetrisPlayController.SetUseDialogWinOnly(flag);
		if (flag)
		{
			ref Nullable reference2 = ref config;
			int? num3;
			if (!reference2.HasValue)
			{
				num3 = null;
			}
			else
			{
				val = reference2.GetValueOrDefault();
				num3 = val.ConditionGroup;
			}
			int? num4 = num3;
			ChatPopViewData param = new ChatPopViewData
			{
				FlowId = list,
				Condition = num4.GetValueOrDefault(),
				ParentViewId = GetViewId(),
				OnAllShownCallback = () =>
				{
					//IL_001a: Unknown result type (might be due to invalid IL or missing references)
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					ref Nullable reference3 = ref config;
					int? num5;
					if (!reference3.HasValue)
					{
						num5 = null;
					}
					else
					{
						Tetris valueOrDefault = reference3.GetValueOrDefault();
						num5 = valueOrDefault.Id;
					}
					int? num6 = num5;
					if (num6.HasValue)
					{
						EventSystem.Instance.Emit<EArcadeGameplayType, int>(EEventName.OnArcadeGameplayFinish, (EArcadeGameplayType)1, num6.Value);
						CloseMe();
					}
				}
			};
			OnBeforeOpenPopup();
			UiManager.Instance.OpenView(EUiViewName.ChatPopView, param);
		}
		OnLogicUpdate(isInit: true);
		IsFirstShow = false;
	}

	public void RefreshEndlessLoading()
	{
		OnBeforeOpenPopup();
		if (TetrisPlayController.GetGameMode() == EGameMode.Infinite)
		{
			UiManager.Instance.OpenView(EUiViewName.TetrisTipsEndLessStartView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.TetrisTipsTargetView, TetrisPlayController.GetCurrentTarget());
		}
	}

	private void RefreshCount()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentConfig = TetrisPlayController.GetCurrentConfig();
		if (currentConfig.HasValue)
		{
			Tetris valueOrDefault = currentConfig.GetValueOrDefault();
			BlockNum = valueOrDefault.BlockNum;
			switch (BlockNum)
			{
			case 2:
				GetItem(9).SetUIActive(true);
				GetItem(10).SetUIActive(false);
				GetItem(11).SetUIActive(false);
				ShapeBagViews[0].SetUiActive(visibility: true);
				ShapeBagViews[1].SetUiActive(visibility: true);
				ShapeBagViews[2].SetUiActive(visibility: false);
				ShapeBagViews[3].SetUiActive(visibility: false);
				break;
			case 3:
				GetItem(10).SetUIActive(true);
				GetItem(9).SetUIActive(false);
				GetItem(11).SetUIActive(false);
				ShapeBagViews[0].SetUiActive(visibility: true);
				ShapeBagViews[1].SetUiActive(visibility: true);
				ShapeBagViews[2].SetUiActive(visibility: true);
				ShapeBagViews[3].SetUiActive(visibility: false);
				break;
			case 4:
				GetItem(11).SetUIActive(true);
				GetItem(9).SetUIActive(false);
				GetItem(10).SetUIActive(false);
				ShapeBagViews[0].SetUiActive(visibility: true);
				ShapeBagViews[1].SetUiActive(visibility: true);
				ShapeBagViews[2].SetUiActive(visibility: true);
				ShapeBagViews[3].SetUiActive(visibility: true);
				break;
			}
		}
	}

	public TetrisPlayController GetTetrisPlayController()
	{
		return TetrisPlayController;
	}

	private void RefreshScroller(IReadOnlyList<BlockInstance?> shapes)
	{
		TetrisDragSession dragSession = DragSession;
		if (dragSession != null && (dragSession.CurrentHandIndex < 0 || dragSession.CurrentHandIndex >= shapes.Count || (object)shapes[dragSession.CurrentHandIndex] != dragSession.CurrentShape))
		{
			DragInputController?.CancelDrag(ETetrisDragCancelReason.InvalidHandShape);
		}
		for (int i = 0; i < BlockNum; i++)
		{
			ShapeBagViews[i].Refresh((i < shapes.Count) ? shapes[i] : null, isSelected: false, i);
		}
		SetShapesInteractable();
	}

	private void RefreshBoard(TetrisBoardData gridModel, bool isInit, bool isTakeBack = false)
	{
		Board.RefreshView(gridModel, isInit, isTakeBack);
	}

	private void OnAnimatingChanged(bool isAnimating)
	{
		if (!isAnimating)
		{
			TetrisDragSession dragSession = DragSession;
			if (dragSession != null)
			{
				ResetDragHighlight();
				RefreshDragPosition(dragSession);
			}
		}
	}

	private void OnScoreSettlementChanged()
	{
		RefreshCloseBtn();
	}

	private void OnLogicUpdate(bool isInit = false, bool isTakeBack = false)
	{
		TetrisBoardData gridModel = TetrisPlayController.GetGridModel();
		List<BlockInstance> handShapes = TetrisPlayController.GetHandShapes();
		RefreshScroller(handShapes);
		RefreshBoard(gridModel, isInit, isTakeBack);
		RefreshProgress(isInit);
		TetrisDragSession dragSession = DragSession;
		if (dragSession != null)
		{
			ResetDragHighlight();
			RefreshDragPosition(dragSession);
		}
	}

	bool ITetrisDragHost.MatchesNativeDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		return MatchesNativeDrag(sessionId, in pointer);
	}

	bool ITetrisDragHost.TryGetHitHandPointer(out TetrisPointerSnapshot pointer, out BlockInstance? shape)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		pointer = default;
		shape = null;
		if (CanHandleDrag() && Info.Instance.IsInGamepad())
		{
			UiNavigationViewHandle dragNavigationHandle = GetDragNavigationHandle();
			if (dragNavigationHandle != null)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = dragNavigationHandle.GetGuideUiListener() ?? dragNavigationHandle.GetHitComponentListener();
				if (tsUiNavigationBehaviorListener != null && ((UnrealObject)tsUiNavigationBehaviorListener).IsValid() && tsUiNavigationBehaviorListener.IsUseDrag && tsUiNavigationBehaviorListener.IsCanFocus() && tsUiNavigationBehaviorListener.PanelConfig?.ViewHandle == dragNavigationHandle)
				{
					ULGUIBehaviour behaviorComponent = tsUiNavigationBehaviorListener.GetBehaviorComponent();
					if (behaviorComponent != null && ((UnrealObject)behaviorComponent).IsValid())
					{
						for (int i = 0; i < BlockNum; i++)
						{
							TetrisShapeBagGridView tetrisShapeBagGridView = ShapeBagViews[i];
							if (tetrisShapeBagGridView == null || tetrisShapeBagGridView.IsDestroyOrDestroying || !tetrisShapeBagGridView.CanDrag() || !tetrisShapeBagGridView.MatchesNavigationBehavior(behaviorComponent))
							{
								continue;
							}
							if (tetrisShapeBagGridView.TryCreatePointerSnapshot(0, out pointer, out shape) && (object)shape != null)
							{
								TetrisPointerSnapshot tetrisPointerSnapshot = pointer;
								if ((int)tetrisPointerSnapshot.InputMode == 2 && (int)tetrisPointerSnapshot.PointerInputType == 1)
								{
									return IsValidHandShape(i, shape);
								}
							}
							return false;
						}
						return false;
					}
				}
				return false;
			}
		}
		return false;
	}

	bool ITetrisDragHost.TryGetHandPointer(int handIndex, out TetrisPointerSnapshot pointer, out BlockInstance? shape)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		pointer = default;
		shape = null;
		if (CanHandleDrag() && Info.Instance.IsInGamepad())
		{
			UiNavigationViewHandle dragNavigationHandle = GetDragNavigationHandle();
			if (dragNavigationHandle != null && handIndex >= 0 && handIndex < BlockNum)
			{
				TetrisShapeBagGridView tetrisShapeBagGridView = ShapeBagViews[handIndex];
				if (tetrisShapeBagGridView != null && !tetrisShapeBagGridView.IsDestroyOrDestroying && tetrisShapeBagGridView.CanDrag())
				{
					UUIItem rootItem = tetrisShapeBagGridView.GetRootItem();
					if (rootItem != null && tetrisShapeBagGridView.TryCreatePointerSnapshot(0, out pointer, out shape) && (object)shape != null && IsValidHandShape(handIndex, shape) && (int)pointer.PointerInputType == 1)
					{
						dragNavigationHandle.UpdateMousePositionByItem(rootItem);
						return tetrisShapeBagGridView.TryCreatePointerSnapshot(0, out pointer, out shape);
					}
				}
			}
		}
		return false;
	}

	void ITetrisDragHost.SetGamepadDragging(bool isDragging)
	{
		IsGamepadDragging = isDragging;
		RefreshCloseBtn();
	}

	bool ITetrisDragHost.TryBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape, out long sessionId)
	{
		return TryBeginDrag(in pointer, shape, out sessionId);
	}

	bool ITetrisDragHost.UpdateDrag(long sessionId, FVector pointerPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return UpdateDrag(sessionId, pointerPosition);
	}

	ETetrisDragCompleteResult ITetrisDragHost.CompleteDrag(long sessionId, FVector pointerPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return CompleteDrag(sessionId, pointerPosition);
	}

	bool ITetrisDragHost.CancelDrag(ETetrisDragCancelReason reason, long? expectedSessionId)
	{
		return CancelDrag(reason, expectedSessionId);
	}

	bool ITetrisDragHost.TryReplaceDragShape(long sessionId, int handIndex)
	{
		return TryReplaceDragShape(sessionId, handIndex);
	}

	private long OnBeginDrag(TetrisPointerSnapshot pointer, BlockInstance? shapeData)
	{
		return DragInputController?.OnBeginDrag(pointer, shapeData) ?? 0;
	}

	private bool OnDrag(long sessionId, TetrisPointerSnapshot pointer)
	{
		return DragInputController?.OnDrag(sessionId, pointer) ?? false;
	}

	private bool OnEndDrag(long sessionId, TetrisPointerSnapshot pointer)
	{
		return DragInputController?.OnEndDrag(sessionId, pointer) ?? false;
	}

	private bool OnCancelDrag(long sessionId, ETetrisDragCancelReason reason)
	{
		return DragInputController?.OnCancelDrag(sessionId, reason) ?? false;
	}

	private void OnPointerDown(TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		DragInputController?.OnPointerDown(pointer, shape);
	}

	private void OnPointerUp(TetrisPointerSnapshot pointer)
	{
		DragInputController?.OnPointerUp(pointer);
	}

	private bool MatchesNativeDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TetrisDragSession dragSession = DragSession;
		if (dragSession != null && dragSession.SessionId == sessionId && dragSession.InputMode == pointer.InputMode && dragSession.PointerId == pointer.PointerId && dragSession.OriginSourceId == pointer.SourceId)
		{
			return dragSession.OriginIndex == pointer.SourceIndex;
		}
		return false;
	}

	private bool CanHandleDrag()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		if (!IsShowOrShowing || IsDestroyOrDestroying || !IsUiActiveInHierarchy() || UiModel.Instance.NormalStack.Empty || UiModel.Instance.NormalStack.Peek() != this || UiModel.Instance.GetTopView(ELayerType.Pop) != null || UiModel.Instance.GetTopView(ELayerType.Loading) != null || ReConnectController.Instance.IsAnyNetworkReconnectViewOpen || !UiModel.Instance.PlotNormalStack.Empty || Application.Instance.GetWindowActivationState() == false)
		{
			return false;
		}
		if ((int)Info.Instance.InputControllerMainType == 3)
		{
			return true;
		}
		TsUiNavigationPanelConfig dragNavigationPanel = GetDragNavigationPanel();
		if (dragNavigationPanel != null && (!dragNavigationPanel.IsInActive || dragNavigationPanel.ViewHandle == null || UiNavigationViewManager.Instance.GetCurrentViewHandle() != dragNavigationPanel.ViewHandle))
		{
			return false;
		}
		string tag = (((int)Info.Instance.InputControllerMainType == 2) ? "UiInputRoot.Navigation" : "UiInputRoot.MouseInputTag");
		if (dragNavigationPanel != null && !UiNavigationGlobalData.IsBlockNavigation)
		{
			return InputDistributeModel.Instance.IsTagMatchAnyCurrentInputTag(tag);
		}
		return false;
	}

	private TsUiNavigationPanelConfig? GetDragNavigationPanel()
	{
		UUIButtonComponent? button = GetButton(3);
		AActor val = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		TsUiNavigationPanelConfig tsUiNavigationPanelConfig = UiNavigationLogic.FindUiNavigationPanelConfig(val);
		if (tsUiNavigationPanelConfig == null || !((UnrealObject)tsUiNavigationPanelConfig).IsValid())
		{
			return null;
		}
		return tsUiNavigationPanelConfig;
	}

	private UiNavigationViewHandle? GetDragNavigationHandle()
	{
		return GetDragNavigationPanel()?.ViewHandle;
	}

	private bool IsValidHandShape(int handIndex, BlockInstance shape)
	{
		if (handIndex >= 0 && handIndex < BlockNum && handIndex < ShapeBagViews.Length && handIndex < TetrisPlayController.HandShapes.Count)
		{
			TetrisShapeBagGridView tetrisShapeBagGridView = ShapeBagViews[handIndex];
			if (tetrisShapeBagGridView != null && !tetrisShapeBagGridView.IsDestroyOrDestroying)
			{
				return (object)TetrisPlayController.HandShapes[handIndex] == shape;
			}
		}
		return false;
	}

	private static bool IsValidPointerPosition(FVector pointerPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (float.IsFinite(pointerPosition.X))
		{
			return float.IsFinite(pointerPosition.Y);
		}
		return false;
	}

	private TetrisDragSession? GetDragSession(long sessionId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		TetrisDragSession dragSession = DragSession;
		if (dragSession == null || dragSession.SessionId != sessionId)
		{
			return null;
		}
		if (!IsValidHandShape(dragSession.CurrentHandIndex, dragSession.CurrentShape))
		{
			CancelDrag(ETetrisDragCancelReason.InvalidHandShape, sessionId);
			return null;
		}
		if (dragSession.InputMode != Info.Instance.InputControllerMainType)
		{
			CancelDrag(ETetrisDragCancelReason.InputModeChanged, sessionId);
			return null;
		}
		if (!CanHandleDrag())
		{
			CancelDrag(ETetrisDragCancelReason.GameplayUnavailable, sessionId);
			return null;
		}
		return dragSession;
	}

	private bool TryBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape, out long sessionId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		sessionId = 0L;
		if (DragSession != null || !CanHandleDrag() || (object)shape == null || (int)pointer.InputMode == 0 || pointer.InputMode != Info.Instance.InputControllerMainType || !IsValidPointerPosition(pointer.PointerPosition) || !IsValidHandShape(pointer.SourceIndex, shape) || ShapeBagViews[pointer.SourceIndex].ComponentId != pointer.SourceId)
		{
			return false;
		}
		TetrisDragSession tetrisDragSession = (DragSession = new TetrisDragSession(++NextDragSessionId, pointer, shape));
		SetShapesInteractable();
		ShapeBagViews[tetrisDragSession.CurrentHandIndex].SetShapeVisible(isVisible: false);
		ResetDragHighlight();
		DragItem.SetUiActive(visibility: true);
		DragItem.RefreshView(shape);
		if (!UpdateDrag(tetrisDragSession.SessionId, pointer.PointerPosition))
		{
			return false;
		}
		bool rotateActionEnabled = TetrisPlayController.IsRotationEnabled();
		SetRotateActionEnabled(rotateActionEnabled);
		RefreshTouchRotationButton();
		sessionId = tetrisDragSession.SessionId;
		ShapeBagViews[tetrisDragSession.OriginIndex].SetDragRoute(sessionId, tetrisDragSession.OriginIndex);
		return true;
	}

	private bool UpdateDrag(long sessionId, FVector pointerPosition)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		TetrisDragSession dragSession = GetDragSession(sessionId);
		if (dragSession == null)
		{
			return false;
		}
		if (!IsValidPointerPosition(pointerPosition))
		{
			CancelDrag(ETetrisDragCancelReason.InvalidPointerPosition, sessionId);
			return false;
		}
		CurrentDragPosition = LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition);
		if (CurrentDragPosition.ContainsNaN())
		{
			CancelDrag(ETetrisDragCancelReason.InvalidPointerPosition, sessionId);
			return false;
		}
		RefreshDragPosition(dragSession);
		return true;
	}

	private void RefreshDragPosition(TetrisDragSession session)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentDragPosition.ContainsNaN())
		{
			UUIItem rootItem = DragItem.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAnchorOffset(TetrisUtils.GetRotateCentreVector(CurrentDragPosition, session.CurrentShape.BoundRectWidth, session.CurrentShape.BoundRectHeight, CellSize.Width, CellSize.Height, session.CurrentShape.Rotation));
			}
			UpdateDragHighlight(CurrentDragPosition);
		}
	}

	private void ResetDragHighlight()
	{
		Board.ClearDragHighlight();
		LastIsRotating = false;
		LastDragRotation = ETetrisRotation.Origin;
		LastDragHighlightRowColumn = null;
	}

	private void UpdateDragHighlight(FVector2D curDragPos)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		if ((object)CurrentDragShape == null)
		{
			return;
		}
		FVector2D rotateCentreVector = TetrisUtils.GetRotateCentreVector(curDragPos, CurrentDragShape.BoundRectWidth, CurrentDragShape.BoundRectHeight, CellSize.Width, CellSize.Height, CurrentDragShape.Rotation);
		(int, int)? dropTargetOffset = TetrisUtils.GetDropTargetOffset(CurrentDragShape, rotateCentreVector, CellSize.Width, CellSize.Height);
		if (DragItem.IsRotating == LastIsRotating && CurrentDragShape.Rotation == LastDragRotation && ((!dropTargetOffset.HasValue && !LastDragHighlightRowColumn.HasValue) || (dropTargetOffset.HasValue && LastDragHighlightRowColumn.HasValue && dropTargetOffset.Value.Equals(LastDragHighlightRowColumn.Value))))
		{
			return;
		}
		LastIsRotating = DragItem.IsRotating;
		LastDragRotation = CurrentDragShape.Rotation;
		LastDragHighlightRowColumn = (dropTargetOffset.HasValue ? new (int, int)?((dropTargetOffset.Value.Item1, dropTargetOffset.Value.Item2)) : (((int, int)?)null));
		Board.ClearDragHighlight();
		if (!dropTargetOffset.HasValue)
		{
			return;
		}
		TetrisDragItemPanel dragItem = DragItem;
		if (dragItem != null && dragItem.IsRotating)
		{
			return;
		}
		(int, int)? dropTargetOffset2 = TetrisUtils.GetDropTargetOffset(CurrentDragShape, rotateCentreVector, CellSize.Width, CellSize.Height);
		if (!dropTargetOffset2.HasValue)
		{
			return;
		}
		(int, int) valueOrDefault = dropTargetOffset2.GetValueOrDefault();
		if (TetrisPlayController.CanPlaceShape(CurrentDragShape, valueOrDefault.Item1, valueOrDefault.Item2, checkAllRotations: false))
		{
			int boundRectWidth = CurrentDragShape.BoundRectWidth;
			int boundRectHeight = CurrentDragShape.BoundRectHeight;
			List<(int, int)> list = new List<(int, int)>();
			(int, int)[] offsets = CurrentDragShape.Offsets;
			for (int i = 0; i < offsets.Length; i++)
			{
				(int, int) rotatedOffset = TetrisUtils.GetRotatedOffset(offsets[i], boundRectWidth, boundRectHeight, CurrentDragShape.Rotation);
				list.Add((valueOrDefault.Item1 + rotatedOffset.Item1, valueOrDefault.Item2 + rotatedOffset.Item2));
			}
			(List<int>, List<int>) clearableRowsAndColsIfPlace = TetrisPlayController.GetClearableRowsAndColsIfPlace(list);
			Board.ShowDragHighlight(list, CurrentDragShape.ColorId, clearableRowsAndColsIfPlace.Item1, clearableRowsAndColsIfPlace.Item2);
		}
	}

	private ETetrisDragCompleteResult CompleteDrag(long sessionId, FVector pointerPosition)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		TetrisDragSession dragSession = GetDragSession(sessionId);
		if (dragSession == null)
		{
			return ETetrisDragCompleteResult.Ignored;
		}
		if (!IsValidPointerPosition(pointerPosition))
		{
			CancelDrag(ETetrisDragCancelReason.InvalidPointerPosition, sessionId);
			return ETetrisDragCompleteResult.Cancelled;
		}
		int currentHandIndex = dragSession.CurrentHandIndex;
		BlockInstance currentShape = dragSession.CurrentShape;
		bool flag = DragItem?.IsRotating ?? false;
		FinishDragSession(dragSession);
		if (TetrisPlayController.IsGameOver)
		{
			return ETetrisDragCompleteResult.GameOver;
		}
		if (IsAnimating)
		{
			return ETetrisDragCompleteResult.IsAnimating;
		}
		FVector2D dragPosition = LguiUtil.Instance.ConvertPointerPositionToLguiCenterPosition(pointerPosition);
		if (dragPosition.ContainsNaN())
		{
			return ETetrisDragCompleteResult.Cancelled;
		}
		FVector2D rotateCentreVector = TetrisUtils.GetRotateCentreVector(dragPosition, currentShape.BoundRectWidth, currentShape.BoundRectHeight, CellSize.Width, CellSize.Height, currentShape.Rotation);
		if (!TetrisUtils.CalcBoardRawColumnByPosition(rotateCentreVector, CellSize.Width, CellSize.Height).HasValue)
		{
			return ETetrisDragCompleteResult.OutsideBoard;
		}
		if (flag)
		{
			return ETetrisDragCompleteResult.Rotating;
		}
		if (!CanHandleDrag() || !IsValidHandShape(currentHandIndex, currentShape))
		{
			return ETetrisDragCompleteResult.Cancelled;
		}
		(int, int)? dropTargetOffset = TetrisUtils.GetDropTargetOffset(currentShape, rotateCentreVector, CellSize.Width, CellSize.Height);
		if (dropTargetOffset.HasValue)
		{
			(int, int) valueOrDefault = dropTargetOffset.GetValueOrDefault();
			TetrisPlayController.OnPlayerDropShape(currentHandIndex, valueOrDefault.Item1, valueOrDefault.Item2);
			return ETetrisDragCompleteResult.DropRequested;
		}
		return ETetrisDragCompleteResult.NoDropTarget;
	}

	private bool CancelDrag(ETetrisDragCancelReason reason, long? expectedSessionId = null)
	{
		TetrisDragSession dragSession = DragSession;
		if (dragSession == null || (expectedSessionId.HasValue && dragSession.SessionId != expectedSessionId.Value))
		{
			return false;
		}
		FinishDragSession(dragSession);
		return true;
	}

	private void FinishDragSession(TetrisDragSession session)
	{
		DragSession = null;
		CurrentDragPosition.Set(float.NaN, float.NaN);
		ResetDragHighlight();
		DragItem.StopRotation();
		SetRotateActionEnabled(enabled: false);
		RotationButton.SetEnabled(enabled: false);
		DragItem.SetUiActive(visibility: false);
		if (session.OriginIndex >= 0 && session.OriginIndex < ShapeBagViews.Length)
		{
			TetrisShapeBagGridView tetrisShapeBagGridView = ShapeBagViews[session.OriginIndex];
			if (tetrisShapeBagGridView != null && !tetrisShapeBagGridView.IsDestroy && tetrisShapeBagGridView.ComponentId == session.OriginSourceId)
			{
				tetrisShapeBagGridView.ClearDragRoute(session.SessionId);
			}
		}
		if (session.CurrentHandIndex >= 0 && session.CurrentHandIndex < ShapeBagViews.Length)
		{
			TetrisShapeBagGridView tetrisShapeBagGridView2 = ShapeBagViews[session.CurrentHandIndex];
			if (tetrisShapeBagGridView2 != null && !tetrisShapeBagGridView2.IsDestroyOrDestroying)
			{
				tetrisShapeBagGridView2.SetShapeVisible(isVisible: true);
			}
		}
		SetShapesInteractable();
		RefreshCloseBtn();
	}

	private void SetShapesInteractable()
	{
		bool interactable = DragSession == null;
		for (int i = 0; i < BlockNum; i++)
		{
			TetrisShapeBagGridView tetrisShapeBagGridView = ShapeBagViews[i];
			if (tetrisShapeBagGridView != null && !tetrisShapeBagGridView.IsDestroyOrDestroying)
			{
				tetrisShapeBagGridView.SetInteractable(interactable);
			}
		}
	}

	private void SetRotateActionEnabled(bool enabled)
	{
		IsRotateActionEnabled = enabled;
		DragItem.SetHotkeyVisible(enabled);
	}

	private bool TryReplaceDragShape(long sessionId, int index)
	{
		TetrisDragSession dragSession = GetDragSession(sessionId);
		if (dragSession != null && index >= 0 && index < BlockNum && index < TetrisPlayController.HandShapes.Count)
		{
			BlockInstance blockInstance = TetrisPlayController.HandShapes[index];
			if ((object)blockInstance != null && IsValidHandShape(index, blockInstance))
			{
				if (dragSession.CurrentHandIndex == index)
				{
					return true;
				}
				ShapeBagViews[dragSession.CurrentHandIndex].SetShapeVisible(isVisible: true);
				ShapeBagViews[index].SetShapeVisible(isVisible: false);
				dragSession.CurrentHandIndex = index;
				dragSession.CurrentShape = blockInstance;
				DragItem.StopRotation();
				DragItem.RefreshView(blockInstance);
				ResetDragHighlight();
				RefreshDragPosition(dragSession);
				return true;
			}
		}
		return false;
	}

	private TetrisGemProgressGrid UpdateProgressItem()
	{
		return new TetrisGemProgressGrid();
	}

	private void RefreshProgress(bool isInit = false)
	{
		switch (TetrisPlayController.GetGameMode())
		{
		case EGameMode.Score:
			RefreshScore();
			break;
		case EGameMode.GemCollection:
			RefreshGem();
			break;
		case EGameMode.Infinite:
			RefreshInfinite();
			if (!isInit)
			{
				break;
			}
			if (TetrisPlayController.IsActivityLevel())
			{
				if (TetrisPlayController.GetCurrentTarget().TryGetValue(0, out var value) && (TetrisPlayController.GetHighestScore().GetValueOrDefault() < value || TetrisPlayController.HasPendingFirstTimeRewards))
				{
					RewardTipPanel.SetUiActive(visibility: true);
					RewardTipPanel.SetTargetText(value);
				}
				else
				{
					RewardTipPanel.SetUiActive(visibility: false);
				}
			}
			else
			{
				RewardTipPanel.SetUiActive(visibility: false);
			}
			break;
		}
	}

	private void RefreshInfinite()
	{
		ScoreProgressItem.SetUiActive(visibility: true);
		long? highestScore = TetrisPlayController.GetHighestScore();
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(highestScore.HasValue);
		}
		if (highestScore.HasValue)
		{
			UUIText? text = GetText(14);
			if (text != null)
			{
				text.SetText(highestScore.Value.ToString(), true);
			}
		}
		ScoreProgressItem.RefreshInfinite(TetrisPlayController.GetCurrentScore(), TetrisPlayController.GetHighestScore());
		if (TetrisPlayController.IsActivityLevel())
		{
			RewardTipPanel.SetTargetCompleted(TetrisPlayController.IsAllTargetsCompleted(shouldConsiderRecord: true));
		}
	}

	private void RefreshScore()
	{
		ScoreProgressItem.SetUiActive(visibility: true);
		TetrisPlayController.GetCurrentTarget().TryGetValue(0, out var value);
		ScoreProgressItem.Refresh(TetrisPlayController.GetCurrentScore(), value);
	}

	private void RefreshGem()
	{
		Dictionary<int, int> currentTarget = TetrisPlayController.GetCurrentTarget();
		if (currentTarget.Count == 0)
		{
			return;
		}
		List<TetrisGemProgressData> list = new List<TetrisGemProgressData>();
		foreach (KeyValuePair<int, int> item in currentTarget)
		{
			list.Add(new TetrisGemProgressData
			{
				GemId = item.Key,
				CurrentGemCount = TetrisPlayController.GetCurrentGem(item.Key),
				TargetGemCount = item.Value
			});
		}
		GemProgressList.RefreshByData(list);
	}

	private void OnBeforeOpenPopup()
	{
		DragInputController?.CancelDrag(ETetrisDragCancelReason.InputOwnershipLost);
	}

	private void OnClickedCloseButton()
	{
		if (TetrisPlayController.IsSettlingScore)
		{
			return;
		}
		OnBeforeOpenPopup();
		int num;
		int configId;
		if (TetrisPlayController.GetGameMode() == EGameMode.Infinite)
		{
			num = (TetrisPlayController.IsActivityLevel() ? 1 : 0);
			if (num != 0)
			{
				configId = 587;
				goto IL_003f;
			}
		}
		else
		{
			num = 0;
		}
		configId = 470;
		goto IL_003f;
		IL_003f:
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)configId)
		{
			IsEscViewTriggerCallBack = false
		};
		confirmBoxDataNew.FunctionMap.Add(1, cancelCallback);
		confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
		if (num != 0)
		{
			confirmBoxDataNew.TextArgs = new string[1] { TetrisPlayController.GetCurrentScore().ToString() };
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void cancelCallback()
		{
			if (TetrisPlayController.GetGameMode() == EGameMode.Infinite)
			{
				TetrisPlayController.SendInfiniteFinishRequest(ResetLevel);
			}
			else
			{
				ResetLevel();
			}
		}
		void confirmCallback()
		{
			if (TetrisPlayController.GetGameMode() == EGameMode.Infinite)
			{
				TetrisPlayController.SendInfiniteFinishRequest(QuitEndlessLevel);
			}
			else
			{
				QuitLevel();
			}
			TetrisPlayController.SendResultLogData(2);
		}
	}

	private void OnClickHelpBtn()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		OnBeforeOpenPopup();
		HelpController instance = HelpController.Instance;
		Tetris value = TetrisPlayController.GetCurrentConfig().Value;
		instance.OpenHelpById(value.HelpId);
	}

	private void OnClickRotationButton()
	{
		TetrisInputController? dragInputController = DragInputController;
		if (dragInputController == null || !dragInputController.CanRouteInput || !IsRotateActionEnabled || !TetrisPlayController.IsRotationEnabled())
		{
			return;
		}
		TetrisDragSession dragSession = DragSession;
		if (dragSession == null)
		{
			return;
		}
		TetrisDragSession dragSession2 = GetDragSession(dragSession.SessionId);
		if (dragSession2 != null)
		{
			TetrisDragItemPanel dragItem = DragItem;
			if (dragItem != null && !dragItem.IsRotating)
			{
				dragSession2.CurrentShape.Rotate();
				TetrisPlayController.RecordRotation(dragSession2.CurrentHandIndex);
				Board.ClearDragHighlight();
				DragItem.StartRotation(dragSession2.CurrentShape);
				AudioSystem.Instance.PostEvent("play_ui_cube_spin_click");
			}
		}
	}

	public (TetrisGridPanel Grid, bool IsNew) GetGrid(UUIItem poolContainer)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (GridPool.Count > 0)
		{
			List<TetrisGridPanel> gridPool = GridPool;
			TetrisGridPanel tetrisGridPanel = gridPool[gridPool.Count - 1];
			GridPool.RemoveAt(GridPool.Count - 1);
			((USceneComponent)tetrisGridPanel.GetRootItem()).K2_AttachToComponent((USceneComponent)(object)poolContainer, FName.op_Implicit((string)null), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			return (Grid: tetrisGridPanel, IsNew: false);
		}
		return (Grid: new TetrisGridPanel(), IsNew: true);
	}

	public void ReturnGrid(TetrisGridPanel grid)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (grid.IsDestroyOrDestroying || grid.WaitToDestroy)
		{
			return;
		}
		if (!IsDestroyOrDestroying && !WaitToDestroy)
		{
			UUIItem? poolContainer = PoolContainer;
			if (poolContainer != null && ((UnrealObject)poolContainer).IsValid())
			{
				UUIItem rootItem = grid.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					grid.SetUiActive(visibility: false);
					((USceneComponent)rootItem).K2_AttachToComponent((USceneComponent)(object)PoolContainer, FName.op_Implicit((string)null), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
					GridPool.Add(grid);
					return;
				}
			}
		}
		grid.Destroy();
	}

	public void TetrisRewardClose()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		CloseMe();
		if (TetrisUtils.IsHardLevel(TetrisPlayController.GetCurrentConfig().Value) || TetrisUtils.IsActivityEggLevel(TetrisPlayController.GetCurrentConfig().Value))
		{
			UiManager.Instance.CloseView(EUiViewName.TetrisLevelDetailView);
		}
	}

	public void RefreshCloseBtn()
	{
		CaptionItem.SetCloseBtnActive(ShouldShowCloseButton);
	}

	protected override void OnBeforeHide()
	{
		DragInputController?.Stop(ETetrisDragCancelReason.ViewHidden);
	}

	protected override void OnBeforeDestroy()
	{
		SetRotateActionEnabled(enabled: false);
		if (TetrisPlayController != null)
		{
			TetrisPlayController.ClearCallback();
			TetrisPlayController = null;
		}
		if (DragInputController != null)
		{
			DragInputController.Stop(ETetrisDragCancelReason.ViewDestroyed);
			DragInputController = null;
		}
		UInputSettings inputSettings = UInputSettings.GetInputSettings();
		if (inputSettings != null && ((UnrealObject)inputSettings).IsValid())
		{
			inputSettings.bEnableMouseSmoothing = CachedEnableMouseSmoothing;
		}
		if (Board != null)
		{
			Board.Destroy();
			Board = null;
		}
		if (DragItem != null)
		{
			DragItem.OnRotationFinished = null;
			DragItem.StopRotation();
			DragItem.Destroy();
			DragItem = null;
		}
		if (ScoreProgressItem != null)
		{
			ScoreProgressItem.Destroy();
			ScoreProgressItem = null;
		}
		if (ComboPanel != null)
		{
			ComboPanel.Destroy();
			ComboPanel = null;
		}
		if (RewardTipPanel != null)
		{
			RewardTipPanel.Destroy();
			RewardTipPanel = null;
		}
		if (RotationButton != null)
		{
			RotationButton.Destroy();
			RotationButton = null;
		}
		foreach (TetrisGridPanel item in GridPool)
		{
			item.Destroy();
		}
		GridPool.Clear();
		PoolContainer = null;
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		DragInputController?.OnInputControllerMainTypeChange(now);
		RefreshTouchRotationButton();
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (TetrisUtils.IsActivityLevel(TetrisPlayController.GetCurrentConfig().Value) && closeActivities.Contains(ActivityTetrisController.Instance.ActivityId))
		{
			DragInputController?.CancelDrag(ETetrisDragCancelReason.GameplayUnavailable);
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}

	private void OnTetrisRotate()
	{
		OnClickRotationButton();
	}

	private void OnTetrisPickShape(int index)
	{
		DragInputController?.OnPickShape(index);
	}

	public void OpenLoseConfirm()
	{
		OnBeforeOpenPopup();
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((TetrisPlayController.GetGameMode() == EGameMode.Infinite) ? EConfirmBoxConfigId.TetrisEndlessLoseConfirm : EConfirmBoxConfigId.TetrisLoseConfirm);
		confirmBoxDataNew.FunctionMap.Add(1, cancelCallback);
		confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void cancelCallback()
		{
			QuitLevel();
			TetrisPlayController.SendResultLogData(0);
		}
		void confirmCallback()
		{
			TetrisPlayController.OnLoseReset();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		string text = configParams[0];
		if (text == "Grid")
		{
			int row = int.Parse(configParams[1]);
			int column = int.Parse(configParams[2]);
			UUIItem val = Board.GetGridPanel(row, column)?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (text == "Shape")
		{
			int num = int.Parse(configParams[1]);
			UUIItem rootItem = ShapeBagViews[num].GetRootItem();
			if (rootItem == null)
			{
				return null;
			}
			return new UUIItem[2] { rootItem, rootItem };
		}
		return null;
	}

	protected override void OnTick(float delta)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		DragInputController?.OnTick(delta);
		TetrisDragSession dragSession = DragSession;
		if (dragSession != null)
		{
			GetDragSession(dragSession.SessionId);
		}
		DragItem.HandleRotation(delta, CurrentDragPosition);
	}

	private void OnRotationFinished()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentDragPosition.ContainsNaN())
		{
			UpdateDragHighlight(CurrentDragPosition);
		}
	}

	private void ResetLevel()
	{
		if (!IsDestroyOrDestroying && !WaitToDestroy)
		{
			DragInputController?.CancelDrag(ETetrisDragCancelReason.InvalidHandShape);
			TetrisPlayController.DoResetTetris();
		}
	}

	private void QuitLevel()
	{
		TetrisPlayController.TryShowPendingFirstTimeRewards(() =>
		{
			CloseMe();
		});
	}

	private void QuitEndlessLevel()
	{
		TetrisPlayController.QuitEndlessLevel();
	}
}
