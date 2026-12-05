using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustPlayerCameraType_UnionUnion
{
	public IAdjustPlayerCameraType_Union Type { get; set; }

	public object Value { get; set; }

	public IAdjustPlayerCameraType_UnionUnion()
	{
		Type = IAdjustPlayerCameraType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAdjustPlayerCameraTypeT AsIAdjustPlayerCameraType()
	{
		return As<IAdjustPlayerCameraTypeT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustPlayerCameraType(IAdjustPlayerCameraTypeT _iadjustplayercameratype)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustPlayerCameraType,
			Value = _iadjustplayercameratype
		};
	}

	public IAdjustBasicCameraT AsIAdjustBasicCamera()
	{
		return As<IAdjustBasicCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustBasicCamera(IAdjustBasicCameraT _iadjustbasiccamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustBasicCamera,
			Value = _iadjustbasiccamera
		};
	}

	public IAdjustHorizontalCameraT AsIAdjustHorizontalCamera()
	{
		return As<IAdjustHorizontalCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustHorizontalCamera(IAdjustHorizontalCameraT _iadjusthorizontalcamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustHorizontalCamera,
			Value = _iadjusthorizontalcamera
		};
	}

	public IAdjustDialogCameraT AsIAdjustDialogCamera()
	{
		return As<IAdjustDialogCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustDialogCamera(IAdjustDialogCameraT _iadjustdialogcamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustDialogCamera,
			Value = _iadjustdialogcamera
		};
	}

	public IAdjustFixedCameraT AsIAdjustFixedCamera()
	{
		return As<IAdjustFixedCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustFixedCamera(IAdjustFixedCameraT _iadjustfixedcamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustFixedCamera,
			Value = _iadjustfixedcamera
		};
	}

	public IAdjustAxisLockCameraT AsIAdjustAxisLockCamera()
	{
		return As<IAdjustAxisLockCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustAxisLockCamera(IAdjustAxisLockCameraT _iadjustaxislockcamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustAxisLockCamera,
			Value = _iadjustaxislockcamera
		};
	}

	public IAdjustFirstPersonCameraT AsIAdjustFirstPersonCamera()
	{
		return As<IAdjustFirstPersonCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustFirstPersonCamera(IAdjustFirstPersonCameraT _iadjustfirstpersoncamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustFirstPersonCamera,
			Value = _iadjustfirstpersoncamera
		};
	}

	public IAdjustFixedLookAtCameraT AsIAdjustFixedLookAtCamera()
	{
		return As<IAdjustFixedLookAtCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustFixedLookAtCamera(IAdjustFixedLookAtCameraT _iadjustfixedlookatcamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustFixedLookAtCamera,
			Value = _iadjustfixedlookatcamera
		};
	}

	public IAdjustZoneFollowCameraT AsIAdjustZoneFollowCamera()
	{
		return As<IAdjustZoneFollowCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustZoneFollowCamera(IAdjustZoneFollowCameraT _iadjustzonefollowcamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustZoneFollowCamera,
			Value = _iadjustzonefollowcamera
		};
	}

	public IAdjustFixedSurveillanceCameraT AsIAdjustFixedSurveillanceCamera()
	{
		return As<IAdjustFixedSurveillanceCameraT>();
	}

	public static IAdjustPlayerCameraType_UnionUnion FromIAdjustFixedSurveillanceCamera(IAdjustFixedSurveillanceCameraT _iadjustfixedsurveillancecamera)
	{
		return new IAdjustPlayerCameraType_UnionUnion
		{
			Type = IAdjustPlayerCameraType_Union.IAdjustFixedSurveillanceCamera,
			Value = _iadjustfixedsurveillancecamera
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAdjustPlayerCameraType_UnionUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAdjustPlayerCameraType_Union.IAdjustPlayerCameraType => IAdjustPlayerCameraType.Pack(builder, _o.AsIAdjustPlayerCameraType()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustBasicCamera => IAdjustBasicCamera.Pack(builder, _o.AsIAdjustBasicCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustHorizontalCamera => IAdjustHorizontalCamera.Pack(builder, _o.AsIAdjustHorizontalCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustDialogCamera => IAdjustDialogCamera.Pack(builder, _o.AsIAdjustDialogCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustFixedCamera => IAdjustFixedCamera.Pack(builder, _o.AsIAdjustFixedCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustAxisLockCamera => IAdjustAxisLockCamera.Pack(builder, _o.AsIAdjustAxisLockCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustFirstPersonCamera => IAdjustFirstPersonCamera.Pack(builder, _o.AsIAdjustFirstPersonCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustFixedLookAtCamera => IAdjustFixedLookAtCamera.Pack(builder, _o.AsIAdjustFixedLookAtCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustZoneFollowCamera => IAdjustZoneFollowCamera.Pack(builder, _o.AsIAdjustZoneFollowCamera()).Value, 
			IAdjustPlayerCameraType_Union.IAdjustFixedSurveillanceCamera => IAdjustFixedSurveillanceCamera.Pack(builder, _o.AsIAdjustFixedSurveillanceCamera()).Value, 
			_ => 0, 
		};
	}
}
