using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct Record_Int_EActionState : IFlatbufferObject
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

	public EActionState Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EActionState.Inactive;
			}
			return (EActionState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_Int_EActionState GetRootAsRecord_Int_EActionState(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_EActionState(_bb, default);
	}

	public static Record_Int_EActionState GetRootAsRecord_Int_EActionState(ByteBuffer _bb, Record_Int_EActionState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_EActionState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<Record_Int_EActionState> CreateRecord_Int_EActionState(FlatBufferBuilder builder, int Key = 0, EActionState Value = EActionState.Inactive)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddKey(builder, Key);
		AddValue(builder, Value);
		return EndRecord_Int_EActionState(builder);
	}

	public static void StartRecord_Int_EActionState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, int key)
	{
		builder.AddInt(0, key, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, EActionState value)
	{
		builder.AddByte(1, (byte)value, (byte)0);
	}

	public static Offset<Record_Int_EActionState> EndRecord_Int_EActionState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_Int_EActionState>(builder.EndTable());
	}

	public Record_Int_EActionStateT UnPack()
	{
		Record_Int_EActionStateT record_Int_EActionStateT = new Record_Int_EActionStateT();
		UnPackTo(record_Int_EActionStateT);
		return record_Int_EActionStateT;
	}

	public void UnPackTo(Record_Int_EActionStateT _o)
	{
		_o.Key = Key;
		_o.Value = Value;
	}

	public static Offset<Record_Int_EActionState> Pack(FlatBufferBuilder builder, Record_Int_EActionStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateRecord_Int_EActionState(builder, _o.Key, _o.Value);
	}
}
