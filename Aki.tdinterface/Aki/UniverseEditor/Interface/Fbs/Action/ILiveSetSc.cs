using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetSc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveScOperation OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveScOperation.NONE;
			}
			return (TLiveScOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveSetSc GetRootAsILiveSetSc(ByteBuffer _bb)
	{
		return GetRootAsILiveSetSc(_bb, default);
	}

	public static ILiveSetSc GetRootAsILiveSetSc(ByteBuffer _bb, ILiveSetSc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetSc __assign(int _i, ByteBuffer _bb)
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

	public ILiveClearScConfig OperationAsILiveClearScConfig()
	{
		return this.Operation<ILiveClearScConfig>().Value;
	}

	public ILiveSendScConfig OperationAsILiveSendScConfig()
	{
		return this.Operation<ILiveSendScConfig>().Value;
	}

	public static Offset<ILiveSetSc> CreateILiveSetSc(FlatBufferBuilder builder, TLiveScOperation Operation_type = TLiveScOperation.NONE, int OperationOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOperation(builder, OperationOffset);
		AddOperationType(builder, Operation_type);
		return EndILiveSetSc(builder);
	}

	public static void StartILiveSetSc(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOperationType(FlatBufferBuilder builder, TLiveScOperation operationType)
	{
		builder.AddByte(0, (byte)operationType, (byte)0);
	}

	public static void AddOperation(FlatBufferBuilder builder, int operationOffset)
	{
		builder.AddOffset(1, operationOffset, 0);
	}

	public static Offset<ILiveSetSc> EndILiveSetSc(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveSetSc>(builder.EndTable());
	}

	public ILiveSetScT UnPack()
	{
		ILiveSetScT liveSetScT = new ILiveSetScT();
		UnPackTo(liveSetScT);
		return liveSetScT;
	}

	public void UnPackTo(ILiveSetScT _o)
	{
		_o.Operation = new TLiveScOperationUnion();
		_o.Operation.Type = OperationType;
		switch (OperationType)
		{
		case TLiveScOperation.ILiveClearScConfig:
			_o.Operation.Value = (this.Operation<ILiveClearScConfig>().HasValue ? this.Operation<ILiveClearScConfig>().Value.UnPack() : null);
			break;
		case TLiveScOperation.ILiveSendScConfig:
			_o.Operation.Value = (this.Operation<ILiveSendScConfig>().HasValue ? this.Operation<ILiveSendScConfig>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILiveSetSc> Pack(FlatBufferBuilder builder, ILiveSetScT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLiveScOperation operation_type = ((_o.Operation != null) ? _o.Operation.Type : TLiveScOperation.NONE);
		int operationOffset = ((_o.Operation != null) ? TLiveScOperationUnion.Pack(builder, _o.Operation) : 0);
		return CreateILiveSetSc(builder, operation_type, operationOffset);
	}
}
