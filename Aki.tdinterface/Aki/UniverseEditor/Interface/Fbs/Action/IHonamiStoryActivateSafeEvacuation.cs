using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStoryActivateSafeEvacuation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStoryActivateSafeEvacuation GetRootAsIHonamiStoryActivateSafeEvacuation(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStoryActivateSafeEvacuation(_bb, default);
	}

	public static IHonamiStoryActivateSafeEvacuation GetRootAsIHonamiStoryActivateSafeEvacuation(ByteBuffer _bb, IHonamiStoryActivateSafeEvacuation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStoryActivateSafeEvacuation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIHonamiStoryActivateSafeEvacuation(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IHonamiStoryActivateSafeEvacuation> EndIHonamiStoryActivateSafeEvacuation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStoryActivateSafeEvacuation>(builder.EndTable());
	}

	public IHonamiStoryActivateSafeEvacuationT UnPack()
	{
		IHonamiStoryActivateSafeEvacuationT honamiStoryActivateSafeEvacuationT = new IHonamiStoryActivateSafeEvacuationT();
		UnPackTo(honamiStoryActivateSafeEvacuationT);
		return honamiStoryActivateSafeEvacuationT;
	}

	public void UnPackTo(IHonamiStoryActivateSafeEvacuationT _o)
	{
	}

	public static Offset<IHonamiStoryActivateSafeEvacuation> Pack(FlatBufferBuilder builder, IHonamiStoryActivateSafeEvacuationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIHonamiStoryActivateSafeEvacuation(builder);
		return EndIHonamiStoryActivateSafeEvacuation(builder);
	}
}
