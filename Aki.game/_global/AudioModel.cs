using System;
using AkiClient.Game.Aki.Audio;
using UnrealEngine;

public class AudioModel : ModelBase
{
	private PriorityQueue<AudioBox>? AmbientAudioQueue;

	private PriorityQueue<AudioBox>? BGMAudioQueue;

	private AActor? SpectrumActor;

	private static AudioModel? _Instance;

	public static AudioModel Instance => _Instance;

	public AActor GetSpectrumActor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (SpectrumActor == null)
		{
			SpectrumActor = ActorSystem.Instance.Get(BP_Wwise_AudioSpectrum_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		}
		return SpectrumActor;
	}

	public void DestroySpectrumActor()
	{
		if (SpectrumActor != null)
		{
			ActorSystem.Instance.Put("AudioModel.DestroySpectrumActor", SpectrumActor, (TClearFunction)null);
			SpectrumActor = null;
		}
	}

	protected override bool OnInit()
	{
		AmbientAudioQueue = new PriorityQueue<AudioBox>((Comparison<AudioBox>)AudioBox.Compare);
		BGMAudioQueue = new PriorityQueue<AudioBox>((Comparison<AudioBox>)AudioBox.Compare);
		return true;
	}

	protected override bool OnClear()
	{
		AmbientAudioQueue = null;
		BGMAudioQueue = null;
		return true;
	}

	public AudioBox? UpdateAudioBoxQueue(AudioBox item, EAudioUpdateType type)
	{
		AudioBox audioBox = null;
		PriorityQueue<AudioBox> val = null;
		switch (item.BoxType)
		{
		case EAudioBoxType.AMB:
			if (AmbientAudioQueue != null && !AmbientAudioQueue.Empty)
			{
				audioBox = AmbientAudioQueue.Top;
			}
			val = AmbientAudioQueue;
			break;
		case EAudioBoxType.BGM:
			if (BGMAudioQueue != null && !BGMAudioQueue.Empty)
			{
				audioBox = BGMAudioQueue.Top;
			}
			val = BGMAudioQueue;
			break;
		default:
			return null;
		}
		bool flag = audioBox == item;
		switch (type)
		{
		case EAudioUpdateType.Enter:
			val.Push(item);
			if (val.Top == item)
			{
				return val.Top;
			}
			break;
		case EAudioUpdateType.Leave:
			val.Remove(item);
			if (flag && !val.Empty)
			{
				return val.Top;
			}
			break;
		case EAudioUpdateType.StateUpdate:
			if (flag)
			{
				return val.Top;
			}
			break;
		default:
			return null;
		}
		return null;
	}

	public static AudioModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AudioModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AudioModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
