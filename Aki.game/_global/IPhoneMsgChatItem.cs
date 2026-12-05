using System;
using Cysharp.Threading.Tasks;

public interface IPhoneMsgChatItem
{
	UniTask PlayVoicePlayingAnimationAsync();

	UniTask ShowVoiceTextPanel(Action? afterShow = null);

	void SkipVoicePlayingAnimation();

	void StopVoicePlayingAnimation();
}
