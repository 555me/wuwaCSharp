using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableCameraOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECameraOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECameraOperationType.Enable;
			}
			return (ECameraOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableCameraOperation GetRootAsIEnableCameraOperation(ByteBuffer _bb)
	{
		return GetRootAsIEnableCameraOperation(_bb, default);
	}

	public static IEnableCameraOperation GetRootAsIEnableCameraOperation(ByteBuffer _bb, IEnableCameraOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableCameraOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableCameraOperation> CreateIEnableCameraOperation(FlatBufferBuilder builder, ECameraOperationType Type = ECameraOperationType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnableCameraOperation(builder);
	}

	public static void StartIEnableCameraOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnableCameraOperation> EndIEnableCameraOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableCameraOperation>(builder.EndTable());
	}

	public IEnableCameraOperationT UnPack()
	{
		IEnableCameraOperationT enableCameraOperationT = new IEnableCameraOperationT();
		UnPackTo(enableCameraOperationT);
		return enableCameraOperationT;
	}

	public void UnPackTo(IEnableCameraOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnableCameraOperation> Pack(FlatBufferBuilder builder, IEnableCameraOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableCameraOperation(builder, _o.Type);
	}
}
