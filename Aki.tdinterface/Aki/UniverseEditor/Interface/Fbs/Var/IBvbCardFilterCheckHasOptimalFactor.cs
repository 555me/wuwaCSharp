using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCheckHasOptimalFactor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef HandCardType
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

	public static IBvbCardFilterCheckHasOptimalFactor GetRootAsIBvbCardFilterCheckHasOptimalFactor(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCheckHasOptimalFactor(_bb, default);
	}

	public static IBvbCardFilterCheckHasOptimalFactor GetRootAsIBvbCardFilterCheckHasOptimalFactor(ByteBuffer _bb, IBvbCardFilterCheckHasOptimalFactor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCheckHasOptimalFactor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HandCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef HandCardAsIConstVarRef()
	{
		return this.HandCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef HandCardAsIGlobalVarRef()
	{
		return this.HandCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef HandCardAsIOtherVarRef()
	{
		return this.HandCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef HandCardAsISelfVarRef()
	{
		return this.HandCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef HandCardAsISystemVarRef()
	{
		return this.HandCard<ISystemVarRef>().Value;
	}

	public static Offset<IBvbCardFilterCheckHasOptimalFactor> CreateIBvbCardFilterCheckHasOptimalFactor(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, TVarRef HandCard_type = TVarRef.NONE, int HandCardOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHandCard(builder, HandCardOffset);
		AddHandCardType(builder, HandCard_type);
		AddType(builder, Type);
		return EndIBvbCardFilterCheckHasOptimalFactor(builder);
	}

	public static void StartIBvbCardFilterCheckHasOptimalFactor(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHandCardType(FlatBufferBuilder builder, TVarRef handCardType)
	{
		builder.AddByte(1, (byte)handCardType, (byte)0);
	}

	public static void AddHandCard(FlatBufferBuilder builder, int handCardOffset)
	{
		builder.AddOffset(2, handCardOffset, 0);
	}

	public static Offset<IBvbCardFilterCheckHasOptimalFactor> EndIBvbCardFilterCheckHasOptimalFactor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCheckHasOptimalFactor>(builder.EndTable());
	}

	public IBvbCardFilterCheckHasOptimalFactorT UnPack()
	{
		IBvbCardFilterCheckHasOptimalFactorT bvbCardFilterCheckHasOptimalFactorT = new IBvbCardFilterCheckHasOptimalFactorT();
		UnPackTo(bvbCardFilterCheckHasOptimalFactorT);
		return bvbCardFilterCheckHasOptimalFactorT;
	}

	public void UnPackTo(IBvbCardFilterCheckHasOptimalFactorT _o)
	{
		_o.Type = Type;
		_o.HandCard = new TVarRefUnion();
		_o.HandCard.Type = HandCardType;
		switch (HandCardType)
		{
		case TVarRef.IConstVarRef:
			_o.HandCard.Value = (this.HandCard<IConstVarRef>().HasValue ? this.HandCard<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.HandCard.Value = (this.HandCard<IGlobalVarRef>().HasValue ? this.HandCard<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.HandCard.Value = (this.HandCard<IOtherVarRef>().HasValue ? this.HandCard<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.HandCard.Value = (this.HandCard<ISelfVarRef>().HasValue ? this.HandCard<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.HandCard.Value = (this.HandCard<ISystemVarRef>().HasValue ? this.HandCard<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbCardFilterCheckHasOptimalFactor> Pack(FlatBufferBuilder builder, IBvbCardFilterCheckHasOptimalFactorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef handCard_type = ((_o.HandCard != null) ? _o.HandCard.Type : TVarRef.NONE);
		int handCardOffset = ((_o.HandCard != null) ? TVarRefUnion.Pack(builder, _o.HandCard) : 0);
		return CreateIBvbCardFilterCheckHasOptimalFactor(builder, _o.Type, handCard_type, handCardOffset);
	}
}
