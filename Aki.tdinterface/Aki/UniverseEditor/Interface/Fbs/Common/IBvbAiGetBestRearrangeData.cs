using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiGetBestRearrangeData : IFlatbufferObject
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

	public TVarRef BoardCardStoredType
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

	public static IBvbAiGetBestRearrangeData GetRootAsIBvbAiGetBestRearrangeData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiGetBestRearrangeData(_bb, default);
	}

	public static IBvbAiGetBestRearrangeData GetRootAsIBvbAiGetBestRearrangeData(ByteBuffer _bb, IBvbAiGetBestRearrangeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiGetBestRearrangeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCardStored<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<IBvbAiGetBestRearrangeData> CreateIBvbAiGetBestRearrangeData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef BoardCardStored_type = TVarRef.NONE, int BoardCardStoredOffset = 0, TVarRef BoardPosStored_type = TVarRef.NONE, int BoardPosStoredOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardPosStored(builder, BoardPosStoredOffset);
		AddBoardCardStored(builder, BoardCardStoredOffset);
		AddBoardPosStoredType(builder, BoardPosStored_type);
		AddBoardCardStoredType(builder, BoardCardStored_type);
		AddType(builder, Type);
		return EndIBvbAiGetBestRearrangeData(builder);
	}

	public static void StartIBvbAiGetBestRearrangeData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBoardCardStoredType(FlatBufferBuilder builder, TVarRef boardCardStoredType)
	{
		builder.AddByte(1, (byte)boardCardStoredType, (byte)0);
	}

	public static void AddBoardCardStored(FlatBufferBuilder builder, int boardCardStoredOffset)
	{
		builder.AddOffset(2, boardCardStoredOffset, 0);
	}

	public static void AddBoardPosStoredType(FlatBufferBuilder builder, TVarRef boardPosStoredType)
	{
		builder.AddByte(3, (byte)boardPosStoredType, (byte)0);
	}

	public static void AddBoardPosStored(FlatBufferBuilder builder, int boardPosStoredOffset)
	{
		builder.AddOffset(4, boardPosStoredOffset, 0);
	}

	public static Offset<IBvbAiGetBestRearrangeData> EndIBvbAiGetBestRearrangeData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiGetBestRearrangeData>(builder.EndTable());
	}

	public IBvbAiGetBestRearrangeDataT UnPack()
	{
		IBvbAiGetBestRearrangeDataT bvbAiGetBestRearrangeDataT = new IBvbAiGetBestRearrangeDataT();
		UnPackTo(bvbAiGetBestRearrangeDataT);
		return bvbAiGetBestRearrangeDataT;
	}

	public void UnPackTo(IBvbAiGetBestRearrangeDataT _o)
	{
		_o.Type = Type;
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

	public static Offset<IBvbAiGetBestRearrangeData> Pack(FlatBufferBuilder builder, IBvbAiGetBestRearrangeDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef boardCardStored_type = ((_o.BoardCardStored != null) ? _o.BoardCardStored.Type : TVarRef.NONE);
		int boardCardStoredOffset = ((_o.BoardCardStored != null) ? TVarRefUnion.Pack(builder, _o.BoardCardStored) : 0);
		TVarRef boardPosStored_type = ((_o.BoardPosStored != null) ? _o.BoardPosStored.Type : TVarRef.NONE);
		int boardPosStoredOffset = ((_o.BoardPosStored != null) ? TVarRefUnion.Pack(builder, _o.BoardPosStored) : 0);
		return CreateIBvbAiGetBestRearrangeData(builder, _o.Type, boardCardStored_type, boardCardStoredOffset, boardPosStored_type, boardPosStoredOffset);
	}
}
