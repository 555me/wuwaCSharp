using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleDragActorPlayEnable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EToggleDragActorPlayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EToggleDragActorPlayType.Enable;
			}
			return (EToggleDragActorPlayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFixedCameraConfig? CameraConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFixedCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidMainText
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidSubText
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidHintText
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool KeepDialog
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableExit
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IToggleDragActorPlayEnable GetRootAsIToggleDragActorPlayEnable(ByteBuffer _bb)
	{
		return GetRootAsIToggleDragActorPlayEnable(_bb, default);
	}

	public static IToggleDragActorPlayEnable GetRootAsIToggleDragActorPlayEnable(ByteBuffer _bb, IToggleDragActorPlayEnable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleDragActorPlayEnable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidMainTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidMainTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTidSubTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidSubTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetTidHintTextBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTidHintTextArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IToggleDragActorPlayEnable> CreateIToggleDragActorPlayEnable(FlatBufferBuilder builder, EToggleDragActorPlayType Type = EToggleDragActorPlayType.Enable, Offset<IFixedCameraConfig> CameraConfigOffset = default(Offset<IFixedCameraConfig>), StringOffset TidMainTextOffset = default(StringOffset), StringOffset TidSubTextOffset = default(StringOffset), StringOffset TidHintTextOffset = default(StringOffset), bool KeepDialog = false, bool DisableExit = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddTidHintText(builder, TidHintTextOffset);
		AddTidSubText(builder, TidSubTextOffset);
		AddTidMainText(builder, TidMainTextOffset);
		AddCameraConfig(builder, CameraConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisableExit(builder, DisableExit);
		AddKeepDialog(builder, KeepDialog);
		AddType(builder, Type);
		return EndIToggleDragActorPlayEnable(builder);
	}

	public static void StartIToggleDragActorPlayEnable(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EToggleDragActorPlayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCameraConfig(FlatBufferBuilder builder, Offset<IFixedCameraConfig> cameraConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cameraConfigOffset.Value, 0);
	}

	public static void AddTidMainText(FlatBufferBuilder builder, StringOffset tidMainTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidMainTextOffset.Value, 0);
	}

	public static void AddTidSubText(FlatBufferBuilder builder, StringOffset tidSubTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidSubTextOffset.Value, 0);
	}

	public static void AddTidHintText(FlatBufferBuilder builder, StringOffset tidHintTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tidHintTextOffset.Value, 0);
	}

	public static void AddKeepDialog(FlatBufferBuilder builder, bool keepDialog)
	{
		builder.AddBool(5, keepDialog, false);
	}

	public static void AddDisableExit(FlatBufferBuilder builder, bool disableExit)
	{
		builder.AddBool(6, disableExit, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IToggleDragActorPlayEnable> EndIToggleDragActorPlayEnable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleDragActorPlayEnable>(builder.EndTable());
	}

	public IToggleDragActorPlayEnableT UnPack()
	{
		IToggleDragActorPlayEnableT toggleDragActorPlayEnableT = new IToggleDragActorPlayEnableT();
		UnPackTo(toggleDragActorPlayEnableT);
		return toggleDragActorPlayEnableT;
	}

	public void UnPackTo(IToggleDragActorPlayEnableT _o)
	{
		_o.Type = Type;
		_o.CameraConfig = (CameraConfig.HasValue ? CameraConfig.Value.UnPack() : null);
		_o.TidMainText = TidMainText;
		_o.TidSubText = TidSubText;
		_o.TidHintText = TidHintText;
		_o.KeepDialog = KeepDialog;
		_o.DisableExit = DisableExit;
		_o.NullMask = NullMask;
	}

	public static Offset<IToggleDragActorPlayEnable> Pack(FlatBufferBuilder builder, IToggleDragActorPlayEnableT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFixedCameraConfig> cameraConfigOffset = ((_o.CameraConfig == null) ? default(Offset<IFixedCameraConfig>) : IFixedCameraConfig.Pack(builder, _o.CameraConfig));
		StringOffset tidMainTextOffset = ((_o.TidMainText == null) ? default(StringOffset) : builder.CreateString(_o.TidMainText));
		StringOffset tidSubTextOffset = ((_o.TidSubText == null) ? default(StringOffset) : builder.CreateString(_o.TidSubText));
		StringOffset tidHintTextOffset = ((_o.TidHintText == null) ? default(StringOffset) : builder.CreateString(_o.TidHintText));
		return CreateIToggleDragActorPlayEnable(builder, _o.Type, cameraConfigOffset, tidMainTextOffset, tidSubTextOffset, tidHintTextOffset, _o.KeepDialog, _o.DisableExit, _o.NullMask);
	}
}
