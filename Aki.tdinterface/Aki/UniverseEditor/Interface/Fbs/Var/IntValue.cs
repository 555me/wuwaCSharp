using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IntValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Value
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IntValue GetRootAsIntValue(ByteBuffer _bb)
	{
		return GetRootAsIntValue(_bb, default);
	}

	public static IntValue GetRootAsIntValue(ByteBuffer _bb, IntValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IntValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IntValue> CreateIntValue(FlatBufferBuilder builder, int value = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, value);
		return EndIntValue(builder);
	}

	public static void StartIntValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(0, value, 0);
	}

	public static Offset<IntValue> EndIntValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IntValue>(builder.EndTable());
	}

	public IntValueT UnPack()
	{
		IntValueT intValueT = new IntValueT();
		UnPackTo(intValueT);
		return intValueT;
	}

	public void UnPackTo(IntValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<IntValue> Pack(FlatBufferBuilder builder, IntValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIntValue(builder, _o.Value);
	}
}
