using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimePathConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float TotalTime
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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

	public static ITimePathConfig GetRootAsITimePathConfig(ByteBuffer _bb)
	{
		return GetRootAsITimePathConfig(_bb, default);
	}

	public static ITimePathConfig GetRootAsITimePathConfig(ByteBuffer _bb, ITimePathConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimePathConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTimePathCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTimePathCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITimePathConfig> CreateITimePathConfig(FlatBufferBuilder builder, float TotalTime = 0f, StringOffset TimePathCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTimePathCurve(builder, TimePathCurveOffset);
		AddTotalTime(builder, TotalTime);
		return EndITimePathConfig(builder);
	}

	public static void StartITimePathConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTotalTime(FlatBufferBuilder builder, float totalTime)
	{
		builder.AddFloat(0, totalTime, 0.0);
	}

	public static void AddTimePathCurve(FlatBufferBuilder builder, StringOffset timePathCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, timePathCurveOffset.Value, 0);
	}

	public static Offset<ITimePathConfig> EndITimePathConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimePathConfig>(builder.EndTable());
	}

	public ITimePathConfigT UnPack()
	{
		ITimePathConfigT timePathConfigT = new ITimePathConfigT();
		UnPackTo(timePathConfigT);
		return timePathConfigT;
	}

	public void UnPackTo(ITimePathConfigT _o)
	{
		_o.TotalTime = TotalTime;
		_o.TimePathCurve = TimePathCurve;
	}

	public static Offset<ITimePathConfig> Pack(FlatBufferBuilder builder, ITimePathConfigT _o)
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
		StringOffset timePathCurveOffset = ((_o.TimePathCurve == null) ? default(StringOffset) : builder.CreateString(_o.TimePathCurve));
		return CreateITimePathConfig(builder, _o.TotalTime, timePathCurveOffset);
	}
}
