using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendBattleEventsForMonsterSummonConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TagConfigId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DelayTime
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

	public static ISendBattleEventsForMonsterSummonConfig GetRootAsISendBattleEventsForMonsterSummonConfig(ByteBuffer _bb)
	{
		return GetRootAsISendBattleEventsForMonsterSummonConfig(_bb, default);
	}

	public static ISendBattleEventsForMonsterSummonConfig GetRootAsISendBattleEventsForMonsterSummonConfig(ByteBuffer _bb, ISendBattleEventsForMonsterSummonConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendBattleEventsForMonsterSummonConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISendBattleEventsForMonsterSummonConfig> CreateISendBattleEventsForMonsterSummonConfig(FlatBufferBuilder builder, int TagConfigId = 0, int DelayTime = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDelayTime(builder, DelayTime);
		AddTagConfigId(builder, TagConfigId);
		AddNullMask(builder, NullMask);
		return EndISendBattleEventsForMonsterSummonConfig(builder);
	}

	public static void StartISendBattleEventsForMonsterSummonConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTagConfigId(FlatBufferBuilder builder, int tagConfigId)
	{
		builder.AddInt(0, tagConfigId, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, int delayTime)
	{
		builder.AddInt(1, delayTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISendBattleEventsForMonsterSummonConfig> EndISendBattleEventsForMonsterSummonConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendBattleEventsForMonsterSummonConfig>(builder.EndTable());
	}

	public ISendBattleEventsForMonsterSummonConfigT UnPack()
	{
		ISendBattleEventsForMonsterSummonConfigT sendBattleEventsForMonsterSummonConfigT = new ISendBattleEventsForMonsterSummonConfigT();
		UnPackTo(sendBattleEventsForMonsterSummonConfigT);
		return sendBattleEventsForMonsterSummonConfigT;
	}

	public void UnPackTo(ISendBattleEventsForMonsterSummonConfigT _o)
	{
		_o.TagConfigId = TagConfigId;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ISendBattleEventsForMonsterSummonConfig> Pack(FlatBufferBuilder builder, ISendBattleEventsForMonsterSummonConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISendBattleEventsForMonsterSummonConfig(builder, _o.TagConfigId, _o.DelayTime, _o.NullMask);
	}
}
