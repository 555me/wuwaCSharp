using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTakePhoto2SuccessCameraBehaviorUnion
{
	public TTakePhoto2SuccessCameraBehavior Type { get; set; }

	public object Value { get; set; }

	public TTakePhoto2SuccessCameraBehaviorUnion()
	{
		Type = TTakePhoto2SuccessCameraBehavior.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITakePhoto2CloseCameraAfterFinishActionsT AsITakePhoto2CloseCameraAfterFinishActions()
	{
		return As<ITakePhoto2CloseCameraAfterFinishActionsT>();
	}

	public static TTakePhoto2SuccessCameraBehaviorUnion FromITakePhoto2CloseCameraAfterFinishActions(ITakePhoto2CloseCameraAfterFinishActionsT _itakephoto2closecameraafterfinishactions)
	{
		return new TTakePhoto2SuccessCameraBehaviorUnion
		{
			Type = TTakePhoto2SuccessCameraBehavior.ITakePhoto2CloseCameraAfterFinishActions,
			Value = _itakephoto2closecameraafterfinishactions
		};
	}

	public ITakePhoto2KeepCameraOpenT AsITakePhoto2KeepCameraOpen()
	{
		return As<ITakePhoto2KeepCameraOpenT>();
	}

	public static TTakePhoto2SuccessCameraBehaviorUnion FromITakePhoto2KeepCameraOpen(ITakePhoto2KeepCameraOpenT _itakephoto2keepcameraopen)
	{
		return new TTakePhoto2SuccessCameraBehaviorUnion
		{
			Type = TTakePhoto2SuccessCameraBehavior.ITakePhoto2KeepCameraOpen,
			Value = _itakephoto2keepcameraopen
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTakePhoto2SuccessCameraBehaviorUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTakePhoto2SuccessCameraBehavior.ITakePhoto2CloseCameraAfterFinishActions => ITakePhoto2CloseCameraAfterFinishActions.Pack(builder, _o.AsITakePhoto2CloseCameraAfterFinishActions()).Value, 
			TTakePhoto2SuccessCameraBehavior.ITakePhoto2KeepCameraOpen => ITakePhoto2KeepCameraOpen.Pack(builder, _o.AsITakePhoto2KeepCameraOpen()).Value, 
			_ => 0, 
		};
	}
}
