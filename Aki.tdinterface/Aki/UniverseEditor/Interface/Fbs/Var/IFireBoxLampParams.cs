using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFireBoxLampParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float RangeRadius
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFireBoxLampParams GetRootAsIFireBoxLampParams(ByteBuffer _bb)
	{
		return GetRootAsIFireBoxLampParams(_bb, default);
	}

	public static IFireBoxLampParams GetRootAsIFireBoxLampParams(ByteBuffer _bb, IFireBoxLampParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBoxLampParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFireBoxLampParams> CreateIFireBoxLampParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, float RangeRadius = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRangeRadius(builder, RangeRadius);
		AddType(builder, Type);
		return EndIFireBoxLampParams(builder);
	}

	public static void StartIFireBoxLampParams(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeRadius(FlatBufferBuilder builder, float rangeRadius)
	{
		builder.AddFloat(1, rangeRadius, 0.0);
	}

	public static Offset<IFireBoxLampParams> EndIFireBoxLampParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBoxLampParams>(builder.EndTable());
	}

	public IFireBoxLampParamsT UnPack()
	{
		IFireBoxLampParamsT fireBoxLampParamsT = new IFireBoxLampParamsT();
		UnPackTo(fireBoxLampParamsT);
		return fireBoxLampParamsT;
	}

	public void UnPackTo(IFireBoxLampParamsT _o)
	{
		_o.Type = Type;
		_o.RangeRadius = RangeRadius;
	}

	public static Offset<IFireBoxLampParams> Pack(FlatBufferBuilder builder, IFireBoxLampParamsT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFireBoxLampParams(builder, _o.Type, _o.RangeRadius);
	}
}
