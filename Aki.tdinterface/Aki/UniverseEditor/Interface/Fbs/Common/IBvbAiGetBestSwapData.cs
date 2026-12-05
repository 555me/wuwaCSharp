using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiGetBestSwapData : IFlatbufferObject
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

	public TVarRef BoardCard1StoredType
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

	public TVarRef BoardCard2StoredType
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

	public static IBvbAiGetBestSwapData GetRootAsIBvbAiGetBestSwapData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiGetBestSwapData(_bb, default);
	}

	public static IBvbAiGetBestSwapData GetRootAsIBvbAiGetBestSwapData(ByteBuffer _bb, IBvbAiGetBestSwapData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiGetBestSwapData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCard1Stored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard1StoredAsIConstVarRef()
	{
		return this.BoardCard1Stored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard1StoredAsIGlobalVarRef()
	{
		return this.BoardCard1Stored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard1StoredAsIOtherVarRef()
	{
		return this.BoardCard1Stored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard1StoredAsISelfVarRef()
	{
		return this.BoardCard1Stored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard1StoredAsISystemVarRef()
	{
		return this.BoardCard1Stored<ISystemVarRef>().Value;
	}

	public TTable? BoardCard2Stored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard2StoredAsIConstVarRef()
	{
		return this.BoardCard2Stored<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard2StoredAsIGlobalVarRef()
	{
		return this.BoardCard2Stored<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard2StoredAsIOtherVarRef()
	{
		return this.BoardCard2Stored<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard2StoredAsISelfVarRef()
	{
		return this.BoardCard2Stored<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard2StoredAsISystemVarRef()
	{
		return this.BoardCard2Stored<ISystemVarRef>().Value;
	}

	public static Offset<IBvbAiGetBestSwapData> CreateIBvbAiGetBestSwapData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef BoardCard1Stored_type = TVarRef.NONE, int BoardCard1StoredOffset = 0, TVarRef BoardCard2Stored_type = TVarRef.NONE, int BoardCard2StoredOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardCard2Stored(builder, BoardCard2StoredOffset);
		AddBoardCard1Stored(builder, BoardCard1StoredOffset);
		AddBoardCard2StoredType(builder, BoardCard2Stored_type);
		AddBoardCard1StoredType(builder, BoardCard1Stored_type);
		AddType(builder, Type);
		return EndIBvbAiGetBestSwapData(builder);
	}

	public static void StartIBvbAiGetBestSwapData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBoardCard1StoredType(FlatBufferBuilder builder, TVarRef boardCard1StoredType)
	{
		builder.AddByte(1, (byte)boardCard1StoredType, (byte)0);
	}

	public static void AddBoardCard1Stored(FlatBufferBuilder builder, int boardCard1StoredOffset)
	{
		builder.AddOffset(2, boardCard1StoredOffset, 0);
	}

	public static void AddBoardCard2StoredType(FlatBufferBuilder builder, TVarRef boardCard2StoredType)
	{
		builder.AddByte(3, (byte)boardCard2StoredType, (byte)0);
	}

	public static void AddBoardCard2Stored(FlatBufferBuilder builder, int boardCard2StoredOffset)
	{
		builder.AddOffset(4, boardCard2StoredOffset, 0);
	}

	public static Offset<IBvbAiGetBestSwapData> EndIBvbAiGetBestSwapData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiGetBestSwapData>(builder.EndTable());
	}

	public IBvbAiGetBestSwapDataT UnPack()
	{
		IBvbAiGetBestSwapDataT bvbAiGetBestSwapDataT = new IBvbAiGetBestSwapDataT();
		UnPackTo(bvbAiGetBestSwapDataT);
		return bvbAiGetBestSwapDataT;
	}

	public void UnPackTo(IBvbAiGetBestSwapDataT _o)
	{
		_o.Type = Type;
		_o.BoardCard1Stored = new TVarRefUnion();
		_o.BoardCard1Stored.Type = BoardCard1StoredType;
		switch (BoardCard1StoredType)
		{
		case TVarRef.IConstVarRef:
			_o.BoardCard1Stored.Value = (this.BoardCard1Stored<IConstVarRef>().HasValue ? this.BoardCard1Stored<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardCard1Stored.Value = (this.BoardCard1Stored<IGlobalVarRef>().HasValue ? this.BoardCard1Stored<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardCard1Stored.Value = (this.BoardCard1Stored<IOtherVarRef>().HasValue ? this.BoardCard1Stored<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardCard1Stored.Value = (this.BoardCard1Stored<ISelfVarRef>().HasValue ? this.BoardCard1Stored<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardCard1Stored.Value = (this.BoardCard1Stored<ISystemVarRef>().HasValue ? this.BoardCard1Stored<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.BoardCard2Stored = new TVarRefUnion();
		_o.BoardCard2Stored.Type = BoardCard2StoredType;
		switch (BoardCard2StoredType)
		{
		case TVarRef.IConstVarRef:
			_o.BoardCard2Stored.Value = (this.BoardCard2Stored<IConstVarRef>().HasValue ? this.BoardCard2Stored<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardCard2Stored.Value = (this.BoardCard2Stored<IGlobalVarRef>().HasValue ? this.BoardCard2Stored<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardCard2Stored.Value = (this.BoardCard2Stored<IOtherVarRef>().HasValue ? this.BoardCard2Stored<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardCard2Stored.Value = (this.BoardCard2Stored<ISelfVarRef>().HasValue ? this.BoardCard2Stored<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardCard2Stored.Value = (this.BoardCard2Stored<ISystemVarRef>().HasValue ? this.BoardCard2Stored<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbAiGetBestSwapData> Pack(FlatBufferBuilder builder, IBvbAiGetBestSwapDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef boardCard1Stored_type = ((_o.BoardCard1Stored != null) ? _o.BoardCard1Stored.Type : TVarRef.NONE);
		int boardCard1StoredOffset = ((_o.BoardCard1Stored != null) ? TVarRefUnion.Pack(builder, _o.BoardCard1Stored) : 0);
		TVarRef boardCard2Stored_type = ((_o.BoardCard2Stored != null) ? _o.BoardCard2Stored.Type : TVarRef.NONE);
		int boardCard2StoredOffset = ((_o.BoardCard2Stored != null) ? TVarRefUnion.Pack(builder, _o.BoardCard2Stored) : 0);
		return CreateIBvbAiGetBestSwapData(builder, _o.Type, boardCard1Stored_type, boardCard1StoredOffset, boardCard2Stored_type, boardCard2StoredOffset);
	}
}
