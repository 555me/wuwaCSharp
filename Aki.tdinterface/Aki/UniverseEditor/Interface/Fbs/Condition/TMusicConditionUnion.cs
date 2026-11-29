using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TMusicConditionUnion
{
	public TMusicCondition Type { get; set; }

	public object Value { get; set; }

	public TMusicConditionUnion()
	{
		Type = TMusicCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckFlForestMusicBeatsT AsICheckFlForestMusicBeats()
	{
		return As<ICheckFlForestMusicBeatsT>();
	}

	public static TMusicConditionUnion FromICheckFlForestMusicBeats(ICheckFlForestMusicBeatsT _icheckflforestmusicbeats)
	{
		return new TMusicConditionUnion
		{
			Type = TMusicCondition.ICheckFlForestMusicBeats,
			Value = _icheckflforestmusicbeats
		};
	}

	public ICheckHcMusicBeatsT AsICheckHcMusicBeats()
	{
		return As<ICheckHcMusicBeatsT>();
	}

	public static TMusicConditionUnion FromICheckHcMusicBeats(ICheckHcMusicBeatsT _icheckhcmusicbeats)
	{
		return new TMusicConditionUnion
		{
			Type = TMusicCondition.ICheckHcMusicBeats,
			Value = _icheckhcmusicbeats
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMusicConditionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMusicCondition.ICheckFlForestMusicBeats => ICheckFlForestMusicBeats.Pack(builder, _o.AsICheckFlForestMusicBeats()).Value, 
			TMusicCondition.ICheckHcMusicBeats => ICheckHcMusicBeats.Pack(builder, _o.AsICheckHcMusicBeats()).Value, 
			_ => 0, 
		};
	}
}
