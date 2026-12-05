using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioDisableRange_UnionUnion
{
	public IMotorRadioDisableRange_Union Type { get; set; }

	public object Value { get; set; }

	public IMotorRadioDisableRange_UnionUnion()
	{
		Type = IMotorRadioDisableRange_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorRadioDisableRangeT AsIMotorRadioDisableRange()
	{
		return As<IMotorRadioDisableRangeT>();
	}

	public static IMotorRadioDisableRange_UnionUnion FromIMotorRadioDisableRange(IMotorRadioDisableRangeT _imotorradiodisablerange)
	{
		return new IMotorRadioDisableRange_UnionUnion
		{
			Type = IMotorRadioDisableRange_Union.IMotorRadioDisableRange,
			Value = _imotorradiodisablerange
		};
	}

	public IMotorRadioDisableByAreaIdT AsIMotorRadioDisableByAreaId()
	{
		return As<IMotorRadioDisableByAreaIdT>();
	}

	public static IMotorRadioDisableRange_UnionUnion FromIMotorRadioDisableByAreaId(IMotorRadioDisableByAreaIdT _imotorradiodisablebyareaid)
	{
		return new IMotorRadioDisableRange_UnionUnion
		{
			Type = IMotorRadioDisableRange_Union.IMotorRadioDisableByAreaId,
			Value = _imotorradiodisablebyareaid
		};
	}

	public IMotorRadioDisableByAbsoluteRangeT AsIMotorRadioDisableByAbsoluteRange()
	{
		return As<IMotorRadioDisableByAbsoluteRangeT>();
	}

	public static IMotorRadioDisableRange_UnionUnion FromIMotorRadioDisableByAbsoluteRange(IMotorRadioDisableByAbsoluteRangeT _imotorradiodisablebyabsoluterange)
	{
		return new IMotorRadioDisableRange_UnionUnion
		{
			Type = IMotorRadioDisableRange_Union.IMotorRadioDisableByAbsoluteRange,
			Value = _imotorradiodisablebyabsoluterange
		};
	}

	public IMotorRadioDisableByRangeEntitiesT AsIMotorRadioDisableByRangeEntities()
	{
		return As<IMotorRadioDisableByRangeEntitiesT>();
	}

	public static IMotorRadioDisableRange_UnionUnion FromIMotorRadioDisableByRangeEntities(IMotorRadioDisableByRangeEntitiesT _imotorradiodisablebyrangeentities)
	{
		return new IMotorRadioDisableRange_UnionUnion
		{
			Type = IMotorRadioDisableRange_Union.IMotorRadioDisableByRangeEntities,
			Value = _imotorradiodisablebyrangeentities
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMotorRadioDisableRange_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMotorRadioDisableRange_Union.IMotorRadioDisableRange => IMotorRadioDisableRange.Pack(builder, _o.AsIMotorRadioDisableRange()).Value, 
			IMotorRadioDisableRange_Union.IMotorRadioDisableByAreaId => IMotorRadioDisableByAreaId.Pack(builder, _o.AsIMotorRadioDisableByAreaId()).Value, 
			IMotorRadioDisableRange_Union.IMotorRadioDisableByAbsoluteRange => IMotorRadioDisableByAbsoluteRange.Pack(builder, _o.AsIMotorRadioDisableByAbsoluteRange()).Value, 
			IMotorRadioDisableRange_Union.IMotorRadioDisableByRangeEntities => IMotorRadioDisableByRangeEntities.Pack(builder, _o.AsIMotorRadioDisableByRangeEntities()).Value, 
			_ => 0, 
		};
	}
}
