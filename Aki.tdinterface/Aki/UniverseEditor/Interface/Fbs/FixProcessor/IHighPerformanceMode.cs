using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public struct IHighPerformanceMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformanceMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformanceMode.High;
			}
			return (EPerformanceMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHighPerformanceMode GetRootAsIHighPerformanceMode(ByteBuffer _bb)
	{
		return GetRootAsIHighPerformanceMode(_bb, default);
	}

	public static IHighPerformanceMode GetRootAsIHighPerformanceMode(ByteBuffer _bb, IHighPerformanceMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHighPerformanceMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHighPerformanceMode> CreateIHighPerformanceMode(FlatBufferBuilder builder, EPerformanceMode Type = EPerformanceMode.High)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHighPerformanceMode(builder);
	}

	public static void StartIHighPerformanceMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformanceMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHighPerformanceMode> EndIHighPerformanceMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHighPerformanceMode>(builder.EndTable());
	}

	public IHighPerformanceModeT UnPack()
	{
		IHighPerformanceModeT highPerformanceModeT = new IHighPerformanceModeT();
		UnPackTo(highPerformanceModeT);
		return highPerformanceModeT;
	}

	public void UnPackTo(IHighPerformanceModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHighPerformanceMode> Pack(FlatBufferBuilder builder, IHighPerformanceModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHighPerformanceMode(builder, _o.Type);
	}
}
