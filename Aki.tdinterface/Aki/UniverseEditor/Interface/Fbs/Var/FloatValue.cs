using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct FloatValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Value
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

	public static FloatValue GetRootAsFloatValue(ByteBuffer _bb)
	{
		return GetRootAsFloatValue(_bb, default);
	}

	public static FloatValue GetRootAsFloatValue(ByteBuffer _bb, FloatValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FloatValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<FloatValue> CreateFloatValue(FlatBufferBuilder builder, float value = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, value);
		return EndFloatValue(builder);
	}

	public static void StartFloatValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, float value)
	{
		builder.AddFloat(0, value, 0.0);
	}

	public static Offset<FloatValue> EndFloatValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<FloatValue>(builder.EndTable());
	}

	public FloatValueT UnPack()
	{
		FloatValueT floatValueT = new FloatValueT();
		UnPackTo(floatValueT);
		return floatValueT;
	}

	public void UnPackTo(FloatValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<FloatValue> Pack(FlatBufferBuilder builder, FloatValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateFloatValue(builder, _o.Value);
	}
}
