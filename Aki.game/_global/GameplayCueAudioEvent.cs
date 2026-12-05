using System;
using UnrealEngine;

public class GameplayCueAudioEvent : GameplayCueBase
{
	private int EventHandle;

	protected override void OnCreate()
	{
		WorldEntity? entity = EntityHandle.Entity;
		CharacterAudioComponent characterAudioComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAudioComponent>() : null);
		if (characterAudioComponent != null && CueConfig.ParametersLength != 0)
		{
			EventHandle = AudioSystem.Instance.PostEvent(CueConfig.Parameters(0), characterAudioComponent.GetAkComponent(), (Nullable)null);
		}
	}

	protected override void OnDestroy()
	{
		if (EventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(EventHandle, (EAudioActionType)0, (Nullable)null);
		}
	}
}
