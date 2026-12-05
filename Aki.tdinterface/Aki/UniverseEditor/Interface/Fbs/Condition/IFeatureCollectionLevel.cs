using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IFeatureCollectionLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFormationRoleInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFormationRoleInfoType.RoleLevel;
			}
			return (EFormationRoleInfoType)__p.bb.Get(num + __p.bb_pos);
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

	public static IFeatureCollectionLevel GetRootAsIFeatureCollectionLevel(ByteBuffer _bb)
	{
		return GetRootAsIFeatureCollectionLevel(_bb, default);
	}

	public static IFeatureCollectionLevel GetRootAsIFeatureCollectionLevel(ByteBuffer _bb, IFeatureCollectionLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFeatureCollectionLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFeatureCollectionLevel> CreateIFeatureCollectionLevel(FlatBufferBuilder builder, EFormationRoleInfoType Type = EFormationRoleInfoType.RoleLevel, int Id = 0, ECompare Compare = ECompare.Eq, int Level = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddLevel(builder, Level);
		AddId(builder, Id);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIFeatureCollectionLevel(builder);
	}

	public static void StartIFeatureCollectionLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFormationRoleInfoType type)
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

	public static Offset<IFeatureCollectionLevel> EndIFeatureCollectionLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFeatureCollectionLevel>(builder.EndTable());
	}

	public IFeatureCollectionLevelT UnPack()
	{
		IFeatureCollectionLevelT featureCollectionLevelT = new IFeatureCollectionLevelT();
		UnPackTo(featureCollectionLevelT);
		return featureCollectionLevelT;
	}

	public void UnPackTo(IFeatureCollectionLevelT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Compare = Compare;
		_o.Level = Level;
	}

	public static Offset<IFeatureCollectionLevel> Pack(FlatBufferBuilder builder, IFeatureCollectionLevelT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFeatureCollectionLevel(builder, _o.Type, _o.Id, _o.Compare, _o.Level);
	}
}
