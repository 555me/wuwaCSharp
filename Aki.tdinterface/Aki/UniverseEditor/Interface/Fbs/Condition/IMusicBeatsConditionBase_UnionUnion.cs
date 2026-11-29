using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IMusicBeatsConditionBase_UnionUnion
{
	public IMusicBeatsConditionBase_Union Type { get; set; }

	public object Value { get; set; }

	public IMusicBeatsConditionBase_UnionUnion()
	{
		Type = IMusicBeatsConditionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMusicBeatsConditionBaseT AsIMusicBeatsConditionBase()
	{
		return As<IMusicBeatsConditionBaseT>();
	}

	public static IMusicBeatsConditionBase_UnionUnion FromIMusicBeatsConditionBase(IMusicBeatsConditionBaseT _imusicbeatsconditionbase)
	{
		return new IMusicBeatsConditionBase_UnionUnion
		{
			Type = IMusicBeatsConditionBase_Union.IMusicBeatsConditionBase,
			Value = _imusicbeatsconditionbase
		};
	}

	public ICheckHcMusicBeatsT AsICheckHcMusicBeats()
	{
		return As<ICheckHcMusicBeatsT>();
	}

	public static IMusicBeatsConditionBase_UnionUnion FromICheckHcMusicBeats(ICheckHcMusicBeatsT _icheckhcmusicbeats)
	{
		return new IMusicBeatsConditionBase_UnionUnion
		{
			Type = IMusicBeatsConditionBase_Union.ICheckHcMusicBeats,
			Value = _icheckhcmusicbeats
		};
	}

	public ICheckFlForestMusicBeatsT AsICheckFlForestMusicBeats()
	{
		return As<ICheckFlForestMusicBeatsT>();
	}

	public static IMusicBeatsConditionBase_UnionUnion FromICheckFlForestMusicBeats(ICheckFlForestMusicBeatsT _icheckflforestmusicbeats)
	{
		return new IMusicBeatsConditionBase_UnionUnion
		{
			Type = IMusicBeatsConditionBase_Union.ICheckFlForestMusicBeats,
			Value = _icheckflforestmusicbeats
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMusicBeatsConditionBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMusicBeatsConditionBase_Union.IMusicBeatsConditionBase => IMusicBeatsConditionBase.Pack(builder, _o.AsIMusicBeatsConditionBase()).Value, 
			IMusicBeatsConditionBase_Union.ICheckHcMusicBeats => ICheckHcMusicBeats.Pack(builder, _o.AsICheckHcMusicBeats()).Value, 
			IMusicBeatsConditionBase_Union.ICheckFlForestMusicBeats => ICheckFlForestMusicBeats.Pack(builder, _o.AsICheckFlForestMusicBeats()).Value, 
			_ => 0, 
		};
	}
}
