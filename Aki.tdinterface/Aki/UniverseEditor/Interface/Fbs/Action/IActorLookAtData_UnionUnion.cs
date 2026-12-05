using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorLookAtData_UnionUnion
{
	public IActorLookAtData_Union Type { get; set; }

	public object Value { get; set; }

	public IActorLookAtData_UnionUnion()
	{
		Type = IActorLookAtData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorLookAtDataT AsIActorLookAtData()
	{
		return As<IActorLookAtDataT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtData(IActorLookAtDataT _iactorlookatdata)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtData,
			Value = _iactorlookatdata
		};
	}

	public IActorLookAtLockableT AsIActorLookAtLockable()
	{
		return As<IActorLookAtLockableT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtLockable(IActorLookAtLockableT _iactorlookatlockable)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtLockable,
			Value = _iactorlookatlockable
		};
	}

	public IActorLookAtTalkerDataT AsIActorLookAtTalkerData()
	{
		return As<IActorLookAtTalkerDataT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtTalkerData(IActorLookAtTalkerDataT _iactorlookattalkerdata)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtTalkerData,
			Value = _iactorlookattalkerdata
		};
	}

	public IActorLookAtEmptyDataT AsIActorLookAtEmptyData()
	{
		return As<IActorLookAtEmptyDataT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtEmptyData(IActorLookAtEmptyDataT _iactorlookatemptydata)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtEmptyData,
			Value = _iactorlookatemptydata
		};
	}

	public IActorLookAtEntityDataT AsIActorLookAtEntityData()
	{
		return As<IActorLookAtEntityDataT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtEntityData(IActorLookAtEntityDataT _iactorlookatentitydata)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtEntityData,
			Value = _iactorlookatentitydata
		};
	}

	public IActorLookAtPositionDataT AsIActorLookAtPositionData()
	{
		return As<IActorLookAtPositionDataT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtPositionData(IActorLookAtPositionDataT _iactorlookatpositiondata)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtPositionData,
			Value = _iactorlookatpositiondata
		};
	}

	public IActorLookAtPlayerDataT AsIActorLookAtPlayerData()
	{
		return As<IActorLookAtPlayerDataT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtPlayerData(IActorLookAtPlayerDataT _iactorlookatplayerdata)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtPlayerData,
			Value = _iactorlookatplayerdata
		};
	}

	public IActorLookAtOtherActorT AsIActorLookAtOtherActor()
	{
		return As<IActorLookAtOtherActorT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtOtherActor(IActorLookAtOtherActorT _iactorlookatotheractor)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtOtherActor,
			Value = _iactorlookatotheractor
		};
	}

	public IActorLookAtUnLockT AsIActorLookAtUnLock()
	{
		return As<IActorLookAtUnLockT>();
	}

	public static IActorLookAtData_UnionUnion FromIActorLookAtUnLock(IActorLookAtUnLockT _iactorlookatunlock)
	{
		return new IActorLookAtData_UnionUnion
		{
			Type = IActorLookAtData_Union.IActorLookAtUnLock,
			Value = _iactorlookatunlock
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActorLookAtData_UnionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActorLookAtData_Union.IActorLookAtData => IActorLookAtData.Pack(builder, _o.AsIActorLookAtData()).Value, 
			IActorLookAtData_Union.IActorLookAtLockable => IActorLookAtLockable.Pack(builder, _o.AsIActorLookAtLockable()).Value, 
			IActorLookAtData_Union.IActorLookAtTalkerData => IActorLookAtTalkerData.Pack(builder, _o.AsIActorLookAtTalkerData()).Value, 
			IActorLookAtData_Union.IActorLookAtEmptyData => IActorLookAtEmptyData.Pack(builder, _o.AsIActorLookAtEmptyData()).Value, 
			IActorLookAtData_Union.IActorLookAtEntityData => IActorLookAtEntityData.Pack(builder, _o.AsIActorLookAtEntityData()).Value, 
			IActorLookAtData_Union.IActorLookAtPositionData => IActorLookAtPositionData.Pack(builder, _o.AsIActorLookAtPositionData()).Value, 
			IActorLookAtData_Union.IActorLookAtPlayerData => IActorLookAtPlayerData.Pack(builder, _o.AsIActorLookAtPlayerData()).Value, 
			IActorLookAtData_Union.IActorLookAtOtherActor => IActorLookAtOtherActor.Pack(builder, _o.AsIActorLookAtOtherActor()).Value, 
			IActorLookAtData_Union.IActorLookAtUnLock => IActorLookAtUnLock.Pack(builder, _o.AsIActorLookAtUnLock()).Value, 
			_ => 0, 
		};
	}
}
