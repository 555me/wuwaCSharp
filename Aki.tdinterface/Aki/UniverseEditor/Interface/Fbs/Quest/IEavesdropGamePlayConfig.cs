using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEavesdropGamePlayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialGamePlayConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialGamePlayConfigType.Stalking;
			}
			return (ESpecialGamePlayConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EavesdropEntityId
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

	public int HintRangeEntityId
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

	public int ListenableRangeEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TooCloseRangeEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HintTag
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ListenableTag
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TooCloseTag
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ListenedTag
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EavesdroppingTag
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool BlockInteractOnListen
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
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

	public static IEavesdropGamePlayConfig GetRootAsIEavesdropGamePlayConfig(ByteBuffer _bb)
	{
		return GetRootAsIEavesdropGamePlayConfig(_bb, default);
	}

	public static IEavesdropGamePlayConfig GetRootAsIEavesdropGamePlayConfig(ByteBuffer _bb, IEavesdropGamePlayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEavesdropGamePlayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEavesdropGamePlayConfig> CreateIEavesdropGamePlayConfig(FlatBufferBuilder builder, ESpecialGamePlayConfigType Type = ESpecialGamePlayConfigType.Stalking, int EavesdropEntityId = 0, int HintRangeEntityId = 0, int ListenableRangeEntityId = 0, int TooCloseRangeEntityId = 0, int HintTag = 0, int ListenableTag = 0, int TooCloseTag = 0, int ListenedTag = 0, int EavesdroppingTag = 0, bool BlockInteractOnListen = false, byte NullMask = 0)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddEavesdroppingTag(builder, EavesdroppingTag);
		AddListenedTag(builder, ListenedTag);
		AddTooCloseTag(builder, TooCloseTag);
		AddListenableTag(builder, ListenableTag);
		AddHintTag(builder, HintTag);
		AddTooCloseRangeEntityId(builder, TooCloseRangeEntityId);
		AddListenableRangeEntityId(builder, ListenableRangeEntityId);
		AddHintRangeEntityId(builder, HintRangeEntityId);
		AddEavesdropEntityId(builder, EavesdropEntityId);
		AddNullMask(builder, NullMask);
		AddBlockInteractOnListen(builder, BlockInteractOnListen);
		AddType(builder, Type);
		return EndIEavesdropGamePlayConfig(builder);
	}

	public static void StartIEavesdropGamePlayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecialGamePlayConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEavesdropEntityId(FlatBufferBuilder builder, int eavesdropEntityId)
	{
		builder.AddInt(1, eavesdropEntityId, 0);
	}

	public static void AddHintRangeEntityId(FlatBufferBuilder builder, int hintRangeEntityId)
	{
		builder.AddInt(2, hintRangeEntityId, 0);
	}

	public static void AddListenableRangeEntityId(FlatBufferBuilder builder, int listenableRangeEntityId)
	{
		builder.AddInt(3, listenableRangeEntityId, 0);
	}

	public static void AddTooCloseRangeEntityId(FlatBufferBuilder builder, int tooCloseRangeEntityId)
	{
		builder.AddInt(4, tooCloseRangeEntityId, 0);
	}

	public static void AddHintTag(FlatBufferBuilder builder, int hintTag)
	{
		builder.AddInt(5, hintTag, 0);
	}

	public static void AddListenableTag(FlatBufferBuilder builder, int listenableTag)
	{
		builder.AddInt(6, listenableTag, 0);
	}

	public static void AddTooCloseTag(FlatBufferBuilder builder, int tooCloseTag)
	{
		builder.AddInt(7, tooCloseTag, 0);
	}

	public static void AddListenedTag(FlatBufferBuilder builder, int listenedTag)
	{
		builder.AddInt(8, listenedTag, 0);
	}

	public static void AddEavesdroppingTag(FlatBufferBuilder builder, int eavesdroppingTag)
	{
		builder.AddInt(9, eavesdroppingTag, 0);
	}

	public static void AddBlockInteractOnListen(FlatBufferBuilder builder, bool blockInteractOnListen)
	{
		builder.AddBool(10, blockInteractOnListen, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IEavesdropGamePlayConfig> EndIEavesdropGamePlayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEavesdropGamePlayConfig>(builder.EndTable());
	}

	public IEavesdropGamePlayConfigT UnPack()
	{
		IEavesdropGamePlayConfigT eavesdropGamePlayConfigT = new IEavesdropGamePlayConfigT();
		UnPackTo(eavesdropGamePlayConfigT);
		return eavesdropGamePlayConfigT;
	}

	public void UnPackTo(IEavesdropGamePlayConfigT _o)
	{
		_o.Type = Type;
		_o.EavesdropEntityId = EavesdropEntityId;
		_o.HintRangeEntityId = HintRangeEntityId;
		_o.ListenableRangeEntityId = ListenableRangeEntityId;
		_o.TooCloseRangeEntityId = TooCloseRangeEntityId;
		_o.HintTag = HintTag;
		_o.ListenableTag = ListenableTag;
		_o.TooCloseTag = TooCloseTag;
		_o.ListenedTag = ListenedTag;
		_o.EavesdroppingTag = EavesdroppingTag;
		_o.BlockInteractOnListen = BlockInteractOnListen;
		_o.NullMask = NullMask;
	}

	public static Offset<IEavesdropGamePlayConfig> Pack(FlatBufferBuilder builder, IEavesdropGamePlayConfigT _o)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEavesdropGamePlayConfig(builder, _o.Type, _o.EavesdropEntityId, _o.HintRangeEntityId, _o.ListenableRangeEntityId, _o.TooCloseRangeEntityId, _o.HintTag, _o.ListenableTag, _o.TooCloseTag, _o.ListenedTag, _o.EavesdroppingTag, _o.BlockInteractOnListen, _o.NullMask);
	}
}
