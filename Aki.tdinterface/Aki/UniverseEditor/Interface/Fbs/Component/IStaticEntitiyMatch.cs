using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStaticEntitiyMatch : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEntityCategory? Category
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EEntityCategory CategoryType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEntityCategory.MonsterMatchType;
			}
			return (EEntityCategory)__p.bb.Get(num + __p.bb_pos);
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

	public static IStaticEntitiyMatch GetRootAsIStaticEntitiyMatch(ByteBuffer _bb)
	{
		return GetRootAsIStaticEntitiyMatch(_bb, default);
	}

	public static IStaticEntitiyMatch GetRootAsIStaticEntitiyMatch(ByteBuffer _bb, IStaticEntitiyMatch obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStaticEntitiyMatch __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStaticEntitiyMatch> CreateIStaticEntitiyMatch(FlatBufferBuilder builder, Offset<IEntityCategory> CategoryOffset = default(Offset<IEntityCategory>), EEntityCategory CategoryType = EEntityCategory.MonsterMatchType, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCategory(builder, CategoryOffset);
		AddNullMask(builder, NullMask);
		AddCategoryType(builder, CategoryType);
		return EndIStaticEntitiyMatch(builder);
	}

	public static void StartIStaticEntitiyMatch(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCategory(FlatBufferBuilder builder, Offset<IEntityCategory> categoryOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, categoryOffset.Value, 0);
	}

	public static void AddCategoryType(FlatBufferBuilder builder, EEntityCategory categoryType)
	{
		builder.AddByte(1, (byte)categoryType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IStaticEntitiyMatch> EndIStaticEntitiyMatch(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStaticEntitiyMatch>(builder.EndTable());
	}

	public IStaticEntitiyMatchT UnPack()
	{
		IStaticEntitiyMatchT staticEntitiyMatchT = new IStaticEntitiyMatchT();
		UnPackTo(staticEntitiyMatchT);
		return staticEntitiyMatchT;
	}

	public void UnPackTo(IStaticEntitiyMatchT _o)
	{
		_o.Category = (Category.HasValue ? Category.Value.UnPack() : null);
		_o.CategoryType = CategoryType;
		_o.NullMask = NullMask;
	}

	public static Offset<IStaticEntitiyMatch> Pack(FlatBufferBuilder builder, IStaticEntitiyMatchT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityCategory> categoryOffset = ((_o.Category == null) ? default(Offset<IEntityCategory>) : IEntityCategory.Pack(builder, _o.Category));
		return CreateIStaticEntitiyMatch(builder, categoryOffset, _o.CategoryType, _o.NullMask);
	}
}
