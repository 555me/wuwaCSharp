using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBossPilingEnterNextInst : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBossPilingEnterNextInst GetRootAsIBossPilingEnterNextInst(ByteBuffer _bb)
	{
		return GetRootAsIBossPilingEnterNextInst(_bb, default);
	}

	public static IBossPilingEnterNextInst GetRootAsIBossPilingEnterNextInst(ByteBuffer _bb, IBossPilingEnterNextInst obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBossPilingEnterNextInst __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIBossPilingEnterNextInst(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IBossPilingEnterNextInst> EndIBossPilingEnterNextInst(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBossPilingEnterNextInst>(builder.EndTable());
	}

	public IBossPilingEnterNextInstT UnPack()
	{
		IBossPilingEnterNextInstT bossPilingEnterNextInstT = new IBossPilingEnterNextInstT();
		UnPackTo(bossPilingEnterNextInstT);
		return bossPilingEnterNextInstT;
	}

	public void UnPackTo(IBossPilingEnterNextInstT _o)
	{
	}

	public static Offset<IBossPilingEnterNextInst> Pack(FlatBufferBuilder builder, IBossPilingEnterNextInstT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIBossPilingEnterNextInst(builder);
		return EndIBossPilingEnterNextInst(builder);
	}
}
