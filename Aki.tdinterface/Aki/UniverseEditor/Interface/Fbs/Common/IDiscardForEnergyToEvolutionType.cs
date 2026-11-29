using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IDiscardForEnergyToEvolutionType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGoalActType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGoalActType.Deploy;
			}
			return (EGoalActType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef ReserveBoardCardType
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

	public TVarRef ReserveHandCardType
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IDiscardForEnergyToEvolutionType GetRootAsIDiscardForEnergyToEvolutionType(ByteBuffer _bb)
	{
		return GetRootAsIDiscardForEnergyToEvolutionType(_bb, default);
	}

	public static IDiscardForEnergyToEvolutionType GetRootAsIDiscardForEnergyToEvolutionType(ByteBuffer _bb, IDiscardForEnergyToEvolutionType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDiscardForEnergyToEvolutionType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReserveBoardCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReserveBoardCardAsIConstVarRef()
	{
		return this.ReserveBoardCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReserveBoardCardAsIGlobalVarRef()
	{
		return this.ReserveBoardCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReserveBoardCardAsIOtherVarRef()
	{
		return this.ReserveBoardCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReserveBoardCardAsISelfVarRef()
	{
		return this.ReserveBoardCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReserveBoardCardAsISystemVarRef()
	{
		return this.ReserveBoardCard<ISystemVarRef>().Value;
	}

	public TTable? ReserveHandCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReserveHandCardAsIConstVarRef()
	{
		return this.ReserveHandCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReserveHandCardAsIGlobalVarRef()
	{
		return this.ReserveHandCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReserveHandCardAsIOtherVarRef()
	{
		return this.ReserveHandCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReserveHandCardAsISelfVarRef()
	{
		return this.ReserveHandCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReserveHandCardAsISystemVarRef()
	{
		return this.ReserveHandCard<ISystemVarRef>().Value;
	}

	public static Offset<IDiscardForEnergyToEvolutionType> CreateIDiscardForEnergyToEvolutionType(FlatBufferBuilder builder, EGoalActType Type = EGoalActType.Deploy, TVarRef ReserveBoardCard_type = TVarRef.NONE, int ReserveBoardCardOffset = 0, TVarRef ReserveHandCard_type = TVarRef.NONE, int ReserveHandCardOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddReserveHandCard(builder, ReserveHandCardOffset);
		AddReserveBoardCard(builder, ReserveBoardCardOffset);
		AddReserveHandCardType(builder, ReserveHandCard_type);
		AddReserveBoardCardType(builder, ReserveBoardCard_type);
		AddType(builder, Type);
		return EndIDiscardForEnergyToEvolutionType(builder);
	}

	public static void StartIDiscardForEnergyToEvolutionType(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGoalActType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddReserveBoardCardType(FlatBufferBuilder builder, TVarRef reserveBoardCardType)
	{
		builder.AddByte(1, (byte)reserveBoardCardType, (byte)0);
	}

	public static void AddReserveBoardCard(FlatBufferBuilder builder, int reserveBoardCardOffset)
	{
		builder.AddOffset(2, reserveBoardCardOffset, 0);
	}

	public static void AddReserveHandCardType(FlatBufferBuilder builder, TVarRef reserveHandCardType)
	{
		builder.AddByte(3, (byte)reserveHandCardType, (byte)0);
	}

	public static void AddReserveHandCard(FlatBufferBuilder builder, int reserveHandCardOffset)
	{
		builder.AddOffset(4, reserveHandCardOffset, 0);
	}

	public static Offset<IDiscardForEnergyToEvolutionType> EndIDiscardForEnergyToEvolutionType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDiscardForEnergyToEvolutionType>(builder.EndTable());
	}

	public IDiscardForEnergyToEvolutionTypeT UnPack()
	{
		IDiscardForEnergyToEvolutionTypeT discardForEnergyToEvolutionTypeT = new IDiscardForEnergyToEvolutionTypeT();
		UnPackTo(discardForEnergyToEvolutionTypeT);
		return discardForEnergyToEvolutionTypeT;
	}

	public void UnPackTo(IDiscardForEnergyToEvolutionTypeT _o)
	{
		_o.Type = Type;
		_o.ReserveBoardCard = new TVarRefUnion();
		_o.ReserveBoardCard.Type = ReserveBoardCardType;
		switch (ReserveBoardCardType)
		{
		case TVarRef.IConstVarRef:
			_o.ReserveBoardCard.Value = (this.ReserveBoardCard<IConstVarRef>().HasValue ? this.ReserveBoardCard<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ReserveBoardCard.Value = (this.ReserveBoardCard<IGlobalVarRef>().HasValue ? this.ReserveBoardCard<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ReserveBoardCard.Value = (this.ReserveBoardCard<IOtherVarRef>().HasValue ? this.ReserveBoardCard<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ReserveBoardCard.Value = (this.ReserveBoardCard<ISelfVarRef>().HasValue ? this.ReserveBoardCard<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ReserveBoardCard.Value = (this.ReserveBoardCard<ISystemVarRef>().HasValue ? this.ReserveBoardCard<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.ReserveHandCard = new TVarRefUnion();
		_o.ReserveHandCard.Type = ReserveHandCardType;
		switch (ReserveHandCardType)
		{
		case TVarRef.IConstVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<IConstVarRef>().HasValue ? this.ReserveHandCard<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<IGlobalVarRef>().HasValue ? this.ReserveHandCard<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<IOtherVarRef>().HasValue ? this.ReserveHandCard<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<ISelfVarRef>().HasValue ? this.ReserveHandCard<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ReserveHandCard.Value = (this.ReserveHandCard<ISystemVarRef>().HasValue ? this.ReserveHandCard<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDiscardForEnergyToEvolutionType> Pack(FlatBufferBuilder builder, IDiscardForEnergyToEvolutionTypeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef reserveBoardCard_type = ((_o.ReserveBoardCard != null) ? _o.ReserveBoardCard.Type : TVarRef.NONE);
		int reserveBoardCardOffset = ((_o.ReserveBoardCard != null) ? TVarRefUnion.Pack(builder, _o.ReserveBoardCard) : 0);
		TVarRef reserveHandCard_type = ((_o.ReserveHandCard != null) ? _o.ReserveHandCard.Type : TVarRef.NONE);
		int reserveHandCardOffset = ((_o.ReserveHandCard != null) ? TVarRefUnion.Pack(builder, _o.ReserveHandCard) : 0);
		return CreateIDiscardForEnergyToEvolutionType(builder, _o.Type, reserveBoardCard_type, reserveBoardCardOffset, reserveHandCard_type, reserveHandCardOffset);
	}
}
