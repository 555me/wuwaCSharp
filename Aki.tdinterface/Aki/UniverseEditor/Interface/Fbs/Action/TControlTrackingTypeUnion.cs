using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TControlTrackingTypeUnion
{
	public TControlTrackingType Type { get; set; }

	public object Value { get; set; }

	public TControlTrackingTypeUnion()
	{
		Type = TControlTrackingType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IControlTrackingOtherT AsIControlTrackingOther()
	{
		return As<IControlTrackingOtherT>();
	}

	public static TControlTrackingTypeUnion FromIControlTrackingOther(IControlTrackingOtherT _icontroltrackingother)
	{
		return new TControlTrackingTypeUnion
		{
			Type = TControlTrackingType.IControlTrackingOther,
			Value = _icontroltrackingother
		};
	}

	public IControlTrackingSelfT AsIControlTrackingSelf()
	{
		return As<IControlTrackingSelfT>();
	}

	public static TControlTrackingTypeUnion FromIControlTrackingSelf(IControlTrackingSelfT _icontroltrackingself)
	{
		return new TControlTrackingTypeUnion
		{
			Type = TControlTrackingType.IControlTrackingSelf,
			Value = _icontroltrackingself
		};
	}

	public static int Pack(FlatBufferBuilder builder, TControlTrackingTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TControlTrackingType.IControlTrackingOther => IControlTrackingOther.Pack(builder, _o.AsIControlTrackingOther()).Value, 
			TControlTrackingType.IControlTrackingSelf => IControlTrackingSelf.Pack(builder, _o.AsIControlTrackingSelf()).Value, 
			_ => 0, 
		};
	}
}
