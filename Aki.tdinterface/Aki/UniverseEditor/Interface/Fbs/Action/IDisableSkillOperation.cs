using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableSkillOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillOperationType.Enable;
			}
			return (ESkillOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDisplayModeInSkillOp DisplayMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDisplayModeInSkillOp.Ashen;
			}
			return (EDisplayModeInSkillOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool DisableSkillWheel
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

	public static IDisableSkillOperation GetRootAsIDisableSkillOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableSkillOperation(_bb, default);
	}

	public static IDisableSkillOperation GetRootAsIDisableSkillOperation(ByteBuffer _bb, IDisableSkillOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableSkillOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableSkillOperation> CreateIDisableSkillOperation(FlatBufferBuilder builder, ESkillOperationType Type = ESkillOperationType.Enable, EDisplayModeInSkillOp DisplayMode = EDisplayModeInSkillOp.Ashen, bool DisableSkillWheel = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddDisableSkillWheel(builder, DisableSkillWheel);
		AddDisplayMode(builder, DisplayMode);
		AddType(builder, Type);
		return EndIDisableSkillOperation(builder);
	}

	public static void StartIDisableSkillOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisplayMode(FlatBufferBuilder builder, EDisplayModeInSkillOp displayMode)
	{
		builder.AddByte(1, (byte)displayMode, (byte)0);
	}

	public static void AddDisableSkillWheel(FlatBufferBuilder builder, bool disableSkillWheel)
	{
		builder.AddBool(2, disableSkillWheel, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDisableSkillOperation> EndIDisableSkillOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableSkillOperation>(builder.EndTable());
	}

	public IDisableSkillOperationT UnPack()
	{
		IDisableSkillOperationT disableSkillOperationT = new IDisableSkillOperationT();
		UnPackTo(disableSkillOperationT);
		return disableSkillOperationT;
	}

	public void UnPackTo(IDisableSkillOperationT _o)
	{
		_o.Type = Type;
		_o.DisplayMode = DisplayMode;
		_o.DisableSkillWheel = DisableSkillWheel;
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableSkillOperation> Pack(FlatBufferBuilder builder, IDisableSkillOperationT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableSkillOperation(builder, _o.Type, _o.DisplayMode, _o.DisableSkillWheel, _o.NullMask);
	}
}
