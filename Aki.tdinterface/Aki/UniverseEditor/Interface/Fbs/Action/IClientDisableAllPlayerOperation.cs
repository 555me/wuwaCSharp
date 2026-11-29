using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientDisableAllPlayerOperation : IFlatbufferObject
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

	public EDisplayModeInPlayerOp DisplayMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDisplayModeInPlayerOp.ShowUi;
			}
			return (EDisplayModeInPlayerOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IClientDisableAllPlayerOperation GetRootAsIClientDisableAllPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIClientDisableAllPlayerOperation(_bb, default);
	}

	public static IClientDisableAllPlayerOperation GetRootAsIClientDisableAllPlayerOperation(ByteBuffer _bb, IClientDisableAllPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientDisableAllPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientDisableAllPlayerOperation> CreateIClientDisableAllPlayerOperation(FlatBufferBuilder builder, EPlayerOperationType Type = EPlayerOperationType.EnableAll, EDisplayModeInPlayerOp DisplayMode = EDisplayModeInPlayerOp.ShowUi, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddDisplayMode(builder, DisplayMode);
		AddType(builder, Type);
		return EndIClientDisableAllPlayerOperation(builder);
	}

	public static void StartIClientDisableAllPlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisplayMode(FlatBufferBuilder builder, EDisplayModeInPlayerOp displayMode)
	{
		builder.AddByte(1, (byte)displayMode, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IClientDisableAllPlayerOperation> EndIClientDisableAllPlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientDisableAllPlayerOperation>(builder.EndTable());
	}

	public IClientDisableAllPlayerOperationT UnPack()
	{
		IClientDisableAllPlayerOperationT clientDisableAllPlayerOperationT = new IClientDisableAllPlayerOperationT();
		UnPackTo(clientDisableAllPlayerOperationT);
		return clientDisableAllPlayerOperationT;
	}

	public void UnPackTo(IClientDisableAllPlayerOperationT _o)
	{
		_o.Type = Type;
		_o.DisplayMode = DisplayMode;
		_o.NullMask = NullMask;
	}

	public static Offset<IClientDisableAllPlayerOperation> Pack(FlatBufferBuilder builder, IClientDisableAllPlayerOperationT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientDisableAllPlayerOperation(builder, _o.Type, _o.DisplayMode, _o.NullMask);
	}
}
