using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandBookModifySystemProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THandBookProgressOption OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THandBookProgressOption.NONE;
			}
			return (THandBookProgressOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHandBookModifySystemProgress GetRootAsIHandBookModifySystemProgress(ByteBuffer _bb)
	{
		return GetRootAsIHandBookModifySystemProgress(_bb, default);
	}

	public static IHandBookModifySystemProgress GetRootAsIHandBookModifySystemProgress(ByteBuffer _bb, IHandBookModifySystemProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandBookModifySystemProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Operation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHandBookGrantEmojiOption OperationAsIHandBookGrantEmojiOption()
	{
		return this.Operation<IHandBookGrantEmojiOption>().Value;
	}

	public IHandBookRollbackEmojiOption OperationAsIHandBookRollbackEmojiOption()
	{
		return this.Operation<IHandBookRollbackEmojiOption>().Value;
	}

	public static Offset<IHandBookModifySystemProgress> CreateIHandBookModifySystemProgress(FlatBufferBuilder builder, THandBookProgressOption Operation_type = THandBookProgressOption.NONE, int OperationOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOperation(builder, OperationOffset);
		AddOperationType(builder, Operation_type);
		return EndIHandBookModifySystemProgress(builder);
	}

	public static void StartIHandBookModifySystemProgress(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOperationType(FlatBufferBuilder builder, THandBookProgressOption operationType)
	{
		builder.AddByte(0, (byte)operationType, (byte)0);
	}

	public static void AddOperation(FlatBufferBuilder builder, int operationOffset)
	{
		builder.AddOffset(1, operationOffset, 0);
	}

	public static Offset<IHandBookModifySystemProgress> EndIHandBookModifySystemProgress(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandBookModifySystemProgress>(builder.EndTable());
	}

	public IHandBookModifySystemProgressT UnPack()
	{
		IHandBookModifySystemProgressT handBookModifySystemProgressT = new IHandBookModifySystemProgressT();
		UnPackTo(handBookModifySystemProgressT);
		return handBookModifySystemProgressT;
	}

	public void UnPackTo(IHandBookModifySystemProgressT _o)
	{
		_o.Operation = new THandBookProgressOptionUnion();
		_o.Operation.Type = OperationType;
		switch (OperationType)
		{
		case THandBookProgressOption.IHandBookGrantEmojiOption:
			_o.Operation.Value = (this.Operation<IHandBookGrantEmojiOption>().HasValue ? this.Operation<IHandBookGrantEmojiOption>().Value.UnPack() : null);
			break;
		case THandBookProgressOption.IHandBookRollbackEmojiOption:
			_o.Operation.Value = (this.Operation<IHandBookRollbackEmojiOption>().HasValue ? this.Operation<IHandBookRollbackEmojiOption>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IHandBookModifySystemProgress> Pack(FlatBufferBuilder builder, IHandBookModifySystemProgressT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		THandBookProgressOption operation_type = ((_o.Operation != null) ? _o.Operation.Type : THandBookProgressOption.NONE);
		int operationOffset = ((_o.Operation != null) ? THandBookProgressOptionUnion.Pack(builder, _o.Operation) : 0);
		return CreateIHandBookModifySystemProgress(builder, operation_type, operationOffset);
	}
}
