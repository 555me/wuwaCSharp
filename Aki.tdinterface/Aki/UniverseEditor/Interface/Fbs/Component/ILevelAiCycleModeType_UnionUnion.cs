using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAiCycleModeType_UnionUnion
{
	public ILevelAiCycleModeType_Union Type { get; set; }

	public object Value { get; set; }

	public ILevelAiCycleModeType_UnionUnion()
	{
		Type = ILevelAiCycleModeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelAiCycleModeTypeT AsILevelAiCycleModeType()
	{
		return As<ILevelAiCycleModeTypeT>();
	}

	public static ILevelAiCycleModeType_UnionUnion FromILevelAiCycleModeType(ILevelAiCycleModeTypeT _ilevelaicyclemodetype)
	{
		return new ILevelAiCycleModeType_UnionUnion
		{
			Type = ILevelAiCycleModeType_Union.ILevelAiCycleModeType,
			Value = _ilevelaicyclemodetype
		};
	}

	public ILevelAiCycleLooplyT AsILevelAiCycleLooply()
	{
		return As<ILevelAiCycleLooplyT>();
	}

	public static ILevelAiCycleModeType_UnionUnion FromILevelAiCycleLooply(ILevelAiCycleLooplyT _ilevelaicyclelooply)
	{
		return new ILevelAiCycleModeType_UnionUnion
		{
			Type = ILevelAiCycleModeType_Union.ILevelAiCycleLooply,
			Value = _ilevelaicyclelooply
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILevelAiCycleModeType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILevelAiCycleModeType_Union.ILevelAiCycleModeType => ILevelAiCycleModeType.Pack(builder, _o.AsILevelAiCycleModeType()).Value, 
			ILevelAiCycleModeType_Union.ILevelAiCycleLooply => ILevelAiCycleLooply.Pack(builder, _o.AsILevelAiCycleLooply()).Value, 
			_ => 0, 
		};
	}
}
