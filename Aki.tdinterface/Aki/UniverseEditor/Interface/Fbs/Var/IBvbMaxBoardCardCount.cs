using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbMaxBoardCardCount : IFlatbufferObject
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

	public static IBvbMaxBoardCardCount GetRootAsIBvbMaxBoardCardCount(ByteBuffer _bb)
	{
		return GetRootAsIBvbMaxBoardCardCount(_bb, default);
	}

	public static IBvbMaxBoardCardCount GetRootAsIBvbMaxBoardCardCount(ByteBuffer _bb, IBvbMaxBoardCardCount obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbMaxBoardCardCount __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbMaxBoardCardCount> CreateIBvbMaxBoardCardCount(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbMaxBoardCardCount(builder);
	}

	public static void StartIBvbMaxBoardCardCount(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbMaxBoardCardCount> EndIBvbMaxBoardCardCount(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbMaxBoardCardCount>(builder.EndTable());
	}

	public IBvbMaxBoardCardCountT UnPack()
	{
		IBvbMaxBoardCardCountT bvbMaxBoardCardCountT = new IBvbMaxBoardCardCountT();
		UnPackTo(bvbMaxBoardCardCountT);
		return bvbMaxBoardCardCountT;
	}

	public void UnPackTo(IBvbMaxBoardCardCountT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbMaxBoardCardCount> Pack(FlatBufferBuilder builder, IBvbMaxBoardCardCountT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbMaxBoardCardCount(builder, _o.Type);
	}
}
