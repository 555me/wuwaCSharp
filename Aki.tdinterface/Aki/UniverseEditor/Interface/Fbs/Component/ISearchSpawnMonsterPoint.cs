using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISearchSpawnMonsterPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERangeConstraint Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERangeConstraint.SearchSpawnMonsterPoint;
			}
			return (ERangeConstraint)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Radius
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

	public int TagId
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

	public static ISearchSpawnMonsterPoint GetRootAsISearchSpawnMonsterPoint(ByteBuffer _bb)
	{
		return GetRootAsISearchSpawnMonsterPoint(_bb, default);
	}

	public static ISearchSpawnMonsterPoint GetRootAsISearchSpawnMonsterPoint(ByteBuffer _bb, ISearchSpawnMonsterPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISearchSpawnMonsterPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISearchSpawnMonsterPoint> CreateISearchSpawnMonsterPoint(FlatBufferBuilder builder, ERangeConstraint Type = ERangeConstraint.SearchSpawnMonsterPoint, int Radius = 0, int TagId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTagId(builder, TagId);
		AddRadius(builder, Radius);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndISearchSpawnMonsterPoint(builder);
	}

	public static void StartISearchSpawnMonsterPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ERangeConstraint type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(1, radius, 0);
	}

	public static void AddTagId(FlatBufferBuilder builder, int tagId)
	{
		builder.AddInt(2, tagId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISearchSpawnMonsterPoint> EndISearchSpawnMonsterPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISearchSpawnMonsterPoint>(builder.EndTable());
	}

	public ISearchSpawnMonsterPointT UnPack()
	{
		ISearchSpawnMonsterPointT searchSpawnMonsterPointT = new ISearchSpawnMonsterPointT();
		UnPackTo(searchSpawnMonsterPointT);
		return searchSpawnMonsterPointT;
	}

	public void UnPackTo(ISearchSpawnMonsterPointT _o)
	{
		_o.Type = Type;
		_o.Radius = Radius;
		_o.TagId = TagId;
		_o.NullMask = NullMask;
	}

	public static Offset<ISearchSpawnMonsterPoint> Pack(FlatBufferBuilder builder, ISearchSpawnMonsterPointT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISearchSpawnMonsterPoint(builder, _o.Type, _o.Radius, _o.TagId, _o.NullMask);
	}
}
