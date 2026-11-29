using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGravityDirectionType_UnionUnion
{
	public IGravityDirectionType_Union Type { get; set; }

	public object Value { get; set; }

	public IGravityDirectionType_UnionUnion()
	{
		Type = IGravityDirectionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGravityDirectionTypeT AsIGravityDirectionType()
	{
		return As<IGravityDirectionTypeT>();
	}

	public static IGravityDirectionType_UnionUnion FromIGravityDirectionType(IGravityDirectionTypeT _igravitydirectiontype)
	{
		return new IGravityDirectionType_UnionUnion
		{
			Type = IGravityDirectionType_Union.IGravityDirectionType,
			Value = _igravitydirectiontype
		};
	}

	public IGravityDirectionSelfRotationT AsIGravityDirectionSelfRotation()
	{
		return As<IGravityDirectionSelfRotationT>();
	}

	public static IGravityDirectionType_UnionUnion FromIGravityDirectionSelfRotation(IGravityDirectionSelfRotationT _igravitydirectionselfrotation)
	{
		return new IGravityDirectionType_UnionUnion
		{
			Type = IGravityDirectionType_Union.IGravityDirectionSelfRotation,
			Value = _igravitydirectionselfrotation
		};
	}

	public IGravityDirectionVectorInfoT AsIGravityDirectionVectorInfo()
	{
		return As<IGravityDirectionVectorInfoT>();
	}

	public static IGravityDirectionType_UnionUnion FromIGravityDirectionVectorInfo(IGravityDirectionVectorInfoT _igravitydirectionvectorinfo)
	{
		return new IGravityDirectionType_UnionUnion
		{
			Type = IGravityDirectionType_Union.IGravityDirectionVectorInfo,
			Value = _igravitydirectionvectorinfo
		};
	}

	public IGravityDirectionWorldAxisT AsIGravityDirectionWorldAxis()
	{
		return As<IGravityDirectionWorldAxisT>();
	}

	public static IGravityDirectionType_UnionUnion FromIGravityDirectionWorldAxis(IGravityDirectionWorldAxisT _igravitydirectionworldaxis)
	{
		return new IGravityDirectionType_UnionUnion
		{
			Type = IGravityDirectionType_Union.IGravityDirectionWorldAxis,
			Value = _igravitydirectionworldaxis
		};
	}

	public IGravityDirectionByEntityGravityT AsIGravityDirectionByEntityGravity()
	{
		return As<IGravityDirectionByEntityGravityT>();
	}

	public static IGravityDirectionType_UnionUnion FromIGravityDirectionByEntityGravity(IGravityDirectionByEntityGravityT _igravitydirectionbyentitygravity)
	{
		return new IGravityDirectionType_UnionUnion
		{
			Type = IGravityDirectionType_Union.IGravityDirectionByEntityGravity,
			Value = _igravitydirectionbyentitygravity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGravityDirectionType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGravityDirectionType_Union.IGravityDirectionType => IGravityDirectionType.Pack(builder, _o.AsIGravityDirectionType()).Value, 
			IGravityDirectionType_Union.IGravityDirectionSelfRotation => IGravityDirectionSelfRotation.Pack(builder, _o.AsIGravityDirectionSelfRotation()).Value, 
			IGravityDirectionType_Union.IGravityDirectionVectorInfo => IGravityDirectionVectorInfo.Pack(builder, _o.AsIGravityDirectionVectorInfo()).Value, 
			IGravityDirectionType_Union.IGravityDirectionWorldAxis => IGravityDirectionWorldAxis.Pack(builder, _o.AsIGravityDirectionWorldAxis()).Value, 
			IGravityDirectionType_Union.IGravityDirectionByEntityGravity => IGravityDirectionByEntityGravity.Pack(builder, _o.AsIGravityDirectionByEntityGravity()).Value, 
			_ => 0, 
		};
	}
}
