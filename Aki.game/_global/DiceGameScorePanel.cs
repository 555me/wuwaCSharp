using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameScorePanel : UiPanelBase
{
	private enum EComponents
	{
		TotalScoreArtText,
		ScoreDetailLayout,
		ScoreDetailTemplate,
		EmptyScoreSprite,
		ScoreDetailScrollView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnimateTotalAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScorePanel _003C_003E4__this;

		public int total;

		public int duration;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScorePanel diceGameScorePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					DiceGameScorePanel diceGameScorePanel2 = _003C_003E4__this;
					int total = this.total;
					diceGameScorePanel.Target = total;
					int serial = ++diceGameScorePanel.ScoreAnimVersion;
					int from = diceGameScorePanel.Total;
					UniTask val = DiceGameUtil.PlayTweenAnimAsync(duration, () => !diceGameScorePanel2.Destroyed && serial == diceGameScorePanel2.ScoreAnimVersion, (float t) =>
					{
						diceGameScorePanel2.Total = (int)Math.Round((float)from + (float)(total - from) * t);
						diceGameScorePanel2.RefreshTotalDisplay();
					}, linear: false, null, cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnimateTotalAsync_003Ed__31>(ref val2, ref this);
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
	private struct _003CClearEntriesAndAnimateZeroAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScorePanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScorePanel diceGameScorePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameScorePanel.PendingScrollAlignFrames = 0;
					diceGameScorePanel.SetDetailScrollActive(active: false);
					diceGameScorePanel.Layout.RefreshByData(Array.Empty<DiceGameBattleScoreEntryData>(), diceGameScorePanel.RequestScrollAlign);
					UniTask val = diceGameScorePanel.AnimateTotalAsync(0, 500, cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearEntriesAndAnimateZeroAsync_003Ed__28>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScorePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScorePanel diceGameScorePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIMultiTemplateLayout multiTemplateLayout = diceGameScorePanel.GetMultiTemplateLayout(1);
					AUIBaseActor gridActor = (AUIBaseActor)((UActorComponent)diceGameScorePanel.GetItem(2)).GetOwner();
					diceGameScorePanel.Layout = new GenericLayout<DiceGameBattleScoreEntryPanel, DiceGameBattleScoreEntryData>((UUILayoutBase)(object)multiTemplateLayout, () => new DiceGameBattleScoreEntryPanel(), gridActor);
					diceGameScorePanel.ScoreScrollView = diceGameScorePanel.GetScrollViewWithScrollbar(4);
					diceGameScorePanel.ApplyScrollAnchorDirection();
					diceGameScorePanel.Layout.BindLateUpdate(diceGameScorePanel.OnLayoutLateUpdate);
					diceGameScorePanel.AnimationPlayer = new LevelSequencePlayer(diceGameScorePanel.RootItem);
					diceGameScorePanel.SetDetailScrollActive(active: false);
					diceGameScorePanel.RefreshTotalDisplay();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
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
	private struct _003CPlayCloseAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameScorePanel _003C_003E4__this;

		public float playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScorePanel diceGameScorePanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					diceGameScorePanel.Shown = false;
					diceGameScorePanel.Collapsed = false;
					diceGameScorePanel.PendingScrollAlignFrames = 0;
					diceGameScorePanel.StopPanelSequences();
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskExtensions.AttachExternalCancellation(diceGameScorePanel.AnimationPlayer.PlaySequenceAsync("Close", new CustomPromise<bool>(), blockClick: false, playReverse: false, playRate), cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__30>(ref val2, ref this);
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
					cancellationToken.ThrowIfCancellationRequested();
				}
				finally
				{
					if (num < 0 && cancellationToken.IsCancellationRequested && !diceGameScorePanel.Destroyed)
					{
						diceGameScorePanel.AnimationPlayer.StopSequenceByKey("Close");
					}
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

	private const string StartSequenceKey = "Start";

	private const string CloseSequenceKey = "Close";

	private const string CollapseSequenceKey = "Down";

	private const string ExpandSequenceKey = "Up";

	private readonly bool AnchorBottom;

	private GenericLayout<DiceGameBattleScoreEntryPanel, DiceGameBattleScoreEntryData>? Layout;

	private UUIScrollViewWithScrollbarComponent? ScoreScrollView;

	private LevelSequencePlayer? AnimationPlayer;

	private int Total;

	private int Target;

	private int ScoreAnimVersion;

	private int PendingScrollAlignFrames;

	private bool Destroyed;

	private bool Shown;

	private bool Collapsed;

	internal DiceGameScorePanel(bool anchorBottom = true)
	{
		AnchorBottom = anchorBottom;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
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

	private void SetDetailScrollActive(bool active)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scoreScrollView = ScoreScrollView;
		UUIItem val = ((scoreScrollView != null) ? ((ULGUIBehaviour)scoreScrollView).RootUIComp.Get() : null);
		if (val != null && ((UnrealObject)val).IsValid() && val.IsUIActiveSelf() != active)
		{
			val.SetUIActive(active);
		}
	}

	private void ApplyScrollAnchorDirection()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scoreScrollView = ScoreScrollView;
		object obj;
		if (scoreScrollView == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scoreScrollView).GetContent();
			obj = ((content != null) ? content.GetUIItem() : null);
		}
		UUIItem val = (UUIItem)obj;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			FVector2D pivot = val.GetPivot();
			float num = (AnchorBottom ? 0f : 1f);
			if (Math.Abs(pivot.Y - num) > 0.001f)
			{
				val.SetPivot(new FVector2D(pivot.X, num));
			}
		}
	}

	private void RequestScrollAlign()
	{
		if (!Destroyed && ScoreScrollView != null && ((UnrealObject)ScoreScrollView).IsValid())
		{
			PendingScrollAlignFrames = 2;
		}
	}

	private void OnLayoutLateUpdate(float _)
	{
		if (!Destroyed && PendingScrollAlignFrames > 0)
		{
			PendingScrollAlignFrames--;
			if (PendingScrollAlignFrames <= 0)
			{
				ApplyScrollPosition();
			}
		}
	}

	private void ApplyScrollPosition()
	{
		UUIScrollViewWithScrollbarComponent scoreScrollView = ScoreScrollView;
		if (!Destroyed && scoreScrollView != null && ((UnrealObject)scoreScrollView).IsValid())
		{
			ApplyScrollAnchorDirection();
			((UUIScrollViewComponent)scoreScrollView).StopMovement();
			scoreScrollView.ScrollToEnd();
			if (!AnchorBottom)
			{
				((UUIScrollViewComponent)scoreScrollView).SetScrollProgress(0f);
			}
		}
	}

	internal void SetVisible(bool visible)
	{
		if (!visible)
		{
			Shown = false;
			Collapsed = false;
			PendingScrollAlignFrames = 0;
			StopPanelSequences();
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		if (!Shown)
		{
			StopPanelSequences();
			Shown = true;
			Collapsed = false;
			AnimationPlayer.PlayLevelSequenceByName("Start", blockClick: false, DiceGameMatchModel.Instance.PlaybackSpeed);
			RefreshTotalDisplay();
			RequestScrollAlign();
		}
	}

	internal void RefreshDisplay(int total, IReadOnlyList<DiceGameBattleScoreEntryData>? entries, bool self)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (Target != total)
		{
			if (!Shown && total == 0)
			{
				ScoreAnimVersion++;
				Total = 0;
				Target = 0;
			}
			else
			{
				UniTaskExtensions.Forget(AnimateTotalAsync(total, 240));
			}
		}
		RefreshTotalDisplay();
		List<DiceGameBattleScoreEntryData> list = new List<DiceGameBattleScoreEntryData>();
		if (entries != null)
		{
			list.AddRange(entries);
		}
		if (!self)
		{
			list.Reverse();
		}
		SetDetailScrollActive(list.Count > 0);
		Layout.RefreshByData(list, RequestScrollAlign);
	}

	internal UUIItem? GetGuideScoreEntryListUiItem()
	{
		if (!Destroyed && Layout != null && !Layout.IsLock && Layout.GetDisplayGridNum() != 0)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null && rootItem.IsUIActiveInHierarchy())
			{
				UUIItem rootUiItem = Layout.GetRootUiItem();
				if (rootUiItem == null || !rootUiItem.IsUIActiveInHierarchy())
				{
					return null;
				}
				return rootUiItem;
			}
		}
		return null;
	}

	internal UUIItem GetScoreNumberItem()
	{
		return (UUIItem)(object)GetArtText(0);
	}

	[AsyncStateMachine(typeof(_003CClearEntriesAndAnimateZeroAsync_003Ed__28))]
	internal UniTask ClearEntriesAndAnimateZeroAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearEntriesAndAnimateZeroAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearEntriesAndAnimateZeroAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void ResetToZeroImmediate()
	{
		ScoreAnimVersion++;
		Total = 0;
		Target = 0;
		PendingScrollAlignFrames = 0;
		Shown = false;
		Collapsed = false;
		if (!Destroyed)
		{
			StopPanelSequences();
			SetDetailScrollActive(active: false);
			Layout?.RefreshByData(Array.Empty<DiceGameBattleScoreEntryData>());
			RefreshTotalDisplay();
			SetUiActive(visibility: false);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__30))]
	internal UniTask PlayCloseAsync(CancellationToken cancellationToken, float playRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAnimateTotalAsync_003Ed__31))]
	internal UniTask AnimateTotalAsync(int total, int duration, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAnimateTotalAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.total = total;
		obj.duration = duration;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnimateTotalAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTotalDisplay()
	{
		UUIArtText? artText = GetArtText(0);
		artText.SetText(Total.ToString());
		((UUIItem)artText).SetUIActive(Total != 0);
		((UUIItem)GetSprite(3)).SetUIActive(Total == 0);
	}

	internal void SetCollapsed(bool collapsed)
	{
		if (Destroyed || AnimationPlayer == null || RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			Collapsed = false;
		}
		else if (!Shown)
		{
			Collapsed = false;
		}
		else
		{
			if (Collapsed == collapsed)
			{
				return;
			}
			Collapsed = collapsed;
			float playbackSpeed = DiceGameMatchModel.Instance.PlaybackSpeed;
			if (collapsed)
			{
				if (AnimationPlayer.IsPlayingSequence("Start"))
				{
					AnimationPlayer.StopSequenceByKey("Start");
				}
				StopMatchingSequence("Up");
				PlayMatchingSequence("Down", playbackSpeed);
			}
			else
			{
				StopMatchingSequence("Down");
				PlayMatchingSequence("Up", playbackSpeed);
				RequestScrollAlign();
			}
		}
	}

	private void StopPanelSequences()
	{
		if (AnimationPlayer != null)
		{
			if (AnimationPlayer.IsPlayingSequence("Start"))
			{
				AnimationPlayer.StopSequenceByKey("Start");
			}
			if (AnimationPlayer.IsPlayingSequence("Close"))
			{
				AnimationPlayer.StopSequenceByKey("Close");
			}
			StopMatchingSequence("Down");
			StopMatchingSequence("Up");
		}
	}

	private void PlayMatchingSequence(string expectedKey, float playRate)
	{
		string text = ResolveSequenceKey(expectedKey);
		if (text != null && AnimationPlayer != null)
		{
			AnimationPlayer.PlayLevelSequenceByName(text, blockClick: false, playRate);
		}
	}

	private void StopMatchingSequence(string expectedKey)
	{
		string text = ResolveSequenceKey(expectedKey);
		if (text != null)
		{
			LevelSequencePlayer? animationPlayer = AnimationPlayer;
			if (animationPlayer != null && animationPlayer.IsPlayingSequence(text))
			{
				AnimationPlayer.StopSequenceByKey(text);
			}
		}
	}

	private string? ResolveSequenceKey(string expectedKey)
	{
		UUIItem? rootItem = RootItem;
		TMap<string, FSequenceInfo> val = ((rootItem != null) ? rootItem.LevelSequences : null);
		if (val == null)
		{
			return null;
		}
		if (val.Contains(expectedKey))
		{
			return expectedKey;
		}
		string text = expectedKey.ToLowerInvariant();
		if (val.Contains(text))
		{
			return text;
		}
		return null;
	}

	internal void SetLostStyle(bool lost)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UUIArtText artText = GetArtText(0);
		if (artText != null)
		{
			FColor color = ((!lost) ? new FColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue) : new FColor((byte)142, (byte)142, (byte)142, byte.MaxValue));
			((UUIItem)artText).SetColor(color);
		}
	}

	protected override void OnBeforeHide()
	{
		SetVisible(visible: false);
	}

	protected override void OnBeforeDestroy()
	{
		Destroyed = true;
		Shown = false;
		Collapsed = false;
		PendingScrollAlignFrames = 0;
		ScoreAnimVersion++;
		Layout?.UnBindLateUpdate();
		ScoreScrollView = null;
		AnimationPlayer?.Clear();
		AnimationPlayer = null;
	}
}
