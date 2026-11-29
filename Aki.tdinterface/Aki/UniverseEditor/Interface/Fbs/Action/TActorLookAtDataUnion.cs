using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TActorLookAtDataUnion
{
	public TActorLookAtData Type { get; set; }

	public object Value { get; set; }

	public TActorLookAtDataUnion()
	{
		Type = TActorLookAtData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorLookAtEmptyDataT AsIActorLookAtEmptyData()
	{
		return As<IActorLookAtEmptyDataT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtEmptyData(IActorLookAtEmptyDataT _iactorlookatemptydata)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtEmptyData,
			Value = _iactorlookatemptydata
		};
	}

	public IActorLookAtEntityDataT AsIActorLookAtEntityData()
	{
		return As<IActorLookAtEntityDataT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtEntityData(IActorLookAtEntityDataT _iactorlookatentitydata)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtEntityData,
			Value = _iactorlookatentitydata
		};
	}

	public IActorLookAtOtherActorT AsIActorLookAtOtherActor()
	{
		return As<IActorLookAtOtherActorT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtOtherActor(IActorLookAtOtherActorT _iactorlookatotheractor)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtOtherActor,
			Value = _iactorlookatotheractor
		};
	}

	public IActorLookAtPlayerDataT AsIActorLookAtPlayerData()
	{
		return As<IActorLookAtPlayerDataT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtPlayerData(IActorLookAtPlayerDataT _iactorlookatplayerdata)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtPlayerData,
			Value = _iactorlookatplayerdata
		};
	}

	public IActorLookAtPositionDataT AsIActorLookAtPositionData()
	{
		return As<IActorLookAtPositionDataT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtPositionData(IActorLookAtPositionDataT _iactorlookatpositiondata)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtPositionData,
			Value = _iactorlookatpositiondata
		};
	}

	public IActorLookAtTalkerDataT AsIActorLookAtTalkerData()
	{
		return As<IActorLookAtTalkerDataT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtTalkerData(IActorLookAtTalkerDataT _iactorlookattalkerdata)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtTalkerData,
			Value = _iactorlookattalkerdata
		};
	}

	public IActorLookAtUnLockT AsIActorLookAtUnLock()
	{
		return As<IActorLookAtUnLockT>();
	}

	public static TActorLookAtDataUnion FromIActorLookAtUnLock(IActorLookAtUnLockT _iactorlookatunlock)
	{
		return new TActorLookAtDataUnion
		{
			Type = TActorLookAtData.IActorLookAtUnLock,
			Value = _iactorlookatunlock
		};
	}

	public static int Pack(FlatBufferBuilder builder, TActorLookAtDataUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TActorLookAtData.IActorLookAtEmptyData => IActorLookAtEmptyData.Pack(builder, _o.AsIActorLookAtEmptyData()).Value, 
			TActorLookAtData.IActorLookAtEntityData => IActorLookAtEntityData.Pack(builder, _o.AsIActorLookAtEntityData()).Value, 
			TActorLookAtData.IActorLookAtOtherActor => IActorLookAtOtherActor.Pack(builder, _o.AsIActorLookAtOtherActor()).Value, 
			TActorLookAtData.IActorLookAtPlayerData => IActorLookAtPlayerData.Pack(builder, _o.AsIActorLookAtPlayerData()).Value, 
			TActorLookAtData.IActorLookAtPositionData => IActorLookAtPositionData.Pack(builder, _o.AsIActorLookAtPositionData()).Value, 
			TActorLookAtData.IActorLookAtTalkerData => IActorLookAtTalkerData.Pack(builder, _o.AsIActorLookAtTalkerData()).Value, 
			TActorLookAtData.IActorLookAtUnLock => IActorLookAtUnLock.Pack(builder, _o.AsIActorLookAtUnLock()).Value, 
			_ => 0, 
		};
	}
}
