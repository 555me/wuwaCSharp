using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TRecallDataUnion
{
	public TRecallData Type { get; set; }

	public object Value { get; set; }

	public TRecallDataUnion()
	{
		Type = TRecallData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelPlayRecallDataT AsILevelPlayRecallData()
	{
		return As<ILevelPlayRecallDataT>();
	}

	public static TRecallDataUnion FromILevelPlayRecallData(ILevelPlayRecallDataT _ilevelplayrecalldata)
	{
		return new TRecallDataUnion
		{
			Type = TRecallData.ILevelPlayRecallData,
			Value = _ilevelplayrecalldata
		};
	}

	public IQuestRecallDataT AsIQuestRecallData()
	{
		return As<IQuestRecallDataT>();
	}

	public static TRecallDataUnion FromIQuestRecallData(IQuestRecallDataT _iquestrecalldata)
	{
		return new TRecallDataUnion
		{
			Type = TRecallData.IQuestRecallData,
			Value = _iquestrecalldata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRecallDataUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRecallData.ILevelPlayRecallData => ILevelPlayRecallData.Pack(builder, _o.AsILevelPlayRecallData()).Value, 
			TRecallData.IQuestRecallData => IQuestRecallData.Pack(builder, _o.AsIQuestRecallData()).Value, 
			_ => 0, 
		};
	}
}
