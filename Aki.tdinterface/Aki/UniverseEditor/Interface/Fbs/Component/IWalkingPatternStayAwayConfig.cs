using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWalkingPatternStayAwayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SplineDistance
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StayAwayTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWalkingPatternStayAwayConfig GetRootAsIWalkingPatternStayAwayConfig(ByteBuffer _bb)
	{
		return GetRootAsIWalkingPatternStayAwayConfig(_bb, default);
	}

	public static IWalkingPatternStayAwayConfig GetRootAsIWalkingPatternStayAwayConfig(ByteBuffer _bb, IWalkingPatternStayAwayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWalkingPatternStayAwayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWalkingPatternStayAwayConfig> CreateIWalkingPatternStayAwayConfig(FlatBufferBuilder builder, int SplineDistance = 0, int StayAwayTime = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStayAwayTime(builder, StayAwayTime);
		AddSplineDistance(builder, SplineDistance);
		AddNullMask(builder, NullMask);
		return EndIWalkingPatternStayAwayConfig(builder);
	}

	public static void StartIWalkingPatternStayAwayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSplineDistance(FlatBufferBuilder builder, int splineDistance)
	{
		builder.AddInt(0, splineDistance, 0);
	}

	public static void AddStayAwayTime(FlatBufferBuilder builder, int stayAwayTime)
	{
		builder.AddInt(1, stayAwayTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IWalkingPatternStayAwayConfig> EndIWalkingPatternStayAwayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWalkingPatternStayAwayConfig>(builder.EndTable());
	}

	public IWalkingPatternStayAwayConfigT UnPack()
	{
		IWalkingPatternStayAwayConfigT walkingPatternStayAwayConfigT = new IWalkingPatternStayAwayConfigT();
		UnPackTo(walkingPatternStayAwayConfigT);
		return walkingPatternStayAwayConfigT;
	}

	public void UnPackTo(IWalkingPatternStayAwayConfigT _o)
	{
		_o.SplineDistance = SplineDistance;
		_o.StayAwayTime = StayAwayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IWalkingPatternStayAwayConfig> Pack(FlatBufferBuilder builder, IWalkingPatternStayAwayConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWalkingPatternStayAwayConfig(builder, _o.SplineDistance, _o.StayAwayTime, _o.NullMask);
	}
}
