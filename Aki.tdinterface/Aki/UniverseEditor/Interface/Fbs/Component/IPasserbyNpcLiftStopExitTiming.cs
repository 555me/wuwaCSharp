using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcLiftStopExitTiming : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcExitTimingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcExitTimingType.LiftStop;
			}
			return (EPasserbyNpcExitTimingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcIntervalExit? IntervalExit
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcIntervalExit).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcLiftStopExitTiming GetRootAsIPasserbyNpcLiftStopExitTiming(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcLiftStopExitTiming(_bb, default);
	}

	public static IPasserbyNpcLiftStopExitTiming GetRootAsIPasserbyNpcLiftStopExitTiming(ByteBuffer _bb, IPasserbyNpcLiftStopExitTiming obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcLiftStopExitTiming __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcLiftStopExitTiming> CreateIPasserbyNpcLiftStopExitTiming(FlatBufferBuilder builder, EPasserbyNpcExitTimingType Type = EPasserbyNpcExitTimingType.LiftStop, Offset<IPasserbyNpcIntervalExit> IntervalExitOffset = default(Offset<IPasserbyNpcIntervalExit>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIntervalExit(builder, IntervalExitOffset);
		AddType(builder, Type);
		return EndIPasserbyNpcLiftStopExitTiming(builder);
	}

	public static void StartIPasserbyNpcLiftStopExitTiming(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcExitTimingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIntervalExit(FlatBufferBuilder builder, Offset<IPasserbyNpcIntervalExit> intervalExitOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, intervalExitOffset.Value, 0);
	}

	public static Offset<IPasserbyNpcLiftStopExitTiming> EndIPasserbyNpcLiftStopExitTiming(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcLiftStopExitTiming>(builder.EndTable());
	}

	public IPasserbyNpcLiftStopExitTimingT UnPack()
	{
		IPasserbyNpcLiftStopExitTimingT passerbyNpcLiftStopExitTimingT = new IPasserbyNpcLiftStopExitTimingT();
		UnPackTo(passerbyNpcLiftStopExitTimingT);
		return passerbyNpcLiftStopExitTimingT;
	}

	public void UnPackTo(IPasserbyNpcLiftStopExitTimingT _o)
	{
		_o.Type = Type;
		_o.IntervalExit = (IntervalExit.HasValue ? IntervalExit.Value.UnPack() : null);
	}

	public static Offset<IPasserbyNpcLiftStopExitTiming> Pack(FlatBufferBuilder builder, IPasserbyNpcLiftStopExitTimingT _o)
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
		Offset<IPasserbyNpcIntervalExit> intervalExitOffset = ((_o.IntervalExit == null) ? default(Offset<IPasserbyNpcIntervalExit>) : IPasserbyNpcIntervalExit.Pack(builder, _o.IntervalExit));
		return CreateIPasserbyNpcLiftStopExitTiming(builder, _o.Type, intervalExitOffset);
	}
}
