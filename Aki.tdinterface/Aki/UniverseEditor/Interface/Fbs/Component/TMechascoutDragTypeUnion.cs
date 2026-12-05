using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TMechascoutDragTypeUnion
{
	public TMechascoutDragType Type { get; set; }

	public object Value { get; set; }

	public TMechascoutDragTypeUnion()
	{
		Type = TMechascoutDragType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechascoutDragInstantT AsIMechascoutDragInstant()
	{
		return As<IMechascoutDragInstantT>();
	}

	public static TMechascoutDragTypeUnion FromIMechascoutDragInstant(IMechascoutDragInstantT _imechascoutdraginstant)
	{
		return new TMechascoutDragTypeUnion
		{
			Type = TMechascoutDragType.IMechascoutDragInstant,
			Value = _imechascoutdraginstant
		};
	}

	public IMechascoutDragLongPressT AsIMechascoutDragLongPress()
	{
		return As<IMechascoutDragLongPressT>();
	}

	public static TMechascoutDragTypeUnion FromIMechascoutDragLongPress(IMechascoutDragLongPressT _imechascoutdraglongpress)
	{
		return new TMechascoutDragTypeUnion
		{
			Type = TMechascoutDragType.IMechascoutDragLongPress,
			Value = _imechascoutdraglongpress
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMechascoutDragTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMechascoutDragType.IMechascoutDragInstant => IMechascoutDragInstant.Pack(builder, _o.AsIMechascoutDragInstant()).Value, 
			TMechascoutDragType.IMechascoutDragLongPress => IMechascoutDragLongPress.Pack(builder, _o.AsIMechascoutDragLongPress()).Value, 
			_ => 0, 
		};
	}
}
