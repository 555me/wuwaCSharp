using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBattleTagConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public int TagConfigId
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

	public int DelayTime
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

	public static ISetBattleTagConfig GetRootAsISetBattleTagConfig(ByteBuffer _bb)
	{
		return GetRootAsISetBattleTagConfig(_bb, default);
	}

	public static ISetBattleTagConfig GetRootAsISetBattleTagConfig(ByteBuffer _bb, ISetBattleTagConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBattleTagConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetBattleTagConfig> CreateISetBattleTagConfig(FlatBufferBuilder builder, int EntityId = 0, int TagConfigId = 0, int DelayTime = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDelayTime(builder, DelayTime);
		AddTagConfigId(builder, TagConfigId);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		return EndISetBattleTagConfig(builder);
	}

	public static void StartISetBattleTagConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddTagConfigId(FlatBufferBuilder builder, int tagConfigId)
	{
		builder.AddInt(1, tagConfigId, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, int delayTime)
	{
		builder.AddInt(2, delayTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISetBattleTagConfig> EndISetBattleTagConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetBattleTagConfig>(builder.EndTable());
	}

	public ISetBattleTagConfigT UnPack()
	{
		ISetBattleTagConfigT setBattleTagConfigT = new ISetBattleTagConfigT();
		UnPackTo(setBattleTagConfigT);
		return setBattleTagConfigT;
	}

	public void UnPackTo(ISetBattleTagConfigT _o)
	{
		_o.EntityId = EntityId;
		_o.TagConfigId = TagConfigId;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetBattleTagConfig> Pack(FlatBufferBuilder builder, ISetBattleTagConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetBattleTagConfig(builder, _o.EntityId, _o.TagConfigId, _o.DelayTime, _o.NullMask);
	}
}
