using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOperation.DisableHLOD;
			}
			return (EOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOperation GetRootAsIOperation(ByteBuffer _bb)
	{
		return GetRootAsIOperation(_bb, default);
	}

	public static IOperation GetRootAsIOperation(ByteBuffer _bb, IOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOperation> CreateIOperation(FlatBufferBuilder builder, EOperation Type = EOperation.DisableHLOD)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIOperation(builder);
	}

	public static void StartIOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IOperation> EndIOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOperation>(builder.EndTable());
	}

	public IOperationT UnPack()
	{
		IOperationT operationT = new IOperationT();
		UnPackTo(operationT);
		return operationT;
	}

	public void UnPackTo(IOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IOperation> Pack(FlatBufferBuilder builder, IOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOperation(builder, _o.Type);
	}
}
