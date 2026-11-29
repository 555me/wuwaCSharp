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
		EmptyScoreSprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAnimateTotalAsync_003Ed__17 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAnimateTotalAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003CClearEntriesAndAnimateZeroAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScorePanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScorePanel diceGameScorePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameScorePanel.Layout.RefreshByData(Array.Empty<DiceGameBattleScoreEntryData>());
					UniTask val = diceGameScorePanel.AnimateTotalAsync(0, 500, cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CClearEntriesAndAnimateZeroAsync_003Ed__15>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameScorePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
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
					diceGameScorePanel.Position = diceGameScorePanel.RootItem.GetAnchorOffset();
					diceGameScorePanel.AnimationPlayer = new LevelSequencePlayer(diceGameScorePanel.RootItem);
					diceGameScorePanel.RefreshTotalDisplay();
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
	private struct _003CPlayCloseAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public DiceGameScorePanel _003C_003E4__this;

		public float playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameScorePanel diceGameScorePanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					diceGameScorePanel.Shown = false;
					if (diceGameScorePanel.AnimationPlayer.IsPlayingSequence("Start"))
					{
						diceGameScorePanel.AnimationPlayer.StopSequenceByKey("Start");
					}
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__16>(ref val2, ref this);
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

	private GenericLayout<DiceGameBattleScoreEntryPanel, DiceGameBattleScoreEntryData>? Layout;

	private LevelSequencePlayer? AnimationPlayer;

	private int Total;

	private int Target;

	private int ScoreAnimVersion;

	private bool Destroyed;

	private bool Shown;

	private FVector2D Position;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void SetVisible(bool visible)
	{
		if (!visible)
		{
			Shown = false;
			LevelSequencePlayer? animationPlayer = AnimationPlayer;
			if (animationPlayer != null && animationPlayer.IsPlayingSequence("Start"))
			{
				AnimationPlayer.StopSequenceByKey("Start");
			}
			LevelSequencePlayer? animationPlayer2 = AnimationPlayer;
			if (animationPlayer2 != null && animationPlayer2.IsPlayingSequence("Close"))
			{
				AnimationPlayer.StopSequenceByKey("Close");
			}
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		if (!Shown)
		{
			if (AnimationPlayer.IsPlayingSequence("Close"))
			{
				AnimationPlayer.StopSequenceByKey("Close");
			}
			Shown = true;
			AnimationPlayer.PlayLevelSequenceByName("Start", blockClick: false, DiceGameMatchModel.Instance.PlaybackSpeed);
			RefreshTotalDisplay();
		}
	}

	internal void RefreshDisplay(int total, IReadOnlyList<DiceGameBattleScoreEntryData>? entries, bool self)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Target != total)
		{
			UniTaskExtensions.Forget(AnimateTotalAsync(total, 240));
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
		Layout.RefreshByData(list);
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

	[AsyncStateMachine(typeof(_003CClearEntriesAndAnimateZeroAsync_003Ed__15))]
	internal UniTask ClearEntriesAndAnimateZeroAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClearEntriesAndAnimateZeroAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearEntriesAndAnimateZeroAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__16))]
	internal UniTask PlayCloseAsync(CancellationToken cancellationToken, float playRate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAnimateTotalAsync_003Ed__17))]
	internal UniTask AnimateTotalAsync(int total, int duration, CancellationToken cancellationToken = default(CancellationToken))
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CAnimateTotalAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.total = total;
		obj.duration = duration;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAnimateTotalAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTotalDisplay()
	{
		UUIArtText? artText = GetArtText(0);
		artText.SetText(Total.ToString());
		((UUIItem)artText).SetUIActive(Total != 0);
		((UUIItem)GetSprite(3)).SetUIActive(Total == 0);
	}

	internal void SetRolling(bool rolling)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = RootItem;
		if (rootItem != null)
		{
			float num = ((!rolling) ? 0f : 70f);
			rootItem.SetAnchorOffset(new FVector2D(Position.X, Position.Y - num));
		}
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
		ScoreAnimVersion++;
		AnimationPlayer?.Clear();
		AnimationPlayer = null;
	}
}
