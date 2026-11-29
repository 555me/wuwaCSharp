using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareFishingTechLevel : IFlatbufferObject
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

	public int TechId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TechLevel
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareFishingTechLevel GetRootAsICompareFishingTechLevel(ByteBuffer _bb)
	{
		return GetRootAsICompareFishingTechLevel(_bb, default);
	}

	public static ICompareFishingTechLevel GetRootAsICompareFishingTechLevel(ByteBuffer _bb, ICompareFishingTechLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareFishingTechLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareFishingTechLevel> CreateICompareFishingTechLevel(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int TechId = 0, ECompare Compare = ECompare.Eq, int TechLevel = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTechLevel(builder, TechLevel);
		AddTechId(builder, TechId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareFishingTechLevel(builder);
	}

	public static void StartICompareFishingTechLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTechId(FlatBufferBuilder builder, int techId)
	{
		builder.AddInt(1, techId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddTechLevel(FlatBufferBuilder builder, int techLevel)
	{
		builder.AddInt(3, techLevel, 0);
	}

	public static Offset<ICompareFishingTechLevel> EndICompareFishingTechLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareFishingTechLevel>(builder.EndTable());
	}

	public ICompareFishingTechLevelT UnPack()
	{
		ICompareFishingTechLevelT compareFishingTechLevelT = new ICompareFishingTechLevelT();
		UnPackTo(compareFishingTechLevelT);
		return compareFishingTechLevelT;
	}

	public void UnPackTo(ICompareFishingTechLevelT _o)
	{
		_o.Type = Type;
		_o.TechId = TechId;
		_o.Compare = Compare;
		_o.TechLevel = TechLevel;
	}

	public static Offset<ICompareFishingTechLevel> Pack(FlatBufferBuilder builder, ICompareFishingTechLevelT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareFishingTechLevel(builder, _o.Type, _o.TechId, _o.Compare, _o.TechLevel);
	}
}
