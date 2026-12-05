using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableAllPlayerOperation : IFlatbufferObject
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

	public bool IsUiFadeEffect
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

	public static IDisableAllPlayerOperation GetRootAsIDisableAllPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableAllPlayerOperation(_bb, default);
	}

	public static IDisableAllPlayerOperation GetRootAsIDisableAllPlayerOperation(ByteBuffer _bb, IDisableAllPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableAllPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableAllPlayerOperation> CreateIDisableAllPlayerOperation(FlatBufferBuilder builder, EPlayerOperationType Type = EPlayerOperationType.EnableAll, EDisplayModeInPlayerOp DisplayMode = EDisplayModeInPlayerOp.ShowUi, bool IsUiFadeEffect = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddIsUiFadeEffect(builder, IsUiFadeEffect);
		AddDisplayMode(builder, DisplayMode);
		AddType(builder, Type);
		return EndIDisableAllPlayerOperation(builder);
	}

	public static void StartIDisableAllPlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisplayMode(FlatBufferBuilder builder, EDisplayModeInPlayerOp displayMode)
	{
		builder.AddByte(1, (byte)displayMode, (byte)0);
	}

	public static void AddIsUiFadeEffect(FlatBufferBuilder builder, bool isUiFadeEffect)
	{
		builder.AddBool(2, isUiFadeEffect, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDisableAllPlayerOperation> EndIDisableAllPlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableAllPlayerOperation>(builder.EndTable());
	}

	public IDisableAllPlayerOperationT UnPack()
	{
		IDisableAllPlayerOperationT disableAllPlayerOperationT = new IDisableAllPlayerOperationT();
		UnPackTo(disableAllPlayerOperationT);
		return disableAllPlayerOperationT;
	}

	public void UnPackTo(IDisableAllPlayerOperationT _o)
	{
		_o.Type = Type;
		_o.DisplayMode = DisplayMode;
		_o.IsUiFadeEffect = IsUiFadeEffect;
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableAllPlayerOperation> Pack(FlatBufferBuilder builder, IDisableAllPlayerOperationT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableAllPlayerOperation(builder, _o.Type, _o.DisplayMode, _o.IsUiFadeEffect, _o.NullMask);
	}
}
