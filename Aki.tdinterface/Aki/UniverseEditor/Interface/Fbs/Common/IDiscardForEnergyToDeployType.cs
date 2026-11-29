using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IDiscardForEnergyToDeployType : IFlatbufferObject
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

	public TVarRef ReserveHandCardType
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

	public TVarRef BoardPosType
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

	public static IDiscardForEnergyToDeployType GetRootAsIDiscardForEnergyToDeployType(ByteBuffer _bb)
	{
		return GetRootAsIDiscardForEnergyToDeployType(_bb, default);
	}

	public static IDiscardForEnergyToDeployType GetRootAsIDiscardForEnergyToDeployType(ByteBuffer _bb, IDiscardForEnergyToDeployType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDiscardForEnergyToDeployType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ReserveHandCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public TTable? BoardPos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardPosAsIConstVarRef()
	{
		return this.BoardPos<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardPosAsIGlobalVarRef()
	{
		return this.BoardPos<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardPosAsIOtherVarRef()
	{
		return this.BoardPos<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardPosAsISelfVarRef()
	{
		return this.BoardPos<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardPosAsISystemVarRef()
	{
		return this.BoardPos<ISystemVarRef>().Value;
	}

	public static Offset<IDiscardForEnergyToDeployType> CreateIDiscardForEnergyToDeployType(FlatBufferBuilder builder, EGoalActType Type = EGoalActType.Deploy, TVarRef ReserveHandCard_type = TVarRef.NONE, int ReserveHandCardOffset = 0, TVarRef BoardPos_type = TVarRef.NONE, int BoardPosOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardPos(builder, BoardPosOffset);
		AddReserveHandCard(builder, ReserveHandCardOffset);
		AddBoardPosType(builder, BoardPos_type);
		AddReserveHandCardType(builder, ReserveHandCard_type);
		AddType(builder, Type);
		return EndIDiscardForEnergyToDeployType(builder);
	}

	public static void StartIDiscardForEnergyToDeployType(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGoalActType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddReserveHandCardType(FlatBufferBuilder builder, TVarRef reserveHandCardType)
	{
		builder.AddByte(1, (byte)reserveHandCardType, (byte)0);
	}

	public static void AddReserveHandCard(FlatBufferBuilder builder, int reserveHandCardOffset)
	{
		builder.AddOffset(2, reserveHandCardOffset, 0);
	}

	public static void AddBoardPosType(FlatBufferBuilder builder, TVarRef boardPosType)
	{
		builder.AddByte(3, (byte)boardPosType, (byte)0);
	}

	public static void AddBoardPos(FlatBufferBuilder builder, int boardPosOffset)
	{
		builder.AddOffset(4, boardPosOffset, 0);
	}

	public static Offset<IDiscardForEnergyToDeployType> EndIDiscardForEnergyToDeployType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDiscardForEnergyToDeployType>(builder.EndTable());
	}

	public IDiscardForEnergyToDeployTypeT UnPack()
	{
		IDiscardForEnergyToDeployTypeT discardForEnergyToDeployTypeT = new IDiscardForEnergyToDeployTypeT();
		UnPackTo(discardForEnergyToDeployTypeT);
		return discardForEnergyToDeployTypeT;
	}

	public void UnPackTo(IDiscardForEnergyToDeployTypeT _o)
	{
		_o.Type = Type;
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
		_o.BoardPos = new TVarRefUnion();
		_o.BoardPos.Type = BoardPosType;
		switch (BoardPosType)
		{
		case TVarRef.IConstVarRef:
			_o.BoardPos.Value = (this.BoardPos<IConstVarRef>().HasValue ? this.BoardPos<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardPos.Value = (this.BoardPos<IGlobalVarRef>().HasValue ? this.BoardPos<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardPos.Value = (this.BoardPos<IOtherVarRef>().HasValue ? this.BoardPos<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardPos.Value = (this.BoardPos<ISelfVarRef>().HasValue ? this.BoardPos<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardPos.Value = (this.BoardPos<ISystemVarRef>().HasValue ? this.BoardPos<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDiscardForEnergyToDeployType> Pack(FlatBufferBuilder builder, IDiscardForEnergyToDeployTypeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef reserveHandCard_type = ((_o.ReserveHandCard != null) ? _o.ReserveHandCard.Type : TVarRef.NONE);
		int reserveHandCardOffset = ((_o.ReserveHandCard != null) ? TVarRefUnion.Pack(builder, _o.ReserveHandCard) : 0);
		TVarRef boardPos_type = ((_o.BoardPos != null) ? _o.BoardPos.Type : TVarRef.NONE);
		int boardPosOffset = ((_o.BoardPos != null) ? TVarRefUnion.Pack(builder, _o.BoardPos) : 0);
		return CreateIDiscardForEnergyToDeployType(builder, _o.Type, reserveHandCard_type, reserveHandCardOffset, boardPos_type, boardPosOffset);
	}
}
