using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Aim;

public class DartsAimPanel : UiPanelBase
{
	private enum EComponent
	{
		Offset,
		CenterLight,
		RingNormal,
		RingGood,
		RingPerfect,
		Crosshair,
		BarScale,
		BarGood,
		BarPerfect,
		BarLine,
		ScorePanel,
		Score,
		GradePanel,
		GradeBackground,
		Miss,
		Good,
		Perfect,
		PerfectLight,
		PnlEmpty,
		SprScoreBg,
		QTEBar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayResultInternal_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsAimPanel _003C_003E4__this;

		public EDartsThrowGrade grade;

		public int generation;

		public DartsPresentationTask task;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsAimPanel dartsAimPanel = _003C_003E4__this;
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
						goto IL_0129;
					}
					if (dartsAimPanel.SequencePlayer == null)
					{
						goto IL_0130;
					}
					val2 = dartsAimPanel.SequencePlayer.PlaySequenceAsync(GetGradeSequence(grade), new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayResultInternal_003Ed__85>(ref val, ref this);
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
				if (generation == dartsAimPanel.PlaybackGeneration)
				{
					val2 = dartsAimPanel.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayResultInternal_003Ed__85>(ref val, ref this);
						return;
					}
					goto IL_0129;
				}
				goto end_IL_000e;
				IL_0129:
				val.GetResult();
				goto IL_0130;
				IL_0130:
				if (generation == dartsAimPanel.PlaybackGeneration)
				{
					dartsAimPanel.SetUiActive(visibility: false);
					dartsAimPanel.ActivePlaybackTask = null;
					task.TryComplete(EDartsPresentationCompletionReason.Completed);
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWatchPlaybackCompletion_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationTask task;

		public int generation;

		public DartsAimPanel _003C_003E4__this;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsAimPanel dartsAimPanel = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num != 0)
				{
					val = task.Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CWatchPlaybackCompletion_003Ed__87>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult().Reason != EDartsPresentationCompletionReason.Completed && generation == dartsAimPanel.PlaybackGeneration)
				{
					dartsAimPanel.CancelFeedback();
				}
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

	private const float QTE_BAR_MIN_ANGLE_DEGREES = -65f;

	private const float QTE_BAR_MAX_ANGLE_DEGREES = 65f;

	private const float QTE_BAR_ANGLE_RANGE_DEGREES = 130f;

	private const float FULL_CIRCLE_DEGREES = 360f;

	private const float RADIUS_TO_DIAMETER = 2f;

	private const float NORMAL_RING_EMPTY_SIZE = 60f;

	private const float GOOD_RING_EMPTY_SIZE = 35f;

	private const float NORMAL_RING_MAX_SIZE = 560f;

	private const float DEFAULT_PANEL_SCALE = 1f;

	private const float UI_POSITION_EPSILON = 0.1f;

	private const float QTE_ANGLE_EPSILON_DEGREES = 0.01f;

	private const float QTE_BAR_LEFT_SCALE_SIGN = 1f;

	private const float QTE_BAR_RIGHT_SCALE_SIGN = -1f;

	private const float QTE_BAR_CANVAS_MARGIN = 0f;

	private const float QTE_BAR_FLIP_HYSTERESIS = 16f;

	private const int INVALID_SCORE = int.MinValue;

	private const string START_SEQUENCE = "Start";

	private const string CLOSE_SEQUENCE = "Close";

	private const string MISS_SEQUENCE = "Miss";

	private const string GOOD_SEQUENCE = "Good";

	private const string PERFECT_SEQUENCE = "Perfect";

	private FRotator QteBarRotation = new FRotator();

	private FRotator QteRangeRotation = new FRotator();

	private float AuthoritativePosition;

	private bool Frozen;

	private bool Locked;

	private bool QteRangeInitialized;

	private Nullable DefaultScoreColor;

	private UUIItem? OffsetItem;

	private UUIItem? ScorePanelItem;

	private UUIItem? GradePanelItem;

	private UUIItem? EmptyPanelItem;

	private UUIText? ScoreText;

	private UUISprite? ScoreBgSprite;

	private UUITexture? NormalRingTexture;

	private UUISprite? GoodRingSprite;

	private UUISprite? QteBarLine;

	private UUIItem? QteBarItem;

	private float LastOffsetX = float.NaN;

	private float LastOffsetY = float.NaN;

	private float LastQteBarAngle = float.NaN;

	private int LastScore = int.MinValue;

	private bool? LastZeroScoreBg;

	private bool? LastBust;

	private bool? LastScorePanelVisible;

	private bool? LastGradePanelVisible;

	private bool? LastEmptyPanelVisible;

	private FVector BasePanelScale = FVector.OneVector;

	private FVector BaseQteBarScale = FVector.OneVector;

	private FVector QteBarScale = FVector.OneVector;

	private float AppliedPanelScale = 1f;

	private bool IsQteBarFlipped;

	private LevelSequencePlayer? SequencePlayer;

	private DartsPresentationTask? ActivePlaybackTask;

	private int PlaybackGeneration;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUISprite));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		CacheHotPathComponents();
		InvalidateVisualCache();
		Nullable defaultScoreColor = DefaultScoreColor;
		if (!defaultScoreColor.HasValue)
		{
			UUIText? scoreText = ScoreText;
			DefaultScoreColor = ((scoreText != null) ? new Nullable(((UUIItem)scoreText).GetColor()) : ((Nullable)null));
		}
		QteRangeInitialized = false;
		RefreshQteRangeStyle();
		SetScorePanelVisible(visible: false);
		SetGradePanelVisible(visible: false);
		SetEmptyPanelVisible(visible: false);
		SetUiActive(visibility: false);
	}

	protected override void OnStart()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		CacheHotPathComponents();
		UUIItem rootItem = GetRootItem();
		BasePanelScale = ((USceneComponent)rootItem).RelativeScale3D;
		if (QteBarItem != null)
		{
			BaseQteBarScale = ((USceneComponent)QteBarItem).RelativeScale3D;
			QteBarScale = BaseQteBarScale;
		}
		SequencePlayer = new LevelSequencePlayer(rootItem);
		EventSystem.Instance.Add<DartsBoardLayoutSnapshot>(EEventName.DartsBoardLayoutChanged, RefreshScatterRingSizes);
		DartsBoardLayoutSnapshot boardLayout = DartsController.Instance.GetBoardLayout();
		if (boardLayout != null)
		{
			RefreshScatterRingSizes(boardLayout);
		}
	}

	protected override void OnAfterShow()
	{
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<DartsBoardLayoutSnapshot>(EEventName.DartsBoardLayoutChanged, RefreshScatterRingSizes);
		ApplyPanelScale(1f);
		CancelFeedback();
		SequencePlayer?.Clear();
		SequencePlayer = null;
		OffsetItem = null;
		ScorePanelItem = null;
		GradePanelItem = null;
		EmptyPanelItem = null;
		ScoreText = null;
		ScoreBgSprite = null;
		NormalRingTexture = null;
		GoodRingSprite = null;
		QteBarLine = null;
		QteBarItem = null;
	}

	public void ShowAim()
	{
		if (!IsUiActiveInHierarchy())
		{
			CancelActivePlayback();
			LastScorePanelVisible = null;
			LastZeroScoreBg = null;
			LastBust = null;
			LastQteBarAngle = float.NaN;
			SetUiActive(visibility: true);
			SequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	public void HideAim()
	{
		CancelFeedback();
	}

	public void RefreshAim(DartsAimState aim, EDartsSide side, int displayedScore)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (Frozen)
		{
			return;
		}
		if (side != EDartsSide.Player)
		{
			HideAim();
			return;
		}
		ShowAim();
		DartsBoardLayoutSnapshot boardLayout = DartsController.Instance.GetBoardLayout();
		if (boardLayout != null)
		{
			SetScorePanelVisible(visible: true);
			SetScore(displayedScore);
			DartsAimPresentationRuntimeConfig dartsAimPresentationRuntimeConfig = DartsModel.Instance?.RuntimeConfig?.AimPresentation;
			SetEmptyPanelVisible(dartsAimPresentationRuntimeConfig != null && aim.CurrentLocal.Ymm > dartsAimPresentationRuntimeConfig.AimScoreTipChangePosLimitMm);
			if (OffsetItem != null)
			{
				DartsScreenGeometry screenGeometry = boardLayout.ScreenGeometry;
				FVector2D val = DartsBoardMappingUtil.BoardLocalToScreen(aim.CurrentLocal, boardLayout);
				float num = (screenGeometry.ViewRect.MinX + screenGeometry.ViewRect.MaxX) * 0.5f;
				float num2 = (screenGeometry.ViewRect.MinY + screenGeometry.ViewRect.MaxY) * 0.5f;
				float offsetX = val.X - num;
				float offsetY = num2 - val.Y;
				SetAimOffset(offsetX, offsetY);
				RefreshQteBarFlip();
			}
		}
	}

	public void RefreshQte(DartsQteState qte)
	{
		RefreshQteRangeStyle();
		if (!Locked)
		{
			AuthoritativePosition = Math.Clamp(qte.NormalizedPosition, 0f, 1f);
		}
	}

	public void TickVisual(float deltaMilliseconds)
	{
		if (QteBarLine != null)
		{
			float num = -65f + 130f * AuthoritativePosition;
			if (!(Math.Abs(num - LastQteBarAngle) <= 0.01f))
			{
				LastQteBarAngle = num;
				QteBarRotation.Yaw = num;
				((UUIItem)QteBarLine).SetUIRelativeRotation(ref QteBarRotation);
			}
		}
	}

	public DartsPresentationTask PlayResult(DartsPendingThrowResult pending, float timeoutSeconds)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		CancelActivePlayback();
		SequencePlayer?.StopPlayingSequence();
		DartsPresentationTask dartsPresentationTask = (ActivePlaybackTask = new DartsPresentationTask(timeoutSeconds));
		int playbackGeneration = PlaybackGeneration;
		SetUiActive(visibility: true);
		SetScorePanelVisible(visible: true);
		SetBustWarning(pending.Result == EDartsThrowResult.Bust);
		SetScore(pending.ScoreBlockedByRegion ? pending.AppliedScore : pending.RawScore);
		SetGradePanelVisible(visible: true);
		ApplyGradeImages(pending.Grade);
		UniTaskExtensions.Forget(PlayResultInternal(pending.Grade, dartsPresentationTask, playbackGeneration));
		UniTaskExtensions.Forget(WatchPlaybackCompletion(dartsPresentationTask, playbackGeneration));
		return dartsPresentationTask;
	}

	public void ShowPending(DartsPendingThrowResult pending)
	{
		SetScorePanelVisible(visible: true);
		SetBustWarning(pending.Result == EDartsThrowResult.Bust);
		SetScore(pending.ScoreBlockedByRegion ? pending.AppliedScore : pending.RawScore);
		SetGradePanelVisible(visible: true);
		ApplyGradeImages(pending.Grade);
	}

	public void CancelFeedback()
	{
		CancelActivePlayback();
		SequencePlayer?.StopPlayingSequence();
		SetUiActive(visibility: false);
	}

	public void SetBustWarning(bool isBust)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreText != null && LastBust != isBust)
		{
			LastBust = isBust;
			((UUIItem)ScoreText).SetColor(isBust ? FColor.FromHex("#FE5858") : (DefaultScoreColor ?? FColor.FromHex("#FFFFFFFF")));
			if (LastScore != int.MinValue)
			{
				RefreshScoreBg((LastScore <= 0) | isBust);
			}
		}
	}

	public void SetFrozen(bool frozen)
	{
		Frozen = frozen;
	}

	public void SetLocked(bool locked)
	{
		Locked = locked;
	}

	public void Reset()
	{
		CancelActivePlayback();
		SequencePlayer?.StopPlayingSequence();
		InvalidateVisualCache();
		AuthoritativePosition = 0f;
		Frozen = false;
		Locked = false;
		QteRangeInitialized = false;
		RefreshQteRangeStyle();
		SetAimOffset(0f, 0f);
		ApplyQteBarFlip(flipped: false);
		SetScorePanelVisible(visible: false);
		SetGradePanelVisible(visible: false);
		SetEmptyPanelVisible(visible: false);
		SetBustWarning(isBust: false);
	}

	private void CacheHotPathComponents()
	{
		if (OffsetItem == null)
		{
			OffsetItem = GetItem(0);
		}
		if (ScorePanelItem == null)
		{
			ScorePanelItem = GetItem(10);
		}
		if (GradePanelItem == null)
		{
			GradePanelItem = GetItem(12);
		}
		if (EmptyPanelItem == null)
		{
			EmptyPanelItem = GetItem(18);
		}
		if (ScoreText == null)
		{
			ScoreText = GetText(11);
		}
		if (ScoreBgSprite == null)
		{
			ScoreBgSprite = GetSprite(19);
		}
		if (NormalRingTexture == null)
		{
			NormalRingTexture = GetTexture(2);
		}
		if (GoodRingSprite == null)
		{
			GoodRingSprite = GetSprite(3);
		}
		if (QteBarLine == null)
		{
			QteBarLine = GetSprite(9);
		}
		if (QteBarItem == null)
		{
			QteBarItem = GetItem(20);
		}
	}

	private void InvalidateVisualCache()
	{
		LastOffsetX = float.NaN;
		LastOffsetY = float.NaN;
		LastQteBarAngle = float.NaN;
		LastScore = int.MinValue;
		LastZeroScoreBg = null;
		LastBust = null;
		LastScorePanelVisible = null;
		LastGradePanelVisible = null;
		LastEmptyPanelVisible = null;
	}

	private void RefreshScatterRingSizes(DartsBoardLayoutSnapshot layout)
	{
		DartsModel instance = DartsModel.Instance;
		DartsRuntimeConfig dartsRuntimeConfig = instance?.RuntimeConfig;
		if (instance != null && dartsRuntimeConfig != null && NormalRingTexture != null && GoodRingSprite != null && !(layout.LogicalBoardRadiusMm <= float.Epsilon) && !(layout.ScreenGeometry.RadiusPx <= float.Epsilon))
		{
			int selectedDartId = instance.MatchState.SelectedDartId;
			if (dartsRuntimeConfig.ResolvedDartsById.TryGetValue(selectedDartId, out var value))
			{
				float num = layout.ScreenGeometry.RadiusPx / layout.LogicalBoardRadiusMm;
				float num2 = value.ScatterRadiusBadMm * num * 2f;
				float num3 = value.ScatterRadiusGoodMm * num * 2f;
				float num4 = num2 + 60f;
				float num5 = ((num4 <= 560f) ? 1f : (num2 / 500f));
				float num6 = MathF.Min(num4, 560f);
				float num7 = num3 / num5 + 35f;
				ApplyPanelScale(num5);
				((UUIItem)NormalRingTexture).SetWidth(num6);
				((UUIItem)NormalRingTexture).SetHeight(num6);
				((UUIItem)GoodRingSprite).SetWidth(num7);
				((UUIItem)GoodRingSprite).SetHeight(num7);
			}
		}
	}

	private void ApplyPanelScale(float scale)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!(MathF.Abs(AppliedPanelScale - scale) <= float.Epsilon))
		{
			AppliedPanelScale = scale;
			UUIItem? rootItem = GetRootItem();
			FVector val = new FVector(BasePanelScale.X * scale, BasePanelScale.Y * scale, BasePanelScale.Z);
			rootItem.SetUIRelativeScale3D(ref val);
		}
	}

	private void SetAimOffset(float offsetX, float offsetY)
	{
		if (OffsetItem != null)
		{
			float num = offsetX / AppliedPanelScale;
			float num2 = offsetY / AppliedPanelScale;
			if (float.IsNaN(LastOffsetX) || Math.Abs(num - LastOffsetX) > 0.1f)
			{
				LastOffsetX = num;
				OffsetItem.SetAnchorOffsetX(num);
			}
			if (float.IsNaN(LastOffsetY) || Math.Abs(num2 - LastOffsetY) > 0.1f)
			{
				LastOffsetY = num2;
				OffsetItem.SetAnchorOffsetY(num2);
			}
		}
	}

	private void RefreshQteBarFlip()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		if (QteBarItem != null && uiRootItem != null)
		{
			float num = QteBarItem.GetLGUISpaceAbsolutePosition().X;
			float num2 = QteBarItem.GetPivot().X;
			float num3 = MathF.Abs(((USceneComponent)QteBarItem).K2_GetComponentScale().X);
			float num4 = num - num2 * QteBarItem.GetWidth() * num3;
			float num5 = uiRootItem.GetLGUISpaceAbsolutePosition().X;
			float num6 = uiRootItem.GetPivot().X;
			float num7 = MathF.Abs(((USceneComponent)uiRootItem).K2_GetComponentScale().X);
			float num8 = num5 - num6 * uiRootItem.GetWidth() * num7;
			float num9 = (IsQteBarFlipped ? 16f : 0f);
			bool flipped = num4 < num8 + 0f + num9;
			ApplyQteBarFlip(flipped);
		}
	}

	private void ApplyQteBarFlip(bool flipped)
	{
		if (QteBarItem != null && IsQteBarFlipped != flipped)
		{
			IsQteBarFlipped = flipped;
			QteBarScale.X = MathF.Abs(BaseQteBarScale.X) * (flipped ? (-1f) : 1f);
			QteBarScale.Y = BaseQteBarScale.Y;
			QteBarScale.Z = BaseQteBarScale.Z;
			QteBarItem.SetUIRelativeScale3D(ref QteBarScale);
		}
	}

	private void SetScore(int score)
	{
		if (ScoreText != null && LastScore != score)
		{
			LastScore = score;
			ScoreText.SetText(score.ToString(), true);
		}
		RefreshScoreBg(score <= 0 || LastBust == true);
	}

	private void RefreshScoreBg(bool isZeroScore)
	{
		if (ScoreBgSprite != null && LastZeroScoreBg != isZeroScore)
		{
			DartsAimPresentationRuntimeConfig dartsAimPresentationRuntimeConfig = DartsModel.Instance?.RuntimeConfig?.AimPresentation;
			if (dartsAimPresentationRuntimeConfig != null)
			{
				LastZeroScoreBg = isZeroScore;
				SetSpriteByPath(isZeroScore ? dartsAimPresentationRuntimeConfig.DartGameScoreFrameRedPath : dartsAimPresentationRuntimeConfig.DartGameScoreFrameYellowPath, ScoreBgSprite, setSize: false);
			}
		}
	}

	private void SetScorePanelVisible(bool visible)
	{
		if (visible)
		{
			SetGradePanelVisible(visible: false);
		}
		if (ScorePanelItem != null && LastScorePanelVisible != visible)
		{
			LastScorePanelVisible = visible;
			ScorePanelItem.SetUIActive(visible);
			if (visible)
			{
				ScorePanelItem.SetAlpha(1f);
			}
		}
	}

	private void SetGradePanelVisible(bool visible)
	{
		if (visible)
		{
			SetScorePanelVisible(visible: false);
		}
		if (GradePanelItem != null && LastGradePanelVisible != visible)
		{
			LastGradePanelVisible = visible;
			GradePanelItem.SetUIActive(visible);
		}
	}

	private void SetEmptyPanelVisible(bool visible)
	{
		if (EmptyPanelItem != null && LastEmptyPanelVisible != visible)
		{
			LastEmptyPanelVisible = visible;
			EmptyPanelItem.SetUIActive(visible);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayResultInternal_003Ed__85))]
	private UniTask PlayResultInternal(EDartsThrowGrade grade, DartsPresentationTask task, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayResultInternal_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.grade = grade;
		obj.task = task;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayResultInternal_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelActivePlayback()
	{
		PlaybackGeneration++;
		ActivePlaybackTask?.Cancel();
		ActivePlaybackTask = null;
	}

	[AsyncStateMachine(typeof(_003CWatchPlaybackCompletion_003Ed__87))]
	private UniTask WatchPlaybackCompletion(DartsPresentationTask task, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchPlaybackCompletion_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchPlaybackCompletion_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static string GetGradeSequence(EDartsThrowGrade grade)
	{
		return grade switch
		{
			EDartsThrowGrade.Good => "Good", 
			EDartsThrowGrade.Perfect => "Perfect", 
			_ => "Miss", 
		};
	}

	private void ApplyGradeImages(EDartsThrowGrade grade)
	{
		DartsAimPresentationRuntimeConfig dartsAimPresentationRuntimeConfig = DartsModel.Instance?.RuntimeConfig?.AimPresentation;
		if (dartsAimPresentationRuntimeConfig != null)
		{
			bool flag = grade == EDartsThrowGrade.Good;
			bool flag2 = grade == EDartsThrowGrade.Perfect;
			DartsAimPanel dartsAimPanel = this;
			string path;
			if (flag2)
			{
				path = dartsAimPresentationRuntimeConfig.QteScalePerfectPath;
			}
			else
			{
				path = (flag ? dartsAimPresentationRuntimeConfig.QteScaleGoodPath : dartsAimPresentationRuntimeConfig.QteScaleBadPath);
			}
			dartsAimPanel.SetTextureByPath(path, GetTexture(6));
			DartsAimPanel dartsAimPanel2 = this;
			string path2;
			if (flag2)
			{
				path2 = dartsAimPresentationRuntimeConfig.QteBackgroundPerfectPath;
			}
			else
			{
				path2 = (flag ? dartsAimPresentationRuntimeConfig.QteBackgroundGoodPath : dartsAimPresentationRuntimeConfig.QteBackgroundBadPath);
			}
			dartsAimPanel2.SetSpriteByPath(path2, GetSprite(13), setSize: false);
		}
	}

	private void RefreshQteRangeStyle()
	{
		if (!QteRangeInitialized)
		{
			DartsModel instance = DartsModel.Instance;
			DartsRuntimeConfig dartsRuntimeConfig = instance?.RuntimeConfig;
			if (instance != null && dartsRuntimeConfig != null && dartsRuntimeConfig.ResolvedDartsById.TryGetValue(instance.MatchState.SelectedDartId, out var value))
			{
				SetQteRangeFill(EComponent.BarGood, value.GoodWindowRatio);
				SetQteRangeFill(EComponent.BarPerfect, value.PerfectWindowRatio);
				SetQteRangeFill(EComponent.PerfectLight, value.PerfectWindowRatio);
				QteRangeInitialized = true;
			}
		}
	}

	private void SetQteRangeFill(EComponent component, float windowRatio)
	{
		UUITexture texture = GetTexture((int)component);
		if (texture != null)
		{
			float num = 130f * Math.Clamp(windowRatio, 0f, 1f);
			texture.SetFillAmount(num / 360f);
			QteRangeRotation.Yaw = (0f - num) * 0.5f;
			((UUIItem)texture).SetUIRelativeRotation(ref QteRangeRotation);
		}
	}

	public DartsAimPanel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
	}
}
