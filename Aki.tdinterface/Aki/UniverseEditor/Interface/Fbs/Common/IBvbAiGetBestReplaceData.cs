using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiGetBestReplaceData : IFlatbufferObject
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

	public TVarRef BoardCardStoredType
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

	public static IBvbAiGetBestReplaceData GetRootAsIBvbAiGetBestReplaceData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiGetBestReplaceData(_bb, default);
	}

	public static IBvbAiGetBestReplaceData GetRootAsIBvbAiGetBestReplaceData(ByteBuffer _bb, IBvbAiGetBestReplaceData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiGetBestReplaceData __assign(int _i, ByteBuffer _bb)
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

	public TTable? BoardCardStored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCardStoredAsIConstVarRef()
	{
		return this.BoardCardStored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCardStoredAsIGlobalVarRef()
	{
		return this.BoardCardStored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCardStoredAsIOtherVarRef()
	{
		return this.BoardCardStored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCardStoredAsISelfVarRef()
	{
		return this.BoardCardStored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCardStoredAsISystemVarRef()
	{
		return this.BoardCardStored<ISystemVarRef>().Value;
	}

	public static Offset<IBvbAiGetBestReplaceData> CreateIBvbAiGetBestReplaceData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef HandCard_type = TVarRef.NONE, int HandCardOffset = 0, TVarRef BoardCardStored_type = TVarRef.NONE, int BoardCardStoredOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardCardStored(builder, BoardCardStoredOffset);
		AddHandCard(builder, HandCardOffset);
		AddBoardCardStoredType(builder, BoardCardStored_type);
		AddHandCardType(builder, HandCard_type);
		AddType(builder, Type);
		return EndIBvbAiGetBestReplaceData(builder);
	}

	public static void StartIBvbAiGetBestReplaceData(FlatBufferBuilder builder)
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

	public static void AddBoardCardStoredType(FlatBufferBuilder builder, TVarRef boardCardStoredType)
	{
		builder.AddByte(3, (byte)boardCardStoredType, (byte)0);
	}

	public static void AddBoardCardStored(FlatBufferBuilder builder, int boardCardStoredOffset)
	{
		builder.AddOffset(4, boardCardStoredOffset, 0);
	}

	public static Offset<IBvbAiGetBestReplaceData> EndIBvbAiGetBestReplaceData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiGetBestReplaceData>(builder.EndTable());
	}

	public IBvbAiGetBestReplaceDataT UnPack()
	{
		IBvbAiGetBestReplaceDataT bvbAiGetBestReplaceDataT = new IBvbAiGetBestReplaceDataT();
		UnPackTo(bvbAiGetBestReplaceDataT);
		return bvbAiGetBestReplaceDataT;
	}

	public void UnPackTo(IBvbAiGetBestReplaceDataT _o)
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
		_o.BoardCardStored = new TVarRefUnion();
		_o.BoardCardStored.Type = BoardCardStoredType;
		switch (BoardCardStoredType)
		{
		case TVarRef.IConstVarRef:
			_o.BoardCardStored.Value = (this.BoardCardStored<IConstVarRef>().HasValue ? this.BoardCardStored<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardCardStored.Value = (this.BoardCardStored<IGlobalVarRef>().HasValue ? this.BoardCardStored<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardCardStored.Value = (this.BoardCardStored<IOtherVarRef>().HasValue ? this.BoardCardStored<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardCardStored.Value = (this.BoardCardStored<ISelfVarRef>().HasValue ? this.BoardCardStored<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardCardStored.Value = (this.BoardCardStored<ISystemVarRef>().HasValue ? this.BoardCardStored<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbAiGetBestReplaceData> Pack(FlatBufferBuilder builder, IBvbAiGetBestReplaceDataT _o)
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
		TVarRef boardCardStored_type = ((_o.BoardCardStored != null) ? _o.BoardCardStored.Type : TVarRef.NONE);
		int boardCardStoredOffset = ((_o.BoardCardStored != null) ? TVarRefUnion.Pack(builder, _o.BoardCardStored) : 0);
		return CreateIBvbAiGetBestReplaceData(builder, _o.Type, handCard_type, handCardOffset, boardCardStored_type, boardCardStoredOffset);
	}
}
