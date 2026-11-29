using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAttachTargetComponent : IFlatbufferObject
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

	public TAttachTarget AttachTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAttachTarget.NONE;
			}
			return (TAttachTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAttachRuleType PosRule
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAttachRuleType.Relatively;
			}
			return (EAttachRuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAttachRuleType RotRule
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EAttachRuleType.Relatively;
			}
			return (EAttachRuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TAttachTiming AttachTimingType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TAttachTiming.NONE;
			}
			return (TAttachTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IAttachTargetComponent GetRootAsIAttachTargetComponent(ByteBuffer _bb)
	{
		return GetRootAsIAttachTargetComponent(_bb, default);
	}

	public static IAttachTargetComponent GetRootAsIAttachTargetComponent(ByteBuffer _bb, IAttachTargetComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttachTargetComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AttachTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorAttachTarget AttachTargetAsIActorAttachTarget()
	{
		return this.AttachTarget<IActorAttachTarget>().Value;
	}

	public IDynamicAttachTarget AttachTargetAsIDynamicAttachTarget()
	{
		return this.AttachTarget<IDynamicAttachTarget>().Value;
	}

	public IEntityAttachTarget AttachTargetAsIEntityAttachTarget()
	{
		return this.AttachTarget<IEntityAttachTarget>().Value;
	}

	public IPlayerAttachTarget AttachTargetAsIPlayerAttachTarget()
	{
		return this.AttachTarget<IPlayerAttachTarget>().Value;
	}

	public IPointAttachTarget AttachTargetAsIPointAttachTarget()
	{
		return this.AttachTarget<IPointAttachTarget>().Value;
	}

	public TTable? AttachTiming<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDefaultAttachTiming AttachTimingAsIDefaultAttachTiming()
	{
		return this.AttachTiming<IDefaultAttachTiming>().Value;
	}

	public IOnEntityStateChangeAttachTiming AttachTimingAsIOnEntityStateChangeAttachTiming()
	{
		return this.AttachTiming<IOnEntityStateChangeAttachTiming>().Value;
	}

	public IOnMoveWithSplineEndAttachTiming AttachTimingAsIOnMoveWithSplineEndAttachTiming()
	{
		return this.AttachTiming<IOnMoveWithSplineEndAttachTiming>().Value;
	}

	public static Offset<IAttachTargetComponent> CreateIAttachTargetComponent(FlatBufferBuilder builder, bool Disabled = false, TAttachTarget AttachTarget_type = TAttachTarget.NONE, int AttachTargetOffset = 0, EAttachRuleType PosRule = EAttachRuleType.Relatively, EAttachRuleType RotRule = EAttachRuleType.Relatively, TAttachTiming AttachTiming_type = TAttachTiming.NONE, int AttachTimingOffset = 0, byte NullMask = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddAttachTiming(builder, AttachTimingOffset);
		AddAttachTarget(builder, AttachTargetOffset);
		AddNullMask(builder, NullMask);
		AddAttachTimingType(builder, AttachTiming_type);
		AddRotRule(builder, RotRule);
		AddPosRule(builder, PosRule);
		AddAttachTargetType(builder, AttachTarget_type);
		AddDisabled(builder, Disabled);
		return EndIAttachTargetComponent(builder);
	}

	public static void StartIAttachTargetComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAttachTargetType(FlatBufferBuilder builder, TAttachTarget attachTargetType)
	{
		builder.AddByte(1, (byte)attachTargetType, (byte)0);
	}

	public static void AddAttachTarget(FlatBufferBuilder builder, int attachTargetOffset)
	{
		builder.AddOffset(2, attachTargetOffset, 0);
	}

	public static void AddPosRule(FlatBufferBuilder builder, EAttachRuleType posRule)
	{
		builder.AddByte(3, (byte)posRule, (byte)0);
	}

	public static void AddRotRule(FlatBufferBuilder builder, EAttachRuleType rotRule)
	{
		builder.AddByte(4, (byte)rotRule, (byte)0);
	}

	public static void AddAttachTimingType(FlatBufferBuilder builder, TAttachTiming attachTimingType)
	{
		builder.AddByte(5, (byte)attachTimingType, (byte)0);
	}

	public static void AddAttachTiming(FlatBufferBuilder builder, int attachTimingOffset)
	{
		builder.AddOffset(6, attachTimingOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IAttachTargetComponent> EndIAttachTargetComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttachTargetComponent>(builder.EndTable());
	}

	public IAttachTargetComponentT UnPack()
	{
		IAttachTargetComponentT attachTargetComponentT = new IAttachTargetComponentT();
		UnPackTo(attachTargetComponentT);
		return attachTargetComponentT;
	}

	public void UnPackTo(IAttachTargetComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AttachTarget = new TAttachTargetUnion();
		_o.AttachTarget.Type = AttachTargetType;
		switch (AttachTargetType)
		{
		case TAttachTarget.IActorAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IActorAttachTarget>().HasValue ? this.AttachTarget<IActorAttachTarget>().Value.UnPack() : null);
			break;
		case TAttachTarget.IDynamicAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IDynamicAttachTarget>().HasValue ? this.AttachTarget<IDynamicAttachTarget>().Value.UnPack() : null);
			break;
		case TAttachTarget.IEntityAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IEntityAttachTarget>().HasValue ? this.AttachTarget<IEntityAttachTarget>().Value.UnPack() : null);
			break;
		case TAttachTarget.IPlayerAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IPlayerAttachTarget>().HasValue ? this.AttachTarget<IPlayerAttachTarget>().Value.UnPack() : null);
			break;
		case TAttachTarget.IPointAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IPointAttachTarget>().HasValue ? this.AttachTarget<IPointAttachTarget>().Value.UnPack() : null);
			break;
		}
		_o.PosRule = PosRule;
		_o.RotRule = RotRule;
		_o.AttachTiming = new TAttachTimingUnion();
		_o.AttachTiming.Type = AttachTimingType;
		switch (AttachTimingType)
		{
		case TAttachTiming.IDefaultAttachTiming:
			_o.AttachTiming.Value = (this.AttachTiming<IDefaultAttachTiming>().HasValue ? this.AttachTiming<IDefaultAttachTiming>().Value.UnPack() : null);
			break;
		case TAttachTiming.IOnEntityStateChangeAttachTiming:
			_o.AttachTiming.Value = (this.AttachTiming<IOnEntityStateChangeAttachTiming>().HasValue ? this.AttachTiming<IOnEntityStateChangeAttachTiming>().Value.UnPack() : null);
			break;
		case TAttachTiming.IOnMoveWithSplineEndAttachTiming:
			_o.AttachTiming.Value = (this.AttachTiming<IOnMoveWithSplineEndAttachTiming>().HasValue ? this.AttachTiming<IOnMoveWithSplineEndAttachTiming>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IAttachTargetComponent> Pack(FlatBufferBuilder builder, IAttachTargetComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAttachTarget attachTarget_type = ((_o.AttachTarget != null) ? _o.AttachTarget.Type : TAttachTarget.NONE);
		int attachTargetOffset = ((_o.AttachTarget != null) ? TAttachTargetUnion.Pack(builder, _o.AttachTarget) : 0);
		TAttachTiming attachTiming_type = ((_o.AttachTiming != null) ? _o.AttachTiming.Type : TAttachTiming.NONE);
		int attachTimingOffset = ((_o.AttachTiming != null) ? TAttachTimingUnion.Pack(builder, _o.AttachTiming) : 0);
		return CreateIAttachTargetComponent(builder, _o.Disabled, attachTarget_type, attachTargetOffset, _o.PosRule, _o.RotRule, attachTiming_type, attachTimingOffset, _o.NullMask);
	}
}
