using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TGravityDirectionUnion
{
	public TGravityDirection Type { get; set; }

	public object Value { get; set; }

	public TGravityDirectionUnion()
	{
		Type = TGravityDirection.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGravityDirectionByEntityGravityT AsIGravityDirectionByEntityGravity()
	{
		return As<IGravityDirectionByEntityGravityT>();
	}

	public static TGravityDirectionUnion FromIGravityDirectionByEntityGravity(IGravityDirectionByEntityGravityT _igravitydirectionbyentitygravity)
	{
		return new TGravityDirectionUnion
		{
			Type = TGravityDirection.IGravityDirectionByEntityGravity,
			Value = _igravitydirectionbyentitygravity
		};
	}

	public IGravityDirectionSelfRotationT AsIGravityDirectionSelfRotation()
	{
		return As<IGravityDirectionSelfRotationT>();
	}

	public static TGravityDirectionUnion FromIGravityDirectionSelfRotation(IGravityDirectionSelfRotationT _igravitydirectionselfrotation)
	{
		return new TGravityDirectionUnion
		{
			Type = TGravityDirection.IGravityDirectionSelfRotation,
			Value = _igravitydirectionselfrotation
		};
	}

	public IGravityDirectionVectorInfoT AsIGravityDirectionVectorInfo()
	{
		return As<IGravityDirectionVectorInfoT>();
	}

	public static TGravityDirectionUnion FromIGravityDirectionVectorInfo(IGravityDirectionVectorInfoT _igravitydirectionvectorinfo)
	{
		return new TGravityDirectionUnion
		{
			Type = TGravityDirection.IGravityDirectionVectorInfo,
			Value = _igravitydirectionvectorinfo
		};
	}

	public IGravityDirectionWorldAxisT AsIGravityDirectionWorldAxis()
	{
		return As<IGravityDirectionWorldAxisT>();
	}

	public static TGravityDirectionUnion FromIGravityDirectionWorldAxis(IGravityDirectionWorldAxisT _igravitydirectionworldaxis)
	{
		return new TGravityDirectionUnion
		{
			Type = TGravityDirection.IGravityDirectionWorldAxis,
			Value = _igravitydirectionworldaxis
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGravityDirectionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGravityDirection.IGravityDirectionByEntityGravity => IGravityDirectionByEntityGravity.Pack(builder, _o.AsIGravityDirectionByEntityGravity()).Value, 
			TGravityDirection.IGravityDirectionSelfRotation => IGravityDirectionSelfRotation.Pack(builder, _o.AsIGravityDirectionSelfRotation()).Value, 
			TGravityDirection.IGravityDirectionVectorInfo => IGravityDirectionVectorInfo.Pack(builder, _o.AsIGravityDirectionVectorInfo()).Value, 
			TGravityDirection.IGravityDirectionWorldAxis => IGravityDirectionWorldAxis.Pack(builder, _o.AsIGravityDirectionWorldAxis()).Value, 
			_ => 0, 
		};
	}
}
