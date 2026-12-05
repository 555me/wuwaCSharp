using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableMoveOperation : IFlatbufferObject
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

	public bool Forward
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

	public bool Back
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

	public bool Left
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Right
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ForceWalk
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ForceJog
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ForbidSprint
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ForbidAndDisableSprint
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ForbidAndDisableMotorcycleSprint
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableClimbAndStep
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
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

	public static IDisableMoveOperation GetRootAsIDisableMoveOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableMoveOperation(_bb, default);
	}

	public static IDisableMoveOperation GetRootAsIDisableMoveOperation(ByteBuffer _bb, IDisableMoveOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableMoveOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableMoveOperation> CreateIDisableMoveOperation(FlatBufferBuilder builder, EMoveOperationType Type = EMoveOperationType.Enable, bool Forward = false, bool Back = false, bool Left = false, bool Right = false, bool ForceWalk = false, bool ForceJog = false, bool ForbidSprint = false, bool ForbidAndDisableSprint = false, bool ForbidAndDisableMotorcycleSprint = false, bool DisableClimbAndStep = false, byte NullMask = 0)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddNullMask(builder, NullMask);
		AddDisableClimbAndStep(builder, DisableClimbAndStep);
		AddForbidAndDisableMotorcycleSprint(builder, ForbidAndDisableMotorcycleSprint);
		AddForbidAndDisableSprint(builder, ForbidAndDisableSprint);
		AddForbidSprint(builder, ForbidSprint);
		AddForceJog(builder, ForceJog);
		AddForceWalk(builder, ForceWalk);
		AddRight(builder, Right);
		AddLeft(builder, Left);
		AddBack(builder, Back);
		AddForward(builder, Forward);
		AddType(builder, Type);
		return EndIDisableMoveOperation(builder);
	}

	public static void StartIDisableMoveOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddForward(FlatBufferBuilder builder, bool forward)
	{
		builder.AddBool(1, forward, false);
	}

	public static void AddBack(FlatBufferBuilder builder, bool back)
	{
		builder.AddBool(2, back, false);
	}

	public static void AddLeft(FlatBufferBuilder builder, bool left)
	{
		builder.AddBool(3, left, false);
	}

	public static void AddRight(FlatBufferBuilder builder, bool right)
	{
		builder.AddBool(4, right, false);
	}

	public static void AddForceWalk(FlatBufferBuilder builder, bool forceWalk)
	{
		builder.AddBool(5, forceWalk, false);
	}

	public static void AddForceJog(FlatBufferBuilder builder, bool forceJog)
	{
		builder.AddBool(6, forceJog, false);
	}

	public static void AddForbidSprint(FlatBufferBuilder builder, bool forbidSprint)
	{
		builder.AddBool(7, forbidSprint, false);
	}

	public static void AddForbidAndDisableSprint(FlatBufferBuilder builder, bool forbidAndDisableSprint)
	{
		builder.AddBool(8, forbidAndDisableSprint, false);
	}

	public static void AddForbidAndDisableMotorcycleSprint(FlatBufferBuilder builder, bool forbidAndDisableMotorcycleSprint)
	{
		builder.AddBool(9, forbidAndDisableMotorcycleSprint, false);
	}

	public static void AddDisableClimbAndStep(FlatBufferBuilder builder, bool disableClimbAndStep)
	{
		builder.AddBool(10, disableClimbAndStep, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IDisableMoveOperation> EndIDisableMoveOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableMoveOperation>(builder.EndTable());
	}

	public IDisableMoveOperationT UnPack()
	{
		IDisableMoveOperationT disableMoveOperationT = new IDisableMoveOperationT();
		UnPackTo(disableMoveOperationT);
		return disableMoveOperationT;
	}

	public void UnPackTo(IDisableMoveOperationT _o)
	{
		_o.Type = Type;
		_o.Forward = Forward;
		_o.Back = Back;
		_o.Left = Left;
		_o.Right = Right;
		_o.ForceWalk = ForceWalk;
		_o.ForceJog = ForceJog;
		_o.ForbidSprint = ForbidSprint;
		_o.ForbidAndDisableSprint = ForbidAndDisableSprint;
		_o.ForbidAndDisableMotorcycleSprint = ForbidAndDisableMotorcycleSprint;
		_o.DisableClimbAndStep = DisableClimbAndStep;
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableMoveOperation> Pack(FlatBufferBuilder builder, IDisableMoveOperationT _o)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableMoveOperation(builder, _o.Type, _o.Forward, _o.Back, _o.Left, _o.Right, _o.ForceWalk, _o.ForceJog, _o.ForbidSprint, _o.ForbidAndDisableSprint, _o.ForbidAndDisableMotorcycleSprint, _o.DisableClimbAndStep, _o.NullMask);
	}
}
