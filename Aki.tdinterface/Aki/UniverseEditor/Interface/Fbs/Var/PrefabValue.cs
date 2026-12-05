using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct PrefabValue : IFlatbufferObject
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

	public static PrefabValue GetRootAsPrefabValue(ByteBuffer _bb)
	{
		return GetRootAsPrefabValue(_bb, default);
	}

	public static PrefabValue GetRootAsPrefabValue(ByteBuffer _bb, PrefabValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PrefabValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<PrefabValue> CreatePrefabValue(FlatBufferBuilder builder, int value = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, value);
		return EndPrefabValue(builder);
	}

	public static void StartPrefabValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(0, value, 0);
	}

	public static Offset<PrefabValue> EndPrefabValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<PrefabValue>(builder.EndTable());
	}

	public PrefabValueT UnPack()
	{
		PrefabValueT prefabValueT = new PrefabValueT();
		UnPackTo(prefabValueT);
		return prefabValueT;
	}

	public void UnPackTo(PrefabValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<PrefabValue> Pack(FlatBufferBuilder builder, PrefabValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreatePrefabValue(builder, _o.Value);
	}
}
