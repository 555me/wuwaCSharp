using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SplineEntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float DelayTime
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

	public float IntervalTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseSpline GetRootAsITrapDefenseSpline(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseSpline(_bb, default);
	}

	public static ITrapDefenseSpline GetRootAsITrapDefenseSpline(ByteBuffer _bb, ITrapDefenseSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSplineEntityIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSplineEntityIdArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITrapDefenseSpline> CreateITrapDefenseSpline(FlatBufferBuilder builder, StringOffset SplineEntityIdOffset = default(StringOffset), float DelayTime = 0f, float IntervalTime = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddIntervalTime(builder, IntervalTime);
		AddDelayTime(builder, DelayTime);
		AddSplineEntityId(builder, SplineEntityIdOffset);
		return EndITrapDefenseSpline(builder);
	}

	public static void StartITrapDefenseSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, StringOffset splineEntityIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, splineEntityIdOffset.Value, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddIntervalTime(FlatBufferBuilder builder, float intervalTime)
	{
		builder.AddFloat(2, intervalTime, 0.0);
	}

	public static Offset<ITrapDefenseSpline> EndITrapDefenseSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseSpline>(builder.EndTable());
	}

	public ITrapDefenseSplineT UnPack()
	{
		ITrapDefenseSplineT trapDefenseSplineT = new ITrapDefenseSplineT();
		UnPackTo(trapDefenseSplineT);
		return trapDefenseSplineT;
	}

	public void UnPackTo(ITrapDefenseSplineT _o)
	{
		_o.SplineEntityId = SplineEntityId;
		_o.DelayTime = DelayTime;
		_o.IntervalTime = IntervalTime;
	}

	public static Offset<ITrapDefenseSpline> Pack(FlatBufferBuilder builder, ITrapDefenseSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset splineEntityIdOffset = ((_o.SplineEntityId == null) ? default(StringOffset) : builder.CreateString(_o.SplineEntityId));
		return CreateITrapDefenseSpline(builder, splineEntityIdOffset, _o.DelayTime, _o.IntervalTime);
	}
}
