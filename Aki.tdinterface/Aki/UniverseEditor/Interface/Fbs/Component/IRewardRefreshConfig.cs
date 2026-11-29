using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRewardRefreshConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TRefreshCondition RefreshConditionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TRefreshCondition.NONE;
			}
			return (TRefreshCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefreshRule RefreshTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRefreshRule.NONE;
			}
			return (TRefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxCount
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

	public static IRewardRefreshConfig GetRootAsIRewardRefreshConfig(ByteBuffer _bb)
	{
		return GetRootAsIRewardRefreshConfig(_bb, default);
	}

	public static IRewardRefreshConfig GetRootAsIRewardRefreshConfig(ByteBuffer _bb, IRewardRefreshConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRewardRefreshConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RefreshCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRefreshOnDeath RefreshConditionAsIRefreshOnDeath()
	{
		return this.RefreshCondition<IRefreshOnDeath>().Value;
	}

	public IRefreshOnHostInteract RefreshConditionAsIRefreshOnHostInteract()
	{
		return this.RefreshCondition<IRefreshOnHostInteract>().Value;
	}

	public TTable? RefreshType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICdRefreshRule RefreshTypeAsICdRefreshRule()
	{
		return this.RefreshType<ICdRefreshRule>().Value;
	}

	public IFixedDateTimeRefreshRule RefreshTypeAsIFixedDateTimeRefreshRule()
	{
		return this.RefreshType<IFixedDateTimeRefreshRule>().Value;
	}

	public IRandomNpcRule RefreshTypeAsIRandomNpcRule()
	{
		return this.RefreshType<IRandomNpcRule>().Value;
	}

	public static Offset<IRewardRefreshConfig> CreateIRewardRefreshConfig(FlatBufferBuilder builder, TRefreshCondition RefreshCondition_type = TRefreshCondition.NONE, int RefreshConditionOffset = 0, TRefreshRule RefreshType_type = TRefreshRule.NONE, int RefreshTypeOffset = 0, int MaxCount = 0, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddMaxCount(builder, MaxCount);
		AddRefreshType(builder, RefreshTypeOffset);
		AddRefreshCondition(builder, RefreshConditionOffset);
		AddNullMask(builder, NullMask);
		AddRefreshTypeType(builder, RefreshType_type);
		AddRefreshConditionType(builder, RefreshCondition_type);
		return EndIRewardRefreshConfig(builder);
	}

	public static void StartIRewardRefreshConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddRefreshConditionType(FlatBufferBuilder builder, TRefreshCondition refreshConditionType)
	{
		builder.AddByte(0, (byte)refreshConditionType, (byte)0);
	}

	public static void AddRefreshCondition(FlatBufferBuilder builder, int refreshConditionOffset)
	{
		builder.AddOffset(1, refreshConditionOffset, 0);
	}

	public static void AddRefreshTypeType(FlatBufferBuilder builder, TRefreshRule refreshTypeType)
	{
		builder.AddByte(2, (byte)refreshTypeType, (byte)0);
	}

	public static void AddRefreshType(FlatBufferBuilder builder, int refreshTypeOffset)
	{
		builder.AddOffset(3, refreshTypeOffset, 0);
	}

	public static void AddMaxCount(FlatBufferBuilder builder, int maxCount)
	{
		builder.AddInt(4, maxCount, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IRewardRefreshConfig> EndIRewardRefreshConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRewardRefreshConfig>(builder.EndTable());
	}

	public IRewardRefreshConfigT UnPack()
	{
		IRewardRefreshConfigT rewardRefreshConfigT = new IRewardRefreshConfigT();
		UnPackTo(rewardRefreshConfigT);
		return rewardRefreshConfigT;
	}

	public void UnPackTo(IRewardRefreshConfigT _o)
	{
		_o.RefreshCondition = new TRefreshConditionUnion();
		_o.RefreshCondition.Type = RefreshConditionType;
		switch (RefreshConditionType)
		{
		case TRefreshCondition.IRefreshOnDeath:
			_o.RefreshCondition.Value = (this.RefreshCondition<IRefreshOnDeath>().HasValue ? this.RefreshCondition<IRefreshOnDeath>().Value.UnPack() : null);
			break;
		case TRefreshCondition.IRefreshOnHostInteract:
			_o.RefreshCondition.Value = (this.RefreshCondition<IRefreshOnHostInteract>().HasValue ? this.RefreshCondition<IRefreshOnHostInteract>().Value.UnPack() : null);
			break;
		}
		_o.RefreshType = new TRefreshRuleUnion();
		_o.RefreshType.Type = RefreshTypeType;
		switch (RefreshTypeType)
		{
		case TRefreshRule.ICdRefreshRule:
			_o.RefreshType.Value = (this.RefreshType<ICdRefreshRule>().HasValue ? this.RefreshType<ICdRefreshRule>().Value.UnPack() : null);
			break;
		case TRefreshRule.IFixedDateTimeRefreshRule:
			_o.RefreshType.Value = (this.RefreshType<IFixedDateTimeRefreshRule>().HasValue ? this.RefreshType<IFixedDateTimeRefreshRule>().Value.UnPack() : null);
			break;
		case TRefreshRule.IRandomNpcRule:
			_o.RefreshType.Value = (this.RefreshType<IRandomNpcRule>().HasValue ? this.RefreshType<IRandomNpcRule>().Value.UnPack() : null);
			break;
		}
		_o.MaxCount = MaxCount;
		_o.NullMask = NullMask;
	}

	public static Offset<IRewardRefreshConfig> Pack(FlatBufferBuilder builder, IRewardRefreshConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRefreshCondition refreshCondition_type = ((_o.RefreshCondition != null) ? _o.RefreshCondition.Type : TRefreshCondition.NONE);
		int refreshConditionOffset = ((_o.RefreshCondition != null) ? TRefreshConditionUnion.Pack(builder, _o.RefreshCondition) : 0);
		TRefreshRule refreshType_type = ((_o.RefreshType != null) ? _o.RefreshType.Type : TRefreshRule.NONE);
		int refreshTypeOffset = ((_o.RefreshType != null) ? TRefreshRuleUnion.Pack(builder, _o.RefreshType) : 0);
		return CreateIRewardRefreshConfig(builder, refreshCondition_type, refreshConditionOffset, refreshType_type, refreshTypeOffset, _o.MaxCount, _o.NullMask);
	}
}
