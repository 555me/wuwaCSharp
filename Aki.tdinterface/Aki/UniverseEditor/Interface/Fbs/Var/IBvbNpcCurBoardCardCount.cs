using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbNpcCurBoardCardCount : IFlatbufferObject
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

	public static IBvbNpcCurBoardCardCount GetRootAsIBvbNpcCurBoardCardCount(ByteBuffer _bb)
	{
		return GetRootAsIBvbNpcCurBoardCardCount(_bb, default);
	}

	public static IBvbNpcCurBoardCardCount GetRootAsIBvbNpcCurBoardCardCount(ByteBuffer _bb, IBvbNpcCurBoardCardCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbNpcCurBoardCardCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbNpcCurBoardCardCount> CreateIBvbNpcCurBoardCardCount(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbNpcCurBoardCardCount(builder);
	}

	public static void StartIBvbNpcCurBoardCardCount(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbNpcCurBoardCardCount> EndIBvbNpcCurBoardCardCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbNpcCurBoardCardCount>(builder.EndTable());
	}

	public IBvbNpcCurBoardCardCountT UnPack()
	{
		IBvbNpcCurBoardCardCountT bvbNpcCurBoardCardCountT = new IBvbNpcCurBoardCardCountT();
		UnPackTo(bvbNpcCurBoardCardCountT);
		return bvbNpcCurBoardCardCountT;
	}

	public void UnPackTo(IBvbNpcCurBoardCardCountT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbNpcCurBoardCardCount> Pack(FlatBufferBuilder builder, IBvbNpcCurBoardCardCountT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbNpcCurBoardCardCount(builder, _o.Type);
	}
}
