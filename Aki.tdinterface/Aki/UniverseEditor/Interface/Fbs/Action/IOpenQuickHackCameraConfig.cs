using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenQuickHackCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool AutoOpenSystem
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? RelativePos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOpenQuickHackCameraFovConfig? FovConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IOpenQuickHackCameraFovConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAdjustFixedCameraRotateConfig? RotateConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IAdjustFixedCameraRotateConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IOpenQuickHackCameraConfig GetRootAsIOpenQuickHackCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIOpenQuickHackCameraConfig(_bb, default);
	}

	public static IOpenQuickHackCameraConfig GetRootAsIOpenQuickHackCameraConfig(ByteBuffer _bb, IOpenQuickHackCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenQuickHackCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenQuickHackCameraConfig> CreateIOpenQuickHackCameraConfig(FlatBufferBuilder builder, bool AutoOpenSystem = false, Offset<IVectorInfo> RelativePosOffset = default(Offset<IVectorInfo>), Offset<IOpenQuickHackCameraFovConfig> FovConfigOffset = default(Offset<IOpenQuickHackCameraFovConfig>), Offset<IAdjustFixedCameraRotateConfig> RotateConfigOffset = default(Offset<IAdjustFixedCameraRotateConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRotateConfig(builder, RotateConfigOffset);
		AddFovConfig(builder, FovConfigOffset);
		AddRelativePos(builder, RelativePosOffset);
		AddNullMask(builder, NullMask);
		AddAutoOpenSystem(builder, AutoOpenSystem);
		return EndIOpenQuickHackCameraConfig(builder);
	}

	public static void StartIOpenQuickHackCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddAutoOpenSystem(FlatBufferBuilder builder, bool autoOpenSystem)
	{
		builder.AddBool(0, autoOpenSystem, false);
	}

	public static void AddRelativePos(FlatBufferBuilder builder, Offset<IVectorInfo> relativePosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, relativePosOffset.Value, 0);
	}

	public static void AddFovConfig(FlatBufferBuilder builder, Offset<IOpenQuickHackCameraFovConfig> fovConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, fovConfigOffset.Value, 0);
	}

	public static void AddRotateConfig(FlatBufferBuilder builder, Offset<IAdjustFixedCameraRotateConfig> rotateConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotateConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IOpenQuickHackCameraConfig> EndIOpenQuickHackCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenQuickHackCameraConfig>(builder.EndTable());
	}

	public IOpenQuickHackCameraConfigT UnPack()
	{
		IOpenQuickHackCameraConfigT openQuickHackCameraConfigT = new IOpenQuickHackCameraConfigT();
		UnPackTo(openQuickHackCameraConfigT);
		return openQuickHackCameraConfigT;
	}

	public void UnPackTo(IOpenQuickHackCameraConfigT _o)
	{
		_o.AutoOpenSystem = AutoOpenSystem;
		_o.RelativePos = (RelativePos.HasValue ? RelativePos.Value.UnPack() : null);
		_o.FovConfig = (FovConfig.HasValue ? FovConfig.Value.UnPack() : null);
		_o.RotateConfig = (RotateConfig.HasValue ? RotateConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IOpenQuickHackCameraConfig> Pack(FlatBufferBuilder builder, IOpenQuickHackCameraConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> relativePosOffset = ((_o.RelativePos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RelativePos));
		Offset<IOpenQuickHackCameraFovConfig> fovConfigOffset = ((_o.FovConfig == null) ? default(Offset<IOpenQuickHackCameraFovConfig>) : IOpenQuickHackCameraFovConfig.Pack(builder, _o.FovConfig));
		Offset<IAdjustFixedCameraRotateConfig> rotateConfigOffset = ((_o.RotateConfig == null) ? default(Offset<IAdjustFixedCameraRotateConfig>) : IAdjustFixedCameraRotateConfig.Pack(builder, _o.RotateConfig));
		return CreateIOpenQuickHackCameraConfig(builder, _o.AutoOpenSystem, relativePosOffset, fovConfigOffset, rotateConfigOffset, _o.NullMask);
	}
}
