using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorTurnToData_UnionUnion
{
	public IActorTurnToData_Union Type { get; set; }

	public object Value { get; set; }

	public IActorTurnToData_UnionUnion()
	{
		Type = IActorTurnToData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorTurnToDataT AsIActorTurnToData()
	{
		return As<IActorTurnToDataT>();
	}

	public static IActorTurnToData_UnionUnion FromIActorTurnToData(IActorTurnToDataT _iactorturntodata)
	{
		return new IActorTurnToData_UnionUnion
		{
			Type = IActorTurnToData_Union.IActorTurnToData,
			Value = _iactorturntodata
		};
	}

	public IActorTurnToTalkerDataT AsIActorTurnToTalkerData()
	{
		return As<IActorTurnToTalkerDataT>();
	}

	public static IActorTurnToData_UnionUnion FromIActorTurnToTalkerData(IActorTurnToTalkerDataT _iactorturntotalkerdata)
	{
		return new IActorTurnToData_UnionUnion
		{
			Type = IActorTurnToData_Union.IActorTurnToTalkerData,
			Value = _iactorturntotalkerdata
		};
	}

	public IActorTurnToEmptyDataT AsIActorTurnToEmptyData()
	{
		return As<IActorTurnToEmptyDataT>();
	}

	public static IActorTurnToData_UnionUnion FromIActorTurnToEmptyData(IActorTurnToEmptyDataT _iactorturntoemptydata)
	{
		return new IActorTurnToData_UnionUnion
		{
			Type = IActorTurnToData_Union.IActorTurnToEmptyData,
			Value = _iactorturntoemptydata
		};
	}

	public IActorTurnToEntityDataT AsIActorTurnToEntityData()
	{
		return As<IActorTurnToEntityDataT>();
	}

	public static IActorTurnToData_UnionUnion FromIActorTurnToEntityData(IActorTurnToEntityDataT _iactorturntoentitydata)
	{
		return new IActorTurnToData_UnionUnion
		{
			Type = IActorTurnToData_Union.IActorTurnToEntityData,
			Value = _iactorturntoentitydata
		};
	}

	public IActorTurnToPositionDataT AsIActorTurnToPositionData()
	{
		return As<IActorTurnToPositionDataT>();
	}

	public static IActorTurnToData_UnionUnion FromIActorTurnToPositionData(IActorTurnToPositionDataT _iactorturntopositiondata)
	{
		return new IActorTurnToData_UnionUnion
		{
			Type = IActorTurnToData_Union.IActorTurnToPositionData,
			Value = _iactorturntopositiondata
		};
	}

	public IActorTurnToPlayerDataT AsIActorTurnToPlayerData()
	{
		return As<IActorTurnToPlayerDataT>();
	}

	public static IActorTurnToData_UnionUnion FromIActorTurnToPlayerData(IActorTurnToPlayerDataT _iactorturntoplayerdata)
	{
		return new IActorTurnToData_UnionUnion
		{
			Type = IActorTurnToData_Union.IActorTurnToPlayerData,
			Value = _iactorturntoplayerdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActorTurnToData_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActorTurnToData_Union.IActorTurnToData => IActorTurnToData.Pack(builder, _o.AsIActorTurnToData()).Value, 
			IActorTurnToData_Union.IActorTurnToTalkerData => IActorTurnToTalkerData.Pack(builder, _o.AsIActorTurnToTalkerData()).Value, 
			IActorTurnToData_Union.IActorTurnToEmptyData => IActorTurnToEmptyData.Pack(builder, _o.AsIActorTurnToEmptyData()).Value, 
			IActorTurnToData_Union.IActorTurnToEntityData => IActorTurnToEntityData.Pack(builder, _o.AsIActorTurnToEntityData()).Value, 
			IActorTurnToData_Union.IActorTurnToPositionData => IActorTurnToPositionData.Pack(builder, _o.AsIActorTurnToPositionData()).Value, 
			IActorTurnToData_Union.IActorTurnToPlayerData => IActorTurnToPlayerData.Pack(builder, _o.AsIActorTurnToPlayerData()).Value, 
			_ => 0, 
		};
	}
}
