using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableAllMotorRadioOperation : IFlatbufferObject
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

	public static IDisableAllMotorRadioOperation GetRootAsIDisableAllMotorRadioOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableAllMotorRadioOperation(_bb, default);
	}

	public static IDisableAllMotorRadioOperation GetRootAsIDisableAllMotorRadioOperation(ByteBuffer _bb, IDisableAllMotorRadioOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableAllMotorRadioOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableAllMotorRadioOperation> CreateIDisableAllMotorRadioOperation(FlatBufferBuilder builder, EMotorRadioOperationType Type = EMotorRadioOperationType.EnableAll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDisableAllMotorRadioOperation(builder);
	}

	public static void StartIDisableAllMotorRadioOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDisableAllMotorRadioOperation> EndIDisableAllMotorRadioOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableAllMotorRadioOperation>(builder.EndTable());
	}

	public IDisableAllMotorRadioOperationT UnPack()
	{
		IDisableAllMotorRadioOperationT disableAllMotorRadioOperationT = new IDisableAllMotorRadioOperationT();
		UnPackTo(disableAllMotorRadioOperationT);
		return disableAllMotorRadioOperationT;
	}

	public void UnPackTo(IDisableAllMotorRadioOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDisableAllMotorRadioOperation> Pack(FlatBufferBuilder builder, IDisableAllMotorRadioOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableAllMotorRadioOperation(builder, _o.Type);
	}
}
