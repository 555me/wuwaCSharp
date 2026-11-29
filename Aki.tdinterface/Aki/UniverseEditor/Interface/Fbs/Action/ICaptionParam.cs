using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICaptionParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float StartTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICaptionParam GetRootAsICaptionParam(ByteBuffer _bb)
	{
		return GetRootAsICaptionParam(_bb, default);
	}

	public static ICaptionParam GetRootAsICaptionParam(ByteBuffer _bb, ICaptionParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICaptionParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICaptionParam> CreateICaptionParam(FlatBufferBuilder builder, float StartTime = 0f, float TotalTime = 0f, float IntervalTime = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddIntervalTime(builder, IntervalTime);
		AddTotalTime(builder, TotalTime);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		return EndICaptionParam(builder);
	}

	public static void StartICaptionParam(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(0, startTime, 0.0);
	}

	public static void AddTotalTime(FlatBufferBuilder builder, float totalTime)
	{
		builder.AddFloat(1, totalTime, 0.0);
	}

	public static void AddIntervalTime(FlatBufferBuilder builder, float intervalTime)
	{
		builder.AddFloat(2, intervalTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICaptionParam> EndICaptionParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICaptionParam>(builder.EndTable());
	}

	public ICaptionParamT UnPack()
	{
		ICaptionParamT captionParamT = new ICaptionParamT();
		UnPackTo(captionParamT);
		return captionParamT;
	}

	public void UnPackTo(ICaptionParamT _o)
	{
		_o.StartTime = StartTime;
		_o.TotalTime = TotalTime;
		_o.IntervalTime = IntervalTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ICaptionParam> Pack(FlatBufferBuilder builder, ICaptionParamT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICaptionParam(builder, _o.StartTime, _o.TotalTime, _o.IntervalTime, _o.NullMask);
	}
}
