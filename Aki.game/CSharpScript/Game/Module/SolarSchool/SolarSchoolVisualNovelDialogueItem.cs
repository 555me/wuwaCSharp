using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelDialogueItem : UiPanelBase
{
	private static class EComponents
	{
		public const int CharacterDialogueItem = 0;

		public const int NarrationDialogueItem = 1;

		public const int NextButton = 2;

		public const int ContentItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelDialogueItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelDialogueItem solarSchoolVisualNovelDialogueItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolVisualNovelDialogueItem.SequencePlayer = new LevelSequencePlayer(solarSchoolVisualNovelDialogueItem.RootItem);
					solarSchoolVisualNovelDialogueItem.SequencePlayer.BindSequenceStartEvent(solarSchoolVisualNovelDialogueItem.OnSequenceStarted);
					solarSchoolVisualNovelDialogueItem.CharacterDialogueItem = new SolarSchoolVisualNovelCharacterDialogueItem();
					solarSchoolVisualNovelDialogueItem.NarrationDialogueItem = new SolarSchoolVisualNovelNarrationDialogueItem();
					AActor owner = ((UActorComponent)solarSchoolVisualNovelDialogueItem.GetItem(0)).GetOwner();
					AActor owner2 = ((UActorComponent)solarSchoolVisualNovelDialogueItem.GetItem(1)).GetOwner();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						solarSchoolVisualNovelDialogueItem.CharacterDialogueItem.CreateByActorAsync(owner),
						solarSchoolVisualNovelDialogueItem.NarrationDialogueItem.CreateByActorAsync(owner2)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				solarSchoolVisualNovelDialogueItem.CharacterDialogueItem.ContinueRequested += solarSchoolVisualNovelDialogueItem.OnNextButtonClicked;
				solarSchoolVisualNovelDialogueItem.NarrationDialogueItem.ContinueRequested += solarSchoolVisualNovelDialogueItem.OnNextButtonClicked;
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
	private struct _003CShowDialogueAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelDialogueItem _003C_003E4__this;

		public int speakerId;

		public EVisualNovelPlaybackMode playbackMode;

		public string speakerName;

		public VisualNovelAudioEvent voice;

		public string content;

		private SolarSchoolVisualNovelCharacterDialogueItem _003CcharacterDialogue_003E5__2;

		private SolarSchoolVisualNovelNarrationDialogueItem _003CnarrationDialogue_003E5__3;

		private int _003Cversion_003E5__4;

		private bool _003CspeakerChanged_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelDialogueItem solarSchoolVisualNovelDialogueItem = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_008f;
				}
				_003CcharacterDialogue_003E5__2 = solarSchoolVisualNovelDialogueItem.CharacterDialogueItem;
				_003CnarrationDialogue_003E5__3 = solarSchoolVisualNovelDialogueItem.NarrationDialogueItem;
				if (_003CcharacterDialogue_003E5__2 != null && _003CnarrationDialogue_003E5__3 != null)
				{
					_003Cversion_003E5__4 = ++solarSchoolVisualNovelDialogueItem.DialogueVersion;
					_003CspeakerChanged_003E5__5 = solarSchoolVisualNovelDialogueItem.HasDialogue && solarSchoolVisualNovelDialogueItem.CurrentSpeakerId != speakerId;
					solarSchoolVisualNovelDialogueItem.CompleteTextImmediately = playbackMode == EVisualNovelPlaybackMode.Skip;
					solarSchoolVisualNovelDialogueItem.IsShowingText = true;
					goto IL_008f;
				}
				goto end_IL_000e;
				IL_008f:
				try
				{
					UniTask val2;
					Awaiter val;
					EVisualNovelPlaybackMode eVisualNovelPlaybackMode;
					UniTask val3;
					UniTask val4;
					switch (num)
					{
					default:
						if (_003CspeakerChanged_003E5__5)
						{
							val2 = solarSchoolVisualNovelDialogueItem.PlaySequenceAsync("Talk_Close");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDialogueAsync_003Ed__35>(ref val, ref this);
								return;
							}
							goto IL_0109;
						}
						goto IL_0110;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0109;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bf;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01bf:
						val.GetResult();
						if (_003Cversion_003E5__4 == solarSchoolVisualNovelDialogueItem.DialogueVersion)
						{
							goto IL_01d9;
						}
						goto end_IL_008f;
						IL_01d9:
						solarSchoolVisualNovelDialogueItem.CurrentSpeakerId = speakerId;
						solarSchoolVisualNovelDialogueItem.HasDialogue = true;
						eVisualNovelPlaybackMode = (solarSchoolVisualNovelDialogueItem.CompleteTextImmediately ? EVisualNovelPlaybackMode.Skip : playbackMode);
						val3 = ((speakerId == 0) ? _003CnarrationDialogue_003E5__3.ShowDialogueAsync(content, eVisualNovelPlaybackMode) : _003CcharacterDialogue_003E5__2.ShowTextAsync(content, eVisualNovelPlaybackMode));
						val4 = (_003CspeakerChanged_003E5__5 ? solarSchoolVisualNovelDialogueItem.PlaySequenceAsync("Talk_Start") : UniTask.CompletedTask);
						val2 = UniTask.WhenAll(new UniTask[2] { val3, val4 });
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDialogueAsync_003Ed__35>(ref val, ref this);
							return;
						}
						break;
						IL_0109:
						val.GetResult();
						goto IL_0110;
						IL_0110:
						if (_003Cversion_003E5__4 == solarSchoolVisualNovelDialogueItem.DialogueVersion)
						{
							solarSchoolVisualNovelDialogueItem.SetUiActive(visibility: true);
							if (speakerId == 0)
							{
								_003CcharacterDialogue_003E5__2.HideDialogue();
								goto IL_01d9;
							}
							_003CnarrationDialogue_003E5__3.HideDialogue();
							val2 = _003CcharacterDialogue_003E5__2.RefreshAsync(speakerId, speakerName, voice);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDialogueAsync_003Ed__35>(ref val, ref this);
								return;
							}
							goto IL_01bf;
						}
						goto end_IL_008f;
					}
					val.GetResult();
					end_IL_008f:;
				}
				finally
				{
					if (num < 0 && _003Cversion_003E5__4 == solarSchoolVisualNovelDialogueItem.DialogueVersion)
					{
						solarSchoolVisualNovelDialogueItem.IsShowingText = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcharacterDialogue_003E5__2 = null;
				_003CnarrationDialogue_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcharacterDialogue_003E5__2 = null;
			_003CnarrationDialogue_003E5__3 = null;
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

	private const string START_SEQUENCE = "Talk_Start";

	private const string CLOSE_SEQUENCE = "Talk_Close";

	private SolarSchoolVisualNovelCharacterDialogueItem? CharacterDialogueItem;

	private SolarSchoolVisualNovelNarrationDialogueItem? NarrationDialogueItem;

	private LevelSequencePlayer SequencePlayer;

	private float PlaybackRate = 1f;

	private int CurrentSpeakerId;

	private int DialogueVersion;

	private bool HasDialogue;

	private bool IsShowingText;

	private bool CompleteTextImmediately;

	private bool IsPaused;

	public bool IsTyping
	{
		get
		{
			if (!IsShowingText)
			{
				SolarSchoolVisualNovelCharacterDialogueItem? characterDialogueItem = CharacterDialogueItem;
				if (characterDialogueItem == null || !characterDialogueItem.IsTyping)
				{
					return NarrationDialogueItem?.IsTyping ?? false;
				}
			}
			return true;
		}
	}

	public event Action? ContinueRequested;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnNextButtonClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetContentVisible(visible: true);
		HideDialogue();
	}

	protected override void OnBeforeDestroy()
	{
		DialogueVersion++;
		IsShowingText = false;
		SequencePlayer.Clear();
		ContinueRequested = null;
		CharacterDialogueItem = null;
		NarrationDialogueItem = null;
	}

	public UniTask ShowCharacterDialogueAsync(int speakerId, string speakerName, string content, EVisualNovelPlaybackMode playbackMode, VisualNovelAudioEvent? voice)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return ShowDialogueAsync(speakerId, speakerName, content, playbackMode, voice);
	}

	public UniTask ShowNarrationAsync(string content, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ShowDialogueAsync(0, string.Empty, content, playbackMode);
	}

	public void CompleteTyping()
	{
		CompleteTextImmediately = true;
		CharacterDialogueItem?.CompleteTyping();
		NarrationDialogueItem?.CompleteTyping();
		if (IsShowingText)
		{
			SequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		}
	}

	public void SetPlaybackRate(float playbackRate)
	{
		PlaybackRate = playbackRate;
		CharacterDialogueItem?.SetPlaybackRate(playbackRate);
		NarrationDialogueItem?.SetPlaybackRate(playbackRate);
		string currentSequence = SequencePlayer.GetCurrentSequence();
		if (currentSequence != null)
		{
			ApplySequencePlaybackRate(currentSequence);
		}
	}

	public void PlayStartSequence()
	{
		SequencePlayer.StopCurrentSequence();
		SequencePlayer.PlayLevelSequenceByName("Talk_Start", blockClick: false, PlaybackRate);
	}

	public UniTask PlayStartSequenceAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return PlaySequenceAsync("Talk_Start");
	}

	public UniTask PlayCloseSequenceAsync()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		DialogueVersion++;
		HasDialogue = false;
		IsShowingText = false;
		CompleteTyping();
		return PlaySequenceAsync("Talk_Close");
	}

	public void SetPaused(bool paused)
	{
		if (IsPaused != paused)
		{
			IsPaused = paused;
			CharacterDialogueItem?.SetPaused(paused);
			NarrationDialogueItem?.SetPaused(paused);
			if (paused)
			{
				SequencePlayer.PauseSequence();
			}
			else
			{
				SequencePlayer.ResumeSequence();
			}
		}
	}

	public void SetInputLocked(bool locked)
	{
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!locked);
		}
	}

	public void SetContentVisible(bool visible)
	{
		GetItem(3).SetUIActive(visible);
	}

	public void SetAssetCache(VisualNovelAssetCache assetCache)
	{
		CharacterDialogueItem?.SetAssetCache(assetCache);
	}

	public void SetAvatarConfig(int speakerId, IVisualNovelRoleConfig roleConfig)
	{
		CharacterDialogueItem?.SetAvatarConfig(speakerId, roleConfig);
	}

	public void HideDialogue()
	{
		DialogueVersion++;
		HasDialogue = false;
		CompleteTyping();
		IsShowingText = false;
		CharacterDialogueItem?.HideDialogue();
		NarrationDialogueItem?.HideDialogue();
		SetUiActive(visibility: false);
	}

	[AsyncStateMachine(typeof(_003CShowDialogueAsync_003Ed__35))]
	private UniTask ShowDialogueAsync(int speakerId, string speakerName, string content, EVisualNovelPlaybackMode playbackMode, VisualNovelAudioEvent? voice = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CShowDialogueAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.speakerId = speakerId;
		obj.speakerName = speakerName;
		obj.content = content;
		obj.playbackMode = playbackMode;
		obj.voice = voice;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowDialogueAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PlaySequenceAsync(string sequenceName)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer.StopCurrentSequence();
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		return SequencePlayer.PlaySequenceAsync(sequenceName, stopPromise, blockClick: false, playReverse: false, PlaybackRate);
	}

	private void OnSequenceStarted(string sequenceName)
	{
		ApplySequencePlaybackRate(sequenceName);
		if (IsShowingText && CompleteTextImmediately)
		{
			SequencePlayer.StopSequenceByKey(sequenceName, needEvent: true, toLastFrame: true);
		}
		else if (IsPaused)
		{
			SequencePlayer.PauseSequence();
		}
	}

	private void ApplySequencePlaybackRate(string sequenceName)
	{
		ALevelSequenceActor sequencePlayerByKey = RootActor.GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(PlaybackRate);
			}
		}
	}

	private void OnNextButtonClicked()
	{
		ContinueRequested?.Invoke();
	}
}
