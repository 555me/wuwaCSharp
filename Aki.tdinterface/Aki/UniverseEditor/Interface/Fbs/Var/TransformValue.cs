using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct TransformValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPosAndRot? Value
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TransformValue GetRootAsTransformValue(ByteBuffer _bb)
	{
		return GetRootAsTransformValue(_bb, default);
	}

	public static TransformValue GetRootAsTransformValue(ByteBuffer _bb, TransformValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TransformValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<TransformValue> CreateTransformValue(FlatBufferBuilder builder, Offset<IPosAndRot> valueOffset = default(Offset<IPosAndRot>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, valueOffset);
		return EndTransformValue(builder);
	}

	public static void StartTransformValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<IPosAndRot> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, valueOffset.Value, 0);
	}

	public static Offset<TransformValue> EndTransformValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TransformValue>(builder.EndTable());
	}

	public TransformValueT UnPack()
	{
		TransformValueT transformValueT = new TransformValueT();
		UnPackTo(transformValueT);
		return transformValueT;
	}

	public void UnPackTo(TransformValueT _o)
	{
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<TransformValue> Pack(FlatBufferBuilder builder, TransformValueT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosAndRot> valueOffset = ((_o.Value == null) ? default(Offset<IPosAndRot>) : IPosAndRot.Pack(builder, _o.Value));
		return CreateTransformValue(builder, valueOffset);
	}
}
