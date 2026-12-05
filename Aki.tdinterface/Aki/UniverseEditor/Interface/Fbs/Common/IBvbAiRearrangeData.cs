using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiRearrangeData : IFlatbufferObject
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

	public TVarRef BoardCardType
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

	public static IBvbAiRearrangeData GetRootAsIBvbAiRearrangeData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiRearrangeData(_bb, default);
	}

	public static IBvbAiRearrangeData GetRootAsIBvbAiRearrangeData(ByteBuffer _bb, IBvbAiRearrangeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiRearrangeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCard<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<IBvbAiRearrangeData> CreateIBvbAiRearrangeData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef BoardCard_type = TVarRef.NONE, int BoardCardOffset = 0, TVarRef BoardPos_type = TVarRef.NONE, int BoardPosOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardPos(builder, BoardPosOffset);
		AddBoardCard(builder, BoardCardOffset);
		AddBoardPosType(builder, BoardPos_type);
		AddBoardCardType(builder, BoardCard_type);
		AddType(builder, Type);
		return EndIBvbAiRearrangeData(builder);
	}

	public static void StartIBvbAiRearrangeData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBoardCardType(FlatBufferBuilder builder, TVarRef boardCardType)
	{
		builder.AddByte(1, (byte)boardCardType, (byte)0);
	}

	public static void AddBoardCard(FlatBufferBuilder builder, int boardCardOffset)
	{
		builder.AddOffset(2, boardCardOffset, 0);
	}

	public static void AddBoardPosType(FlatBufferBuilder builder, TVarRef boardPosType)
	{
		builder.AddByte(3, (byte)boardPosType, (byte)0);
	}

	public static void AddBoardPos(FlatBufferBuilder builder, int boardPosOffset)
	{
		builder.AddOffset(4, boardPosOffset, 0);
	}

	public static Offset<IBvbAiRearrangeData> EndIBvbAiRearrangeData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiRearrangeData>(builder.EndTable());
	}

	public IBvbAiRearrangeDataT UnPack()
	{
		IBvbAiRearrangeDataT bvbAiRearrangeDataT = new IBvbAiRearrangeDataT();
		UnPackTo(bvbAiRearrangeDataT);
		return bvbAiRearrangeDataT;
	}

	public void UnPackTo(IBvbAiRearrangeDataT _o)
	{
		_o.Type = Type;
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

	public static Offset<IBvbAiRearrangeData> Pack(FlatBufferBuilder builder, IBvbAiRearrangeDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef boardCard_type = ((_o.BoardCard != null) ? _o.BoardCard.Type : TVarRef.NONE);
		int boardCardOffset = ((_o.BoardCard != null) ? TVarRefUnion.Pack(builder, _o.BoardCard) : 0);
		TVarRef boardPos_type = ((_o.BoardPos != null) ? _o.BoardPos.Type : TVarRef.NONE);
		int boardPosOffset = ((_o.BoardPos != null) ? TVarRefUnion.Pack(builder, _o.BoardPos) : 0);
		return CreateIBvbAiRearrangeData(builder, _o.Type, boardCard_type, boardCardOffset, boardPos_type, boardPosOffset);
	}
}
