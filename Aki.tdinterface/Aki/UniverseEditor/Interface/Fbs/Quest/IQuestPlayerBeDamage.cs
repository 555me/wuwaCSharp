using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestPlayerBeDamage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerHitStatisticsType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerHitStatisticsType.HitCount;
			}
			return (EPlayerHitStatisticsType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayerDamageInfoType StatisticsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPlayerDamageInfoType.DamagePoint;
			}
			return (EPlayerDamageInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestPlayerBeDamage GetRootAsIQuestPlayerBeDamage(ByteBuffer _bb)
	{
		return GetRootAsIQuestPlayerBeDamage(_bb, default);
	}

	public static IQuestPlayerBeDamage GetRootAsIQuestPlayerBeDamage(ByteBuffer _bb, IQuestPlayerBeDamage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestPlayerBeDamage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestPlayerBeDamage> CreateIQuestPlayerBeDamage(FlatBufferBuilder builder, EPlayerHitStatisticsType Type = EPlayerHitStatisticsType.HitCount, EPlayerDamageInfoType StatisticsType = EPlayerDamageInfoType.DamagePoint)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStatisticsType(builder, StatisticsType);
		AddType(builder, Type);
		return EndIQuestPlayerBeDamage(builder);
	}

	public static void StartIQuestPlayerBeDamage(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerHitStatisticsType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStatisticsType(FlatBufferBuilder builder, EPlayerDamageInfoType statisticsType)
	{
		builder.AddByte(1, (byte)statisticsType, (byte)0);
	}

	public static Offset<IQuestPlayerBeDamage> EndIQuestPlayerBeDamage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestPlayerBeDamage>(builder.EndTable());
	}

	public IQuestPlayerBeDamageT UnPack()
	{
		IQuestPlayerBeDamageT questPlayerBeDamageT = new IQuestPlayerBeDamageT();
		UnPackTo(questPlayerBeDamageT);
		return questPlayerBeDamageT;
	}

	public void UnPackTo(IQuestPlayerBeDamageT _o)
	{
		_o.Type = Type;
		_o.StatisticsType = StatisticsType;
	}

	public static Offset<IQuestPlayerBeDamage> Pack(FlatBufferBuilder builder, IQuestPlayerBeDamageT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestPlayerBeDamage(builder, _o.Type, _o.StatisticsType);
	}
}
