using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareLiftCondition : IFlatbufferObject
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

	public bool IsSelf
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EntityId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Location
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static ICompareLiftCondition GetRootAsICompareLiftCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareLiftCondition(_bb, default);
	}

	public static ICompareLiftCondition GetRootAsICompareLiftCondition(ByteBuffer _bb, ICompareLiftCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareLiftCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareLiftCondition> CreateICompareLiftCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsSelf = false, int EntityId = 0, ECompare Compare = ECompare.Eq, int Location = 0, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLocation(builder, Location);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddCompare(builder, Compare);
		AddIsSelf(builder, IsSelf);
		AddType(builder, Type);
		return EndICompareLiftCondition(builder);
	}

	public static void StartICompareLiftCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsSelf(FlatBufferBuilder builder, bool isSelf)
	{
		builder.AddBool(1, isSelf, false);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static void AddLocation(FlatBufferBuilder builder, int location)
	{
		builder.AddInt(4, location, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICompareLiftCondition> EndICompareLiftCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareLiftCondition>(builder.EndTable());
	}

	public ICompareLiftConditionT UnPack()
	{
		ICompareLiftConditionT compareLiftConditionT = new ICompareLiftConditionT();
		UnPackTo(compareLiftConditionT);
		return compareLiftConditionT;
	}

	public void UnPackTo(ICompareLiftConditionT _o)
	{
		_o.Type = Type;
		_o.IsSelf = IsSelf;
		_o.EntityId = EntityId;
		_o.Compare = Compare;
		_o.Location = Location;
		_o.NullMask = NullMask;
	}

	public static Offset<ICompareLiftCondition> Pack(FlatBufferBuilder builder, ICompareLiftConditionT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareLiftCondition(builder, _o.Type, _o.IsSelf, _o.EntityId, _o.Compare, _o.Location, _o.NullMask);
	}
}
