using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiftMoveTypeCustomSpeed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiftMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiftMoveType.Default;
			}
			return (ELiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float TotalTime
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

	public string TimePathCurve
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiftMoveTypeCustomSpeed GetRootAsILiftMoveTypeCustomSpeed(ByteBuffer _bb)
	{
		return GetRootAsILiftMoveTypeCustomSpeed(_bb, default);
	}

	public static ILiftMoveTypeCustomSpeed GetRootAsILiftMoveTypeCustomSpeed(ByteBuffer _bb, ILiftMoveTypeCustomSpeed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftMoveTypeCustomSpeed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTimePathCurveBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTimePathCurveArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ILiftMoveTypeCustomSpeed> CreateILiftMoveTypeCustomSpeed(FlatBufferBuilder builder, ELiftMoveType Type = ELiftMoveType.Default, float TotalTime = 0f, StringOffset TimePathCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimePathCurve(builder, TimePathCurveOffset);
		AddTotalTime(builder, TotalTime);
		AddType(builder, Type);
		return EndILiftMoveTypeCustomSpeed(builder);
	}

	public static void StartILiftMoveTypeCustomSpeed(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELiftMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTotalTime(FlatBufferBuilder builder, float totalTime)
	{
		builder.AddFloat(1, totalTime, 0.0);
	}

	public static void AddTimePathCurve(FlatBufferBuilder builder, StringOffset timePathCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, timePathCurveOffset.Value, 0);
	}

	public static Offset<ILiftMoveTypeCustomSpeed> EndILiftMoveTypeCustomSpeed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftMoveTypeCustomSpeed>(builder.EndTable());
	}

	public ILiftMoveTypeCustomSpeedT UnPack()
	{
		ILiftMoveTypeCustomSpeedT liftMoveTypeCustomSpeedT = new ILiftMoveTypeCustomSpeedT();
		UnPackTo(liftMoveTypeCustomSpeedT);
		return liftMoveTypeCustomSpeedT;
	}

	public void UnPackTo(ILiftMoveTypeCustomSpeedT _o)
	{
		_o.Type = Type;
		_o.TotalTime = TotalTime;
		_o.TimePathCurve = TimePathCurve;
	}

	public static Offset<ILiftMoveTypeCustomSpeed> Pack(FlatBufferBuilder builder, ILiftMoveTypeCustomSpeedT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset timePathCurveOffset = ((_o.TimePathCurve == null) ? default(StringOffset) : builder.CreateString(_o.TimePathCurve));
		return CreateILiftMoveTypeCustomSpeed(builder, _o.Type, _o.TotalTime, timePathCurveOffset);
	}
}
