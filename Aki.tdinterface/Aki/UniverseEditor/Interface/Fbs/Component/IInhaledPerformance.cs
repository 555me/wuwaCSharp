using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhaledPerformance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float InhaledTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInhaledPerformance GetRootAsIInhaledPerformance(ByteBuffer _bb)
	{
		return GetRootAsIInhaledPerformance(_bb, default);
	}

	public static IInhaledPerformance GetRootAsIInhaledPerformance(ByteBuffer _bb, IInhaledPerformance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhaledPerformance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInhaledPerformance> CreateIInhaledPerformance(FlatBufferBuilder builder, float InhaledTime = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddInhaledTime(builder, InhaledTime);
		return EndIInhaledPerformance(builder);
	}

	public static void StartIInhaledPerformance(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddInhaledTime(FlatBufferBuilder builder, float inhaledTime)
	{
		builder.AddFloat(0, inhaledTime, 0.0);
	}

	public static Offset<IInhaledPerformance> EndIInhaledPerformance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInhaledPerformance>(builder.EndTable());
	}

	public IInhaledPerformanceT UnPack()
	{
		IInhaledPerformanceT inhaledPerformanceT = new IInhaledPerformanceT();
		UnPackTo(inhaledPerformanceT);
		return inhaledPerformanceT;
	}

	public void UnPackTo(IInhaledPerformanceT _o)
	{
		_o.InhaledTime = InhaledTime;
	}

	public static Offset<IInhaledPerformance> Pack(FlatBufferBuilder builder, IInhaledPerformanceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInhaledPerformance(builder, _o.InhaledTime);
	}
}
