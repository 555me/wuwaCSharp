using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMotorRadioDisableRangeUnion
{
	public TMotorRadioDisableRange Type { get; set; }

	public object Value { get; set; }

	public TMotorRadioDisableRangeUnion()
	{
		Type = TMotorRadioDisableRange.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorRadioDisableByAbsoluteRangeT AsIMotorRadioDisableByAbsoluteRange()
	{
		return As<IMotorRadioDisableByAbsoluteRangeT>();
	}

	public static TMotorRadioDisableRangeUnion FromIMotorRadioDisableByAbsoluteRange(IMotorRadioDisableByAbsoluteRangeT _imotorradiodisablebyabsoluterange)
	{
		return new TMotorRadioDisableRangeUnion
		{
			Type = TMotorRadioDisableRange.IMotorRadioDisableByAbsoluteRange,
			Value = _imotorradiodisablebyabsoluterange
		};
	}

	public IMotorRadioDisableByAreaIdT AsIMotorRadioDisableByAreaId()
	{
		return As<IMotorRadioDisableByAreaIdT>();
	}

	public static TMotorRadioDisableRangeUnion FromIMotorRadioDisableByAreaId(IMotorRadioDisableByAreaIdT _imotorradiodisablebyareaid)
	{
		return new TMotorRadioDisableRangeUnion
		{
			Type = TMotorRadioDisableRange.IMotorRadioDisableByAreaId,
			Value = _imotorradiodisablebyareaid
		};
	}

	public IMotorRadioDisableByRangeEntitiesT AsIMotorRadioDisableByRangeEntities()
	{
		return As<IMotorRadioDisableByRangeEntitiesT>();
	}

	public static TMotorRadioDisableRangeUnion FromIMotorRadioDisableByRangeEntities(IMotorRadioDisableByRangeEntitiesT _imotorradiodisablebyrangeentities)
	{
		return new TMotorRadioDisableRangeUnion
		{
			Type = TMotorRadioDisableRange.IMotorRadioDisableByRangeEntities,
			Value = _imotorradiodisablebyrangeentities
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMotorRadioDisableRangeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMotorRadioDisableRange.IMotorRadioDisableByAbsoluteRange => IMotorRadioDisableByAbsoluteRange.Pack(builder, _o.AsIMotorRadioDisableByAbsoluteRange()).Value, 
			TMotorRadioDisableRange.IMotorRadioDisableByAreaId => IMotorRadioDisableByAreaId.Pack(builder, _o.AsIMotorRadioDisableByAreaId()).Value, 
			TMotorRadioDisableRange.IMotorRadioDisableByRangeEntities => IMotorRadioDisableByRangeEntities.Pack(builder, _o.AsIMotorRadioDisableByRangeEntities()).Value, 
			_ => 0, 
		};
	}
}
