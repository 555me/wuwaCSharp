using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelCharacterDialogueItem : UiPanelBase
{
	private static class EComponents
	{
		public const int CharacterSpineItem = 0;

		public const int SpeakerNameText = 1;

		public const int DialogueScrollView = 2;

		public const int DialogueText = 3;
	}

	private struct AvatarState
	{
		public int AnimationId;

		public bool Hidden;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelCharacterDialogueItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelCharacterDialogueItem solarSchoolVisualNovelCharacterDialogueItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)solarSchoolVisualNovelCharacterDialogueItem.GetItem(0)).GetOwner();
					solarSchoolVisualNovelCharacterDialogueItem.CharacterSpineItem = new SolarSchoolCharacterSpineItem();
					UniTask val = solarSchoolVisualNovelCharacterDialogueItem.CharacterSpineItem.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				solarSchoolVisualNovelCharacterDialogueItem.CharacterSpineItem.Character?.SetBlinkEnabled(enabled: true);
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
	private struct _003CRefreshAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelCharacterDialogueItem _003C_003E4__this;

		public string speakerName;

		public int speakerId;

		public VisualNovelAudioEvent voice;

		private AvatarState _003Cavatar_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelCharacterDialogueItem solarSchoolVisualNovelCharacterDialogueItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolVisualNovelCharacterDialogueItem.GetText(1).SetText(speakerName, true);
					solarSchoolVisualNovelCharacterDialogueItem.GetText(3).SetText(string.Empty, true);
					solarSchoolVisualNovelCharacterDialogueItem.SetUiActive(visibility: true);
					int key = solarSchoolVisualNovelCharacterDialogueItem.AssetCache?.ConfigCenter.GetAvgTalkerId(speakerId) ?? 0;
					_003Cavatar_003E5__2 = solarSchoolVisualNovelCharacterDialogueItem.AvatarStates.GetValueOrDefault(key, default);
					UniTask val = solarSchoolVisualNovelCharacterDialogueItem.ShowCharacterSpineAsync(speakerId, _003Cavatar_003E5__2.AnimationId, _003Cavatar_003E5__2.Hidden);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__16>(ref val2, ref this);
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
				if (!_003Cavatar_003E5__2.Hidden && voice != null)
				{
					solarSchoolVisualNovelCharacterDialogueItem.CharacterSpineItem?.Character?.SetVoice(voice);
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
	private struct _003CShowCharacterSpineAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelCharacterDialogueItem _003C_003E4__this;

		public bool hideAvatar;

		public int speakerId;

		public int animationId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelCharacterDialogueItem solarSchoolVisualNovelCharacterDialogueItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				}
				VisualNovelSpineCharacter visualNovelSpineCharacter = solarSchoolVisualNovelCharacterDialogueItem.CharacterSpineItem?.Character;
				UniTask val2;
				if (visualNovelSpineCharacter != null)
				{
					if (hideAvatar)
					{
						val2 = visualNovelSpineCharacter.HideAsync(0f);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCharacterSpineAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0098;
					}
					if (visualNovelSpineCharacter.CharacterId == speakerId)
					{
						goto IL_00fc;
					}
					if (visualNovelSpineCharacter.Load(speakerId))
					{
						VisualNovelTransform characterHeadIconTransform = solarSchoolVisualNovelCharacterDialogueItem.AssetCache.ConfigCenter.GetCharacterHeadIconTransform(speakerId);
						visualNovelSpineCharacter.ApplyHeadIconTransform(characterHeadIconTransform);
						goto IL_00fc;
					}
				}
				goto end_IL_000e;
				IL_00fc:
				visualNovelSpineCharacter.ApplyAnimation(animationId);
				visualNovelSpineCharacter.SetSpeaking(speaking: true);
				visualNovelSpineCharacter.SetTemporarilyHidden(hidden: false);
				val2 = visualNovelSpineCharacter.ShowAsync(0f);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCharacterSpineAsync_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_0170;
				IL_0170:
				val.GetResult();
				goto end_IL_000e;
				IL_0098:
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

	private readonly Dictionary<int, AvatarState> AvatarStates = new Dictionary<int, AvatarState>();

	private readonly PlotTextScrollComponent TextScroll = new PlotTextScrollComponent();

	private SolarSchoolCharacterSpineItem? CharacterSpineItem;

	private VisualNovelAssetCache? AssetCache;

	private VisualNovelTextPlayer? TextPlayer;

	public bool IsTyping => TextPlayer?.IsTyping ?? false;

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
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIText text = GetText(3);
		TextScroll.Init(new PlotTextScrollComponentContext
		{
			TextComponent = text,
			TextScrollView = GetScrollView(2)
		});
		TextScroll.EnableManualScroll(OnTextClicked);
		TextPlayer = new VisualNovelTextPlayer(text, TextScroll);
		HideDialogue();
	}

	protected override void OnBeforeDestroy()
	{
		ContinueRequested = null;
		TextPlayer?.Destroy();
		TextPlayer = null;
		TextScroll.Clear();
		CharacterSpineItem?.Character?.Reset();
		CharacterSpineItem = null;
		AvatarStates.Clear();
		AssetCache = null;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__16))]
	public UniTask RefreshAsync(int speakerId, string speakerName, VisualNovelAudioEvent? voice)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.speakerId = speakerId;
		obj.speakerName = speakerName;
		obj.voice = voice;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask ShowTextAsync(string content, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return TextPlayer.PlayAsync(content, playbackMode);
	}

	public void CompleteTyping()
	{
		TextPlayer?.CompleteTyping();
	}

	public void SetPlaybackRate(float playbackRate)
	{
		TextPlayer?.SetPlaybackRate(playbackRate);
		CharacterSpineItem?.Character?.SetPlaybackRate(playbackRate);
	}

	public void SetPaused(bool paused)
	{
		TextPlayer?.SetPaused(paused);
		CharacterSpineItem?.Character?.SetPaused(paused);
	}

	public void SetAssetCache(VisualNovelAssetCache assetCache)
	{
		if (AssetCache != assetCache)
		{
			AvatarStates.Clear();
			CharacterSpineItem?.Character?.Reset();
			AssetCache = assetCache;
		}
		CharacterSpineItem?.SetAssetCache(assetCache);
	}

	public void SetAvatarConfig(int speakerId, IVisualNovelRoleConfig roleConfig)
	{
		if (!roleConfig.Expression.HasValue && !roleConfig.HideAvatar.HasValue)
		{
			return;
		}
		int num = AssetCache?.ConfigCenter.GetAvgTalkerId(speakerId) ?? 0;
		if (num != 0)
		{
			AvatarState valueOrDefault = AvatarStates.GetValueOrDefault(num, default);
			if (roleConfig.Expression.HasValue)
			{
				valueOrDefault.AnimationId = roleConfig.Expression.Value;
			}
			if (roleConfig.HideAvatar.HasValue)
			{
				valueOrDefault.Hidden = roleConfig.HideAvatar.Value;
			}
			AvatarStates[num] = valueOrDefault;
		}
	}

	public void HideDialogue()
	{
		CharacterSpineItem?.Character?.SetTemporarilyHidden(hidden: true);
		SetUiActive(visibility: false);
	}

	[AsyncStateMachine(typeof(_003CShowCharacterSpineAsync_003Ed__24))]
	private UniTask ShowCharacterSpineAsync(int speakerId, int animationId, bool hideAvatar)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCharacterSpineAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.speakerId = speakerId;
		obj.animationId = animationId;
		obj.hideAvatar = hideAvatar;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCharacterSpineAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTextClicked()
	{
		ContinueRequested?.Invoke();
	}
}
