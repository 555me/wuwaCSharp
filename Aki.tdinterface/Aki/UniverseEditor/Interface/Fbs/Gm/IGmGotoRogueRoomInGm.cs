using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGmGotoRogueRoomInGm : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RoomId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RoomType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGmGotoRogueRoomInGm GetRootAsIGmGotoRogueRoomInGm(ByteBuffer _bb)
	{
		return GetRootAsIGmGotoRogueRoomInGm(_bb, default);
	}

	public static IGmGotoRogueRoomInGm GetRootAsIGmGotoRogueRoomInGm(ByteBuffer _bb, IGmGotoRogueRoomInGm obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGmGotoRogueRoomInGm __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRoomTypeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRoomTypeArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IGmGotoRogueRoomInGm> CreateIGmGotoRogueRoomInGm(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int RoomId = 0, StringOffset RoomTypeOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRoomType(builder, RoomTypeOffset);
		AddRoomId(builder, RoomId);
		AddType(builder, Type);
		return EndIGmGotoRogueRoomInGm(builder);
	}

	public static void StartIGmGotoRogueRoomInGm(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoomId(FlatBufferBuilder builder, int roomId)
	{
		builder.AddInt(1, roomId, 0);
	}

	public static void AddRoomType(FlatBufferBuilder builder, StringOffset roomTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, roomTypeOffset.Value, 0);
	}

	public static Offset<IGmGotoRogueRoomInGm> EndIGmGotoRogueRoomInGm(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGmGotoRogueRoomInGm>(builder.EndTable());
	}

	public IGmGotoRogueRoomInGmT UnPack()
	{
		IGmGotoRogueRoomInGmT gmGotoRogueRoomInGmT = new IGmGotoRogueRoomInGmT();
		UnPackTo(gmGotoRogueRoomInGmT);
		return gmGotoRogueRoomInGmT;
	}

	public void UnPackTo(IGmGotoRogueRoomInGmT _o)
	{
		_o.Type = Type;
		_o.RoomId = RoomId;
		_o.RoomType = RoomType;
	}

	public static Offset<IGmGotoRogueRoomInGm> Pack(FlatBufferBuilder builder, IGmGotoRogueRoomInGmT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset roomTypeOffset = ((_o.RoomType == null) ? default(StringOffset) : builder.CreateString(_o.RoomType));
		return CreateIGmGotoRogueRoomInGm(builder, _o.Type, _o.RoomId, roomTypeOffset);
	}
}
