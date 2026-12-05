using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallData_UnionUnion
{
	public IRecallData_Union Type { get; set; }

	public object Value { get; set; }

	public IRecallData_UnionUnion()
	{
		Type = IRecallData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRecallDataT AsIRecallData()
	{
		return As<IRecallDataT>();
	}

	public static IRecallData_UnionUnion FromIRecallData(IRecallDataT _irecalldata)
	{
		return new IRecallData_UnionUnion
		{
			Type = IRecallData_Union.IRecallData,
			Value = _irecalldata
		};
	}

	public IQuestRecallDataT AsIQuestRecallData()
	{
		return As<IQuestRecallDataT>();
	}

	public static IRecallData_UnionUnion FromIQuestRecallData(IQuestRecallDataT _iquestrecalldata)
	{
		return new IRecallData_UnionUnion
		{
			Type = IRecallData_Union.IQuestRecallData,
			Value = _iquestrecalldata
		};
	}

	public ILevelPlayRecallDataT AsILevelPlayRecallData()
	{
		return As<ILevelPlayRecallDataT>();
	}

	public static IRecallData_UnionUnion FromILevelPlayRecallData(ILevelPlayRecallDataT _ilevelplayrecalldata)
	{
		return new IRecallData_UnionUnion
		{
			Type = IRecallData_Union.ILevelPlayRecallData,
			Value = _ilevelplayrecalldata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRecallData_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRecallData_Union.IRecallData => IRecallData.Pack(builder, _o.AsIRecallData()).Value, 
			IRecallData_Union.IQuestRecallData => IQuestRecallData.Pack(builder, _o.AsIQuestRecallData()).Value, 
			IRecallData_Union.ILevelPlayRecallData => ILevelPlayRecallData.Pack(builder, _o.AsILevelPlayRecallData()).Value, 
			_ => 0, 
		};
	}
}
