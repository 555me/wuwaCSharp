using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPlaneMovementOptimizationConfig : IFlatbufferObject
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

	public static IPlaneMovementOptimizationConfig GetRootAsIPlaneMovementOptimizationConfig(ByteBuffer _bb)
	{
		return GetRootAsIPlaneMovementOptimizationConfig(_bb, default);
	}

	public static IPlaneMovementOptimizationConfig GetRootAsIPlaneMovementOptimizationConfig(ByteBuffer _bb, IPlaneMovementOptimizationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlaneMovementOptimizationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlaneMovementOptimizationConfig> CreateIPlaneMovementOptimizationConfig(FlatBufferBuilder builder, EPerformanceOptimizationType Type = EPerformanceOptimizationType.PlaneMovementOptimization)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlaneMovementOptimizationConfig(builder);
	}

	public static void StartIPlaneMovementOptimizationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformanceOptimizationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlaneMovementOptimizationConfig> EndIPlaneMovementOptimizationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlaneMovementOptimizationConfig>(builder.EndTable());
	}

	public IPlaneMovementOptimizationConfigT UnPack()
	{
		IPlaneMovementOptimizationConfigT planeMovementOptimizationConfigT = new IPlaneMovementOptimizationConfigT();
		UnPackTo(planeMovementOptimizationConfigT);
		return planeMovementOptimizationConfigT;
	}

	public void UnPackTo(IPlaneMovementOptimizationConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlaneMovementOptimizationConfig> Pack(FlatBufferBuilder builder, IPlaneMovementOptimizationConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlaneMovementOptimizationConfig(builder, _o.Type);
	}
}
