using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPointChooseType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPointChooseType.SpawnMonsterPoint;
			}
			return (EPointChooseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISearchSpawnMonsterPoint? RangeConstraint
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISearchSpawnMonsterPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnMonsterPoint GetRootAsISpawnMonsterPoint(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterPoint(_bb, default);
	}

	public static ISpawnMonsterPoint GetRootAsISpawnMonsterPoint(ByteBuffer _bb, ISpawnMonsterPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISpawnMonsterPoint> CreateISpawnMonsterPoint(FlatBufferBuilder builder, EPointChooseType Type = EPointChooseType.SpawnMonsterPoint, Offset<ISearchSpawnMonsterPoint> RangeConstraintOffset = default(Offset<ISearchSpawnMonsterPoint>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRangeConstraint(builder, RangeConstraintOffset);
		AddType(builder, Type);
		return EndISpawnMonsterPoint(builder);
	}

	public static void StartISpawnMonsterPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPointChooseType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeConstraint(FlatBufferBuilder builder, Offset<ISearchSpawnMonsterPoint> rangeConstraintOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeConstraintOffset.Value, 0);
	}

	public static Offset<ISpawnMonsterPoint> EndISpawnMonsterPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterPoint>(builder.EndTable());
	}

	public ISpawnMonsterPointT UnPack()
	{
		ISpawnMonsterPointT spawnMonsterPointT = new ISpawnMonsterPointT();
		UnPackTo(spawnMonsterPointT);
		return spawnMonsterPointT;
	}

	public void UnPackTo(ISpawnMonsterPointT _o)
	{
		_o.Type = Type;
		_o.RangeConstraint = (RangeConstraint.HasValue ? RangeConstraint.Value.UnPack() : null);
	}

	public static Offset<ISpawnMonsterPoint> Pack(FlatBufferBuilder builder, ISpawnMonsterPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISearchSpawnMonsterPoint> rangeConstraintOffset = ((_o.RangeConstraint == null) ? default(Offset<ISearchSpawnMonsterPoint>) : ISearchSpawnMonsterPoint.Pack(builder, _o.RangeConstraint));
		return CreateISpawnMonsterPoint(builder, _o.Type, rangeConstraintOffset);
	}
}
