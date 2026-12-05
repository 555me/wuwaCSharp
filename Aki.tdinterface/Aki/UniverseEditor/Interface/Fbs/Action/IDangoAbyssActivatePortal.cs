using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDangoAbyssActivatePortal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDangoAbyssActivatePortal GetRootAsIDangoAbyssActivatePortal(ByteBuffer _bb)
	{
		return GetRootAsIDangoAbyssActivatePortal(_bb, default);
	}

	public static IDangoAbyssActivatePortal GetRootAsIDangoAbyssActivatePortal(ByteBuffer _bb, IDangoAbyssActivatePortal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDangoAbyssActivatePortal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDangoAbyssActivatePortal(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDangoAbyssActivatePortal> EndIDangoAbyssActivatePortal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDangoAbyssActivatePortal>(builder.EndTable());
	}

	public IDangoAbyssActivatePortalT UnPack()
	{
		IDangoAbyssActivatePortalT dangoAbyssActivatePortalT = new IDangoAbyssActivatePortalT();
		UnPackTo(dangoAbyssActivatePortalT);
		return dangoAbyssActivatePortalT;
	}

	public void UnPackTo(IDangoAbyssActivatePortalT _o)
	{
	}

	public static Offset<IDangoAbyssActivatePortal> Pack(FlatBufferBuilder builder, IDangoAbyssActivatePortalT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDangoAbyssActivatePortal(builder);
		return EndIDangoAbyssActivatePortal(builder);
	}
}
