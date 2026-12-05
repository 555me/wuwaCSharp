using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVariableMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveMotion.UniformMotion;
			}
			return (EMoveMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Acceleration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxSpeed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVariableMotion GetRootAsIVariableMotion(ByteBuffer _bb)
	{
		return GetRootAsIVariableMotion(_bb, default);
	}

	public static IVariableMotion GetRootAsIVariableMotion(ByteBuffer _bb, IVariableMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVariableMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVariableMotion> CreateIVariableMotion(FlatBufferBuilder builder, EMoveMotion Type = EMoveMotion.UniformMotion, float Acceleration = 0f, float MaxSpeed = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMaxSpeed(builder, MaxSpeed);
		AddAcceleration(builder, Acceleration);
		AddType(builder, Type);
		return EndIVariableMotion(builder);
	}

	public static void StartIVariableMotion(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAcceleration(FlatBufferBuilder builder, float acceleration)
	{
		builder.AddFloat(1, acceleration, 0.0);
	}

	public static void AddMaxSpeed(FlatBufferBuilder builder, float maxSpeed)
	{
		builder.AddFloat(2, maxSpeed, 0.0);
	}

	public static Offset<IVariableMotion> EndIVariableMotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVariableMotion>(builder.EndTable());
	}

	public IVariableMotionT UnPack()
	{
		IVariableMotionT variableMotionT = new IVariableMotionT();
		UnPackTo(variableMotionT);
		return variableMotionT;
	}

	public void UnPackTo(IVariableMotionT _o)
	{
		_o.Type = Type;
		_o.Acceleration = Acceleration;
		_o.MaxSpeed = MaxSpeed;
	}

	public static Offset<IVariableMotion> Pack(FlatBufferBuilder builder, IVariableMotionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVariableMotion(builder, _o.Type, _o.Acceleration, _o.MaxSpeed);
	}
}
