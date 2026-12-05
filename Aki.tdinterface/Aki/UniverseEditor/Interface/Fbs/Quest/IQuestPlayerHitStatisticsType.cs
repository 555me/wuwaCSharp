using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestPlayerHitStatisticsType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestPlayerHitStatisticsType GetRootAsIQuestPlayerHitStatisticsType(ByteBuffer _bb)
	{
		return GetRootAsIQuestPlayerHitStatisticsType(_bb, default);
	}

	public static IQuestPlayerHitStatisticsType GetRootAsIQuestPlayerHitStatisticsType(ByteBuffer _bb, IQuestPlayerHitStatisticsType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestPlayerHitStatisticsType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestPlayerHitStatisticsType> CreateIQuestPlayerHitStatisticsType(FlatBufferBuilder builder, EPlayerHitStatisticsType Type = EPlayerHitStatisticsType.HitCount)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQuestPlayerHitStatisticsType(builder);
	}

	public static void StartIQuestPlayerHitStatisticsType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerHitStatisticsType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQuestPlayerHitStatisticsType> EndIQuestPlayerHitStatisticsType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestPlayerHitStatisticsType>(builder.EndTable());
	}

	public IQuestPlayerHitStatisticsTypeT UnPack()
	{
		IQuestPlayerHitStatisticsTypeT questPlayerHitStatisticsTypeT = new IQuestPlayerHitStatisticsTypeT();
		UnPackTo(questPlayerHitStatisticsTypeT);
		return questPlayerHitStatisticsTypeT;
	}

	public void UnPackTo(IQuestPlayerHitStatisticsTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQuestPlayerHitStatisticsType> Pack(FlatBufferBuilder builder, IQuestPlayerHitStatisticsTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestPlayerHitStatisticsType(builder, _o.Type);
	}
}
