using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct BooleanValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Value
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static BooleanValue GetRootAsBooleanValue(ByteBuffer _bb)
	{
		return GetRootAsBooleanValue(_bb, default);
	}

	public static BooleanValue GetRootAsBooleanValue(ByteBuffer _bb, BooleanValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public BooleanValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<BooleanValue> CreateBooleanValue(FlatBufferBuilder builder, bool value = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, value);
		return EndBooleanValue(builder);
	}

	public static void StartBooleanValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, bool value)
	{
		builder.AddBool(0, value, false);
	}

	public static Offset<BooleanValue> EndBooleanValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<BooleanValue>(builder.EndTable());
	}

	public BooleanValueT UnPack()
	{
		BooleanValueT booleanValueT = new BooleanValueT();
		UnPackTo(booleanValueT);
		return booleanValueT;
	}

	public void UnPackTo(BooleanValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<BooleanValue> Pack(FlatBufferBuilder builder, BooleanValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateBooleanValue(builder, _o.Value);
	}
}
