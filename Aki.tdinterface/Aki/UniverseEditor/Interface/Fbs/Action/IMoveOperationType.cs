using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveOperationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveOperationType.Enable;
			}
			return (EMoveOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveOperationType GetRootAsIMoveOperationType(ByteBuffer _bb)
	{
		return GetRootAsIMoveOperationType(_bb, default);
	}

	public static IMoveOperationType GetRootAsIMoveOperationType(ByteBuffer _bb, IMoveOperationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveOperationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMoveOperationType> CreateIMoveOperationType(FlatBufferBuilder builder, EMoveOperationType Type = EMoveOperationType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMoveOperationType(builder);
	}

	public static void StartIMoveOperationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMoveOperationType> EndIMoveOperationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveOperationType>(builder.EndTable());
	}

	public IMoveOperationTypeT UnPack()
	{
		IMoveOperationTypeT moveOperationTypeT = new IMoveOperationTypeT();
		UnPackTo(moveOperationTypeT);
		return moveOperationTypeT;
	}

	public void UnPackTo(IMoveOperationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMoveOperationType> Pack(FlatBufferBuilder builder, IMoveOperationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMoveOperationType(builder, _o.Type);
	}
}
