using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIntervalSplineSpawnAudioConfigBase_UnionUnion
{
	public IIntervalSplineSpawnAudioConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IIntervalSplineSpawnAudioConfigBase_UnionUnion()
	{
		Type = IIntervalSplineSpawnAudioConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IIntervalSplineSpawnAudioConfigBaseT AsIIntervalSplineSpawnAudioConfigBase()
	{
		return As<IIntervalSplineSpawnAudioConfigBaseT>();
	}

	public static IIntervalSplineSpawnAudioConfigBase_UnionUnion FromIIntervalSplineSpawnAudioConfigBase(IIntervalSplineSpawnAudioConfigBaseT _iintervalsplinespawnaudioconfigbase)
	{
		return new IIntervalSplineSpawnAudioConfigBase_UnionUnion
		{
			Type = IIntervalSplineSpawnAudioConfigBase_Union.IIntervalSplineSpawnAudioConfigBase,
			Value = _iintervalsplinespawnaudioconfigbase
		};
	}

	public IIntervalSplineSpawnAllActorAudioT AsIIntervalSplineSpawnAllActorAudio()
	{
		return As<IIntervalSplineSpawnAllActorAudioT>();
	}

	public static IIntervalSplineSpawnAudioConfigBase_UnionUnion FromIIntervalSplineSpawnAllActorAudio(IIntervalSplineSpawnAllActorAudioT _iintervalsplinespawnallactoraudio)
	{
		return new IIntervalSplineSpawnAudioConfigBase_UnionUnion
		{
			Type = IIntervalSplineSpawnAudioConfigBase_Union.IIntervalSplineSpawnAllActorAudio,
			Value = _iintervalsplinespawnallactoraudio
		};
	}

	public static int Pack(FlatBufferBuilder builder, IIntervalSplineSpawnAudioConfigBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IIntervalSplineSpawnAudioConfigBase_Union.IIntervalSplineSpawnAudioConfigBase => IIntervalSplineSpawnAudioConfigBase.Pack(builder, _o.AsIIntervalSplineSpawnAudioConfigBase()).Value, 
			IIntervalSplineSpawnAudioConfigBase_Union.IIntervalSplineSpawnAllActorAudio => IIntervalSplineSpawnAllActorAudio.Pack(builder, _o.AsIIntervalSplineSpawnAllActorAudio()).Value, 
			_ => 0, 
		};
	}
}
