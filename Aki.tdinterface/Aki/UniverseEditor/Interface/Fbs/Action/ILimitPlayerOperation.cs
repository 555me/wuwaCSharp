using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLimitPlayOperation TypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLimitPlayOperation.NONE;
			}
			return (TLimitPlayOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILimitPlayerOperation GetRootAsILimitPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerOperation(_bb, default);
	}

	public static ILimitPlayerOperation GetRootAsILimitPlayerOperation(ByteBuffer _bb, ILimitPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILimitPlayerAction TypeAsILimitPlayerAction()
	{
		return this.Type<ILimitPlayerAction>().Value;
	}

	public ILimitPlayerBlockAll TypeAsILimitPlayerBlockAll()
	{
		return this.Type<ILimitPlayerBlockAll>().Value;
	}

	public ILimitPlayerCamera TypeAsILimitPlayerCamera()
	{
		return this.Type<ILimitPlayerCamera>().Value;
	}

	public ILimitPlayerMouse TypeAsILimitPlayerMouse()
	{
		return this.Type<ILimitPlayerMouse>().Value;
	}

	public ILimitPlayerMove TypeAsILimitPlayerMove()
	{
		return this.Type<ILimitPlayerMove>().Value;
	}

	public ILimitPlayerMoveNew TypeAsILimitPlayerMoveNew()
	{
		return this.Type<ILimitPlayerMoveNew>().Value;
	}

	public ILimitPlayerUI TypeAsILimitPlayerUI()
	{
		return this.Type<ILimitPlayerUI>().Value;
	}

	public static Offset<ILimitPlayerOperation> CreateILimitPlayerOperation(FlatBufferBuilder builder, TLimitPlayOperation Type_type = TLimitPlayOperation.NONE, int TypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddType(builder, TypeOffset);
		AddTypeType(builder, Type_type);
		return EndILimitPlayerOperation(builder);
	}

	public static void StartILimitPlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTypeType(FlatBufferBuilder builder, TLimitPlayOperation typeType)
	{
		builder.AddByte(0, (byte)typeType, (byte)0);
	}

	public static void AddType(FlatBufferBuilder builder, int typeOffset)
	{
		builder.AddOffset(1, typeOffset, 0);
	}

	public static Offset<ILimitPlayerOperation> EndILimitPlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILimitPlayerOperation>(builder.EndTable());
	}

	public ILimitPlayerOperationT UnPack()
	{
		ILimitPlayerOperationT limitPlayerOperationT = new ILimitPlayerOperationT();
		UnPackTo(limitPlayerOperationT);
		return limitPlayerOperationT;
	}

	public void UnPackTo(ILimitPlayerOperationT _o)
	{
		_o.Type = new TLimitPlayOperationUnion();
		_o.Type.Type = TypeType;
		switch (TypeType)
		{
		case TLimitPlayOperation.ILimitPlayerAction:
			_o.Type.Value = (this.Type<ILimitPlayerAction>().HasValue ? this.Type<ILimitPlayerAction>().Value.UnPack() : null);
			break;
		case TLimitPlayOperation.ILimitPlayerBlockAll:
			_o.Type.Value = (this.Type<ILimitPlayerBlockAll>().HasValue ? this.Type<ILimitPlayerBlockAll>().Value.UnPack() : null);
			break;
		case TLimitPlayOperation.ILimitPlayerCamera:
			_o.Type.Value = (this.Type<ILimitPlayerCamera>().HasValue ? this.Type<ILimitPlayerCamera>().Value.UnPack() : null);
			break;
		case TLimitPlayOperation.ILimitPlayerMouse:
			_o.Type.Value = (this.Type<ILimitPlayerMouse>().HasValue ? this.Type<ILimitPlayerMouse>().Value.UnPack() : null);
			break;
		case TLimitPlayOperation.ILimitPlayerMove:
			_o.Type.Value = (this.Type<ILimitPlayerMove>().HasValue ? this.Type<ILimitPlayerMove>().Value.UnPack() : null);
			break;
		case TLimitPlayOperation.ILimitPlayerMoveNew:
			_o.Type.Value = (this.Type<ILimitPlayerMoveNew>().HasValue ? this.Type<ILimitPlayerMoveNew>().Value.UnPack() : null);
			break;
		case TLimitPlayOperation.ILimitPlayerUI:
			_o.Type.Value = (this.Type<ILimitPlayerUI>().HasValue ? this.Type<ILimitPlayerUI>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILimitPlayerOperation> Pack(FlatBufferBuilder builder, ILimitPlayerOperationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLimitPlayOperation type_type = ((_o.Type != null) ? _o.Type.Type : TLimitPlayOperation.NONE);
		int typeOffset = ((_o.Type != null) ? TLimitPlayOperationUnion.Pack(builder, _o.Type) : 0);
		return CreateILimitPlayerOperation(builder, type_type, typeOffset);
	}
}
