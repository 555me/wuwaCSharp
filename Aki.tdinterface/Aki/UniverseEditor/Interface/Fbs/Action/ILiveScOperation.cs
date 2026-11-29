using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveScOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveScOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveScOperationType.Send;
			}
			return (ELiveScOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveScOperation GetRootAsILiveScOperation(ByteBuffer _bb)
	{
		return GetRootAsILiveScOperation(_bb, default);
	}

	public static ILiveScOperation GetRootAsILiveScOperation(ByteBuffer _bb, ILiveScOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveScOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveScOperation> CreateILiveScOperation(FlatBufferBuilder builder, ELiveScOperationType Type = ELiveScOperationType.Send)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiveScOperation(builder);
	}

	public static void StartILiveScOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveScOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiveScOperation> EndILiveScOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveScOperation>(builder.EndTable());
	}

	public ILiveScOperationT UnPack()
	{
		ILiveScOperationT liveScOperationT = new ILiveScOperationT();
		UnPackTo(liveScOperationT);
		return liveScOperationT;
	}

	public void UnPackTo(ILiveScOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiveScOperation> Pack(FlatBufferBuilder builder, ILiveScOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveScOperation(builder, _o.Type);
	}
}
