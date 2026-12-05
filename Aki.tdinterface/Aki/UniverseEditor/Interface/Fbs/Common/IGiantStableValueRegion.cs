using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantStableValueRegion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantStableValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantStableValueType.Region;
			}
			return (EGiantStableValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantEcoType EcoType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantEcoType.Fire;
			}
			return (EGiantEcoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IGiantStableValueRange? Range
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IGiantStableValueRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantStableValueRegion GetRootAsIGiantStableValueRegion(ByteBuffer _bb)
	{
		return GetRootAsIGiantStableValueRegion(_bb, default);
	}

	public static IGiantStableValueRegion GetRootAsIGiantStableValueRegion(ByteBuffer _bb, IGiantStableValueRegion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantStableValueRegion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantStableValueRegion> CreateIGiantStableValueRegion(FlatBufferBuilder builder, EGiantStableValueType Type = EGiantStableValueType.Region, EGiantEcoType EcoType = EGiantEcoType.Fire, Offset<IGiantStableValueRange> RangeOffset = default(Offset<IGiantStableValueRange>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRange(builder, RangeOffset);
		AddEcoType(builder, EcoType);
		AddType(builder, Type);
		return EndIGiantStableValueRegion(builder);
	}

	public static void StartIGiantStableValueRegion(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantStableValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEcoType(FlatBufferBuilder builder, EGiantEcoType ecoType)
	{
		builder.AddByte(1, (byte)ecoType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<IGiantStableValueRange> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rangeOffset.Value, 0);
	}

	public static Offset<IGiantStableValueRegion> EndIGiantStableValueRegion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantStableValueRegion>(builder.EndTable());
	}

	public IGiantStableValueRegionT UnPack()
	{
		IGiantStableValueRegionT giantStableValueRegionT = new IGiantStableValueRegionT();
		UnPackTo(giantStableValueRegionT);
		return giantStableValueRegionT;
	}

	public void UnPackTo(IGiantStableValueRegionT _o)
	{
		_o.Type = Type;
		_o.EcoType = EcoType;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
	}

	public static Offset<IGiantStableValueRegion> Pack(FlatBufferBuilder builder, IGiantStableValueRegionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGiantStableValueRange> rangeOffset = ((_o.Range == null) ? default(Offset<IGiantStableValueRange>) : IGiantStableValueRange.Pack(builder, _o.Range));
		return CreateIGiantStableValueRegion(builder, _o.Type, _o.EcoType, rangeOffset);
	}
}
