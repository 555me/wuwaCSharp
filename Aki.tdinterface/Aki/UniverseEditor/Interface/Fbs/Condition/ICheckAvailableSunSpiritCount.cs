using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckAvailableSunSpiritCount : IFlatbufferObject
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

	public int AreaId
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

	public int Count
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

	public static ICheckAvailableSunSpiritCount GetRootAsICheckAvailableSunSpiritCount(ByteBuffer _bb)
	{
		return GetRootAsICheckAvailableSunSpiritCount(_bb, default);
	}

	public static ICheckAvailableSunSpiritCount GetRootAsICheckAvailableSunSpiritCount(ByteBuffer _bb, ICheckAvailableSunSpiritCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckAvailableSunSpiritCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckAvailableSunSpiritCount> CreateICheckAvailableSunSpiritCount(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int AreaId = 0, ECompare Compare = ECompare.Eq, int Count = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCount(builder, Count);
		AddAreaId(builder, AreaId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckAvailableSunSpiritCount(builder);
	}

	public static void StartICheckAvailableSunSpiritCount(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(3, count, 0);
	}

	public static Offset<ICheckAvailableSunSpiritCount> EndICheckAvailableSunSpiritCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckAvailableSunSpiritCount>(builder.EndTable());
	}

	public ICheckAvailableSunSpiritCountT UnPack()
	{
		ICheckAvailableSunSpiritCountT checkAvailableSunSpiritCountT = new ICheckAvailableSunSpiritCountT();
		UnPackTo(checkAvailableSunSpiritCountT);
		return checkAvailableSunSpiritCountT;
	}

	public void UnPackTo(ICheckAvailableSunSpiritCountT _o)
	{
		_o.Type = Type;
		_o.AreaId = AreaId;
		_o.Compare = Compare;
		_o.Count = Count;
	}

	public static Offset<ICheckAvailableSunSpiritCount> Pack(FlatBufferBuilder builder, ICheckAvailableSunSpiritCountT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckAvailableSunSpiritCount(builder, _o.Type, _o.AreaId, _o.Compare, _o.Count);
	}
}
