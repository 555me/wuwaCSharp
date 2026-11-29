using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IBuffDurationBase_UnionUnion
{
	public IBuffDurationBase_Union Type { get; set; }

	public object Value { get; set; }

	public IBuffDurationBase_UnionUnion()
	{
		Type = IBuffDurationBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBuffDurationBaseT AsIBuffDurationBase()
	{
		return As<IBuffDurationBaseT>();
	}

	public static IBuffDurationBase_UnionUnion FromIBuffDurationBase(IBuffDurationBaseT _ibuffdurationbase)
	{
		return new IBuffDurationBase_UnionUnion
		{
			Type = IBuffDurationBase_Union.IBuffDurationBase,
			Value = _ibuffdurationbase
		};
	}

	public IBuffDurationInstantT AsIBuffDurationInstant()
	{
		return As<IBuffDurationInstantT>();
	}

	public static IBuffDurationBase_UnionUnion FromIBuffDurationInstant(IBuffDurationInstantT _ibuffdurationinstant)
	{
		return new IBuffDurationBase_UnionUnion
		{
			Type = IBuffDurationBase_Union.IBuffDurationInstant,
			Value = _ibuffdurationinstant
		};
	}

	public IBuffDurationPermanentT AsIBuffDurationPermanent()
	{
		return As<IBuffDurationPermanentT>();
	}

	public static IBuffDurationBase_UnionUnion FromIBuffDurationPermanent(IBuffDurationPermanentT _ibuffdurationpermanent)
	{
		return new IBuffDurationBase_UnionUnion
		{
			Type = IBuffDurationBase_Union.IBuffDurationPermanent,
			Value = _ibuffdurationpermanent
		};
	}

	public IBuffHasDurationT AsIBuffHasDuration()
	{
		return As<IBuffHasDurationT>();
	}

	public static IBuffDurationBase_UnionUnion FromIBuffHasDuration(IBuffHasDurationT _ibuffhasduration)
	{
		return new IBuffDurationBase_UnionUnion
		{
			Type = IBuffDurationBase_Union.IBuffHasDuration,
			Value = _ibuffhasduration
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBuffDurationBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBuffDurationBase_Union.IBuffDurationBase => IBuffDurationBase.Pack(builder, _o.AsIBuffDurationBase()).Value, 
			IBuffDurationBase_Union.IBuffDurationInstant => IBuffDurationInstant.Pack(builder, _o.AsIBuffDurationInstant()).Value, 
			IBuffDurationBase_Union.IBuffDurationPermanent => IBuffDurationPermanent.Pack(builder, _o.AsIBuffDurationPermanent()).Value, 
			IBuffDurationBase_Union.IBuffHasDuration => IBuffHasDuration.Pack(builder, _o.AsIBuffHasDuration()).Value, 
			_ => 0, 
		};
	}
}
