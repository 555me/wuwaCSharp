using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportToVehicleInfo_UnionUnion
{
	public ITeleportToVehicleInfo_Union Type { get; set; }

	public object Value { get; set; }

	public ITeleportToVehicleInfo_UnionUnion()
	{
		Type = ITeleportToVehicleInfo_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleportToVehicleInfoT AsITeleportToVehicleInfo()
	{
		return As<ITeleportToVehicleInfoT>();
	}

	public static ITeleportToVehicleInfo_UnionUnion FromITeleportToVehicleInfo(ITeleportToVehicleInfoT _iteleporttovehicleinfo)
	{
		return new ITeleportToVehicleInfo_UnionUnion
		{
			Type = ITeleportToVehicleInfo_Union.ITeleportToVehicleInfo,
			Value = _iteleporttovehicleinfo
		};
	}

	public ITeleportToAndEnterFishingBoatT AsITeleportToAndEnterFishingBoat()
	{
		return As<ITeleportToAndEnterFishingBoatT>();
	}

	public static ITeleportToVehicleInfo_UnionUnion FromITeleportToAndEnterFishingBoat(ITeleportToAndEnterFishingBoatT _iteleporttoandenterfishingboat)
	{
		return new ITeleportToVehicleInfo_UnionUnion
		{
			Type = ITeleportToVehicleInfo_Union.ITeleportToAndEnterFishingBoat,
			Value = _iteleporttoandenterfishingboat
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeleportToVehicleInfo_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeleportToVehicleInfo_Union.ITeleportToVehicleInfo => ITeleportToVehicleInfo.Pack(builder, _o.AsITeleportToVehicleInfo()).Value, 
			ITeleportToVehicleInfo_Union.ITeleportToAndEnterFishingBoat => ITeleportToAndEnterFishingBoat.Pack(builder, _o.AsITeleportToAndEnterFishingBoat()).Value, 
			_ => 0, 
		};
	}
}
