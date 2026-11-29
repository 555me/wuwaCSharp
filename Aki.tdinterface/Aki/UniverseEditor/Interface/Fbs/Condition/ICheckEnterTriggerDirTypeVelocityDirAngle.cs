using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEnterTriggerDirTypeVelocityDirAngle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckEnterTriggerDirType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckEnterTriggerDirType.ForwardAngle;
			}
			return (ECheckEnterTriggerDirType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEllipseConeRange? AngleRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEllipseConeRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckEnterTriggerDirTypeVelocityDirAngle GetRootAsICheckEnterTriggerDirTypeVelocityDirAngle(ByteBuffer _bb)
	{
		return GetRootAsICheckEnterTriggerDirTypeVelocityDirAngle(_bb, default);
	}

	public static ICheckEnterTriggerDirTypeVelocityDirAngle GetRootAsICheckEnterTriggerDirTypeVelocityDirAngle(ByteBuffer _bb, ICheckEnterTriggerDirTypeVelocityDirAngle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEnterTriggerDirTypeVelocityDirAngle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckEnterTriggerDirTypeVelocityDirAngle> CreateICheckEnterTriggerDirTypeVelocityDirAngle(FlatBufferBuilder builder, ECheckEnterTriggerDirType Type = ECheckEnterTriggerDirType.ForwardAngle, Offset<IEllipseConeRange> AngleRangeOffset = default(Offset<IEllipseConeRange>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAngleRange(builder, AngleRangeOffset);
		AddType(builder, Type);
		return EndICheckEnterTriggerDirTypeVelocityDirAngle(builder);
	}

	public static void StartICheckEnterTriggerDirTypeVelocityDirAngle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckEnterTriggerDirType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAngleRange(FlatBufferBuilder builder, Offset<IEllipseConeRange> angleRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, angleRangeOffset.Value, 0);
	}

	public static Offset<ICheckEnterTriggerDirTypeVelocityDirAngle> EndICheckEnterTriggerDirTypeVelocityDirAngle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEnterTriggerDirTypeVelocityDirAngle>(builder.EndTable());
	}

	public ICheckEnterTriggerDirTypeVelocityDirAngleT UnPack()
	{
		ICheckEnterTriggerDirTypeVelocityDirAngleT checkEnterTriggerDirTypeVelocityDirAngleT = new ICheckEnterTriggerDirTypeVelocityDirAngleT();
		UnPackTo(checkEnterTriggerDirTypeVelocityDirAngleT);
		return checkEnterTriggerDirTypeVelocityDirAngleT;
	}

	public void UnPackTo(ICheckEnterTriggerDirTypeVelocityDirAngleT _o)
	{
		_o.Type = Type;
		_o.AngleRange = (AngleRange.HasValue ? AngleRange.Value.UnPack() : null);
	}

	public static Offset<ICheckEnterTriggerDirTypeVelocityDirAngle> Pack(FlatBufferBuilder builder, ICheckEnterTriggerDirTypeVelocityDirAngleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEllipseConeRange> angleRangeOffset = ((_o.AngleRange == null) ? default(Offset<IEllipseConeRange>) : IEllipseConeRange.Pack(builder, _o.AngleRange));
		return CreateICheckEnterTriggerDirTypeVelocityDirAngle(builder, _o.Type, angleRangeOffset);
	}
}
