using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiSwapData : IFlatbufferObject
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

	public TVarRef BoardCard1Type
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

	public TVarRef BoardCard2Type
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

	public static IBvbAiSwapData GetRootAsIBvbAiSwapData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiSwapData(_bb, default);
	}

	public static IBvbAiSwapData GetRootAsIBvbAiSwapData(ByteBuffer _bb, IBvbAiSwapData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiSwapData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoardCard1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard1AsIConstVarRef()
	{
		return this.BoardCard1<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard1AsIGlobalVarRef()
	{
		return this.BoardCard1<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard1AsIOtherVarRef()
	{
		return this.BoardCard1<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard1AsISelfVarRef()
	{
		return this.BoardCard1<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard1AsISystemVarRef()
	{
		return this.BoardCard1<ISystemVarRef>().Value;
	}

	public TTable? BoardCard2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BoardCard2AsIConstVarRef()
	{
		return this.BoardCard2<IConstVarRef>().Value;
	}

	public IGlobalVarRef BoardCard2AsIGlobalVarRef()
	{
		return this.BoardCard2<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BoardCard2AsIOtherVarRef()
	{
		return this.BoardCard2<IOtherVarRef>().Value;
	}

	public ISelfVarRef BoardCard2AsISelfVarRef()
	{
		return this.BoardCard2<ISelfVarRef>().Value;
	}

	public ISystemVarRef BoardCard2AsISystemVarRef()
	{
		return this.BoardCard2<ISystemVarRef>().Value;
	}

	public static Offset<IBvbAiSwapData> CreateIBvbAiSwapData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TVarRef BoardCard1_type = TVarRef.NONE, int BoardCard1Offset = 0, TVarRef BoardCard2_type = TVarRef.NONE, int BoardCard2Offset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardCard2(builder, BoardCard2Offset);
		AddBoardCard1(builder, BoardCard1Offset);
		AddBoardCard2Type(builder, BoardCard2_type);
		AddBoardCard1Type(builder, BoardCard1_type);
		AddType(builder, Type);
		return EndIBvbAiSwapData(builder);
	}

	public static void StartIBvbAiSwapData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBoardCard1Type(FlatBufferBuilder builder, TVarRef boardCard1Type)
	{
		builder.AddByte(1, (byte)boardCard1Type, (byte)0);
	}

	public static void AddBoardCard1(FlatBufferBuilder builder, int boardCard1Offset)
	{
		builder.AddOffset(2, boardCard1Offset, 0);
	}

	public static void AddBoardCard2Type(FlatBufferBuilder builder, TVarRef boardCard2Type)
	{
		builder.AddByte(3, (byte)boardCard2Type, (byte)0);
	}

	public static void AddBoardCard2(FlatBufferBuilder builder, int boardCard2Offset)
	{
		builder.AddOffset(4, boardCard2Offset, 0);
	}

	public static Offset<IBvbAiSwapData> EndIBvbAiSwapData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiSwapData>(builder.EndTable());
	}

	public IBvbAiSwapDataT UnPack()
	{
		IBvbAiSwapDataT bvbAiSwapDataT = new IBvbAiSwapDataT();
		UnPackTo(bvbAiSwapDataT);
		return bvbAiSwapDataT;
	}

	public void UnPackTo(IBvbAiSwapDataT _o)
	{
		_o.Type = Type;
		_o.BoardCard1 = new TVarRefUnion();
		_o.BoardCard1.Type = BoardCard1Type;
		switch (BoardCard1Type)
		{
		case TVarRef.IConstVarRef:
			_o.BoardCard1.Value = (this.BoardCard1<IConstVarRef>().HasValue ? this.BoardCard1<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardCard1.Value = (this.BoardCard1<IGlobalVarRef>().HasValue ? this.BoardCard1<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardCard1.Value = (this.BoardCard1<IOtherVarRef>().HasValue ? this.BoardCard1<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardCard1.Value = (this.BoardCard1<ISelfVarRef>().HasValue ? this.BoardCard1<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardCard1.Value = (this.BoardCard1<ISystemVarRef>().HasValue ? this.BoardCard1<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.BoardCard2 = new TVarRefUnion();
		_o.BoardCard2.Type = BoardCard2Type;
		switch (BoardCard2Type)
		{
		case TVarRef.IConstVarRef:
			_o.BoardCard2.Value = (this.BoardCard2<IConstVarRef>().HasValue ? this.BoardCard2<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.BoardCard2.Value = (this.BoardCard2<IGlobalVarRef>().HasValue ? this.BoardCard2<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.BoardCard2.Value = (this.BoardCard2<IOtherVarRef>().HasValue ? this.BoardCard2<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.BoardCard2.Value = (this.BoardCard2<ISelfVarRef>().HasValue ? this.BoardCard2<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.BoardCard2.Value = (this.BoardCard2<ISystemVarRef>().HasValue ? this.BoardCard2<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IBvbAiSwapData> Pack(FlatBufferBuilder builder, IBvbAiSwapDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef boardCard1_type = ((_o.BoardCard1 != null) ? _o.BoardCard1.Type : TVarRef.NONE);
		int boardCard1Offset = ((_o.BoardCard1 != null) ? TVarRefUnion.Pack(builder, _o.BoardCard1) : 0);
		TVarRef boardCard2_type = ((_o.BoardCard2 != null) ? _o.BoardCard2.Type : TVarRef.NONE);
		int boardCard2Offset = ((_o.BoardCard2 != null) ? TVarRefUnion.Pack(builder, _o.BoardCard2) : 0);
		return CreateIBvbAiSwapData(builder, _o.Type, boardCard1_type, boardCard1Offset, boardCard2_type, boardCard2Offset);
	}
}
