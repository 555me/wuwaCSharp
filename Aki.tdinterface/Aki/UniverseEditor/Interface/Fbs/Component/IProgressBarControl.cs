using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProgressBarControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProgressBarControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProgressBarControlType.CaptureStrategicPoint;
			}
			return (EProgressBarControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxValue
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

	public int InitValue
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ProgressPerformanceAttribute
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IProgressBarControl GetRootAsIProgressBarControl(ByteBuffer _bb)
	{
		return GetRootAsIProgressBarControl(_bb, default);
	}

	public static IProgressBarControl GetRootAsIProgressBarControl(ByteBuffer _bb, IProgressBarControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProgressBarControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IProgressBarControl> CreateIProgressBarControl(FlatBufferBuilder builder, EProgressBarControlType Type = EProgressBarControlType.CaptureStrategicPoint, int MaxValue = 0, int InitValue = 0, int ProgressPerformanceAttribute = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddProgressPerformanceAttribute(builder, ProgressPerformanceAttribute);
		AddInitValue(builder, InitValue);
		AddMaxValue(builder, MaxValue);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIProgressBarControl(builder);
	}

	public static void StartIProgressBarControl(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EProgressBarControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, int maxValue)
	{
		builder.AddInt(1, maxValue, 0);
	}

	public static void AddInitValue(FlatBufferBuilder builder, int initValue)
	{
		builder.AddInt(2, initValue, 0);
	}

	public static void AddProgressPerformanceAttribute(FlatBufferBuilder builder, int progressPerformanceAttribute)
	{
		builder.AddInt(3, progressPerformanceAttribute, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IProgressBarControl> EndIProgressBarControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProgressBarControl>(builder.EndTable());
	}

	public IProgressBarControlT UnPack()
	{
		IProgressBarControlT progressBarControlT = new IProgressBarControlT();
		UnPackTo(progressBarControlT);
		return progressBarControlT;
	}

	public void UnPackTo(IProgressBarControlT _o)
	{
		_o.Type = Type;
		_o.MaxValue = MaxValue;
		_o.InitValue = InitValue;
		_o.ProgressPerformanceAttribute = ProgressPerformanceAttribute;
		_o.NullMask = NullMask;
	}

	public static Offset<IProgressBarControl> Pack(FlatBufferBuilder builder, IProgressBarControlT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIProgressBarControl(builder, _o.Type, _o.MaxValue, _o.InitValue, _o.ProgressPerformanceAttribute, _o.NullMask);
	}
}
