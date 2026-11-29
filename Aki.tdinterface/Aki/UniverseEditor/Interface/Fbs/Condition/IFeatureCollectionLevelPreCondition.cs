using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IFeatureCollectionLevelPreCondition : IFlatbufferObject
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

	public int Id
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

	public int Level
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

	public static IFeatureCollectionLevelPreCondition GetRootAsIFeatureCollectionLevelPreCondition(ByteBuffer _bb)
	{
		return GetRootAsIFeatureCollectionLevelPreCondition(_bb, default);
	}

	public static IFeatureCollectionLevelPreCondition GetRootAsIFeatureCollectionLevelPreCondition(ByteBuffer _bb, IFeatureCollectionLevelPreCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFeatureCollectionLevelPreCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFeatureCollectionLevelPreCondition> CreateIFeatureCollectionLevelPreCondition(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int Id = 0, ECompare Compare = ECompare.Eq, int Level = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLevel(builder, Level);
		AddId(builder, Id);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIFeatureCollectionLevelPreCondition(builder);
	}

	public static void StartIFeatureCollectionLevelPreCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(3, level, 0);
	}

	public static Offset<IFeatureCollectionLevelPreCondition> EndIFeatureCollectionLevelPreCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFeatureCollectionLevelPreCondition>(builder.EndTable());
	}

	public IFeatureCollectionLevelPreConditionT UnPack()
	{
		IFeatureCollectionLevelPreConditionT featureCollectionLevelPreConditionT = new IFeatureCollectionLevelPreConditionT();
		UnPackTo(featureCollectionLevelPreConditionT);
		return featureCollectionLevelPreConditionT;
	}

	public void UnPackTo(IFeatureCollectionLevelPreConditionT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Compare = Compare;
		_o.Level = Level;
	}

	public static Offset<IFeatureCollectionLevelPreCondition> Pack(FlatBufferBuilder builder, IFeatureCollectionLevelPreConditionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFeatureCollectionLevelPreCondition(builder, _o.Type, _o.Id, _o.Compare, _o.Level);
	}
}
