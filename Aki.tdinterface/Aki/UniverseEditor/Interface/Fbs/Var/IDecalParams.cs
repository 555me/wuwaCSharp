using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IDecalParams : IFlatbufferObject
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

	public float SpreadRadius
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

	public float SpreadTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDecalParams GetRootAsIDecalParams(ByteBuffer _bb)
	{
		return GetRootAsIDecalParams(_bb, default);
	}

	public static IDecalParams GetRootAsIDecalParams(ByteBuffer _bb, IDecalParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDecalParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDecalParams> CreateIDecalParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, float SpreadRadius = 0f, float SpreadTime = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpreadTime(builder, SpreadTime);
		AddSpreadRadius(builder, SpreadRadius);
		AddType(builder, Type);
		return EndIDecalParams(builder);
	}

	public static void StartIDecalParams(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpreadRadius(FlatBufferBuilder builder, float spreadRadius)
	{
		builder.AddFloat(1, spreadRadius, 0.0);
	}

	public static void AddSpreadTime(FlatBufferBuilder builder, float spreadTime)
	{
		builder.AddFloat(2, spreadTime, 0.0);
	}

	public static Offset<IDecalParams> EndIDecalParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDecalParams>(builder.EndTable());
	}

	public IDecalParamsT UnPack()
	{
		IDecalParamsT decalParamsT = new IDecalParamsT();
		UnPackTo(decalParamsT);
		return decalParamsT;
	}

	public void UnPackTo(IDecalParamsT _o)
	{
		_o.Type = Type;
		_o.SpreadRadius = SpreadRadius;
		_o.SpreadTime = SpreadTime;
	}

	public static Offset<IDecalParams> Pack(FlatBufferBuilder builder, IDecalParamsT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDecalParams(builder, _o.Type, _o.SpreadRadius, _o.SpreadTime);
	}
}
