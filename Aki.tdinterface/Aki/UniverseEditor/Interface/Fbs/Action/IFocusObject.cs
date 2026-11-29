using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFocusObject : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFocusObjectRotationConfig? RotationConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFocusObjectRotationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFocusObjectCameraConfig? CameraConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFocusObjectCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LeaveIndex
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IFocusObject GetRootAsIFocusObject(ByteBuffer _bb)
	{
		return GetRootAsIFocusObject(_bb, default);
	}

	public static IFocusObject GetRootAsIFocusObject(ByteBuffer _bb, IFocusObject obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFocusObject __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFocusObject> CreateIFocusObject(FlatBufferBuilder builder, Offset<IFocusObjectRotationConfig> RotationConfigOffset = default(Offset<IFocusObjectRotationConfig>), Offset<IFocusObjectCameraConfig> CameraConfigOffset = default(Offset<IFocusObjectCameraConfig>), int LeaveIndex = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLeaveIndex(builder, LeaveIndex);
		AddCameraConfig(builder, CameraConfigOffset);
		AddRotationConfig(builder, RotationConfigOffset);
		AddNullMask(builder, NullMask);
		return EndIFocusObject(builder);
	}

	public static void StartIFocusObject(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRotationConfig(FlatBufferBuilder builder, Offset<IFocusObjectRotationConfig> rotationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rotationConfigOffset.Value, 0);
	}

	public static void AddCameraConfig(FlatBufferBuilder builder, Offset<IFocusObjectCameraConfig> cameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cameraConfigOffset.Value, 0);
	}

	public static void AddLeaveIndex(FlatBufferBuilder builder, int leaveIndex)
	{
		builder.AddInt(2, leaveIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFocusObject> EndIFocusObject(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFocusObject>(builder.EndTable());
	}

	public IFocusObjectT UnPack()
	{
		IFocusObjectT focusObjectT = new IFocusObjectT();
		UnPackTo(focusObjectT);
		return focusObjectT;
	}

	public void UnPackTo(IFocusObjectT _o)
	{
		_o.RotationConfig = (RotationConfig.HasValue ? RotationConfig.Value.UnPack() : null);
		_o.CameraConfig = (CameraConfig.HasValue ? CameraConfig.Value.UnPack() : null);
		_o.LeaveIndex = LeaveIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IFocusObject> Pack(FlatBufferBuilder builder, IFocusObjectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFocusObjectRotationConfig> rotationConfigOffset = ((_o.RotationConfig == null) ? default(Offset<IFocusObjectRotationConfig>) : IFocusObjectRotationConfig.Pack(builder, _o.RotationConfig));
		Offset<IFocusObjectCameraConfig> cameraConfigOffset = ((_o.CameraConfig == null) ? default(Offset<IFocusObjectCameraConfig>) : IFocusObjectCameraConfig.Pack(builder, _o.CameraConfig));
		return CreateIFocusObject(builder, rotationConfigOffset, cameraConfigOffset, _o.LeaveIndex, _o.NullMask);
	}
}
