using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSoarInWindFieldExitWindField : IFlatbufferObject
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

	public static IMotorSoarInWindFieldExitWindField GetRootAsIMotorSoarInWindFieldExitWindField(ByteBuffer _bb)
	{
		return GetRootAsIMotorSoarInWindFieldExitWindField(_bb, default);
	}

	public static IMotorSoarInWindFieldExitWindField GetRootAsIMotorSoarInWindFieldExitWindField(ByteBuffer _bb, IMotorSoarInWindFieldExitWindField obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSoarInWindFieldExitWindField __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorSoarInWindFieldExitWindField> CreateIMotorSoarInWindFieldExitWindField(FlatBufferBuilder builder, EMotorSoarInWindFieldControlType Type = EMotorSoarInWindFieldControlType.EnterWindField)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMotorSoarInWindFieldExitWindField(builder);
	}

	public static void StartIMotorSoarInWindFieldExitWindField(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorSoarInWindFieldControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMotorSoarInWindFieldExitWindField> EndIMotorSoarInWindFieldExitWindField(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSoarInWindFieldExitWindField>(builder.EndTable());
	}

	public IMotorSoarInWindFieldExitWindFieldT UnPack()
	{
		IMotorSoarInWindFieldExitWindFieldT motorSoarInWindFieldExitWindFieldT = new IMotorSoarInWindFieldExitWindFieldT();
		UnPackTo(motorSoarInWindFieldExitWindFieldT);
		return motorSoarInWindFieldExitWindFieldT;
	}

	public void UnPackTo(IMotorSoarInWindFieldExitWindFieldT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMotorSoarInWindFieldExitWindField> Pack(FlatBufferBuilder builder, IMotorSoarInWindFieldExitWindFieldT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorSoarInWindFieldExitWindField(builder, _o.Type);
	}
}
