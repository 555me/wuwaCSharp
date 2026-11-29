using UnrealEngine;

public class EffectModelInfo : IAudioInfo
{
	public EffectModelAudio? Model;

	public bool Start { get; set; }

	public EffectModelInfo(EffectModelAudio model)
	{
		Model = model;
		Start = false;
	}

	public string? GetName()
	{
		EffectModelAudio? model = Model;
		if (model == null)
		{
			return null;
		}
		return ((UnrealUObject)model).GetName();
	}

	public string? GetAudioEvent()
	{
		EffectModelAudio? model = Model;
		if (model == null)
		{
			return null;
		}
		UAkAudioEvent audioEvent = ((UEffectModelAudio)model).AudioEvent;
		if (audioEvent == null)
		{
			return null;
		}
		return ((UnrealUObject)audioEvent).GetName();
	}

	public bool IsValid()
	{
		EffectModelAudio? model = Model;
		if (model == null)
		{
			return false;
		}
		return ((UnrealObject)model).IsValid();
	}

	public bool IsAudioEventValid()
	{
		EffectModelAudio? model = Model;
		bool? flag;
		if (model == null)
		{
			flag = null;
		}
		else
		{
			UAkAudioEvent audioEvent = ((UEffectModelAudio)model).AudioEvent;
			flag = ((audioEvent != null) ? new bool?(((UnrealObject)audioEvent).IsValid()) : ((bool?)null));
		}
		bool? flag2 = flag;
		return flag2 == true;
	}

	public object GetCompare()
	{
		return Model;
	}
}
