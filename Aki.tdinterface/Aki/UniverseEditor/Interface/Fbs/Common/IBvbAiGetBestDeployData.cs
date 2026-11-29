using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiGetBestDeployData : IFlatbufferObject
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

	public TVarRef BoardPosStoredType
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

	public static IBvbAiGetBestDeployData GetRootAsIBvbAiGetBestDeployData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiGetBestDeployData(_bb, default);
	}

	public static IBvbAiGetBestDeployData GetRootAsIBvbAiGetBestDeployData(ByteBuffer _bb, IBvbAiGetBestDeployData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiGetBestDeployData __assign(int _i, ByteBuffer _bb)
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

	public TTable? BoardPosStored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardPosStoredAsIConstVarRef()
	{
		return this.BoardPosStored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardPosStoredAsIGlobalVarRef()
	{
		return this.BoardPosStored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardPosStoredAsIOtherVarRef()
	{
		return this.BoardPosStored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardPosStoredAsISelfVarRef()
	{
		return this.BoardPosStored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardPosStoredAsISystemVarRef()
	{
		return this.BoardPosStored<ISystemVarRef>().Value;
	}

	public static Offset<IBvbAiGetBestDeployData> CreateIBvbAiGetBestDeployData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef HandCard_type = TVarRef.NONE, int HandCardOffset = 0, TVarRef BoardPosStored_type = TVarRef.NONE, int BoardPosStoredOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardPosStored(builder, BoardPosStoredOffset);
		AddHandCard(builder, HandCardOffset);
		AddBoardPosStoredType(builder, BoardPosStored_type);
		AddHandCardType(builder, HandCard_type);
		AddType(builder, Type);
		return EndIBvbAiGetBestDeployData(builder);
	}

	public static void StartIBvbAiGetBestDeployData(FlatBufferBuilder builder)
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

	public static void AddBoardPosStoredType(FlatBufferBuilder builder, TVarRef boardPosStoredType)
	{
		builder.AddByte(3, (byte)boardPosStoredType, (byte)0);
	}

	public static void AddBoardPosStored(FlatBufferBuilder builder, int boardPosStoredOffset)
	{
		builder.AddOffset(4, boardPosStoredOffset, 0);
	}

	public static Offset<IBvbAiGetBestDeployData> EndIBvbAiGetBestDeployData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiGetBestDeployData>(builder.EndTable());
	}

	public IBvbAiGetBestDeployDataT UnPack()
	{
		IBvbAiGetBestDeployDataT bvbAiGetBestDeployDataT = new IBvbAiGetBestDeployDataT();
		UnPackTo(bvbAiGetBestDeployDataT);
		return bvbAiGetBestDeployDataT;
	}

	public void UnPackTo(IBvbAiGetBestDeployDataT _o)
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
		_o.BoardPosStored = new TVarRefUnion();
		_o.BoardPosStored.Type = BoardPosStoredType;
		switch (BoardPosStoredType)
		{
		case TVarRef.IConstVarRef:
			_o.BoardPosStored.Value = (this.BoardPosStored<IConstVarRef>().HasValue ? this.BoardPosStored<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardPosStored.Value = (this.BoardPosStored<IGlobalVarRef>().HasValue ? this.BoardPosStored<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardPosStored.Value = (this.BoardPosStored<IOtherVarRef>().HasValue ? this.BoardPosStored<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardPosStored.Value = (this.BoardPosStored<ISelfVarRef>().HasValue ? this.BoardPosStored<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardPosStored.Value = (this.BoardPosStored<ISystemVarRef>().HasValue ? this.BoardPosStored<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbAiGetBestDeployData> Pack(FlatBufferBuilder builder, IBvbAiGetBestDeployDataT _o)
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
		TVarRef boardPosStored_type = ((_o.BoardPosStored != null) ? _o.BoardPosStored.Type : TVarRef.NONE);
		int boardPosStoredOffset = ((_o.BoardPosStored != null) ? TVarRefUnion.Pack(builder, _o.BoardPosStored) : 0);
		return CreateIBvbAiGetBestDeployData(builder, _o.Type, handCard_type, handCardOffset, boardPosStored_type, boardPosStoredOffset);
	}
}
