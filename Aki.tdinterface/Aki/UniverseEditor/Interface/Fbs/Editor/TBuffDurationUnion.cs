using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class TBuffDurationUnion
{
	public TBuffDuration Type { get; set; }

	public object Value { get; set; }

	public TBuffDurationUnion()
	{
		Type = TBuffDuration.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBuffDurationInstantT AsIBuffDurationInstant()
	{
		return As<IBuffDurationInstantT>();
	}

	public static TBuffDurationUnion FromIBuffDurationInstant(IBuffDurationInstantT _ibuffdurationinstant)
	{
		return new TBuffDurationUnion
		{
			Type = TBuffDuration.IBuffDurationInstant,
			Value = _ibuffdurationinstant
		};
	}

	public IBuffDurationPermanentT AsIBuffDurationPermanent()
	{
		return As<IBuffDurationPermanentT>();
	}

	public static TBuffDurationUnion FromIBuffDurationPermanent(IBuffDurationPermanentT _ibuffdurationpermanent)
	{
		return new TBuffDurationUnion
		{
			Type = TBuffDuration.IBuffDurationPermanent,
			Value = _ibuffdurationpermanent
		};
	}

	public IBuffHasDurationT AsIBuffHasDuration()
	{
		return As<IBuffHasDurationT>();
	}

	public static TBuffDurationUnion FromIBuffHasDuration(IBuffHasDurationT _ibuffhasduration)
	{
		return new TBuffDurationUnion
		{
			Type = TBuffDuration.IBuffHasDuration,
			Value = _ibuffhasduration
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBuffDurationUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBuffDuration.IBuffDurationInstant => IBuffDurationInstant.Pack(builder, _o.AsIBuffDurationInstant()).Value, 
			TBuffDuration.IBuffDurationPermanent => IBuffDurationPermanent.Pack(builder, _o.AsIBuffDurationPermanent()).Value, 
			TBuffDuration.IBuffHasDuration => IBuffHasDuration.Pack(builder, _o.AsIBuffHasDuration()).Value, 
			_ => 0, 
		};
	}
}
