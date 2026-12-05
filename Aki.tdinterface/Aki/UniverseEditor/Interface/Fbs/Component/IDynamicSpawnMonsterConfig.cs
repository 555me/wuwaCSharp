using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicSpawnMonsterConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TSpawnMonsterCompleteCondition CompleteConditionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSpawnMonsterCompleteCondition.NONE;
			}
			return (TSpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISpawnMonsterPreDependOnPreceding? PreCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterPreDependOnPreceding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Interval
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IRandomPoolChoose? MonsterChooseType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IRandomPoolChoose).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISpawnMonsterPoint? PointChooseType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IDynamicSpawnMonsterConfig GetRootAsIDynamicSpawnMonsterConfig(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterConfig(_bb, default);
	}

	public static IDynamicSpawnMonsterConfig GetRootAsIDynamicSpawnMonsterConfig(ByteBuffer _bb, IDynamicSpawnMonsterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CompleteCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAllKillCondition CompleteConditionAsIAllKillCondition()
	{
		return this.CompleteCondition<IAllKillCondition>().Value;
	}

	public IDurationCondition CompleteConditionAsIDurationCondition()
	{
		return this.CompleteCondition<IDurationCondition>().Value;
	}

	public IQuantityRefillCondition CompleteConditionAsIQuantityRefillCondition()
	{
		return this.CompleteCondition<IQuantityRefillCondition>().Value;
	}

	public static Offset<IDynamicSpawnMonsterConfig> CreateIDynamicSpawnMonsterConfig(FlatBufferBuilder builder, int Id = 0, float DelayTime = 0f, TSpawnMonsterCompleteCondition CompleteCondition_type = TSpawnMonsterCompleteCondition.NONE, int CompleteConditionOffset = 0, Offset<ISpawnMonsterPreDependOnPreceding> PreConditionOffset = default(Offset<ISpawnMonsterPreDependOnPreceding>), float Interval = 0f, Offset<IRandomPoolChoose> MonsterChooseTypeOffset = default(Offset<IRandomPoolChoose>), Offset<ISpawnMonsterPoint> PointChooseTypeOffset = default(Offset<ISpawnMonsterPoint>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddPointChooseType(builder, PointChooseTypeOffset);
		AddMonsterChooseType(builder, MonsterChooseTypeOffset);
		AddInterval(builder, Interval);
		AddPreCondition(builder, PreConditionOffset);
		AddCompleteCondition(builder, CompleteConditionOffset);
		AddDelayTime(builder, DelayTime);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddCompleteConditionType(builder, CompleteCondition_type);
		return EndIDynamicSpawnMonsterConfig(builder);
	}

	public static void StartIDynamicSpawnMonsterConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddCompleteConditionType(FlatBufferBuilder builder, TSpawnMonsterCompleteCondition completeConditionType)
	{
		builder.AddByte(2, (byte)completeConditionType, (byte)0);
	}

	public static void AddCompleteCondition(FlatBufferBuilder builder, int completeConditionOffset)
	{
		builder.AddOffset(3, completeConditionOffset, 0);
	}

	public static void AddPreCondition(FlatBufferBuilder builder, Offset<ISpawnMonsterPreDependOnPreceding> preConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, preConditionOffset.Value, 0);
	}

	public static void AddInterval(FlatBufferBuilder builder, float interval)
	{
		builder.AddFloat(5, interval, 0.0);
	}

	public static void AddMonsterChooseType(FlatBufferBuilder builder, Offset<IRandomPoolChoose> monsterChooseTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, monsterChooseTypeOffset.Value, 0);
	}

	public static void AddPointChooseType(FlatBufferBuilder builder, Offset<ISpawnMonsterPoint> pointChooseTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, pointChooseTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IDynamicSpawnMonsterConfig> EndIDynamicSpawnMonsterConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSpawnMonsterConfig>(builder.EndTable());
	}

	public IDynamicSpawnMonsterConfigT UnPack()
	{
		IDynamicSpawnMonsterConfigT dynamicSpawnMonsterConfigT = new IDynamicSpawnMonsterConfigT();
		UnPackTo(dynamicSpawnMonsterConfigT);
		return dynamicSpawnMonsterConfigT;
	}

	public void UnPackTo(IDynamicSpawnMonsterConfigT _o)
	{
		_o.Id = Id;
		_o.DelayTime = DelayTime;
		_o.CompleteCondition = new TSpawnMonsterCompleteConditionUnion();
		_o.CompleteCondition.Type = CompleteConditionType;
		switch (CompleteConditionType)
		{
		case TSpawnMonsterCompleteCondition.IAllKillCondition:
			_o.CompleteCondition.Value = (this.CompleteCondition<IAllKillCondition>().HasValue ? this.CompleteCondition<IAllKillCondition>().Value.UnPack() : null);
			break;
		case TSpawnMonsterCompleteCondition.IDurationCondition:
			_o.CompleteCondition.Value = (this.CompleteCondition<IDurationCondition>().HasValue ? this.CompleteCondition<IDurationCondition>().Value.UnPack() : null);
			break;
		case TSpawnMonsterCompleteCondition.IQuantityRefillCondition:
			_o.CompleteCondition.Value = (this.CompleteCondition<IQuantityRefillCondition>().HasValue ? this.CompleteCondition<IQuantityRefillCondition>().Value.UnPack() : null);
			break;
		}
		_o.PreCondition = (PreCondition.HasValue ? PreCondition.Value.UnPack() : null);
		_o.Interval = Interval;
		_o.MonsterChooseType = (MonsterChooseType.HasValue ? MonsterChooseType.Value.UnPack() : null);
		_o.PointChooseType = (PointChooseType.HasValue ? PointChooseType.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicSpawnMonsterConfig> Pack(FlatBufferBuilder builder, IDynamicSpawnMonsterConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSpawnMonsterCompleteCondition completeCondition_type = ((_o.CompleteCondition != null) ? _o.CompleteCondition.Type : TSpawnMonsterCompleteCondition.NONE);
		int completeConditionOffset = ((_o.CompleteCondition != null) ? TSpawnMonsterCompleteConditionUnion.Pack(builder, _o.CompleteCondition) : 0);
		Offset<ISpawnMonsterPreDependOnPreceding> preConditionOffset = ((_o.PreCondition == null) ? default(Offset<ISpawnMonsterPreDependOnPreceding>) : ISpawnMonsterPreDependOnPreceding.Pack(builder, _o.PreCondition));
		Offset<IRandomPoolChoose> monsterChooseTypeOffset = ((_o.MonsterChooseType == null) ? default(Offset<IRandomPoolChoose>) : IRandomPoolChoose.Pack(builder, _o.MonsterChooseType));
		Offset<ISpawnMonsterPoint> pointChooseTypeOffset = ((_o.PointChooseType == null) ? default(Offset<ISpawnMonsterPoint>) : ISpawnMonsterPoint.Pack(builder, _o.PointChooseType));
		return CreateIDynamicSpawnMonsterConfig(builder, _o.Id, _o.DelayTime, completeCondition_type, completeConditionOffset, preConditionOffset, _o.Interval, monsterChooseTypeOffset, pointChooseTypeOffset, _o.NullMask);
	}
}
