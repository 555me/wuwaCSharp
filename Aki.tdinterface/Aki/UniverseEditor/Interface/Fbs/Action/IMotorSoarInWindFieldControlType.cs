using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSoarInWindFieldControlType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorSoarInWindFieldControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorSoarInWindFieldControlType.EnterWindField;
			}
			return (EMotorSoarInWindFieldControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorSoarInWindFieldControlType GetRootAsIMotorSoarInWindFieldControlType(ByteBuffer _bb)
	{
		return GetRootAsIMotorSoarInWindFieldControlType(_bb, default);
	}

	public static IMotorSoarInWindFieldControlType GetRootAsIMotorSoarInWindFieldControlType(ByteBuffer _bb, IMotorSoarInWindFieldControlType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSoarInWindFieldControlType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorSoarInWindFieldControlType> CreateIMotorSoarInWindFieldControlType(FlatBufferBuilder builder, EMotorSoarInWindFieldControlType Type = EMotorSoarInWindFieldControlType.EnterWindField)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMotorSoarInWindFieldControlType(builder);
	}

	public static void StartIMotorSoarInWindFieldControlType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorSoarInWindFieldControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMotorSoarInWindFieldControlType> EndIMotorSoarInWindFieldControlType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSoarInWindFieldControlType>(builder.EndTable());
	}

	public IMotorSoarInWindFieldControlTypeT UnPack()
	{
		IMotorSoarInWindFieldControlTypeT motorSoarInWindFieldControlTypeT = new IMotorSoarInWindFieldControlTypeT();
		UnPackTo(motorSoarInWindFieldControlTypeT);
		return motorSoarInWindFieldControlTypeT;
	}

	public void UnPackTo(IMotorSoarInWindFieldControlTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMotorSoarInWindFieldControlType> Pack(FlatBufferBuilder builder, IMotorSoarInWindFieldControlTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorSoarInWindFieldControlType(builder, _o.Type);
	}
}
