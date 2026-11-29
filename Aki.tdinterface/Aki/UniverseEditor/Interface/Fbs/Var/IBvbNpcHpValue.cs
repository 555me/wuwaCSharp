using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbNpcHpValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbNpcHpValue GetRootAsIBvbNpcHpValue(ByteBuffer _bb)
	{
		return GetRootAsIBvbNpcHpValue(_bb, default);
	}

	public static IBvbNpcHpValue GetRootAsIBvbNpcHpValue(ByteBuffer _bb, IBvbNpcHpValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbNpcHpValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbNpcHpValue> CreateIBvbNpcHpValue(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbNpcHpValue(builder);
	}

	public static void StartIBvbNpcHpValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbNpcHpValue> EndIBvbNpcHpValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbNpcHpValue>(builder.EndTable());
	}

	public IBvbNpcHpValueT UnPack()
	{
		IBvbNpcHpValueT bvbNpcHpValueT = new IBvbNpcHpValueT();
		UnPackTo(bvbNpcHpValueT);
		return bvbNpcHpValueT;
	}

	public void UnPackTo(IBvbNpcHpValueT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbNpcHpValue> Pack(FlatBufferBuilder builder, IBvbNpcHpValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbNpcHpValue(builder, _o.Type);
	}
}
