using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionRogueRandomEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return (ETalkOptionParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OptionId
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

	public static ITalkOptionRogueRandomEvent GetRootAsITalkOptionRogueRandomEvent(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionRogueRandomEvent(_bb, default);
	}

	public static ITalkOptionRogueRandomEvent GetRootAsITalkOptionRogueRandomEvent(ByteBuffer _bb, ITalkOptionRogueRandomEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionRogueRandomEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionRogueRandomEvent> CreateITalkOptionRogueRandomEvent(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed, int OptionId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOptionId(builder, OptionId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITalkOptionRogueRandomEvent(builder);
	}

	public static void StartITalkOptionRogueRandomEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOptionId(FlatBufferBuilder builder, int optionId)
	{
		builder.AddInt(1, optionId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITalkOptionRogueRandomEvent> EndITalkOptionRogueRandomEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionRogueRandomEvent>(builder.EndTable());
	}

	public ITalkOptionRogueRandomEventT UnPack()
	{
		ITalkOptionRogueRandomEventT talkOptionRogueRandomEventT = new ITalkOptionRogueRandomEventT();
		UnPackTo(talkOptionRogueRandomEventT);
		return talkOptionRogueRandomEventT;
	}

	public void UnPackTo(ITalkOptionRogueRandomEventT _o)
	{
		_o.Type = Type;
		_o.OptionId = OptionId;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkOptionRogueRandomEvent> Pack(FlatBufferBuilder builder, ITalkOptionRogueRandomEventT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionRogueRandomEvent(builder, _o.Type, _o.OptionId, _o.NullMask);
	}
}
