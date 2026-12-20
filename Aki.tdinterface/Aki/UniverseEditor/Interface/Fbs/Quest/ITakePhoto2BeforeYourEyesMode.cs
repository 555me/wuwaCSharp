using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2BeforeYourEyesMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETakePhoto2Mode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETakePhoto2Mode.BeforeYourEyes;
			}
			return (ETakePhoto2Mode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTakePhoto2SuccessCameraBehavior SuccessCameraBehaviorType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTakePhoto2SuccessCameraBehavior.NONE;
			}
			return (TTakePhoto2SuccessCameraBehavior)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITakePhoto2SuccessCameraRestriction? SuccessCameraRestriction
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhoto2SuccessCameraRestriction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITakePhoto2BeforeYourEyesMode GetRootAsITakePhoto2BeforeYourEyesMode(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2BeforeYourEyesMode(_bb, default);
	}

	public static ITakePhoto2BeforeYourEyesMode GetRootAsITakePhoto2BeforeYourEyesMode(ByteBuffer _bb, ITakePhoto2BeforeYourEyesMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2BeforeYourEyesMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SuccessCameraBehavior<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITakePhoto2CloseCameraAfterFinishActions SuccessCameraBehaviorAsITakePhoto2CloseCameraAfterFinishActions()
	{
		return this.SuccessCameraBehavior<ITakePhoto2CloseCameraAfterFinishActions>().Value;
	}

	public ITakePhoto2CloseCameraAfterRestriction SuccessCameraBehaviorAsITakePhoto2CloseCameraAfterRestriction()
	{
		return this.SuccessCameraBehavior<ITakePhoto2CloseCameraAfterRestriction>().Value;
	}

	public ITakePhoto2KeepCameraOpen SuccessCameraBehaviorAsITakePhoto2KeepCameraOpen()
	{
		return this.SuccessCameraBehavior<ITakePhoto2KeepCameraOpen>().Value;
	}
}
