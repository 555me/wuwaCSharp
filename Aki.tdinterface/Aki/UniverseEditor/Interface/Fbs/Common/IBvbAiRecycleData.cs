using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiRecycleData : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbAiRecycleData GetRootAsIBvbAiRecycleData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiRecycleData(_bb, default);
	}

	public static IBvbAiRecycleData GetRootAsIBvbAiRecycleData(ByteBuffer _bb, IBvbAiRecycleData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiRecycleData __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IBvbAiRecycleData> CreateIBvbAiRecycleData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef BoardCard_type = TVarRef.NONE, int BoardCardOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBoardCard(builder, BoardCardOffset);
		AddBoardCardType(builder, BoardCard_type);
		AddType(builder, Type);
		return EndIBvbAiRecycleData(builder);
	}

	public static void StartIBvbAiRecycleData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<IBvbAiRecycleData> EndIBvbAiRecycleData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiRecycleData>(builder.EndTable());
	}

	public IBvbAiRecycleDataT UnPack()
	{
		IBvbAiRecycleDataT bvbAiRecycleDataT = new IBvbAiRecycleDataT();
		UnPackTo(bvbAiRecycleDataT);
		return bvbAiRecycleDataT;
	}

	public void UnPackTo(IBvbAiRecycleDataT _o)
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
	}

	public static Offset<IBvbAiRecycleData> Pack(FlatBufferBuilder builder, IBvbAiRecycleDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef boardCard_type = ((_o.BoardCard != null) ? _o.BoardCard.Type : TVarRef.NONE);
		int boardCardOffset = ((_o.BoardCard != null) ? TVarRefUnion.Pack(builder, _o.BoardCard) : 0);
		return CreateIBvbAiRecycleData(builder, _o.Type, boardCard_type, boardCardOffset);
	}
}
