using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class CacheDialogueData
{
	public readonly bool Show;

	public readonly string DialogueId;

	public readonly float GuardTime;

	public readonly float AudioDelay;

	public readonly float AudioTransitionDuration;

	public readonly ELanguageAudio LanguageAudio;

	public readonly float AutoPlayDelay;

	public readonly TArray<int> UnisonIdList;

	public CacheDialogueData(bool show, string dialogueId, float guardTime, float audioDelay, float audioTransitionDuration, ELanguageAudio languageAudio, float autoPlayDelay, TArray<int> unisonIdList)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Show = show;
		DialogueId = dialogueId;
		GuardTime = guardTime;
		AudioDelay = audioDelay;
		AudioTransitionDuration = audioTransitionDuration;
		LanguageAudio = languageAudio;
		AutoPlayDelay = autoPlayDelay;
		UnisonIdList = unisonIdList;
	}
}
