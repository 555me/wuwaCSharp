using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITakePlotPhoto : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePlotPhoto GetRootAsITakePlotPhoto(ByteBuffer _bb)
	{
		return GetRootAsITakePlotPhoto(_bb, default);
	}

	public static ITakePlotPhoto GetRootAsITakePlotPhoto(ByteBuffer _bb, ITakePlotPhoto obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePlotPhoto __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartITakePlotPhoto(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<ITakePlotPhoto> EndITakePlotPhoto(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePlotPhoto>(builder.EndTable());
	}

	public ITakePlotPhotoT UnPack()
	{
		ITakePlotPhotoT takePlotPhotoT = new ITakePlotPhotoT();
		UnPackTo(takePlotPhotoT);
		return takePlotPhotoT;
	}

	public void UnPackTo(ITakePlotPhotoT _o)
	{
	}

	public static Offset<ITakePlotPhoto> Pack(FlatBufferBuilder builder, ITakePlotPhotoT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartITakePlotPhoto(builder);
		return EndITakePlotPhoto(builder);
	}
}
