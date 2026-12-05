using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TAdjustPlayerCameraOptionUnion
{
	public TAdjustPlayerCameraOption Type { get; set; }

	public object Value { get; set; }

	public TAdjustPlayerCameraOptionUnion()
	{
		Type = TAdjustPlayerCameraOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAdjustAxisLockCameraT AsIAdjustAxisLockCamera()
	{
		return As<IAdjustAxisLockCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustAxisLockCamera(IAdjustAxisLockCameraT _iadjustaxislockcamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustAxisLockCamera,
			Value = _iadjustaxislockcamera
		};
	}

	public IAdjustBasicCameraT AsIAdjustBasicCamera()
	{
		return As<IAdjustBasicCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustBasicCamera(IAdjustBasicCameraT _iadjustbasiccamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustBasicCamera,
			Value = _iadjustbasiccamera
		};
	}

	public IAdjustDialogCameraT AsIAdjustDialogCamera()
	{
		return As<IAdjustDialogCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustDialogCamera(IAdjustDialogCameraT _iadjustdialogcamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustDialogCamera,
			Value = _iadjustdialogcamera
		};
	}

	public IAdjustFirstPersonCameraT AsIAdjustFirstPersonCamera()
	{
		return As<IAdjustFirstPersonCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustFirstPersonCamera(IAdjustFirstPersonCameraT _iadjustfirstpersoncamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustFirstPersonCamera,
			Value = _iadjustfirstpersoncamera
		};
	}

	public IAdjustFixedCameraT AsIAdjustFixedCamera()
	{
		return As<IAdjustFixedCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustFixedCamera(IAdjustFixedCameraT _iadjustfixedcamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustFixedCamera,
			Value = _iadjustfixedcamera
		};
	}

	public IAdjustFixedLookAtCameraT AsIAdjustFixedLookAtCamera()
	{
		return As<IAdjustFixedLookAtCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustFixedLookAtCamera(IAdjustFixedLookAtCameraT _iadjustfixedlookatcamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustFixedLookAtCamera,
			Value = _iadjustfixedlookatcamera
		};
	}

	public IAdjustFixedSurveillanceCameraT AsIAdjustFixedSurveillanceCamera()
	{
		return As<IAdjustFixedSurveillanceCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustFixedSurveillanceCamera(IAdjustFixedSurveillanceCameraT _iadjustfixedsurveillancecamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustFixedSurveillanceCamera,
			Value = _iadjustfixedsurveillancecamera
		};
	}

	public IAdjustHorizontalCameraT AsIAdjustHorizontalCamera()
	{
		return As<IAdjustHorizontalCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustHorizontalCamera(IAdjustHorizontalCameraT _iadjusthorizontalcamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustHorizontalCamera,
			Value = _iadjusthorizontalcamera
		};
	}

	public IAdjustZoneFollowCameraT AsIAdjustZoneFollowCamera()
	{
		return As<IAdjustZoneFollowCameraT>();
	}

	public static TAdjustPlayerCameraOptionUnion FromIAdjustZoneFollowCamera(IAdjustZoneFollowCameraT _iadjustzonefollowcamera)
	{
		return new TAdjustPlayerCameraOptionUnion
		{
			Type = TAdjustPlayerCameraOption.IAdjustZoneFollowCamera,
			Value = _iadjustzonefollowcamera
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAdjustPlayerCameraOptionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAdjustPlayerCameraOption.IAdjustAxisLockCamera => IAdjustAxisLockCamera.Pack(builder, _o.AsIAdjustAxisLockCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustBasicCamera => IAdjustBasicCamera.Pack(builder, _o.AsIAdjustBasicCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustDialogCamera => IAdjustDialogCamera.Pack(builder, _o.AsIAdjustDialogCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustFirstPersonCamera => IAdjustFirstPersonCamera.Pack(builder, _o.AsIAdjustFirstPersonCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustFixedCamera => IAdjustFixedCamera.Pack(builder, _o.AsIAdjustFixedCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustFixedLookAtCamera => IAdjustFixedLookAtCamera.Pack(builder, _o.AsIAdjustFixedLookAtCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustFixedSurveillanceCamera => IAdjustFixedSurveillanceCamera.Pack(builder, _o.AsIAdjustFixedSurveillanceCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustHorizontalCamera => IAdjustHorizontalCamera.Pack(builder, _o.AsIAdjustHorizontalCamera()).Value, 
			TAdjustPlayerCameraOption.IAdjustZoneFollowCamera => IAdjustZoneFollowCamera.Pack(builder, _o.AsIAdjustZoneFollowCamera()).Value, 
			_ => 0, 
		};
	}
}
