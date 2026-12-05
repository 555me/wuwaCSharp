using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveDanmakuOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveDanmakuOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return (ELiveDanmakuOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveDanmakuOperation GetRootAsILiveDanmakuOperation(ByteBuffer _bb)
	{
		return GetRootAsILiveDanmakuOperation(_bb, default);
	}

	public static ILiveDanmakuOperation GetRootAsILiveDanmakuOperation(ByteBuffer _bb, ILiveDanmakuOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveDanmakuOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveDanmakuOperation> CreateILiveDanmakuOperation(FlatBufferBuilder builder, ELiveDanmakuOperationType Type = ELiveDanmakuOperationType.Load)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiveDanmakuOperation(builder);
	}

	public static void StartILiveDanmakuOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveDanmakuOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiveDanmakuOperation> EndILiveDanmakuOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveDanmakuOperation>(builder.EndTable());
	}

	public ILiveDanmakuOperationT UnPack()
	{
		ILiveDanmakuOperationT liveDanmakuOperationT = new ILiveDanmakuOperationT();
		UnPackTo(liveDanmakuOperationT);
		return liveDanmakuOperationT;
	}

	public void UnPackTo(ILiveDanmakuOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiveDanmakuOperation> Pack(FlatBufferBuilder builder, ILiveDanmakuOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveDanmakuOperation(builder, _o.Type);
	}
}
