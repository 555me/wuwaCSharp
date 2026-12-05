using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorSoarInWindField : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMotorSoarInWindFieldControlType ControlTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMotorSoarInWindFieldControlType.NONE;
			}
			return (TMotorSoarInWindFieldControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorSoarInWindField GetRootAsIMotorSoarInWindField(ByteBuffer _bb)
	{
		return GetRootAsIMotorSoarInWindField(_bb, default);
	}

	public static IMotorSoarInWindField GetRootAsIMotorSoarInWindField(ByteBuffer _bb, IMotorSoarInWindField obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSoarInWindField __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ControlType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorSoarInWindFieldEnterWindField ControlTypeAsIMotorSoarInWindFieldEnterWindField()
	{
		return this.ControlType<IMotorSoarInWindFieldEnterWindField>().Value;
	}

	public IMotorSoarInWindFieldExitWindField ControlTypeAsIMotorSoarInWindFieldExitWindField()
	{
		return this.ControlType<IMotorSoarInWindFieldExitWindField>().Value;
	}

	public static Offset<IMotorSoarInWindField> CreateIMotorSoarInWindField(FlatBufferBuilder builder, TMotorSoarInWindFieldControlType ControlType_type = TMotorSoarInWindFieldControlType.NONE, int ControlTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddControlType(builder, ControlTypeOffset);
		AddControlTypeType(builder, ControlType_type);
		return EndIMotorSoarInWindField(builder);
	}

	public static void StartIMotorSoarInWindField(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddControlTypeType(FlatBufferBuilder builder, TMotorSoarInWindFieldControlType controlTypeType)
	{
		builder.AddByte(0, (byte)controlTypeType, (byte)0);
	}

	public static void AddControlType(FlatBufferBuilder builder, int controlTypeOffset)
	{
		builder.AddOffset(1, controlTypeOffset, 0);
	}

	public static Offset<IMotorSoarInWindField> EndIMotorSoarInWindField(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSoarInWindField>(builder.EndTable());
	}

	public IMotorSoarInWindFieldT UnPack()
	{
		IMotorSoarInWindFieldT motorSoarInWindFieldT = new IMotorSoarInWindFieldT();
		UnPackTo(motorSoarInWindFieldT);
		return motorSoarInWindFieldT;
	}

	public void UnPackTo(IMotorSoarInWindFieldT _o)
	{
		_o.ControlType = new TMotorSoarInWindFieldControlTypeUnion();
		_o.ControlType.Type = ControlTypeType;
		switch (ControlTypeType)
		{
		case TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldEnterWindField:
			_o.ControlType.Value = (this.ControlType<IMotorSoarInWindFieldEnterWindField>().HasValue ? this.ControlType<IMotorSoarInWindFieldEnterWindField>().Value.UnPack() : null);
			break;
		case TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldExitWindField:
			_o.ControlType.Value = (this.ControlType<IMotorSoarInWindFieldExitWindField>().HasValue ? this.ControlType<IMotorSoarInWindFieldExitWindField>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMotorSoarInWindField> Pack(FlatBufferBuilder builder, IMotorSoarInWindFieldT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMotorSoarInWindFieldControlType controlType_type = ((_o.ControlType != null) ? _o.ControlType.Type : TMotorSoarInWindFieldControlType.NONE);
		int controlTypeOffset = ((_o.ControlType != null) ? TMotorSoarInWindFieldControlTypeUnion.Pack(builder, _o.ControlType) : 0);
		return CreateIMotorSoarInWindField(builder, controlType_type, controlTypeOffset);
	}
}
