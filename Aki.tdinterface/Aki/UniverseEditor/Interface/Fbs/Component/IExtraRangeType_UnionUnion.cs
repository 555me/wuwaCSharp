using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExtraRangeType_UnionUnion
{
	public IExtraRangeType_Union Type { get; set; }

	public object Value { get; set; }

	public IExtraRangeType_UnionUnion()
	{
		Type = IExtraRangeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExtraRangeTypeT AsIExtraRangeType()
	{
		return As<IExtraRangeTypeT>();
	}

	public static IExtraRangeType_UnionUnion FromIExtraRangeType(IExtraRangeTypeT _iextrarangetype)
	{
		return new IExtraRangeType_UnionUnion
		{
			Type = IExtraRangeType_Union.IExtraRangeType,
			Value = _iextrarangetype
		};
	}

	public ISunSpiritBlockExtraRangeT AsISunSpiritBlockExtraRange()
	{
		return As<ISunSpiritBlockExtraRangeT>();
	}

	public static IExtraRangeType_UnionUnion FromISunSpiritBlockExtraRange(ISunSpiritBlockExtraRangeT _isunspiritblockextrarange)
	{
		return new IExtraRangeType_UnionUnion
		{
			Type = IExtraRangeType_Union.ISunSpiritBlockExtraRange,
			Value = _isunspiritblockextrarange
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExtraRangeType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExtraRangeType_Union.IExtraRangeType => IExtraRangeType.Pack(builder, _o.AsIExtraRangeType()).Value, 
			IExtraRangeType_Union.ISunSpiritBlockExtraRange => ISunSpiritBlockExtraRange.Pack(builder, _o.AsISunSpiritBlockExtraRange()).Value, 
			_ => 0, 
		};
	}
}
