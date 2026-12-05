using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallVehicle_UnionUnion
{
	public IRecallVehicle_Union Type { get; set; }

	public object Value { get; set; }

	public IRecallVehicle_UnionUnion()
	{
		Type = IRecallVehicle_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRecallVehicleT AsIRecallVehicle()
	{
		return As<IRecallVehicleT>();
	}

	public static IRecallVehicle_UnionUnion FromIRecallVehicle(IRecallVehicleT _irecallvehicle)
	{
		return new IRecallVehicle_UnionUnion
		{
			Type = IRecallVehicle_Union.IRecallVehicle,
			Value = _irecallvehicle
		};
	}

	public IRecallFishingBoatT AsIRecallFishingBoat()
	{
		return As<IRecallFishingBoatT>();
	}

	public static IRecallVehicle_UnionUnion FromIRecallFishingBoat(IRecallFishingBoatT _irecallfishingboat)
	{
		return new IRecallVehicle_UnionUnion
		{
			Type = IRecallVehicle_Union.IRecallFishingBoat,
			Value = _irecallfishingboat
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRecallVehicle_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRecallVehicle_Union.IRecallVehicle => IRecallVehicle.Pack(builder, _o.AsIRecallVehicle()).Value, 
			IRecallVehicle_Union.IRecallFishingBoat => IRecallFishingBoat.Pack(builder, _o.AsIRecallFishingBoat()).Value, 
			_ => 0, 
		};
	}
}
