using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetDanmaku : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveDanmakuOperation OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveDanmakuOperation.NONE;
			}
			return (TLiveDanmakuOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveSetDanmaku GetRootAsILiveSetDanmaku(ByteBuffer _bb)
	{
		return GetRootAsILiveSetDanmaku(_bb, default);
	}

	public static ILiveSetDanmaku GetRootAsILiveSetDanmaku(ByteBuffer _bb, ILiveSetDanmaku obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetDanmaku __assign(int _i, ByteBuffer _bb)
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

	public ILiveLoadDanmakuConfig OperationAsILiveLoadDanmakuConfig()
	{
		return this.Operation<ILiveLoadDanmakuConfig>().Value;
	}

	public ILiveStartInteractDanmakuConfig OperationAsILiveStartInteractDanmakuConfig()
	{
		return this.Operation<ILiveStartInteractDanmakuConfig>().Value;
	}

	public ILiveStopInteractDanmakuConfig OperationAsILiveStopInteractDanmakuConfig()
	{
		return this.Operation<ILiveStopInteractDanmakuConfig>().Value;
	}

	public ILiveUnloadDanmakuConfig OperationAsILiveUnloadDanmakuConfig()
	{
		return this.Operation<ILiveUnloadDanmakuConfig>().Value;
	}

	public static Offset<ILiveSetDanmaku> CreateILiveSetDanmaku(FlatBufferBuilder builder, TLiveDanmakuOperation Operation_type = TLiveDanmakuOperation.NONE, int OperationOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOperation(builder, OperationOffset);
		AddOperationType(builder, Operation_type);
		return EndILiveSetDanmaku(builder);
	}

	public static void StartILiveSetDanmaku(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOperationType(FlatBufferBuilder builder, TLiveDanmakuOperation operationType)
	{
		builder.AddByte(0, (byte)operationType, (byte)0);
	}

	public static void AddOperation(FlatBufferBuilder builder, int operationOffset)
	{
		builder.AddOffset(1, operationOffset, 0);
	}

	public static Offset<ILiveSetDanmaku> EndILiveSetDanmaku(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveSetDanmaku>(builder.EndTable());
	}

	public ILiveSetDanmakuT UnPack()
	{
		ILiveSetDanmakuT liveSetDanmakuT = new ILiveSetDanmakuT();
		UnPackTo(liveSetDanmakuT);
		return liveSetDanmakuT;
	}

	public void UnPackTo(ILiveSetDanmakuT _o)
	{
		_o.Operation = new TLiveDanmakuOperationUnion();
		_o.Operation.Type = OperationType;
		switch (OperationType)
		{
		case TLiveDanmakuOperation.ILiveLoadDanmakuConfig:
			_o.Operation.Value = (this.Operation<ILiveLoadDanmakuConfig>().HasValue ? this.Operation<ILiveLoadDanmakuConfig>().Value.UnPack() : null);
			break;
		case TLiveDanmakuOperation.ILiveStartInteractDanmakuConfig:
			_o.Operation.Value = (this.Operation<ILiveStartInteractDanmakuConfig>().HasValue ? this.Operation<ILiveStartInteractDanmakuConfig>().Value.UnPack() : null);
			break;
		case TLiveDanmakuOperation.ILiveStopInteractDanmakuConfig:
			_o.Operation.Value = (this.Operation<ILiveStopInteractDanmakuConfig>().HasValue ? this.Operation<ILiveStopInteractDanmakuConfig>().Value.UnPack() : null);
			break;
		case TLiveDanmakuOperation.ILiveUnloadDanmakuConfig:
			_o.Operation.Value = (this.Operation<ILiveUnloadDanmakuConfig>().HasValue ? this.Operation<ILiveUnloadDanmakuConfig>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILiveSetDanmaku> Pack(FlatBufferBuilder builder, ILiveSetDanmakuT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLiveDanmakuOperation operation_type = ((_o.Operation != null) ? _o.Operation.Type : TLiveDanmakuOperation.NONE);
		int operationOffset = ((_o.Operation != null) ? TLiveDanmakuOperationUnion.Pack(builder, _o.Operation) : 0);
		return CreateILiveSetDanmaku(builder, operation_type, operationOffset);
	}
}
