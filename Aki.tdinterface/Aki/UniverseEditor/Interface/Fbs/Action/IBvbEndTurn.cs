using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbEndTurn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return (EBvbPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbEndTurn GetRootAsIBvbEndTurn(ByteBuffer _bb)
	{
		return GetRootAsIBvbEndTurn(_bb, default);
	}

	public static IBvbEndTurn GetRootAsIBvbEndTurn(ByteBuffer _bb, IBvbEndTurn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbEndTurn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbEndTurn> CreateIBvbEndTurn(FlatBufferBuilder builder, EBvbPlayerOperationType Type = EBvbPlayerOperationType.BvbDeploy)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbEndTurn(builder);
	}

	public static void StartIBvbEndTurn(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbEndTurn> EndIBvbEndTurn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbEndTurn>(builder.EndTable());
	}

	public IBvbEndTurnT UnPack()
	{
		IBvbEndTurnT bvbEndTurnT = new IBvbEndTurnT();
		UnPackTo(bvbEndTurnT);
		return bvbEndTurnT;
	}

	public void UnPackTo(IBvbEndTurnT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbEndTurn> Pack(FlatBufferBuilder builder, IBvbEndTurnT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbEndTurn(builder, _o.Type);
	}
}
