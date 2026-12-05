using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityDistanceCondition : IFlatbufferObject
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

	public TTargetEntity TargetAType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetBType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Distance
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ICheckEntityDistanceCondition GetRootAsICheckEntityDistanceCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityDistanceCondition(_bb, default);
	}

	public static ICheckEntityDistanceCondition GetRootAsICheckEntityDistanceCondition(ByteBuffer _bb, ICheckEntityDistanceCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityDistanceCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetA<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAAsIPlayerEntity()
	{
		return this.TargetA<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAAsISelfEntity()
	{
		return this.TargetA<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAAsITargetEntity()
	{
		return this.TargetA<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAAsITriggeredEntity()
	{
		return this.TargetA<ITriggeredEntity>().Value;
	}

	public TTable? TargetB<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetBAsIPlayerEntity()
	{
		return this.TargetB<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetBAsISelfEntity()
	{
		return this.TargetB<ISelfEntity>().Value;
	}

	public ITargetEntity TargetBAsITargetEntity()
	{
		return this.TargetB<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetBAsITriggeredEntity()
	{
		return this.TargetB<ITriggeredEntity>().Value;
	}

	public static Offset<ICheckEntityDistanceCondition> CreateICheckEntityDistanceCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TTargetEntity TargetA_type = TTargetEntity.NONE, int TargetAOffset = 0, TTargetEntity TargetB_type = TTargetEntity.NONE, int TargetBOffset = 0, ECompare Compare = ECompare.Eq, int Distance = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDistance(builder, Distance);
		AddTargetB(builder, TargetBOffset);
		AddTargetA(builder, TargetAOffset);
		AddCompare(builder, Compare);
		AddTargetBType(builder, TargetB_type);
		AddTargetAType(builder, TargetA_type);
		AddType(builder, Type);
		return EndICheckEntityDistanceCondition(builder);
	}

	public static void StartICheckEntityDistanceCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetAType(FlatBufferBuilder builder, TTargetEntity targetAType)
	{
		builder.AddByte(1, (byte)targetAType, (byte)0);
	}

	public static void AddTargetA(FlatBufferBuilder builder, int targetAOffset)
	{
		builder.AddOffset(2, targetAOffset, 0);
	}

	public static void AddTargetBType(FlatBufferBuilder builder, TTargetEntity targetBType)
	{
		builder.AddByte(3, (byte)targetBType, (byte)0);
	}

	public static void AddTargetB(FlatBufferBuilder builder, int targetBOffset)
	{
		builder.AddOffset(4, targetBOffset, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(5, (byte)compare, (byte)0);
	}

	public static void AddDistance(FlatBufferBuilder builder, int distance)
	{
		builder.AddInt(6, distance, 0);
	}

	public static Offset<ICheckEntityDistanceCondition> EndICheckEntityDistanceCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityDistanceCondition>(builder.EndTable());
	}

	public ICheckEntityDistanceConditionT UnPack()
	{
		ICheckEntityDistanceConditionT checkEntityDistanceConditionT = new ICheckEntityDistanceConditionT();
		UnPackTo(checkEntityDistanceConditionT);
		return checkEntityDistanceConditionT;
	}

	public void UnPackTo(ICheckEntityDistanceConditionT _o)
	{
		_o.Type = Type;
		_o.TargetA = new TTargetEntityUnion();
		_o.TargetA.Type = TargetAType;
		switch (TargetAType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.TargetA.Value = (this.TargetA<IPlayerEntity>().HasValue ? this.TargetA<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.TargetA.Value = (this.TargetA<ISelfEntity>().HasValue ? this.TargetA<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.TargetA.Value = (this.TargetA<ITargetEntity>().HasValue ? this.TargetA<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.TargetA.Value = (this.TargetA<ITriggeredEntity>().HasValue ? this.TargetA<ITriggeredEntity>().Value.UnPack() : null);
			break;
		}
		_o.TargetB = new TTargetEntityUnion();
		_o.TargetB.Type = TargetBType;
		switch (TargetBType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.TargetB.Value = (this.TargetB<IPlayerEntity>().HasValue ? this.TargetB<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.TargetB.Value = (this.TargetB<ISelfEntity>().HasValue ? this.TargetB<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.TargetB.Value = (this.TargetB<ITargetEntity>().HasValue ? this.TargetB<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.TargetB.Value = (this.TargetB<ITriggeredEntity>().HasValue ? this.TargetB<ITriggeredEntity>().Value.UnPack() : null);
			break;
		}
		_o.Compare = Compare;
		_o.Distance = Distance;
	}

	public static Offset<ICheckEntityDistanceCondition> Pack(FlatBufferBuilder builder, ICheckEntityDistanceConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity targetA_type = ((_o.TargetA != null) ? _o.TargetA.Type : TTargetEntity.NONE);
		int targetAOffset = ((_o.TargetA != null) ? TTargetEntityUnion.Pack(builder, _o.TargetA) : 0);
		TTargetEntity targetB_type = ((_o.TargetB != null) ? _o.TargetB.Type : TTargetEntity.NONE);
		int targetBOffset = ((_o.TargetB != null) ? TTargetEntityUnion.Pack(builder, _o.TargetB) : 0);
		return CreateICheckEntityDistanceCondition(builder, _o.Type, targetA_type, targetAOffset, targetB_type, targetBOffset, _o.Compare, _o.Distance);
	}
}
