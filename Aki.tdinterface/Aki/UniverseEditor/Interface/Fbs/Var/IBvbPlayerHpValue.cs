using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbPlayerHpValue : IFlatbufferObject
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

	public static IBvbPlayerHpValue GetRootAsIBvbPlayerHpValue(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayerHpValue(_bb, default);
	}

	public static IBvbPlayerHpValue GetRootAsIBvbPlayerHpValue(ByteBuffer _bb, IBvbPlayerHpValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayerHpValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbPlayerHpValue> CreateIBvbPlayerHpValue(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbPlayerHpValue(builder);
	}

	public static void StartIBvbPlayerHpValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbPlayerHpValue> EndIBvbPlayerHpValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbPlayerHpValue>(builder.EndTable());
	}

	public IBvbPlayerHpValueT UnPack()
	{
		IBvbPlayerHpValueT bvbPlayerHpValueT = new IBvbPlayerHpValueT();
		UnPackTo(bvbPlayerHpValueT);
		return bvbPlayerHpValueT;
	}

	public void UnPackTo(IBvbPlayerHpValueT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbPlayerHpValue> Pack(FlatBufferBuilder builder, IBvbPlayerHpValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbPlayerHpValue(builder, _o.Type);
	}
}
