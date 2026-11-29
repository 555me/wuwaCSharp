using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITurntableControlType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EControllerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EControllerType.FreeAngle;
			}
			return (EControllerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RotationSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITurntableControlType GetRootAsITurntableControlType(ByteBuffer _bb)
	{
		return GetRootAsITurntableControlType(_bb, default);
	}

	public static ITurntableControlType GetRootAsITurntableControlType(ByteBuffer _bb, ITurntableControlType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableControlType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITurntableControlType> CreateITurntableControlType(FlatBufferBuilder builder, EControllerType Type = EControllerType.FreeAngle, int RotationSpeed = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRotationSpeed(builder, RotationSpeed);
		AddType(builder, Type);
		return EndITurntableControlType(builder);
	}

	public static void StartITurntableControlType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EControllerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRotationSpeed(FlatBufferBuilder builder, int rotationSpeed)
	{
		builder.AddInt(1, rotationSpeed, 0);
	}

	public static Offset<ITurntableControlType> EndITurntableControlType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableControlType>(builder.EndTable());
	}

	public ITurntableControlTypeT UnPack()
	{
		ITurntableControlTypeT turntableControlTypeT = new ITurntableControlTypeT();
		UnPackTo(turntableControlTypeT);
		return turntableControlTypeT;
	}

	public void UnPackTo(ITurntableControlTypeT _o)
	{
		_o.Type = Type;
		_o.RotationSpeed = RotationSpeed;
	}

	public static Offset<ITurntableControlType> Pack(FlatBufferBuilder builder, ITurntableControlTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITurntableControlType(builder, _o.Type, _o.RotationSpeed);
	}
}
