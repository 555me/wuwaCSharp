using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICollectSunSpirit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICollectSunSpirit GetRootAsICollectSunSpirit(ByteBuffer _bb)
	{
		return GetRootAsICollectSunSpirit(_bb, default);
	}

	public static ICollectSunSpirit GetRootAsICollectSunSpirit(ByteBuffer _bb, ICollectSunSpirit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICollectSunSpirit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartICollectSunSpirit(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ICollectSunSpirit> EndICollectSunSpirit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICollectSunSpirit>(builder.EndTable());
	}

	public ICollectSunSpiritT UnPack()
	{
		ICollectSunSpiritT collectSunSpiritT = new ICollectSunSpiritT();
		UnPackTo(collectSunSpiritT);
		return collectSunSpiritT;
	}

	public void UnPackTo(ICollectSunSpiritT _o)
	{
	}

	public static Offset<ICollectSunSpirit> Pack(FlatBufferBuilder builder, ICollectSunSpiritT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartICollectSunSpirit(builder);
		return EndICollectSunSpirit(builder);
	}
}
