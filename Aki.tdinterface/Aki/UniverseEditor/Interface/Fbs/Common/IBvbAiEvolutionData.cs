using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiEvolutionData : IFlatbufferObject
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

	public TVarRef BoardCardType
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

	public static IBvbAiEvolutionData GetRootAsIBvbAiEvolutionData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiEvolutionData(_bb, default);
	}

	public static IBvbAiEvolutionData GetRootAsIBvbAiEvolutionData(ByteBuffer _bb, IBvbAiEvolutionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiEvolutionData __assign(int _i, ByteBuffer _bb)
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

	public TTable? BoardCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCardAsIConstVarRef()
	{
		return this.BoardCard<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCardAsIGlobalVarRef()
	{
		return this.BoardCard<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCardAsIOtherVarRef()
	{
		return this.BoardCard<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCardAsISelfVarRef()
	{
		return this.BoardCard<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCardAsISystemVarRef()
	{
		return this.BoardCard<ISystemVarRef>().Value;
	}

	public static Offset<IBvbAiEvolutionData> CreateIBvbAiEvolutionData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef HandCard_type = TVarRef.NONE, int HandCardOffset = 0, TVarRef BoardCard_type = TVarRef.NONE, int BoardCardOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardCard(builder, BoardCardOffset);
		AddHandCard(builder, HandCardOffset);
		AddBoardCardType(builder, BoardCard_type);
		AddHandCardType(builder, HandCard_type);
		AddType(builder, Type);
		return EndIBvbAiEvolutionData(builder);
	}

	public static void StartIBvbAiEvolutionData(FlatBufferBuilder builder)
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

	public static void AddBoardCardType(FlatBufferBuilder builder, TVarRef boardCardType)
	{
		builder.AddByte(3, (byte)boardCardType, (byte)0);
	}

	public static void AddBoardCard(FlatBufferBuilder builder, int boardCardOffset)
	{
		builder.AddOffset(4, boardCardOffset, 0);
	}

	public static Offset<IBvbAiEvolutionData> EndIBvbAiEvolutionData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiEvolutionData>(builder.EndTable());
	}

	public IBvbAiEvolutionDataT UnPack()
	{
		IBvbAiEvolutionDataT bvbAiEvolutionDataT = new IBvbAiEvolutionDataT();
		UnPackTo(bvbAiEvolutionDataT);
		return bvbAiEvolutionDataT;
	}

	public void UnPackTo(IBvbAiEvolutionDataT _o)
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
		_o.BoardCard = new TVarRefUnion();
		_o.BoardCard.Type = BoardCardType;
		switch (BoardCardType)
		{
		case TVarRef.IConstVarRef:
			_o.BoardCard.Value = (this.BoardCard<IConstVarRef>().HasValue ? this.BoardCard<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardCard.Value = (this.BoardCard<IGlobalVarRef>().HasValue ? this.BoardCard<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardCard.Value = (this.BoardCard<IOtherVarRef>().HasValue ? this.BoardCard<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardCard.Value = (this.BoardCard<ISelfVarRef>().HasValue ? this.BoardCard<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardCard.Value = (this.BoardCard<ISystemVarRef>().HasValue ? this.BoardCard<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbAiEvolutionData> Pack(FlatBufferBuilder builder, IBvbAiEvolutionDataT _o)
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
		TVarRef boardCard_type = ((_o.BoardCard != null) ? _o.BoardCard.Type : TVarRef.NONE);
		int boardCardOffset = ((_o.BoardCard != null) ? TVarRefUnion.Pack(builder, _o.BoardCard) : 0);
		return CreateIBvbAiEvolutionData(builder, _o.Type, handCard_type, handCardOffset, boardCard_type, boardCardOffset);
	}
}
