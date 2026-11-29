using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorInteractConstraintType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorInteractConstraintType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorInteractConstraintType.FaceToTarget;
			}
			return (EMotorInteractConstraintType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorInteractConstraintType GetRootAsIMotorInteractConstraintType(ByteBuffer _bb)
	{
		return GetRootAsIMotorInteractConstraintType(_bb, default);
	}

	public static IMotorInteractConstraintType GetRootAsIMotorInteractConstraintType(ByteBuffer _bb, IMotorInteractConstraintType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorInteractConstraintType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorInteractConstraintType> CreateIMotorInteractConstraintType(FlatBufferBuilder builder, EMotorInteractConstraintType Type = EMotorInteractConstraintType.FaceToTarget)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMotorInteractConstraintType(builder);
	}

	public static void StartIMotorInteractConstraintType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorInteractConstraintType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMotorInteractConstraintType> EndIMotorInteractConstraintType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorInteractConstraintType>(builder.EndTable());
	}

	public IMotorInteractConstraintTypeT UnPack()
	{
		IMotorInteractConstraintTypeT motorInteractConstraintTypeT = new IMotorInteractConstraintTypeT();
		UnPackTo(motorInteractConstraintTypeT);
		return motorInteractConstraintTypeT;
	}

	public void UnPackTo(IMotorInteractConstraintTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMotorInteractConstraintType> Pack(FlatBufferBuilder builder, IMotorInteractConstraintTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorInteractConstraintType(builder, _o.Type);
	}
}
