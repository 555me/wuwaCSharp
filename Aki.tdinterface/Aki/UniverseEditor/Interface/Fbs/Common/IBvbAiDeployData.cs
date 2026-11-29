using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiDeployData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbEventName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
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

	public static IBvbAiDeployData GetRootAsIBvbAiDeployData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiDeployData(_bb, default);
	}

	public static IBvbAiDeployData GetRootAsIBvbAiDeployData(ByteBuffer _bb, IBvbAiDeployData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiDeployData __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IBvbAiDeployData> CreateIBvbAiDeployData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef HandCard_type = TVarRef.NONE, int HandCardOffset = 0, TVarRef BoardPos_type = TVarRef.NONE, int BoardPosOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardPos(builder, BoardPosOffset);
		AddHandCard(builder, HandCardOffset);
		AddBoardPosType(builder, BoardPos_type);
		AddHandCardType(builder, HandCard_type);
		AddType(builder, Type);
		return EndIBvbAiDeployData(builder);
	}

	public static void StartIBvbAiDeployData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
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

	public static void AddBoardPosType(FlatBufferBuilder builder, TVarRef boardPosType)
	{
		builder.AddByte(3, (byte)boardPosType, (byte)0);
	}

	public static void AddBoardPos(FlatBufferBuilder builder, int boardPosOffset)
	{
		builder.AddOffset(4, boardPosOffset, 0);
	}

	public static Offset<IBvbAiDeployData> EndIBvbAiDeployData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiDeployData>(builder.EndTable());
	}

	public IBvbAiDeployDataT UnPack()
	{
		IBvbAiDeployDataT bvbAiDeployDataT = new IBvbAiDeployDataT();
		UnPackTo(bvbAiDeployDataT);
		return bvbAiDeployDataT;
	}

	public void UnPackTo(IBvbAiDeployDataT _o)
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

	public static Offset<IBvbAiDeployData> Pack(FlatBufferBuilder builder, IBvbAiDeployDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef handCard_type = ((_o.HandCard != null) ? _o.HandCard.Type : TVarRef.NONE);
		int handCardOffset = ((_o.HandCard != null) ? TVarRefUnion.Pack(builder, _o.HandCard) : 0);
		TVarRef boardPos_type = ((_o.BoardPos != null) ? _o.BoardPos.Type : TVarRef.NONE);
		int boardPosOffset = ((_o.BoardPos != null) ? TVarRefUnion.Pack(builder, _o.BoardPos) : 0);
		return CreateIBvbAiDeployData(builder, _o.Type, handCard_type, handCardOffset, boardPos_type, boardPosOffset);
	}
}
