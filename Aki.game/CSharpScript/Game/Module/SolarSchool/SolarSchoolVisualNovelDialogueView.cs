using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelDialogueView : UiViewBase, IVisualNovelView
{
	private static class EComponents
	{
		public const int DialogueItem = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelDialogueView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelDialogueView solarSchoolVisualNovelDialogueView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)solarSchoolVisualNovelDialogueView.GetItem(0)).GetOwner();
					solarSchoolVisualNovelDialogueView.DialogueItem = new SolarSchoolVisualNovelDialogueItem();
					solarSchoolVisualNovelDialogueView.DialogueItem.ContinueRequested += solarSchoolVisualNovelDialogueView.OnContinueRequested;
					UniTask val = solarSchoolVisualNovelDialogueView.DialogueItem.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelDialogueView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelDialogueView solarSchoolVisualNovelDialogueView = _003C_003E4__this;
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
						goto IL_010c;
					}
					solarSchoolVisualNovelDialogueView.Context?.Effects.Destroy();
					if (solarSchoolVisualNovelDialogueView.Scene == null)
					{
						goto IL_0099;
					}
					val2 = solarSchoolVisualNovelDialogueView.Scene.DestroyAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__33>(ref val, ref this);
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
				goto IL_0099;
				IL_0099:
				solarSchoolVisualNovelDialogueView.Context?.ClearSceneAndView();
				solarSchoolVisualNovelDialogueView.Scene = null;
				solarSchoolVisualNovelDialogueView.Context = null;
				val2 = ((UiViewBase)solarSchoolVisualNovelDialogueView).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_010c;
				IL_010c:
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
	private struct _003CShowTextAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelDialogueView _003C_003E4__this;

		public VisualNovelItem item;

		public EVisualNovelPlaybackMode playbackMode;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Invalid comparison between Unknown and I4
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelDialogueView solarSchoolVisualNovelDialogueView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0100;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				}
				if (solarSchoolVisualNovelDialogueView.DialogueItem != null)
				{
					string talkText = GetTalkText(item);
					UniTask val2;
					if ((int)item.Type == 13 && item.SpeakerId != 0)
					{
						string speakerName = GetSpeakerName(item.SpeakerId);
						VisualNovelAudioEvent voice = solarSchoolVisualNovelDialogueView.Context?.Audio.GetVoice(item.SpeakerId);
						val2 = solarSchoolVisualNovelDialogueView.DialogueItem.ShowCharacterDialogueAsync(item.SpeakerId, speakerName, talkText, playbackMode, voice);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_0100;
					}
					val2 = solarSchoolVisualNovelDialogueView.DialogueItem.ShowNarrationAsync(talkText, playbackMode);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0170;
				}
				goto end_IL_000e;
				IL_0170:
				val.GetResult();
				goto end_IL_000e;
				IL_0100:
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

	private const string INPUT_MASK_TAG = "VisualNovelUltraFastForward";

	private SolarSchoolVisualNovelDialogueItem? DialogueItem;

	private VisualNovelContext? Context;

	private VisualNovelScene? Scene;

	private bool IsInputLocked;

	public bool IsTyping => DialogueItem?.IsTyping ?? false;

	public VisualNovelTransform CgTransform => new VisualNovelTransform(0f, 0f, 1f);

	public event Action? ContinueRequested;

	public event Action<int>? ChoiceSelected;

	public event Action? AutoPlayRequested;

	public event Action? FastForwardStarted;

	public event Action? FastForwardEnded;

	public event Action? UltraFastForwardRequested;

	public SolarSchoolVisualNovelDialogueView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Context = OpenParam as VisualNovelContext;
		if (Context == null)
		{
			Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "轻量视觉小说对话界面缺少播放上下文", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Scene = new VisualNovelScene();
		Context.SetSceneAndView(Scene, this);
		DialogueItem.SetAssetCache(Context.Assets);
		SetDialogueVisible(Context.DialogueVisible);
		SetPlaybackRate(Context.PlaybackRate);
		SetPaused(Context.IsPaused);
		SetInputLocked(Context.IsInputLocked);
	}

	protected override void OnBeforeDestroy()
	{
		SetInputLocked(locked: false);
		Context?.Player.Stop();
		if (DialogueItem != null)
		{
			DialogueItem.ContinueRequested -= OnContinueRequested;
		}
		DialogueItem = null;
		ContinueRequested = null;
		ChoiceSelected = null;
		AutoPlayRequested = null;
		FastForwardStarted = null;
		FastForwardEnded = null;
		UltraFastForwardRequested = null;
		IsInputLocked = false;
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__33))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetAvatarConfig(int speakerId, IVisualNovelRoleConfig roleConfig)
	{
		DialogueItem?.SetAvatarConfig(speakerId, roleConfig);
	}

	public UniTask PrepareAsync(VisualNovelItem item)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	[AsyncStateMachine(typeof(_003CShowTextAsync_003Ed__36))]
	public UniTask ShowTextAsync(VisualNovelItem item, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTextAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTextAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UniTask ApplyCgAsync(IVisualNovelCgBase cgConfig)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask PlayCgMoveAsync(VisualNovelCgMoveParameters parameters)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void SetCgTransform(VisualNovelTransform transform)
	{
	}

	public UniTask PlayScreenEffectAsync(string path, bool persistent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask StopScreenEffectAsync(string path)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void CompleteScreenEffect(string path)
	{
	}

	public UniTask PlayCustomScreenEffectAsync(EVisualNovelScreenEffectCustomType effectType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void CompleteCustomScreenEffect(EVisualNovelScreenEffectCustomType effectType)
	{
	}

	public void ClearScreenEffects()
	{
	}

	public UniTask ShowChoicesAsync(VisualNovelChoiceData choiceData)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Error((ELogModule)356, (ELogAuthor)44, "轻量视觉小说对话界面不支持选项", default(ReadOnlySpan<(string, object)>));
		ChoiceSelected?.Invoke(-1);
		return UniTask.CompletedTask;
	}

	public bool ShowCharacterIntroduction(int characterId)
	{
		return false;
	}

	public void HideCharacterIntroduction()
	{
	}

	public void CompleteTyping()
	{
		DialogueItem?.CompleteTyping();
	}

	public void SetPlaybackRate(float playbackRate)
	{
		DialogueItem?.SetPlaybackRate(playbackRate);
	}

	public void SetPaused(bool paused)
	{
		DialogueItem?.SetPaused(paused);
	}

	public void HideChoices()
	{
	}

	public void SetDialogueVisible(bool visible)
	{
		DialogueItem?.SetUiActive(visible);
	}

	public void SetAutoButtonVisible(bool visible)
	{
	}

	public void SetReviewButtonVisible(bool visible)
	{
	}

	public void SetMenuButtonVisible(bool visible)
	{
	}

	public void SetAccelerateButtonVisible(bool visible)
	{
	}

	public void SetHideUiButtonVisible(bool visible)
	{
	}

	public void SetUltraFastForwardButtonVisible(bool visible)
	{
	}

	public void SetPlaybackMode(EVisualNovelPlaybackMode playbackMode)
	{
	}

	public void SetInputLocked(bool locked)
	{
		IsInputLocked = locked;
		UiLayer.Instance.SetShowMaskLayer("VisualNovelUltraFastForward", locked);
		DialogueItem?.SetInputLocked(locked);
	}

	private void OnContinueRequested()
	{
		if (!IsInputLocked)
		{
			ContinueRequested?.Invoke();
		}
	}

	private static string GetTalkText(VisualNovelItem item)
	{
		if (!string.IsNullOrEmpty(item.TextKey))
		{
			return PublicUtil.Instance.GetFlowConfigLocalText(item.TextKey) ?? item.TextKey;
		}
		if (!item.TextId.HasValue)
		{
			return string.Empty;
		}
		return $"[TextId: {item.TextId.Value}]";
	}

	private static string GetSpeakerName(int speakerId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpeakerById.GetConfig(speakerId, true);
		if (!config.HasValue)
		{
			return string.Empty;
		}
		PublicUtil instance = PublicUtil.Instance;
		Speaker value = config.Value;
		return instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id) ?? string.Empty;
	}
}
