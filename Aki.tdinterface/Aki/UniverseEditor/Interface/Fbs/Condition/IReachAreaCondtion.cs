using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IReachAreaCondtion : IFlatbufferObject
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

	public int RangeEntityId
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

	public static IReachAreaCondtion GetRootAsIReachAreaCondtion(ByteBuffer _bb)
	{
		return GetRootAsIReachAreaCondtion(_bb, default);
	}

	public static IReachAreaCondtion GetRootAsIReachAreaCondtion(ByteBuffer _bb, IReachAreaCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReachAreaCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReachAreaCondtion> CreateIReachAreaCondtion(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int RangeEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRangeEntityId(builder, RangeEntityId);
		AddType(builder, Type);
		return EndIReachAreaCondtion(builder);
	}

	public static void StartIReachAreaCondtion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeEntityId(FlatBufferBuilder builder, int rangeEntityId)
	{
		builder.AddInt(1, rangeEntityId, 0);
	}

	public static Offset<IReachAreaCondtion> EndIReachAreaCondtion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReachAreaCondtion>(builder.EndTable());
	}

	public IReachAreaCondtionT UnPack()
	{
		IReachAreaCondtionT reachAreaCondtionT = new IReachAreaCondtionT();
		UnPackTo(reachAreaCondtionT);
		return reachAreaCondtionT;
	}

	public void UnPackTo(IReachAreaCondtionT _o)
	{
		_o.Type = Type;
		_o.RangeEntityId = RangeEntityId;
	}

	public static Offset<IReachAreaCondtion> Pack(FlatBufferBuilder builder, IReachAreaCondtionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIReachAreaCondtion(builder, _o.Type, _o.RangeEntityId);
	}
}
