using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct IFrequencyDetectAiLineConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFrequencyDetectLineOwner Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFrequencyDetectLineOwner.AI;
			}
			return (EFrequencyDetectLineOwner)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Batch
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

	public string LineId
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

	public float TrackStayDuration
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float StartDelay
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float PaintSpeed
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IFrequencyDetectAiLineConfig GetRootAsIFrequencyDetectAiLineConfig(ByteBuffer _bb)
	{
		return GetRootAsIFrequencyDetectAiLineConfig(_bb, default);
	}

	public static IFrequencyDetectAiLineConfig GetRootAsIFrequencyDetectAiLineConfig(ByteBuffer _bb, IFrequencyDetectAiLineConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrequencyDetectAiLineConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLineIdBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetLineIdArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IFrequencyDetectAiLineConfig> CreateIFrequencyDetectAiLineConfig(FlatBufferBuilder builder, EFrequencyDetectLineOwner Type = EFrequencyDetectLineOwner.AI, int Batch = 0, StringOffset LineIdOffset = default(StringOffset), float TrackStayDuration = 0f, float StartDelay = 0f, float PaintSpeed = 0f)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPaintSpeed(builder, PaintSpeed);
		AddStartDelay(builder, StartDelay);
		AddTrackStayDuration(builder, TrackStayDuration);
		AddLineId(builder, LineIdOffset);
		AddBatch(builder, Batch);
		AddType(builder, Type);
		return EndIFrequencyDetectAiLineConfig(builder);
	}

	public static void StartIFrequencyDetectAiLineConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EFrequencyDetectLineOwner type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBatch(FlatBufferBuilder builder, int batch)
	{
		builder.AddInt(1, batch, 0);
	}

	public static void AddLineId(FlatBufferBuilder builder, StringOffset lineIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, lineIdOffset.Value, 0);
	}

	public static void AddTrackStayDuration(FlatBufferBuilder builder, float trackStayDuration)
	{
		builder.AddFloat(3, trackStayDuration, 0.0);
	}

	public static void AddStartDelay(FlatBufferBuilder builder, float startDelay)
	{
		builder.AddFloat(4, startDelay, 0.0);
	}

	public static void AddPaintSpeed(FlatBufferBuilder builder, float paintSpeed)
	{
		builder.AddFloat(5, paintSpeed, 0.0);
	}

	public static Offset<IFrequencyDetectAiLineConfig> EndIFrequencyDetectAiLineConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrequencyDetectAiLineConfig>(builder.EndTable());
	}

	public IFrequencyDetectAiLineConfigT UnPack()
	{
		IFrequencyDetectAiLineConfigT frequencyDetectAiLineConfigT = new IFrequencyDetectAiLineConfigT();
		UnPackTo(frequencyDetectAiLineConfigT);
		return frequencyDetectAiLineConfigT;
	}

	public void UnPackTo(IFrequencyDetectAiLineConfigT _o)
	{
		_o.Type = Type;
		_o.Batch = Batch;
		_o.LineId = LineId;
		_o.TrackStayDuration = TrackStayDuration;
		_o.StartDelay = StartDelay;
		_o.PaintSpeed = PaintSpeed;
	}

	public static Offset<IFrequencyDetectAiLineConfig> Pack(FlatBufferBuilder builder, IFrequencyDetectAiLineConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset lineIdOffset = ((_o.LineId == null) ? default(StringOffset) : builder.CreateString(_o.LineId));
		return CreateIFrequencyDetectAiLineConfig(builder, _o.Type, _o.Batch, lineIdOffset, _o.TrackStayDuration, _o.StartDelay, _o.PaintSpeed);
	}
}
