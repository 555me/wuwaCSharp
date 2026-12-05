using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityCategoryWeight : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IStaticEntitiyMatch? EntitiyMatch
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IStaticEntitiyMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Weight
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

	public static IEntityCategoryWeight GetRootAsIEntityCategoryWeight(ByteBuffer _bb)
	{
		return GetRootAsIEntityCategoryWeight(_bb, default);
	}

	public static IEntityCategoryWeight GetRootAsIEntityCategoryWeight(ByteBuffer _bb, IEntityCategoryWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityCategoryWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityCategoryWeight> CreateIEntityCategoryWeight(FlatBufferBuilder builder, Offset<IStaticEntitiyMatch> EntitiyMatchOffset = default(Offset<IStaticEntitiyMatch>), int Weight = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWeight(builder, Weight);
		AddEntitiyMatch(builder, EntitiyMatchOffset);
		return EndIEntityCategoryWeight(builder);
	}

	public static void StartIEntityCategoryWeight(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntitiyMatch(FlatBufferBuilder builder, Offset<IStaticEntitiyMatch> entitiyMatchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entitiyMatchOffset.Value, 0);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(1, weight, 0);
	}

	public static Offset<IEntityCategoryWeight> EndIEntityCategoryWeight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityCategoryWeight>(builder.EndTable());
	}

	public IEntityCategoryWeightT UnPack()
	{
		IEntityCategoryWeightT entityCategoryWeightT = new IEntityCategoryWeightT();
		UnPackTo(entityCategoryWeightT);
		return entityCategoryWeightT;
	}

	public void UnPackTo(IEntityCategoryWeightT _o)
	{
		_o.EntitiyMatch = (EntitiyMatch.HasValue ? EntitiyMatch.Value.UnPack() : null);
		_o.Weight = Weight;
	}

	public static Offset<IEntityCategoryWeight> Pack(FlatBufferBuilder builder, IEntityCategoryWeightT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IStaticEntitiyMatch> entitiyMatchOffset = ((_o.EntitiyMatch == null) ? default(Offset<IStaticEntitiyMatch>) : IStaticEntitiyMatch.Pack(builder, _o.EntitiyMatch));
		return CreateIEntityCategoryWeight(builder, entitiyMatchOffset, _o.Weight);
	}
}
