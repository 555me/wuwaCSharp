using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IRushWarningEffectParams : IFlatbufferObject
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

	public int Length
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

	public int Width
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

	public float Time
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRushWarningEffectParams GetRootAsIRushWarningEffectParams(ByteBuffer _bb)
	{
		return GetRootAsIRushWarningEffectParams(_bb, default);
	}

	public static IRushWarningEffectParams GetRootAsIRushWarningEffectParams(ByteBuffer _bb, IRushWarningEffectParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRushWarningEffectParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRushWarningEffectParams> CreateIRushWarningEffectParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, int Length = 0, int Width = 0, float Time = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTime(builder, Time);
		AddWidth(builder, Width);
		AddLength(builder, Length);
		AddType(builder, Type);
		return EndIRushWarningEffectParams(builder);
	}

	public static void StartIRushWarningEffectParams(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLength(FlatBufferBuilder builder, int length)
	{
		builder.AddInt(1, length, 0);
	}

	public static void AddWidth(FlatBufferBuilder builder, int width)
	{
		builder.AddInt(2, width, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(3, time, 0.0);
	}

	public static Offset<IRushWarningEffectParams> EndIRushWarningEffectParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRushWarningEffectParams>(builder.EndTable());
	}

	public IRushWarningEffectParamsT UnPack()
	{
		IRushWarningEffectParamsT rushWarningEffectParamsT = new IRushWarningEffectParamsT();
		UnPackTo(rushWarningEffectParamsT);
		return rushWarningEffectParamsT;
	}

	public void UnPackTo(IRushWarningEffectParamsT _o)
	{
		_o.Type = Type;
		_o.Length = Length;
		_o.Width = Width;
		_o.Time = Time;
	}

	public static Offset<IRushWarningEffectParams> Pack(FlatBufferBuilder builder, IRushWarningEffectParamsT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRushWarningEffectParams(builder, _o.Type, _o.Length, _o.Width, _o.Time);
	}
}
