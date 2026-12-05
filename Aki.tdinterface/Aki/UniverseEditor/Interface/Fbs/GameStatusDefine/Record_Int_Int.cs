using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct Record_Int_Int : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Key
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

	public int Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_Int_Int GetRootAsRecord_Int_Int(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_Int(_bb, default);
	}

	public static Record_Int_Int GetRootAsRecord_Int_Int(ByteBuffer _bb, Record_Int_Int obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_Int __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<Record_Int_Int> CreateRecord_Int_Int(FlatBufferBuilder builder, int Key = 0, int Value = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, Value);
		AddKey(builder, Key);
		return EndRecord_Int_Int(builder);
	}

	public static void StartRecord_Int_Int(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, int key)
	{
		builder.AddInt(0, key, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(1, value, 0);
	}

	public static Offset<Record_Int_Int> EndRecord_Int_Int(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_Int_Int>(builder.EndTable());
	}

	public Record_Int_IntT UnPack()
	{
		Record_Int_IntT record_Int_IntT = new Record_Int_IntT();
		UnPackTo(record_Int_IntT);
		return record_Int_IntT;
	}

	public void UnPackTo(Record_Int_IntT _o)
	{
		_o.Key = Key;
		_o.Value = Value;
	}

	public static Offset<Record_Int_Int> Pack(FlatBufferBuilder builder, Record_Int_IntT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateRecord_Int_Int(builder, _o.Key, _o.Value);
	}
}
