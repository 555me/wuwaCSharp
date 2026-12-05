using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TRefreshRule RefreshRuleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRefreshRule.NONE;
			}
			return (TRefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsDisableRefreshAfterDroppingReward
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsResetOnDungeonRestart
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IRefreshComponent GetRootAsIRefreshComponent(ByteBuffer _bb)
	{
		return GetRootAsIRefreshComponent(_bb, default);
	}

	public static IRefreshComponent GetRootAsIRefreshComponent(ByteBuffer _bb, IRefreshComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RefreshRule<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICdRefreshRule RefreshRuleAsICdRefreshRule()
	{
		return this.RefreshRule<ICdRefreshRule>().Value;
	}

	public IFixedDateTimeRefreshRule RefreshRuleAsIFixedDateTimeRefreshRule()
	{
		return this.RefreshRule<IFixedDateTimeRefreshRule>().Value;
	}

	public IRandomNpcRule RefreshRuleAsIRandomNpcRule()
	{
		return this.RefreshRule<IRandomNpcRule>().Value;
	}

	public static Offset<IRefreshComponent> CreateIRefreshComponent(FlatBufferBuilder builder, bool Disabled = false, TRefreshRule RefreshRule_type = TRefreshRule.NONE, int RefreshRuleOffset = 0, bool IsDisableRefreshAfterDroppingReward = false, bool IsResetOnDungeonRestart = false, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddRefreshRule(builder, RefreshRuleOffset);
		AddNullMask(builder, NullMask);
		AddIsResetOnDungeonRestart(builder, IsResetOnDungeonRestart);
		AddIsDisableRefreshAfterDroppingReward(builder, IsDisableRefreshAfterDroppingReward);
		AddRefreshRuleType(builder, RefreshRule_type);
		AddDisabled(builder, Disabled);
		return EndIRefreshComponent(builder);
	}

	public static void StartIRefreshComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRefreshRuleType(FlatBufferBuilder builder, TRefreshRule refreshRuleType)
	{
		builder.AddByte(1, (byte)refreshRuleType, (byte)0);
	}

	public static void AddRefreshRule(FlatBufferBuilder builder, int refreshRuleOffset)
	{
		builder.AddOffset(2, refreshRuleOffset, 0);
	}

	public static void AddIsDisableRefreshAfterDroppingReward(FlatBufferBuilder builder, bool isDisableRefreshAfterDroppingReward)
	{
		builder.AddBool(3, isDisableRefreshAfterDroppingReward, false);
	}

	public static void AddIsResetOnDungeonRestart(FlatBufferBuilder builder, bool isResetOnDungeonRestart)
	{
		builder.AddBool(4, isResetOnDungeonRestart, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IRefreshComponent> EndIRefreshComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshComponent>(builder.EndTable());
	}

	public IRefreshComponentT UnPack()
	{
		IRefreshComponentT refreshComponentT = new IRefreshComponentT();
		UnPackTo(refreshComponentT);
		return refreshComponentT;
	}

	public void UnPackTo(IRefreshComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.RefreshRule = new TRefreshRuleUnion();
		_o.RefreshRule.Type = RefreshRuleType;
		switch (RefreshRuleType)
		{
		case TRefreshRule.ICdRefreshRule:
			_o.RefreshRule.Value = (this.RefreshRule<ICdRefreshRule>().HasValue ? this.RefreshRule<ICdRefreshRule>().Value.UnPack() : null);
			break;
		case TRefreshRule.IFixedDateTimeRefreshRule:
			_o.RefreshRule.Value = (this.RefreshRule<IFixedDateTimeRefreshRule>().HasValue ? this.RefreshRule<IFixedDateTimeRefreshRule>().Value.UnPack() : null);
			break;
		case TRefreshRule.IRandomNpcRule:
			_o.RefreshRule.Value = (this.RefreshRule<IRandomNpcRule>().HasValue ? this.RefreshRule<IRandomNpcRule>().Value.UnPack() : null);
			break;
		}
		_o.IsDisableRefreshAfterDroppingReward = IsDisableRefreshAfterDroppingReward;
		_o.IsResetOnDungeonRestart = IsResetOnDungeonRestart;
		_o.NullMask = NullMask;
	}

	public static Offset<IRefreshComponent> Pack(FlatBufferBuilder builder, IRefreshComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRefreshRule refreshRule_type = ((_o.RefreshRule != null) ? _o.RefreshRule.Type : TRefreshRule.NONE);
		int refreshRuleOffset = ((_o.RefreshRule != null) ? TRefreshRuleUnion.Pack(builder, _o.RefreshRule) : 0);
		return CreateIRefreshComponent(builder, _o.Disabled, refreshRule_type, refreshRuleOffset, _o.IsDisableRefreshAfterDroppingReward, _o.IsResetOnDungeonRestart, _o.NullMask);
	}
}
