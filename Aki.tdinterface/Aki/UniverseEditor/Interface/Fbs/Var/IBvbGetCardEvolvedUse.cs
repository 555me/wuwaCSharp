using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbGetCardEvolvedUse : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef CardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbGetCardEvolvedUse GetRootAsIBvbGetCardEvolvedUse(ByteBuffer _bb)
	{
		return GetRootAsIBvbGetCardEvolvedUse(_bb, default);
	}

	public static IBvbGetCardEvolvedUse GetRootAsIBvbGetCardEvolvedUse(ByteBuffer _bb, IBvbGetCardEvolvedUse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbGetCardEvolvedUse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Card<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef CardAsIConstVarRef()
	{
		return this.Card<IConstVarRef>().Value;
	}

	public IGlobalVarRef CardAsIGlobalVarRef()
	{
		return this.Card<IGlobalVarRef>().Value;
	}

	public IOtherVarRef CardAsIOtherVarRef()
	{
		return this.Card<IOtherVarRef>().Value;
	}

	public ISelfVarRef CardAsISelfVarRef()
	{
		return this.Card<ISelfVarRef>().Value;
	}

	public ISystemVarRef CardAsISystemVarRef()
	{
		return this.Card<ISystemVarRef>().Value;
	}

	public static Offset<IBvbGetCardEvolvedUse> CreateIBvbGetCardEvolvedUse(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar, TVarRef Card_type = TVarRef.NONE, int CardOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCard(builder, CardOffset);
		AddCardType(builder, Card_type);
		AddType(builder, Type);
		return EndIBvbGetCardEvolvedUse(builder);
	}

	public static void StartIBvbGetCardEvolvedUse(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCardType(FlatBufferBuilder builder, TVarRef cardType)
	{
		builder.AddByte(1, (byte)cardType, (byte)0);
	}

	public static void AddCard(FlatBufferBuilder builder, int cardOffset)
	{
		builder.AddOffset(2, cardOffset, 0);
	}

	public static Offset<IBvbGetCardEvolvedUse> EndIBvbGetCardEvolvedUse(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbGetCardEvolvedUse>(builder.EndTable());
	}

	public IBvbGetCardEvolvedUseT UnPack()
	{
		IBvbGetCardEvolvedUseT bvbGetCardEvolvedUseT = new IBvbGetCardEvolvedUseT();
		UnPackTo(bvbGetCardEvolvedUseT);
		return bvbGetCardEvolvedUseT;
	}

	public void UnPackTo(IBvbGetCardEvolvedUseT _o)
	{
		_o.Type = Type;
		_o.Card = new TVarRefUnion();
		_o.Card.Type = CardType;
		switch (CardType)
		{
		case TVarRef.IConstVarRef:
			_o.Card.Value = (this.Card<IConstVarRef>().HasValue ? this.Card<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Card.Value = (this.Card<IGlobalVarRef>().HasValue ? this.Card<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Card.Value = (this.Card<IOtherVarRef>().HasValue ? this.Card<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Card.Value = (this.Card<ISelfVarRef>().HasValue ? this.Card<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Card.Value = (this.Card<ISystemVarRef>().HasValue ? this.Card<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbGetCardEvolvedUse> Pack(FlatBufferBuilder builder, IBvbGetCardEvolvedUseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef card_type = ((_o.Card != null) ? _o.Card.Type : TVarRef.NONE);
		int cardOffset = ((_o.Card != null) ? TVarRefUnion.Pack(builder, _o.Card) : 0);
		return CreateIBvbGetCardEvolvedUse(builder, _o.Type, card_type, cardOffset);
	}
}
