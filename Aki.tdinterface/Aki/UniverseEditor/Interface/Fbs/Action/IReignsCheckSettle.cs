using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsCheckSettle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReignsCheckSettle GetRootAsIReignsCheckSettle(ByteBuffer _bb)
	{
		return GetRootAsIReignsCheckSettle(_bb, default);
	}

	public static IReignsCheckSettle GetRootAsIReignsCheckSettle(ByteBuffer _bb, IReignsCheckSettle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsCheckSettle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIReignsCheckSettle(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IReignsCheckSettle> EndIReignsCheckSettle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsCheckSettle>(builder.EndTable());
	}

	public IReignsCheckSettleT UnPack()
	{
		IReignsCheckSettleT reignsCheckSettleT = new IReignsCheckSettleT();
		UnPackTo(reignsCheckSettleT);
		return reignsCheckSettleT;
	}

	public void UnPackTo(IReignsCheckSettleT _o)
	{
	}

	public static Offset<IReignsCheckSettle> Pack(FlatBufferBuilder builder, IReignsCheckSettleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIReignsCheckSettle(builder);
		return EndIReignsCheckSettle(builder);
	}
}
