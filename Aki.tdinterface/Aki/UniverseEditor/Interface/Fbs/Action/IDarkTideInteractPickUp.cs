using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideInteractPickUp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideInteractPickUp GetRootAsIDarkTideInteractPickUp(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideInteractPickUp(_bb, default);
	}

	public static IDarkTideInteractPickUp GetRootAsIDarkTideInteractPickUp(ByteBuffer _bb, IDarkTideInteractPickUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideInteractPickUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDarkTideInteractPickUp(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDarkTideInteractPickUp> EndIDarkTideInteractPickUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideInteractPickUp>(builder.EndTable());
	}

	public IDarkTideInteractPickUpT UnPack()
	{
		IDarkTideInteractPickUpT darkTideInteractPickUpT = new IDarkTideInteractPickUpT();
		UnPackTo(darkTideInteractPickUpT);
		return darkTideInteractPickUpT;
	}

	public void UnPackTo(IDarkTideInteractPickUpT _o)
	{
	}

	public static Offset<IDarkTideInteractPickUp> Pack(FlatBufferBuilder builder, IDarkTideInteractPickUpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDarkTideInteractPickUp(builder);
		return EndIDarkTideInteractPickUp(builder);
	}
}
