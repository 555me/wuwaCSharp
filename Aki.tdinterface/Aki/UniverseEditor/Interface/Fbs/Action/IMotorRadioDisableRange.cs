using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioDisableRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioDisableRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioDisableRangeType.ByAreaId;
			}
			return (EMotorRadioDisableRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorRadioDisableRange GetRootAsIMotorRadioDisableRange(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioDisableRange(_bb, default);
	}

	public static IMotorRadioDisableRange GetRootAsIMotorRadioDisableRange(ByteBuffer _bb, IMotorRadioDisableRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioDisableRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorRadioDisableRange> CreateIMotorRadioDisableRange(FlatBufferBuilder builder, EMotorRadioDisableRangeType Type = EMotorRadioDisableRangeType.ByAreaId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMotorRadioDisableRange(builder);
	}

	public static void StartIMotorRadioDisableRange(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioDisableRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMotorRadioDisableRange> EndIMotorRadioDisableRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRadioDisableRange>(builder.EndTable());
	}

	public IMotorRadioDisableRangeT UnPack()
	{
		IMotorRadioDisableRangeT motorRadioDisableRangeT = new IMotorRadioDisableRangeT();
		UnPackTo(motorRadioDisableRangeT);
		return motorRadioDisableRangeT;
	}

	public void UnPackTo(IMotorRadioDisableRangeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMotorRadioDisableRange> Pack(FlatBufferBuilder builder, IMotorRadioDisableRangeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMotorRadioDisableRange(builder, _o.Type);
	}
}
