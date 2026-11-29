using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTargetAttributeCondition : IFlatbufferObject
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

	public IPlayerAttribute? Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayerAttribute).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOptionType
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckTargetAttributeCondition GetRootAsICheckTargetAttributeCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckTargetAttributeCondition(_bb, default);
	}

	public static ICheckTargetAttributeCondition GetRootAsICheckTargetAttributeCondition(ByteBuffer _bb, ICheckTargetAttributeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTargetAttributeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? OnlinePlayerConditionTargetOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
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

	public static Offset<ICheckTargetAttributeCondition> CreateICheckTargetAttributeCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<IPlayerAttribute> OptionOffset = default(Offset<IPlayerAttribute>), TOnlinePlayerConditionTarget OnlinePlayerConditionTargetOption_type = TOnlinePlayerConditionTarget.NONE, int OnlinePlayerConditionTargetOptionOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddOnlinePlayerConditionTargetOption(builder, OnlinePlayerConditionTargetOptionOffset);
		AddOption(builder, OptionOffset);
		AddOnlinePlayerConditionTargetOptionType(builder, OnlinePlayerConditionTargetOption_type);
		AddType(builder, Type);
		return EndICheckTargetAttributeCondition(builder);
	}

	public static void StartICheckTargetAttributeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IPlayerAttribute> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionOffset.Value, 0);
	}

	public static void AddOnlinePlayerConditionTargetOptionType(FlatBufferBuilder builder, TOnlinePlayerConditionTarget onlinePlayerConditionTargetOptionType)
	{
		builder.AddByte(2, (byte)onlinePlayerConditionTargetOptionType, (byte)0);
	}

	public static void AddOnlinePlayerConditionTargetOption(FlatBufferBuilder builder, int onlinePlayerConditionTargetOptionOffset)
	{
		builder.AddOffset(3, onlinePlayerConditionTargetOptionOffset, 0);
	}

	public static Offset<ICheckTargetAttributeCondition> EndICheckTargetAttributeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTargetAttributeCondition>(builder.EndTable());
	}

	public ICheckTargetAttributeConditionT UnPack()
	{
		ICheckTargetAttributeConditionT checkTargetAttributeConditionT = new ICheckTargetAttributeConditionT();
		UnPackTo(checkTargetAttributeConditionT);
		return checkTargetAttributeConditionT;
	}

	public void UnPackTo(ICheckTargetAttributeConditionT _o)
	{
		_o.Type = Type;
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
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

	public static Offset<ICheckTargetAttributeCondition> Pack(FlatBufferBuilder builder, ICheckTargetAttributeConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayerAttribute> optionOffset = ((_o.Option == null) ? default(Offset<IPlayerAttribute>) : IPlayerAttribute.Pack(builder, _o.Option));
		TOnlinePlayerConditionTarget onlinePlayerConditionTargetOption_type = ((_o.OnlinePlayerConditionTargetOption != null) ? _o.OnlinePlayerConditionTargetOption.Type : TOnlinePlayerConditionTarget.NONE);
		int onlinePlayerConditionTargetOptionOffset = ((_o.OnlinePlayerConditionTargetOption != null) ? TOnlinePlayerConditionTargetUnion.Pack(builder, _o.OnlinePlayerConditionTargetOption) : 0);
		return CreateICheckTargetAttributeCondition(builder, _o.Type, optionOffset, onlinePlayerConditionTargetOption_type, onlinePlayerConditionTargetOptionOffset);
	}
}
