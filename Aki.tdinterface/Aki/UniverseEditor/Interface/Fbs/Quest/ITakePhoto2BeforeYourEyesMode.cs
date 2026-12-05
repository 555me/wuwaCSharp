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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public ITakePhoto2KeepCameraOpen SuccessCameraBehaviorAsITakePhoto2KeepCameraOpen()
	{
		return this.SuccessCameraBehavior<ITakePhoto2KeepCameraOpen>().Value;
	}

	public static Offset<ITakePhoto2BeforeYourEyesMode> CreateITakePhoto2BeforeYourEyesMode(FlatBufferBuilder builder, ETakePhoto2Mode Type = ETakePhoto2Mode.BeforeYourEyes, TTakePhoto2SuccessCameraBehavior SuccessCameraBehavior_type = TTakePhoto2SuccessCameraBehavior.NONE, int SuccessCameraBehaviorOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSuccessCameraBehavior(builder, SuccessCameraBehaviorOffset);
		AddSuccessCameraBehaviorType(builder, SuccessCameraBehavior_type);
		AddType(builder, Type);
		return EndITakePhoto2BeforeYourEyesMode(builder);
	}

	public static void StartITakePhoto2BeforeYourEyesMode(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETakePhoto2Mode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSuccessCameraBehaviorType(FlatBufferBuilder builder, TTakePhoto2SuccessCameraBehavior successCameraBehaviorType)
	{
		builder.AddByte(1, (byte)successCameraBehaviorType, (byte)0);
	}

	public static void AddSuccessCameraBehavior(FlatBufferBuilder builder, int successCameraBehaviorOffset)
	{
		builder.AddOffset(2, successCameraBehaviorOffset, 0);
	}

	public static Offset<ITakePhoto2BeforeYourEyesMode> EndITakePhoto2BeforeYourEyesMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2BeforeYourEyesMode>(builder.EndTable());
	}

	public ITakePhoto2BeforeYourEyesModeT UnPack()
	{
		ITakePhoto2BeforeYourEyesModeT takePhoto2BeforeYourEyesModeT = new ITakePhoto2BeforeYourEyesModeT();
		UnPackTo(takePhoto2BeforeYourEyesModeT);
		return takePhoto2BeforeYourEyesModeT;
	}

	public void UnPackTo(ITakePhoto2BeforeYourEyesModeT _o)
	{
		_o.Type = Type;
		_o.SuccessCameraBehavior = new TTakePhoto2SuccessCameraBehaviorUnion();
		_o.SuccessCameraBehavior.Type = SuccessCameraBehaviorType;
		switch (SuccessCameraBehaviorType)
		{
		case TTakePhoto2SuccessCameraBehavior.ITakePhoto2CloseCameraAfterFinishActions:
			_o.SuccessCameraBehavior.Value = (this.SuccessCameraBehavior<ITakePhoto2CloseCameraAfterFinishActions>().HasValue ? this.SuccessCameraBehavior<ITakePhoto2CloseCameraAfterFinishActions>().Value.UnPack() : null);
			break;
		case TTakePhoto2SuccessCameraBehavior.ITakePhoto2KeepCameraOpen:
			_o.SuccessCameraBehavior.Value = (this.SuccessCameraBehavior<ITakePhoto2KeepCameraOpen>().HasValue ? this.SuccessCameraBehavior<ITakePhoto2KeepCameraOpen>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ITakePhoto2BeforeYourEyesMode> Pack(FlatBufferBuilder builder, ITakePhoto2BeforeYourEyesModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTakePhoto2SuccessCameraBehavior successCameraBehavior_type = ((_o.SuccessCameraBehavior != null) ? _o.SuccessCameraBehavior.Type : TTakePhoto2SuccessCameraBehavior.NONE);
		int successCameraBehaviorOffset = ((_o.SuccessCameraBehavior != null) ? TTakePhoto2SuccessCameraBehaviorUnion.Pack(builder, _o.SuccessCameraBehavior) : 0);
		return CreateITakePhoto2BeforeYourEyesMode(builder, _o.Type, successCameraBehavior_type, successCameraBehaviorOffset);
	}
}
