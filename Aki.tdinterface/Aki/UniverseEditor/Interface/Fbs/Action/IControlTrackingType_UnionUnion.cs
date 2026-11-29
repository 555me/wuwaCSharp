using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlTrackingType_UnionUnion
{
	public IControlTrackingType_Union Type { get; set; }

	public object Value { get; set; }

	public IControlTrackingType_UnionUnion()
	{
		Type = IControlTrackingType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IControlTrackingTypeT AsIControlTrackingType()
	{
		return As<IControlTrackingTypeT>();
	}

	public static IControlTrackingType_UnionUnion FromIControlTrackingType(IControlTrackingTypeT _icontroltrackingtype)
	{
		return new IControlTrackingType_UnionUnion
		{
			Type = IControlTrackingType_Union.IControlTrackingType,
			Value = _icontroltrackingtype
		};
	}

	public IControlTrackingSelfT AsIControlTrackingSelf()
	{
		return As<IControlTrackingSelfT>();
	}

	public static IControlTrackingType_UnionUnion FromIControlTrackingSelf(IControlTrackingSelfT _icontroltrackingself)
	{
		return new IControlTrackingType_UnionUnion
		{
			Type = IControlTrackingType_Union.IControlTrackingSelf,
			Value = _icontroltrackingself
		};
	}

	public IControlTrackingOtherT AsIControlTrackingOther()
	{
		return As<IControlTrackingOtherT>();
	}

	public static IControlTrackingType_UnionUnion FromIControlTrackingOther(IControlTrackingOtherT _icontroltrackingother)
	{
		return new IControlTrackingType_UnionUnion
		{
			Type = IControlTrackingType_Union.IControlTrackingOther,
			Value = _icontroltrackingother
		};
	}

	public static int Pack(FlatBufferBuilder builder, IControlTrackingType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IControlTrackingType_Union.IControlTrackingType => IControlTrackingType.Pack(builder, _o.AsIControlTrackingType()).Value, 
			IControlTrackingType_Union.IControlTrackingSelf => IControlTrackingSelf.Pack(builder, _o.AsIControlTrackingSelf()).Value, 
			IControlTrackingType_Union.IControlTrackingOther => IControlTrackingOther.Pack(builder, _o.AsIControlTrackingOther()).Value, 
			_ => 0, 
		};
	}
}
