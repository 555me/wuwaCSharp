using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDetectBattleTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDetectBattleConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDetectBattleConditionType.DetectBattleTag;
			}
			return (EDetectBattleConditionType)__p.bb.Get(num + __p.bb_pos);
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

	public IDetectBattleMonsterOnGround? TagOption
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDetectBattleMonsterOnGround).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float MaxWaitTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDetectBattleTag GetRootAsIDetectBattleTag(ByteBuffer _bb)
	{
		return GetRootAsIDetectBattleTag(_bb, default);
	}

	public static IDetectBattleTag GetRootAsIDetectBattleTag(ByteBuffer _bb, IDetectBattleTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDetectBattleTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDetectBattleTag> CreateIDetectBattleTag(FlatBufferBuilder builder, EDetectBattleConditionType Type = EDetectBattleConditionType.DetectBattleTag, int EntityId = 0, Offset<IDetectBattleMonsterOnGround> TagOptionOffset = default(Offset<IDetectBattleMonsterOnGround>), float MaxWaitTime = 0f)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMaxWaitTime(builder, MaxWaitTime);
		AddTagOption(builder, TagOptionOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIDetectBattleTag(builder);
	}

	public static void StartIDetectBattleTag(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EDetectBattleConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddTagOption(FlatBufferBuilder builder, Offset<IDetectBattleMonsterOnGround> tagOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tagOptionOffset.Value, 0);
	}

	public static void AddMaxWaitTime(FlatBufferBuilder builder, float maxWaitTime)
	{
		builder.AddFloat(3, maxWaitTime, 0.0);
	}

	public static Offset<IDetectBattleTag> EndIDetectBattleTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDetectBattleTag>(builder.EndTable());
	}

	public IDetectBattleTagT UnPack()
	{
		IDetectBattleTagT detectBattleTagT = new IDetectBattleTagT();
		UnPackTo(detectBattleTagT);
		return detectBattleTagT;
	}

	public void UnPackTo(IDetectBattleTagT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.TagOption = (TagOption.HasValue ? TagOption.Value.UnPack() : null);
		_o.MaxWaitTime = MaxWaitTime;
	}

	public static Offset<IDetectBattleTag> Pack(FlatBufferBuilder builder, IDetectBattleTagT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDetectBattleMonsterOnGround> tagOptionOffset = ((_o.TagOption == null) ? default(Offset<IDetectBattleMonsterOnGround>) : IDetectBattleMonsterOnGround.Pack(builder, _o.TagOption));
		return CreateIDetectBattleTag(builder, _o.Type, _o.EntityId, tagOptionOffset, _o.MaxWaitTime);
	}
}
