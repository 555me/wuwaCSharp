using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TActorTurnToDataUnion
{
	public TActorTurnToData Type { get; set; }

	public object Value { get; set; }

	public TActorTurnToDataUnion()
	{
		Type = TActorTurnToData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorTurnToEmptyDataT AsIActorTurnToEmptyData()
	{
		return As<IActorTurnToEmptyDataT>();
	}

	public static TActorTurnToDataUnion FromIActorTurnToEmptyData(IActorTurnToEmptyDataT _iactorturntoemptydata)
	{
		return new TActorTurnToDataUnion
		{
			Type = TActorTurnToData.IActorTurnToEmptyData,
			Value = _iactorturntoemptydata
		};
	}

	public IActorTurnToEntityDataT AsIActorTurnToEntityData()
	{
		return As<IActorTurnToEntityDataT>();
	}

	public static TActorTurnToDataUnion FromIActorTurnToEntityData(IActorTurnToEntityDataT _iactorturntoentitydata)
	{
		return new TActorTurnToDataUnion
		{
			Type = TActorTurnToData.IActorTurnToEntityData,
			Value = _iactorturntoentitydata
		};
	}

	public IActorTurnToPlayerDataT AsIActorTurnToPlayerData()
	{
		return As<IActorTurnToPlayerDataT>();
	}

	public static TActorTurnToDataUnion FromIActorTurnToPlayerData(IActorTurnToPlayerDataT _iactorturntoplayerdata)
	{
		return new TActorTurnToDataUnion
		{
			Type = TActorTurnToData.IActorTurnToPlayerData,
			Value = _iactorturntoplayerdata
		};
	}

	public IActorTurnToPositionDataT AsIActorTurnToPositionData()
	{
		return As<IActorTurnToPositionDataT>();
	}

	public static TActorTurnToDataUnion FromIActorTurnToPositionData(IActorTurnToPositionDataT _iactorturntopositiondata)
	{
		return new TActorTurnToDataUnion
		{
			Type = TActorTurnToData.IActorTurnToPositionData,
			Value = _iactorturntopositiondata
		};
	}

	public IActorTurnToTalkerDataT AsIActorTurnToTalkerData()
	{
		return As<IActorTurnToTalkerDataT>();
	}

	public static TActorTurnToDataUnion FromIActorTurnToTalkerData(IActorTurnToTalkerDataT _iactorturntotalkerdata)
	{
		return new TActorTurnToDataUnion
		{
			Type = TActorTurnToData.IActorTurnToTalkerData,
			Value = _iactorturntotalkerdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TActorTurnToDataUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TActorTurnToData.IActorTurnToEmptyData => IActorTurnToEmptyData.Pack(builder, _o.AsIActorTurnToEmptyData()).Value, 
			TActorTurnToData.IActorTurnToEntityData => IActorTurnToEntityData.Pack(builder, _o.AsIActorTurnToEntityData()).Value, 
			TActorTurnToData.IActorTurnToPlayerData => IActorTurnToPlayerData.Pack(builder, _o.AsIActorTurnToPlayerData()).Value, 
			TActorTurnToData.IActorTurnToPositionData => IActorTurnToPositionData.Pack(builder, _o.AsIActorTurnToPositionData()).Value, 
			TActorTurnToData.IActorTurnToTalkerData => IActorTurnToTalkerData.Pack(builder, _o.AsIActorTurnToTalkerData()).Value, 
			_ => 0, 
		};
	}
}
