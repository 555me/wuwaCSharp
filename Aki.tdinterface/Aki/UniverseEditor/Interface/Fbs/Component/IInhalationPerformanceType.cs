using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhalationPerformanceType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInhalationPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInhalationPerformanceType.Role;
			}
			return (EInhalationPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInhalationPerformanceType GetRootAsIInhalationPerformanceType(ByteBuffer _bb)
	{
		return GetRootAsIInhalationPerformanceType(_bb, default);
	}

	public static IInhalationPerformanceType GetRootAsIInhalationPerformanceType(ByteBuffer _bb, IInhalationPerformanceType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhalationPerformanceType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInhalationPerformanceType> CreateIInhalationPerformanceType(FlatBufferBuilder builder, EInhalationPerformanceType Type = EInhalationPerformanceType.Role)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInhalationPerformanceType(builder);
	}

	public static void StartIInhalationPerformanceType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInhalationPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInhalationPerformanceType> EndIInhalationPerformanceType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInhalationPerformanceType>(builder.EndTable());
	}

	public IInhalationPerformanceTypeT UnPack()
	{
		IInhalationPerformanceTypeT inhalationPerformanceTypeT = new IInhalationPerformanceTypeT();
		UnPackTo(inhalationPerformanceTypeT);
		return inhalationPerformanceTypeT;
	}

	public void UnPackTo(IInhalationPerformanceTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInhalationPerformanceType> Pack(FlatBufferBuilder builder, IInhalationPerformanceTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInhalationPerformanceType(builder, _o.Type);
	}
}
