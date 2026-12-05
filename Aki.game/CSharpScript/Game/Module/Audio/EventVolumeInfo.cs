using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

public class EventVolumeInfo
{
	public int Volume = -1;

	public int Handle;

	public string Event = "";

	public AActor? Owner;

	public EventVolumeInfo(int handle, string eventName, AActor owner)
	{
		Handle = handle;
		Event = eventName;
		Owner = owner;
	}

	public void OnChangeVolume(int volume, RoleVolumeInfo info)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		AActor? owner = Owner;
		if (owner != null && ((UnrealObject)owner).IsValid() && Volume != volume)
		{
			Volume = volume;
			AudioSystem.Instance.SetRtpcValue("role_skill_music_volume", (float)volume, (Nullable)new SetRtpcValueArgs
			{
				Actor = Owner,
				TransitionDuration = 2000,
				TransitionFadeCurve = (EAudioFadeCurve)5
			});
		}
	}
}
