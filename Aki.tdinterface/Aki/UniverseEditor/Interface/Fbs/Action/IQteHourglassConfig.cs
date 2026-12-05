using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQteHourglassConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QteId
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

	public float TrailTime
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

	public string TrailCurveX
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

	public string TrailCurveY
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IQteHourglassConfig GetRootAsIQteHourglassConfig(ByteBuffer _bb)
	{
		return GetRootAsIQteHourglassConfig(_bb, default);
	}

	public static IQteHourglassConfig GetRootAsIQteHourglassConfig(ByteBuffer _bb, IQteHourglassConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQteHourglassConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTrailCurveXBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTrailCurveXArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTrailCurveYBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTrailCurveYArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IQteHourglassConfig> CreateIQteHourglassConfig(FlatBufferBuilder builder, int QteId = 0, float TrailTime = 0f, StringOffset TrailCurveXOffset = default(StringOffset), StringOffset TrailCurveYOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTrailCurveY(builder, TrailCurveYOffset);
		AddTrailCurveX(builder, TrailCurveXOffset);
		AddTrailTime(builder, TrailTime);
		AddQteId(builder, QteId);
		return EndIQteHourglassConfig(builder);
	}

	public static void StartIQteHourglassConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddQteId(FlatBufferBuilder builder, int qteId)
	{
		builder.AddInt(0, qteId, 0);
	}

	public static void AddTrailTime(FlatBufferBuilder builder, float trailTime)
	{
		builder.AddFloat(1, trailTime, 0.0);
	}

	public static void AddTrailCurveX(FlatBufferBuilder builder, StringOffset trailCurveXOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, trailCurveXOffset.Value, 0);
	}

	public static void AddTrailCurveY(FlatBufferBuilder builder, StringOffset trailCurveYOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, trailCurveYOffset.Value, 0);
	}

	public static Offset<IQteHourglassConfig> EndIQteHourglassConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQteHourglassConfig>(builder.EndTable());
	}

	public IQteHourglassConfigT UnPack()
	{
		IQteHourglassConfigT qteHourglassConfigT = new IQteHourglassConfigT();
		UnPackTo(qteHourglassConfigT);
		return qteHourglassConfigT;
	}

	public void UnPackTo(IQteHourglassConfigT _o)
	{
		_o.QteId = QteId;
		_o.TrailTime = TrailTime;
		_o.TrailCurveX = TrailCurveX;
		_o.TrailCurveY = TrailCurveY;
	}

	public static Offset<IQteHourglassConfig> Pack(FlatBufferBuilder builder, IQteHourglassConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset trailCurveXOffset = ((_o.TrailCurveX == null) ? default(StringOffset) : builder.CreateString(_o.TrailCurveX));
		StringOffset trailCurveYOffset = ((_o.TrailCurveY == null) ? default(StringOffset) : builder.CreateString(_o.TrailCurveY));
		return CreateIQteHourglassConfig(builder, _o.QteId, _o.TrailTime, trailCurveXOffset, trailCurveYOffset);
	}
}
