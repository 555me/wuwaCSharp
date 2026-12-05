using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public static ICheckEntityReward GetRootAsICheckEntityReward(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityReward(_bb, default);
	}

	public static ICheckEntityReward GetRootAsICheckEntityReward(ByteBuffer _bb, ICheckEntityReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEntityReward> CreateICheckEntityReward(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int EntityId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICheckEntityReward(builder);
	}

	public static void StartICheckEntityReward(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICheckEntityReward> EndICheckEntityReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityReward>(builder.EndTable());
	}

	public ICheckEntityRewardT UnPack()
	{
		ICheckEntityRewardT checkEntityRewardT = new ICheckEntityRewardT();
		UnPackTo(checkEntityRewardT);
		return checkEntityRewardT;
	}

	public void UnPackTo(ICheckEntityRewardT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckEntityReward> Pack(FlatBufferBuilder builder, ICheckEntityRewardT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckEntityReward(builder, _o.Type, _o.EntityId, _o.NullMask);
	}
}
