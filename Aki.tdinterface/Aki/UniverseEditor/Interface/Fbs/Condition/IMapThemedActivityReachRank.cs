using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IMapThemedActivityReachRank : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetRank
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMapThemedActivityReachRank GetRootAsIMapThemedActivityReachRank(ByteBuffer _bb)
	{
		return GetRootAsIMapThemedActivityReachRank(_bb, default);
	}

	public static IMapThemedActivityReachRank GetRootAsIMapThemedActivityReachRank(ByteBuffer _bb, IMapThemedActivityReachRank obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMapThemedActivityReachRank __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMapThemedActivityReachRank> CreateIMapThemedActivityReachRank(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int TargetRank = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetRank(builder, TargetRank);
		AddType(builder, Type);
		return EndIMapThemedActivityReachRank(builder);
	}

	public static void StartIMapThemedActivityReachRank(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetRank(FlatBufferBuilder builder, int targetRank)
	{
		builder.AddInt(1, targetRank, 0);
	}

	public static Offset<IMapThemedActivityReachRank> EndIMapThemedActivityReachRank(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMapThemedActivityReachRank>(builder.EndTable());
	}

	public IMapThemedActivityReachRankT UnPack()
	{
		IMapThemedActivityReachRankT mapThemedActivityReachRankT = new IMapThemedActivityReachRankT();
		UnPackTo(mapThemedActivityReachRankT);
		return mapThemedActivityReachRankT;
	}

	public void UnPackTo(IMapThemedActivityReachRankT _o)
	{
		_o.Type = Type;
		_o.TargetRank = TargetRank;
	}

	public static Offset<IMapThemedActivityReachRank> Pack(FlatBufferBuilder builder, IMapThemedActivityReachRankT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMapThemedActivityReachRank(builder, _o.Type, _o.TargetRank);
	}
}
