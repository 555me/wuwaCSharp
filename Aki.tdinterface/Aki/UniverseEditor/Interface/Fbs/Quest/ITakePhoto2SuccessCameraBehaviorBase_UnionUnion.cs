using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2SuccessCameraBehaviorBase_UnionUnion
{
	public ITakePhoto2SuccessCameraBehaviorBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITakePhoto2SuccessCameraBehaviorBase_UnionUnion()
	{
		Type = ITakePhoto2SuccessCameraBehaviorBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITakePhoto2SuccessCameraBehaviorBaseT AsITakePhoto2SuccessCameraBehaviorBase()
	{
		return As<ITakePhoto2SuccessCameraBehaviorBaseT>();
	}

	public static ITakePhoto2SuccessCameraBehaviorBase_UnionUnion FromITakePhoto2SuccessCameraBehaviorBase(ITakePhoto2SuccessCameraBehaviorBaseT _itakephoto2successcamerabehaviorbase)
	{
		return new ITakePhoto2SuccessCameraBehaviorBase_UnionUnion
		{
			Type = ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2SuccessCameraBehaviorBase,
			Value = _itakephoto2successcamerabehaviorbase
		};
	}

	public ITakePhoto2KeepCameraOpenT AsITakePhoto2KeepCameraOpen()
	{
		return As<ITakePhoto2KeepCameraOpenT>();
	}

	public static ITakePhoto2SuccessCameraBehaviorBase_UnionUnion FromITakePhoto2KeepCameraOpen(ITakePhoto2KeepCameraOpenT _itakephoto2keepcameraopen)
	{
		return new ITakePhoto2SuccessCameraBehaviorBase_UnionUnion
		{
			Type = ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2KeepCameraOpen,
			Value = _itakephoto2keepcameraopen
		};
	}

	public ITakePhoto2CloseCameraAfterFinishActionsT AsITakePhoto2CloseCameraAfterFinishActions()
	{
		return As<ITakePhoto2CloseCameraAfterFinishActionsT>();
	}

	public static ITakePhoto2SuccessCameraBehaviorBase_UnionUnion FromITakePhoto2CloseCameraAfterFinishActions(ITakePhoto2CloseCameraAfterFinishActionsT _itakephoto2closecameraafterfinishactions)
	{
		return new ITakePhoto2SuccessCameraBehaviorBase_UnionUnion
		{
			Type = ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2CloseCameraAfterFinishActions,
			Value = _itakephoto2closecameraafterfinishactions
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITakePhoto2SuccessCameraBehaviorBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2SuccessCameraBehaviorBase => ITakePhoto2SuccessCameraBehaviorBase.Pack(builder, _o.AsITakePhoto2SuccessCameraBehaviorBase()).Value, 
			ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2KeepCameraOpen => ITakePhoto2KeepCameraOpen.Pack(builder, _o.AsITakePhoto2KeepCameraOpen()).Value, 
			ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2CloseCameraAfterFinishActions => ITakePhoto2CloseCameraAfterFinishActions.Pack(builder, _o.AsITakePhoto2CloseCameraAfterFinishActions()).Value, 
			_ => 0, 
		};
	}
}
