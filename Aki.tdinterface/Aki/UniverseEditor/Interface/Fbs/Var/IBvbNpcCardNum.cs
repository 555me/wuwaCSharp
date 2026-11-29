using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbNpcCardNum : IFlatbufferObject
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

	public static IBvbNpcCardNum GetRootAsIBvbNpcCardNum(ByteBuffer _bb)
	{
		return GetRootAsIBvbNpcCardNum(_bb, default);
	}

	public static IBvbNpcCardNum GetRootAsIBvbNpcCardNum(ByteBuffer _bb, IBvbNpcCardNum obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbNpcCardNum __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbNpcCardNum> CreateIBvbNpcCardNum(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbNpcCardNum(builder);
	}

	public static void StartIBvbNpcCardNum(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbNpcCardNum> EndIBvbNpcCardNum(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbNpcCardNum>(builder.EndTable());
	}

	public IBvbNpcCardNumT UnPack()
	{
		IBvbNpcCardNumT bvbNpcCardNumT = new IBvbNpcCardNumT();
		UnPackTo(bvbNpcCardNumT);
		return bvbNpcCardNumT;
	}

	public void UnPackTo(IBvbNpcCardNumT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbNpcCardNum> Pack(FlatBufferBuilder builder, IBvbNpcCardNumT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbNpcCardNum(builder, _o.Type);
	}
}
