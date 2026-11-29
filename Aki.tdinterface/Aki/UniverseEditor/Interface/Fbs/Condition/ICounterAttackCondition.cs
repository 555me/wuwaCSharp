using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICounterAttackCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBattleConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBattleConditionType.BattleTag;
			}
			return (EBattleConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TOnlinePlayerConditionTarget.NONE;
			}
			return (TOnlinePlayerConditionTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICounterAttackCondition GetRootAsICounterAttackCondition(ByteBuffer _bb)
	{
		return GetRootAsICounterAttackCondition(_bb, default);
	}

	public static ICounterAttackCondition GetRootAsICounterAttackCondition(ByteBuffer _bb, ICounterAttackCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICounterAttackCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? OnlinePlayerConditionTargetOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IOnlinePlayerConditionTargetHost OnlinePlayerConditionTargetOptionAsIOnlinePlayerConditionTargetHost()
	{
		return this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetHost>().Value;
	}

	public IOnlinePlayerConditionTargetParticipator OnlinePlayerConditionTargetOptionAsIOnlinePlayerConditionTargetParticipator()
	{
		return this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetParticipator>().Value;
	}

	public static Offset<ICounterAttackCondition> CreateICounterAttackCondition(FlatBufferBuilder builder, EBattleConditionType Type = EBattleConditionType.BattleTag, TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOption_type = TOnlinePlayerConditionTarget.NONE, int OnlinePlayerConditionTargetOptionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOnlinePlayerConditionTargetOption(builder, OnlinePlayerConditionTargetOptionOffset);
		AddOnlinePlayerConditionTargetOptionType(builder, OnlinePlayerConditionTargetOption_type);
		AddType(builder, Type);
		return EndICounterAttackCondition(builder);
	}

	public static void StartICounterAttackCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBattleConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOnlinePlayerConditionTargetOptionType(FlatBufferBuilder builder, TOnlinePlayerConditionTarget onlinePlayerConditionTargetOptionType)
	{
		builder.AddByte(1, (byte)onlinePlayerConditionTargetOptionType, (byte)0);
	}

	public static void AddOnlinePlayerConditionTargetOption(FlatBufferBuilder builder, int onlinePlayerConditionTargetOptionOffset)
	{
		builder.AddOffset(2, onlinePlayerConditionTargetOptionOffset, 0);
	}

	public static Offset<ICounterAttackCondition> EndICounterAttackCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICounterAttackCondition>(builder.EndTable());
	}

	public ICounterAttackConditionT UnPack()
	{
		ICounterAttackConditionT counterAttackConditionT = new ICounterAttackConditionT();
		UnPackTo(counterAttackConditionT);
		return counterAttackConditionT;
	}

	public void UnPackTo(ICounterAttackConditionT _o)
	{
		_o.Type = Type;
		_o.OnlinePlayerConditionTargetOption = new TOnlinePlayerConditionTargetUnion();
		_o.OnlinePlayerConditionTargetOption.Type = OnlinePlayerConditionTargetOptionType;
		switch (OnlinePlayerConditionTargetOptionType)
		{
		case TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetHost:
			_o.OnlinePlayerConditionTargetOption.Value = (this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetHost>().HasValue ? this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetHost>().Value.UnPack() : null);
			break;
		case TOnlinePlayerConditionTarget.IOnlinePlayerConditionTargetParticipator:
			_o.OnlinePlayerConditionTargetOption.Value = (this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetParticipator>().HasValue ? this.OnlinePlayerConditionTargetOption<IOnlinePlayerConditionTargetParticipator>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICounterAttackCondition> Pack(FlatBufferBuilder builder, ICounterAttackConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TOnlinePlayerConditionTarget onlinePlayerConditionTargetOption_type = ((_o.OnlinePlayerConditionTargetOption != null) ? _o.OnlinePlayerConditionTargetOption.Type : TOnlinePlayerConditionTarget.NONE);
		int onlinePlayerConditionTargetOptionOffset = ((_o.OnlinePlayerConditionTargetOption != null) ? TOnlinePlayerConditionTargetUnion.Pack(builder, _o.OnlinePlayerConditionTargetOption) : 0);
		return CreateICounterAttackCondition(builder, _o.Type, onlinePlayerConditionTargetOption_type, onlinePlayerConditionTargetOptionOffset);
	}
}
