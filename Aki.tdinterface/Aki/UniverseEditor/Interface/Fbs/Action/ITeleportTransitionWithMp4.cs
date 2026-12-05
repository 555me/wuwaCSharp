using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithMp4 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mp4Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsFadeInScreenAfterTeleport
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ReplayWhenReLogin
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IMp4BackgroundColor? BackgroundColor
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4BackgroundColor).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public EAfterTeleportScreenColor AfterTeleportScreenColor
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EAfterTeleportScreenColor.Black;
			}
			return (EAfterTeleportScreenColor)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ITeleportTransitionWithMp4 GetRootAsITeleportTransitionWithMp4(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithMp4(_bb, default);
	}

	public static ITeleportTransitionWithMp4 GetRootAsITeleportTransitionWithMp4(ByteBuffer _bb, ITeleportTransitionWithMp4 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithMp4 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMp4PathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMp4PathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITeleportTransitionWithMp4> CreateITeleportTransitionWithMp4(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, StringOffset Mp4PathOffset = default(StringOffset), bool IsFadeInScreenAfterTeleport = false, bool ReplayWhenReLogin = false, IMp4BackgroundColorT BackgroundColor = null, EAfterTeleportScreenColor AfterTeleportScreenColor = EAfterTeleportScreenColor.Black, byte NullMask = 0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddBackgroundColor(builder, IMp4BackgroundColor.Pack(builder, BackgroundColor));
		AddMp4Path(builder, Mp4PathOffset);
		AddNullMask(builder, NullMask);
		AddAfterTeleportScreenColor(builder, AfterTeleportScreenColor);
		AddReplayWhenReLogin(builder, ReplayWhenReLogin);
		AddIsFadeInScreenAfterTeleport(builder, IsFadeInScreenAfterTeleport);
		AddType(builder, Type);
		return EndITeleportTransitionWithMp4(builder);
	}

	public static void StartITeleportTransitionWithMp4(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMp4Path(FlatBufferBuilder builder, StringOffset mp4PathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mp4PathOffset.Value, 0);
	}

	public static void AddIsFadeInScreenAfterTeleport(FlatBufferBuilder builder, bool isFadeInScreenAfterTeleport)
	{
		builder.AddBool(2, isFadeInScreenAfterTeleport, false);
	}

	public static void AddReplayWhenReLogin(FlatBufferBuilder builder, bool replayWhenReLogin)
	{
		builder.AddBool(3, replayWhenReLogin, false);
	}

	public static void AddBackgroundColor(FlatBufferBuilder builder, Offset<IMp4BackgroundColor> backgroundColorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(4, backgroundColorOffset.Value, 0);
	}

	public static void AddAfterTeleportScreenColor(FlatBufferBuilder builder, EAfterTeleportScreenColor afterTeleportScreenColor)
	{
		builder.AddByte(5, (byte)afterTeleportScreenColor, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ITeleportTransitionWithMp4> EndITeleportTransitionWithMp4(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithMp4>(builder.EndTable());
	}

	public ITeleportTransitionWithMp4T UnPack()
	{
		ITeleportTransitionWithMp4T teleportTransitionWithMp4T = new ITeleportTransitionWithMp4T();
		UnPackTo(teleportTransitionWithMp4T);
		return teleportTransitionWithMp4T;
	}

	public void UnPackTo(ITeleportTransitionWithMp4T _o)
	{
		_o.Type = Type;
		_o.Mp4Path = Mp4Path;
		_o.IsFadeInScreenAfterTeleport = IsFadeInScreenAfterTeleport;
		_o.ReplayWhenReLogin = ReplayWhenReLogin;
		_o.BackgroundColor = (BackgroundColor.HasValue ? BackgroundColor.Value.UnPack() : null);
		_o.AfterTeleportScreenColor = AfterTeleportScreenColor;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportTransitionWithMp4> Pack(FlatBufferBuilder builder, ITeleportTransitionWithMp4T _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset mp4PathOffset = ((_o.Mp4Path == null) ? default(StringOffset) : builder.CreateString(_o.Mp4Path));
		return CreateITeleportTransitionWithMp4(builder, _o.Type, mp4PathOffset, _o.IsFadeInScreenAfterTeleport, _o.ReplayWhenReLogin, _o.BackgroundColor, _o.AfterTeleportScreenColor, _o.NullMask);
	}
}
