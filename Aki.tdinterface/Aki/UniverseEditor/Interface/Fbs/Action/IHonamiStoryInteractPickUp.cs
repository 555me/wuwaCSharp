using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryInteractPickUp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStoryInteractPickUp GetRootAsIHonamiStoryInteractPickUp(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryInteractPickUp(_bb, default);
	}

	public static IHonamiStoryInteractPickUp GetRootAsIHonamiStoryInteractPickUp(ByteBuffer _bb, IHonamiStoryInteractPickUp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryInteractPickUp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIHonamiStoryInteractPickUp(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IHonamiStoryInteractPickUp> EndIHonamiStoryInteractPickUp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryInteractPickUp>(builder.EndTable());
	}

	public IHonamiStoryInteractPickUpT UnPack()
	{
		IHonamiStoryInteractPickUpT honamiStoryInteractPickUpT = new IHonamiStoryInteractPickUpT();
		UnPackTo(honamiStoryInteractPickUpT);
		return honamiStoryInteractPickUpT;
	}

	public void UnPackTo(IHonamiStoryInteractPickUpT _o)
	{
	}

	public static Offset<IHonamiStoryInteractPickUp> Pack(FlatBufferBuilder builder, IHonamiStoryInteractPickUpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIHonamiStoryInteractPickUp(builder);
		return EndIHonamiStoryInteractPickUp(builder);
	}
}
