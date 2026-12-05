using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPerformanceOptimization : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformanceOptimizationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformanceOptimizationType.PlaneMovementOptimization;
			}
			return (EPerformanceOptimizationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformanceOptimization GetRootAsIPerformanceOptimization(ByteBuffer _bb)
	{
		return GetRootAsIPerformanceOptimization(_bb, default);
	}

	public static IPerformanceOptimization GetRootAsIPerformanceOptimization(ByteBuffer _bb, IPerformanceOptimization obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformanceOptimization __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformanceOptimization> CreateIPerformanceOptimization(FlatBufferBuilder builder, EPerformanceOptimizationType Type = EPerformanceOptimizationType.PlaneMovementOptimization)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPerformanceOptimization(builder);
	}

	public static void StartIPerformanceOptimization(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformanceOptimizationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPerformanceOptimization> EndIPerformanceOptimization(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformanceOptimization>(builder.EndTable());
	}

	public IPerformanceOptimizationT UnPack()
	{
		IPerformanceOptimizationT performanceOptimizationT = new IPerformanceOptimizationT();
		UnPackTo(performanceOptimizationT);
		return performanceOptimizationT;
	}

	public void UnPackTo(IPerformanceOptimizationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPerformanceOptimization> Pack(FlatBufferBuilder builder, IPerformanceOptimizationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformanceOptimization(builder, _o.Type);
	}
}
