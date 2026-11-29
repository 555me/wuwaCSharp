using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClearFishingCabinInSaleItems : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClearFishingCabinInSaleItems GetRootAsIClearFishingCabinInSaleItems(ByteBuffer _bb)
	{
		return GetRootAsIClearFishingCabinInSaleItems(_bb, default);
	}

	public static IClearFishingCabinInSaleItems GetRootAsIClearFishingCabinInSaleItems(ByteBuffer _bb, IClearFishingCabinInSaleItems obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClearFishingCabinInSaleItems __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIClearFishingCabinInSaleItems(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IClearFishingCabinInSaleItems> EndIClearFishingCabinInSaleItems(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClearFishingCabinInSaleItems>(builder.EndTable());
	}

	public IClearFishingCabinInSaleItemsT UnPack()
	{
		IClearFishingCabinInSaleItemsT clearFishingCabinInSaleItemsT = new IClearFishingCabinInSaleItemsT();
		UnPackTo(clearFishingCabinInSaleItemsT);
		return clearFishingCabinInSaleItemsT;
	}

	public void UnPackTo(IClearFishingCabinInSaleItemsT _o)
	{
	}

	public static Offset<IClearFishingCabinInSaleItems> Pack(FlatBufferBuilder builder, IClearFishingCabinInSaleItemsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIClearFishingCabinInSaleItems(builder);
		return EndIClearFishingCabinInSaleItems(builder);
	}
}
