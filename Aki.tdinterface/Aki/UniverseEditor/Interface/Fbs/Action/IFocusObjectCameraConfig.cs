using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusObjectCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICameraParams? CameraConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float BlendInTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFocusObjectCameraConfig GetRootAsIFocusObjectCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIFocusObjectCameraConfig(_bb, default);
	}

	public static IFocusObjectCameraConfig GetRootAsIFocusObjectCameraConfig(ByteBuffer _bb, IFocusObjectCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusObjectCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFocusObjectCameraConfig> CreateIFocusObjectCameraConfig(FlatBufferBuilder builder, Offset<ICameraParams> CameraConfigOffset = default(Offset<ICameraParams>), float BlendInTime = 0f, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBlendInTime(builder, BlendInTime);
		AddCameraConfig(builder, CameraConfigOffset);
		AddNullMask(builder, NullMask);
		return EndIFocusObjectCameraConfig(builder);
	}

	public static void StartIFocusObjectCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCameraConfig(FlatBufferBuilder builder, Offset<ICameraParams> cameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraConfigOffset.Value, 0);
	}

	public static void AddBlendInTime(FlatBufferBuilder builder, float blendInTime)
	{
		builder.AddFloat(1, blendInTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IFocusObjectCameraConfig> EndIFocusObjectCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusObjectCameraConfig>(builder.EndTable());
	}

	public IFocusObjectCameraConfigT UnPack()
	{
		IFocusObjectCameraConfigT focusObjectCameraConfigT = new IFocusObjectCameraConfigT();
		UnPackTo(focusObjectCameraConfigT);
		return focusObjectCameraConfigT;
	}

	public void UnPackTo(IFocusObjectCameraConfigT _o)
	{
		_o.CameraConfig = (CameraConfig.HasValue ? CameraConfig.Value.UnPack() : null);
		_o.BlendInTime = BlendInTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IFocusObjectCameraConfig> Pack(FlatBufferBuilder builder, IFocusObjectCameraConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICameraParams> cameraConfigOffset = ((_o.CameraConfig == null) ? default(Offset<ICameraParams>) : ICameraParams.Pack(builder, _o.CameraConfig));
		return CreateIFocusObjectCameraConfig(builder, cameraConfigOffset, _o.BlendInTime, _o.NullMask);
	}
}
