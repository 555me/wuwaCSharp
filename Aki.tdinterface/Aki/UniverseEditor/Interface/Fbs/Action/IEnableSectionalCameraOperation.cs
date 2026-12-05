using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableSectionalCameraOperation : IFlatbufferObject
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

	public bool EnableRotate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableZoom
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableSectionalCameraOperation GetRootAsIEnableSectionalCameraOperation(ByteBuffer _bb)
	{
		return GetRootAsIEnableSectionalCameraOperation(_bb, default);
	}

	public static IEnableSectionalCameraOperation GetRootAsIEnableSectionalCameraOperation(ByteBuffer _bb, IEnableSectionalCameraOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSectionalCameraOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableSectionalCameraOperation> CreateIEnableSectionalCameraOperation(FlatBufferBuilder builder, ECameraOperationType Type = ECameraOperationType.Enable, bool EnableRotate = false, bool EnableZoom = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddEnableZoom(builder, EnableZoom);
		AddEnableRotate(builder, EnableRotate);
		AddType(builder, Type);
		return EndIEnableSectionalCameraOperation(builder);
	}

	public static void StartIEnableSectionalCameraOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnableRotate(FlatBufferBuilder builder, bool enableRotate)
	{
		builder.AddBool(1, enableRotate, false);
	}

	public static void AddEnableZoom(FlatBufferBuilder builder, bool enableZoom)
	{
		builder.AddBool(2, enableZoom, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEnableSectionalCameraOperation> EndIEnableSectionalCameraOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSectionalCameraOperation>(builder.EndTable());
	}

	public IEnableSectionalCameraOperationT UnPack()
	{
		IEnableSectionalCameraOperationT enableSectionalCameraOperationT = new IEnableSectionalCameraOperationT();
		UnPackTo(enableSectionalCameraOperationT);
		return enableSectionalCameraOperationT;
	}

	public void UnPackTo(IEnableSectionalCameraOperationT _o)
	{
		_o.Type = Type;
		_o.EnableRotate = EnableRotate;
		_o.EnableZoom = EnableZoom;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableSectionalCameraOperation> Pack(FlatBufferBuilder builder, IEnableSectionalCameraOperationT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableSectionalCameraOperation(builder, _o.Type, _o.EnableRotate, _o.EnableZoom, _o.NullMask);
	}
}
