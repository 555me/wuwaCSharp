using System;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.VisualNovel;

public interface IVisualNovelView
{
	bool IsTyping { get; }

	VisualNovelTransform CgTransform { get; }

	event System.Action? ContinueRequested;

	event Action<int>? ChoiceSelected;

	event System.Action? AutoPlayRequested;

	event System.Action? FastForwardStarted;

	event System.Action? FastForwardEnded;

	event System.Action? UltraFastForwardRequested;

	void SetAvatarConfig(int speakerId, IVisualNovelRoleConfig roleConfig);

	UniTask PrepareAsync(VisualNovelItem item);

	UniTask ShowTextAsync(VisualNovelItem item, EVisualNovelPlaybackMode playbackMode);

	UniTask ApplyCgAsync(IVisualNovelCgBase cgConfig);

	UniTask PlayCgMoveAsync(VisualNovelCgMoveParameters parameters);

	void SetCgTransform(VisualNovelTransform transform);

	UniTask PlayScreenEffectAsync(string path, bool persistent);

	UniTask StopScreenEffectAsync(string path);

	void CompleteScreenEffect(string path);

	UniTask PlayCustomScreenEffectAsync(EVisualNovelScreenEffectCustomType effectType);

	void CompleteCustomScreenEffect(EVisualNovelScreenEffectCustomType effectType);

	void ClearScreenEffects();

	UniTask ShowChoicesAsync(VisualNovelChoiceData choiceData);

	bool ShowCharacterIntroduction(int characterId);

	void HideCharacterIntroduction();

	void CompleteTyping();

	void SetPlaybackRate(float playbackRate);

	void SetPaused(bool paused);

	void HideChoices();

	void SetDialogueVisible(bool visible);

	void SetAutoButtonVisible(bool visible);

	void SetReviewButtonVisible(bool visible);

	void SetMenuButtonVisible(bool visible);

	void SetAccelerateButtonVisible(bool visible);

	void SetHideUiButtonVisible(bool visible);

	void SetUltraFastForwardButtonVisible(bool visible);

	void SetPlaybackMode(EVisualNovelPlaybackMode playbackMode);

	void SetInputLocked(bool locked);
}
