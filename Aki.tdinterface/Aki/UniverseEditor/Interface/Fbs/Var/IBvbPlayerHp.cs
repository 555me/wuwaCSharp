using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbPlayerHp : IFlatbufferObject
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

	public static IBvbPlayerHp GetRootAsIBvbPlayerHp(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayerHp(_bb, default);
	}

	public static IBvbPlayerHp GetRootAsIBvbPlayerHp(ByteBuffer _bb, IBvbPlayerHp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayerHp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbPlayerHp> CreateIBvbPlayerHp(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbPlayerHp(builder);
	}

	public static void StartIBvbPlayerHp(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbPlayerHp> EndIBvbPlayerHp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbPlayerHp>(builder.EndTable());
	}

	public IBvbPlayerHpT UnPack()
	{
		IBvbPlayerHpT bvbPlayerHpT = new IBvbPlayerHpT();
		UnPackTo(bvbPlayerHpT);
		return bvbPlayerHpT;
	}

	public void UnPackTo(IBvbPlayerHpT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbPlayerHp> Pack(FlatBufferBuilder builder, IBvbPlayerHpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbPlayerHp(builder, _o.Type);
	}
}
