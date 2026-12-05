using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Dialogue;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelContext
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureResumedAsync_003Ed__207 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelContext _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelContext visualNovelContext = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visualNovelContext.WaitUntilResumedAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureResumedAsync_003Ed__207>(ref val2, ref this);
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
				if (visualNovelContext.IsStopped || !visualNovelContext.IsReady)
				{
					throw new OperationCanceledException();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitUntilAutoAdvanceResumedAsync_003Ed__208 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelContext _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelContext visualNovelContext = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num != 1)
					{
						goto IL_00e2;
					}
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00db;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0075;
				IL_00db:
				val.GetResult();
				goto IL_00e2;
				IL_00e2:
				UniTask val2;
				if (!visualNovelContext.IsStopped && (visualNovelContext.IsPaused || visualNovelContext.IsAutoAdvanceMuted))
				{
					val2 = visualNovelContext.WaitUntilResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitUntilAutoAdvanceResumedAsync_003Ed__208>(ref val, ref this);
						return;
					}
					goto IL_0075;
				}
				goto end_IL_000e;
				IL_0075:
				val.GetResult();
				UniTaskCompletionSource autoAdvanceResumePromise = visualNovelContext.AutoAdvanceResumePromise;
				if (autoAdvanceResumePromise != null)
				{
					val2 = autoAdvanceResumePromise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitUntilAutoAdvanceResumedAsync_003Ed__208>(ref val, ref this);
						return;
					}
					goto IL_00db;
				}
				goto IL_00e2;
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
	private struct _003CWaitUntilResumedAsync_003Ed__206 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelContext _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelContext visualNovelContext = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (visualNovelContext.IsPaused && !visualNovelContext.IsStopped && visualNovelContext.ResumePromise != null)
				{
					UniTask task = visualNovelContext.ResumePromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitUntilResumedAsync_003Ed__206>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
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

	private readonly List<VisualNovelItem> ItemList = new List<VisualNovelItem>();

	private readonly Dictionary<DialogueItem, VisualNovelItem> ItemByDialogueItem = new Dictionary<DialogueItem, VisualNovelItem>();

	private UniTaskCompletionSource? ResumePromise;

	private UniTaskCompletionSource? AutoAdvanceResumePromise;

	private readonly CancellationTokenSource StopSource = new CancellationTokenSource();

	public DialogueScript Script { get; }

	public IReadOnlyList<VisualNovelItem> Items => ItemList;

	public VisualNovelActionCenter ActionCenter { get; init; } = new VisualNovelActionCenter();

	public VisualNovelConfigCenter ConfigCenter { get; }

	public VisualNovelAssetCache Assets { get; }

	public VisualNovelAudio Audio { get; }

	public VisualNovelEffects Effects { get; }

	public VisualNovelReadRecord ReadRecord { get; } = new VisualNovelReadRecord();

	public Action<int>? SyncReadRecord { get; init; }

	public VisualNovelPlayer Player { get; private set; }

	public VisualNovelScene Scene { get; private set; }

	public IVisualNovelView View { get; private set; }

	public bool IsReady { get; private set; }

	public bool IsPrepared { get; internal set; }

	public bool IsStopped { get; private set; }

	public bool IsPaused { get; private set; }

	public bool IsAutoAdvanceMuted { get; private set; }

	public bool IsInputLocked { get; private set; }

	public bool AreCharactersTemporarilyHidden { get; internal set; }

	public EVisualNovelPlaybackMode PlaybackMode { get; private set; }

	public float PlaybackRate { get; private set; } = 1f;

	public float AutoAdvanceDelay { get; init; } = 1f;

	public float NoVoiceEndWaitTime { get; init; } = 3f;

	public float CharacterEnterDuration { get; init; } = 0.5f;

	public float CharacterExitDuration { get; init; } = 0.5f;

	public float BlackScreenDuration { get; init; } = 1f;

	public float CharacterIntroductionDuration { get; init; } = 5f;

	public float FastForwardRate { get; init; } = 2f;

	public float ReadFastForwardRate { get; init; } = 10f;

	public float UltraFastForwardRate { get; init; } = 10f;

	public bool RemainLastMovieView { get; init; }

	public bool IsMovieViewRemained { get; internal set; }

	public bool FastForwardEnabled { get; }

	public VisualNovelDate Date { get; private set; }

	public int BackgroundId { get; private set; }

	public bool DateVisible { get; internal set; } = true;

	public bool DialogueVisible { get; internal set; }

	public bool AutoButtonVisible { get; internal set; }

	public bool ReviewButtonVisible { get; internal set; }

	public bool MenuButtonVisible { get; internal set; }

	public bool AccelerateButtonVisible { get; internal set; }

	public bool HideUiButtonVisible { get; internal set; }

	public bool UltraFastForwardButtonVisible { get; internal set; }

	public int CurrentSpeakerId { get; private set; }

	public int CurrentAvgTalkerId { get; private set; }

	public VisualNovelItem? CurrentItem { get; internal set; }

	public VisualNovelItem? NextItem { get; internal set; }

	internal CancellationToken StopToken => StopSource.Token;

	internal event Action<EVisualNovelPlaybackMode>? PlaybackModeChanged;

	internal event System.Action? AutoAdvanceMutedChanged;

	public VisualNovelContext(DialogueScript script, VisualNovelDate date, int backgroundId, VisualNovelConfigCenter? configCenter = null)
	{
		Script = script;
		foreach (DialogueItem item in script.GetItems())
		{
			VisualNovelItem visualNovelItem = VisualNovelItem.Create(item);
			if (visualNovelItem != null)
			{
				int? plotKeyId = visualNovelItem.PlotKeyId;
				visualNovelItem.ReadPlotKeyId = ((plotKeyId.HasValue && plotKeyId.GetValueOrDefault() > 0) ? visualNovelItem.PlotKeyId : ((int?)null));
				ItemList.Add(visualNovelItem);
				ItemByDialogueItem.Add(item, visualNovelItem);
			}
		}
		InitializeReadPlotKeys();
		ConfigCenter = configCenter ?? new VisualNovelConfigCenter();
		Assets = new VisualNovelAssetCache(ConfigCenter);
		Audio = new VisualNovelAudio(Assets);
		Effects = new VisualNovelEffects(this, "VisualNovel");
		Date = date;
		BackgroundId = backgroundId;
		SetPlotMode? plotMode = script.GetPlotMode();
		IVisualNovelConfig val = ((plotMode != null) ? plotMode.VisualNovelConfig : null);
		FastForwardEnabled = val != null && val.EnableFastForward == true;
		AccelerateButtonVisible = (MenuButtonVisible = (ReviewButtonVisible = (AutoButtonVisible = val == null || val.HideControlUi != true))) && FastForwardEnabled;
		HideUiButtonVisible = true;
		UltraFastForwardButtonVisible = true;
	}

	private void InitializeReadPlotKeys()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Invalid comparison between Unknown and I4
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Invalid comparison between Unknown and I4
		Dictionary<int, int> readKeyUses = new Dictionary<int, int>();
		foreach (VisualNovelItem item5 in ItemList)
		{
			CountReadKey(item5.PlotKeyId);
			foreach (VisualNovelOption option in item5.Options)
			{
				CountReadKey(option.PlotOptionId);
			}
		}
		foreach (ActionInfo playbackAction in Script.GetPlaybackActions())
		{
			ActionParams val = playbackAction.Params;
			ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			IReadOnlyList<DialogueItem> items = Script.GetItems(val2);
			Dictionary<int, DialogueItem> itemById = new Dictionary<int, DialogueItem>();
			Dictionary<DialogueItem, DialogueItem?> predecessors = new Dictionary<DialogueItem, DialogueItem>();
			Dictionary<DialogueItem, int> incomingEdges = new Dictionary<DialogueItem, int>();
			Dictionary<DialogueItem, DialogueItem> dictionary = new Dictionary<DialogueItem, DialogueItem>();
			HashSet<DialogueItem> hashSet = new HashSet<DialogueItem>();
			foreach (DialogueItem item6 in items)
			{
				itemById.TryAdd(item6.Id, item6);
				VisualNovelItem item = GetItem(item6);
				if (item == null)
				{
					continue;
				}
				foreach (IVisualNovelPerformanceBase startPerformance in item.StartPerformances)
				{
					if (startPerformance != null && (int)startPerformance.Type == 15)
					{
						hashSet.Add(item6);
					}
				}
				foreach (IVisualNovelPerformanceBase endPerformance in item.EndPerformances)
				{
					if (endPerformance != null && (int)endPerformance.Type == 15)
					{
						hashSet.Add(item6);
					}
				}
			}
			for (int i = 0; i < items.Count; i++)
			{
				DialogueItem dialogueItem = items[i];
				DialogueItem dialogueItem2 = ((i + 1 < items.Count) ? items[i + 1] : null);
				dictionary.Add(dialogueItem, dialogueItem2);
				if (dialogueItem.Options.Count == 0)
				{
					AddPredecessor(dialogueItem, dialogueItem.Jump, dialogueItem2);
					continue;
				}
				foreach (DialogueOption option2 in dialogueItem.Options)
				{
					AddPredecessor(dialogueItem, option2.Jump ?? dialogueItem.Jump, dialogueItem2);
				}
			}
			foreach (DialogueItem item7 in items)
			{
				VisualNovelItem item2 = GetItem(item7);
				if (item2 == null)
				{
					continue;
				}
				int? plotKeyId = item2.PlotKeyId;
				if (!plotKeyId.HasValue || plotKeyId.GetValueOrDefault() <= 0)
				{
					continue;
				}
				DialogueItem dialogueItem3 = item7;
				HashSet<DialogueItem> hashSet2 = new HashSet<DialogueItem>();
				DialogueItem value;
				while (hashSet2.Add(dialogueItem3) && !hashSet.Contains(dialogueItem3) && predecessors.TryGetValue(dialogueItem3, out value) && value != null)
				{
					VisualNovelItem item3 = GetItem(value);
					if (item3 == null)
					{
						break;
					}
					plotKeyId = item3.PlotKeyId;
					if ((plotKeyId.HasValue && plotKeyId.GetValueOrDefault() > 0) || value.Options.Count > 0 || hashSet.Contains(value))
					{
						break;
					}
					item3.ReadPlotKeyId = item2.PlotKeyId;
					dialogueItem3 = value;
				}
			}
			foreach (DialogueItem item8 in items)
			{
				if (GetItem(item8) == null || hashSet.Contains(item8))
				{
					continue;
				}
				foreach (DialogueOption option3 in item8.Options)
				{
					ITalkOptionParamType typeParams = option3.Config.TypeParams;
					ITalkOptionVisualNovel val3 = (ITalkOptionVisualNovel)(object)((typeParams is ITalkOptionVisualNovel) ? typeParams : null);
					int? readPlotKeyId = ((val3 != null) ? val3.PlotOptionId : ((int?)null));
					if (!readPlotKeyId.HasValue || readPlotKeyId.GetValueOrDefault() <= 0 || readKeyUses.GetValueOrDefault(readPlotKeyId.Value, 0) != 1)
					{
						continue;
					}
					bool flag = false;
					foreach (IVisualNovelPerformanceBase item9 in ((val3 != null) ? val3.OptionPerformances : null) ?? new List<IVisualNovelPerformanceBase>())
					{
						if (item9 != null && (int)item9.Type == 15)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
					DialogueItem dialogueItem4 = GetTarget(option3.Jump ?? item8.Jump, dictionary[item8]);
					DialogueItem dialogueItem5 = item8;
					HashSet<DialogueItem> hashSet3 = new HashSet<DialogueItem>();
					List<VisualNovelItem> list = new List<VisualNovelItem>();
					while (dialogueItem4 != null)
					{
						if (!hashSet3.Add(dialogueItem4))
						{
							list.Clear();
							break;
						}
						if (incomingEdges.GetValueOrDefault(dialogueItem4, 0) != 1 || !predecessors.TryGetValue(dialogueItem4, out DialogueItem value2) || value2 != dialogueItem5)
						{
							break;
						}
						VisualNovelItem item4 = GetItem(dialogueItem4);
						if (item4 == null)
						{
							break;
						}
						int? plotKeyId = item4.ReadPlotKeyId;
						if ((plotKeyId.HasValue && plotKeyId.GetValueOrDefault() > 0) || dialogueItem4.Options.Count > 0 || hashSet.Contains(dialogueItem4))
						{
							break;
						}
						list.Add(item4);
						DialogueItem dialogueItem6 = GetTarget(dialogueItem4.Jump, dictionary[dialogueItem4]);
						if (dialogueItem6 == null)
						{
							DialogueJump? jump = dialogueItem4.Jump;
							if (jump.HasValue && !jump.GetValueOrDefault().EndsDialogue)
							{
								list.Clear();
								break;
							}
						}
						dialogueItem5 = dialogueItem4;
						dialogueItem4 = dialogueItem6;
					}
					foreach (VisualNovelItem item10 in list)
					{
						item10.ReadPlotKeyId = readPlotKeyId;
					}
				}
			}
			void AddPredecessor(DialogueItem source, DialogueJump? jump2, DialogueItem? next)
			{
				DialogueItem dialogueItem7 = GetTarget(jump2, next);
				if (dialogueItem7 != null)
				{
					incomingEdges[dialogueItem7] = incomingEdges.GetValueOrDefault(dialogueItem7, 0) + 1;
					if (!predecessors.TryGetValue(dialogueItem7, out DialogueItem value3))
					{
						predecessors.Add(dialogueItem7, source);
					}
					else if (value3 != source)
					{
						predecessors[dialogueItem7] = null;
					}
				}
			}
			DialogueItem? GetTarget(DialogueJump? dialogueJump, DialogueItem? next)
			{
				if (!dialogueJump.HasValue || !dialogueJump.GetValueOrDefault().EndsDialogue)
				{
					if (!dialogueJump.HasValue)
					{
						return next;
					}
					return itemById.GetValueOrDefault(dialogueJump.Value.TargetId);
				}
				return null;
			}
		}
		void CountReadKey(int? plotId)
		{
			if (plotId.HasValue && plotId.GetValueOrDefault() > 0)
			{
				readKeyUses[plotId.Value] = readKeyUses.GetValueOrDefault(plotId.Value, 0) + 1;
			}
		}
	}

	internal void BindPlayer(VisualNovelPlayer player)
	{
		Player = player;
	}

	public void SetSceneAndView(VisualNovelScene scene, IVisualNovelView view)
	{
		Scene = scene;
		View = view;
		IsReady = true;
		scene.GetBackground()?.SetPlaybackRate(PlaybackRate);
		scene.GetBackground()?.SetPaused(IsPaused);
		Effects.SetPlaybackRate(PlaybackRate);
		Effects.SetPaused(IsPaused);
	}

	public void ClearSceneAndView()
	{
		if (IsReady)
		{
			View.ClearScreenEffects();
		}
		Scene = null;
		View = null;
		IsReady = false;
		AreCharactersTemporarilyHidden = false;
	}

	internal void SetCurrentSpeaker(int speakerId)
	{
		CurrentSpeakerId = speakerId;
		CurrentAvgTalkerId = ((speakerId > 0) ? ConfigCenter.GetAvgTalkerId(speakerId) : 0);
	}

	internal void SetDate(VisualNovelDate date)
	{
		Date = date;
	}

	internal void SetBackground(int backgroundId)
	{
		BackgroundId = backgroundId;
	}

	internal void SetPlaybackMode(EVisualNovelPlaybackMode playbackMode)
	{
		PlaybackMode = playbackMode;
		PlaybackModeChanged?.Invoke(playbackMode);
	}

	internal void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		Audio.SetPlaybackRate(PlaybackRate);
	}

	internal void SetInputLocked(bool locked)
	{
		IsInputLocked = locked;
	}

	internal void SetAutoAdvanceMuted(bool muted)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		if (!IsStopped && IsAutoAdvanceMuted != muted)
		{
			IsAutoAdvanceMuted = muted;
			if (muted)
			{
				AutoAdvanceResumePromise = new UniTaskCompletionSource();
			}
			AutoAdvanceMutedChanged?.Invoke();
			if (!muted)
			{
				CompleteAutoAdvanceResumePromise();
			}
		}
	}

	internal bool Pause()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if (IsStopped || IsPaused)
		{
			return false;
		}
		IsPaused = true;
		ResumePromise = new UniTaskCompletionSource();
		Audio.SetPaused(paused: true);
		return true;
	}

	internal bool Resume()
	{
		if (!IsPaused)
		{
			return false;
		}
		IsPaused = false;
		Audio.SetPaused(paused: false);
		CompleteResumePromise();
		return true;
	}

	[AsyncStateMachine(typeof(_003CWaitUntilResumedAsync_003Ed__206))]
	internal UniTask WaitUntilResumedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitUntilResumedAsync_003Ed__206 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitUntilResumedAsync_003Ed__206>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureResumedAsync_003Ed__207))]
	internal UniTask EnsureResumedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureResumedAsync_003Ed__207 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureResumedAsync_003Ed__207>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitUntilAutoAdvanceResumedAsync_003Ed__208))]
	internal UniTask WaitUntilAutoAdvanceResumedAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitUntilAutoAdvanceResumedAsync_003Ed__208 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitUntilAutoAdvanceResumedAsync_003Ed__208>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void Stop()
	{
		IsStopped = true;
		IsPaused = false;
		IsAutoAdvanceMuted = false;
		Audio.SetPaused(paused: true);
		CompleteResumePromise();
		CompleteAutoAdvanceResumePromise();
		Assets.Clear();
	}

	internal void CancelExecutingActions()
	{
		StopSource.Cancel();
	}

	internal void Dispose()
	{
		PlaybackModeChanged = null;
		AutoAdvanceMutedChanged = null;
		Audio.Dispose();
		Effects.Destroy();
		Assets.Clear();
	}

	public void Jump(int talkId)
	{
		VisualNovelItem visualNovelItem = (Script.TryGetItem(talkId, out DialogueItem item) ? GetItem(item) : null);
		if (visualNovelItem == null)
		{
			Player.Fail($"找不到可播放的目标 TalkItem: {talkId}");
		}
		else
		{
			NextItem = visualNovelItem;
		}
	}

	internal VisualNovelItem? GetItem(DialogueItem item)
	{
		return ItemByDialogueItem.GetValueOrDefault(item);
	}

	public VisualNovelItem? GetFirstItem()
	{
		foreach (ActionInfo playbackAction in Script.GetPlaybackActions())
		{
			ActionParams val = playbackAction.Params;
			ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
			if (val2 != null)
			{
				IReadOnlyList<DialogueItem> items = Script.GetItems(val2);
				if (items.Count > 0)
				{
					return GetItem(items[0]);
				}
				continue;
			}
			ActionParams val3 = playbackAction.Params;
			PlayMovie val4 = (PlayMovie)(object)((val3 is PlayMovie) ? val3 : null);
			if (val4 != null && !string.IsNullOrEmpty(val4.VideoName))
			{
				return null;
			}
		}
		return null;
	}

	private void CompleteResumePromise()
	{
		UniTaskCompletionSource? resumePromise = ResumePromise;
		ResumePromise = null;
		if (resumePromise != null)
		{
			resumePromise.TrySetResult();
		}
	}

	private void CompleteAutoAdvanceResumePromise()
	{
		UniTaskCompletionSource? autoAdvanceResumePromise = AutoAdvanceResumePromise;
		AutoAdvanceResumePromise = null;
		if (autoAdvanceResumePromise != null)
		{
			autoAdvanceResumePromise.TrySetResult();
		}
	}
}
