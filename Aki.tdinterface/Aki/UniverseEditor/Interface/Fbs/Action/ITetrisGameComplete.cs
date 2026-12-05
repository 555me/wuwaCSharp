using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITetrisGameComplete : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisGameComplete GetRootAsITetrisGameComplete(ByteBuffer _bb)
	{
		return GetRootAsITetrisGameComplete(_bb, default);
	}

	public static ITetrisGameComplete GetRootAsITetrisGameComplete(ByteBuffer _bb, ITetrisGameComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisGameComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartITetrisGameComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ITetrisGameComplete> EndITetrisGameComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisGameComplete>(builder.EndTable());
	}

	public ITetrisGameCompleteT UnPack()
	{
		ITetrisGameCompleteT tetrisGameCompleteT = new ITetrisGameCompleteT();
		UnPackTo(tetrisGameCompleteT);
		return tetrisGameCompleteT;
	}

	public void UnPackTo(ITetrisGameCompleteT _o)
	{
	}

	public static Offset<ITetrisGameComplete> Pack(FlatBufferBuilder builder, ITetrisGameCompleteT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartITetrisGameComplete(builder);
		return EndITetrisGameComplete(builder);
	}
}
