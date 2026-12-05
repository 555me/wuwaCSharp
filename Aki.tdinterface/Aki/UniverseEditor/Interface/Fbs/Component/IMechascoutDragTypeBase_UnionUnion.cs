using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechascoutDragTypeBase_UnionUnion
{
	public IMechascoutDragTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IMechascoutDragTypeBase_UnionUnion()
	{
		Type = IMechascoutDragTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechascoutDragTypeBaseT AsIMechascoutDragTypeBase()
	{
		return As<IMechascoutDragTypeBaseT>();
	}

	public static IMechascoutDragTypeBase_UnionUnion FromIMechascoutDragTypeBase(IMechascoutDragTypeBaseT _imechascoutdragtypebase)
	{
		return new IMechascoutDragTypeBase_UnionUnion
		{
			Type = IMechascoutDragTypeBase_Union.IMechascoutDragTypeBase,
			Value = _imechascoutdragtypebase
		};
	}

	public IMechascoutDragInstantT AsIMechascoutDragInstant()
	{
		return As<IMechascoutDragInstantT>();
	}

	public static IMechascoutDragTypeBase_UnionUnion FromIMechascoutDragInstant(IMechascoutDragInstantT _imechascoutdraginstant)
	{
		return new IMechascoutDragTypeBase_UnionUnion
		{
			Type = IMechascoutDragTypeBase_Union.IMechascoutDragInstant,
			Value = _imechascoutdraginstant
		};
	}

	public IMechascoutDragLongPressT AsIMechascoutDragLongPress()
	{
		return As<IMechascoutDragLongPressT>();
	}

	public static IMechascoutDragTypeBase_UnionUnion FromIMechascoutDragLongPress(IMechascoutDragLongPressT _imechascoutdraglongpress)
	{
		return new IMechascoutDragTypeBase_UnionUnion
		{
			Type = IMechascoutDragTypeBase_Union.IMechascoutDragLongPress,
			Value = _imechascoutdraglongpress
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMechascoutDragTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMechascoutDragTypeBase_Union.IMechascoutDragTypeBase => IMechascoutDragTypeBase.Pack(builder, _o.AsIMechascoutDragTypeBase()).Value, 
			IMechascoutDragTypeBase_Union.IMechascoutDragInstant => IMechascoutDragInstant.Pack(builder, _o.AsIMechascoutDragInstant()).Value, 
			IMechascoutDragTypeBase_Union.IMechascoutDragLongPress => IMechascoutDragLongPress.Pack(builder, _o.AsIMechascoutDragLongPress()).Value, 
			_ => 0, 
		};
	}
}
