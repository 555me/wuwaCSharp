using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEnableAllPlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerOperationType.EnableAll;
			}
			return (EPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEnableAllPlayerOperation GetRootAsIClientEnableAllPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIClientEnableAllPlayerOperation(_bb, default);
	}

	public static IClientEnableAllPlayerOperation GetRootAsIClientEnableAllPlayerOperation(ByteBuffer _bb, IClientEnableAllPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEnableAllPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEnableAllPlayerOperation> CreateIClientEnableAllPlayerOperation(FlatBufferBuilder builder, EPlayerOperationType Type = EPlayerOperationType.EnableAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientEnableAllPlayerOperation(builder);
	}

	public static void StartIClientEnableAllPlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientEnableAllPlayerOperation> EndIClientEnableAllPlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEnableAllPlayerOperation>(builder.EndTable());
	}

	public IClientEnableAllPlayerOperationT UnPack()
	{
		IClientEnableAllPlayerOperationT clientEnableAllPlayerOperationT = new IClientEnableAllPlayerOperationT();
		UnPackTo(clientEnableAllPlayerOperationT);
		return clientEnableAllPlayerOperationT;
	}

	public void UnPackTo(IClientEnableAllPlayerOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientEnableAllPlayerOperation> Pack(FlatBufferBuilder builder, IClientEnableAllPlayerOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientEnableAllPlayerOperation(builder, _o.Type);
	}
}
