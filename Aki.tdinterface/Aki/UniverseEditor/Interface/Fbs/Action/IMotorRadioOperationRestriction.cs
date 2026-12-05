using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioOperationRestriction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioOperationType.EnableAll;
			}
			return (EMotorRadioOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorRadioOperationRestriction GetRootAsIMotorRadioOperationRestriction(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioOperationRestriction(_bb, default);
	}

	public static IMotorRadioOperationRestriction GetRootAsIMotorRadioOperationRestriction(ByteBuffer _bb, IMotorRadioOperationRestriction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioOperationRestriction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorRadioOperationRestriction> CreateIMotorRadioOperationRestriction(FlatBufferBuilder builder, EMotorRadioOperationType Type = EMotorRadioOperationType.EnableAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMotorRadioOperationRestriction(builder);
	}

	public static void StartIMotorRadioOperationRestriction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMotorRadioOperationRestriction> EndIMotorRadioOperationRestriction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRadioOperationRestriction>(builder.EndTable());
	}

	public IMotorRadioOperationRestrictionT UnPack()
	{
		IMotorRadioOperationRestrictionT motorRadioOperationRestrictionT = new IMotorRadioOperationRestrictionT();
		UnPackTo(motorRadioOperationRestrictionT);
		return motorRadioOperationRestrictionT;
	}

	public void UnPackTo(IMotorRadioOperationRestrictionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMotorRadioOperationRestriction> Pack(FlatBufferBuilder builder, IMotorRadioOperationRestrictionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorRadioOperationRestriction(builder, _o.Type);
	}
}
