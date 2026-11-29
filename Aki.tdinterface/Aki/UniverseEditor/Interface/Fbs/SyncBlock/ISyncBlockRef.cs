using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public struct ISyncBlockRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISyncBlockRef GetRootAsISyncBlockRef(ByteBuffer _bb)
	{
		return GetRootAsISyncBlockRef(_bb, default);
	}

	public static ISyncBlockRef GetRootAsISyncBlockRef(ByteBuffer _bb, ISyncBlockRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISyncBlockRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartISyncBlockRef(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ISyncBlockRef> EndISyncBlockRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISyncBlockRef>(builder.EndTable());
	}

	public ISyncBlockRefT UnPack()
	{
		ISyncBlockRefT syncBlockRefT = new ISyncBlockRefT();
		UnPackTo(syncBlockRefT);
		return syncBlockRefT;
	}

	public void UnPackTo(ISyncBlockRefT _o)
	{
	}

	public static Offset<ISyncBlockRef> Pack(FlatBufferBuilder builder, ISyncBlockRefT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartISyncBlockRef(builder);
		return EndISyncBlockRef(builder);
	}
}
