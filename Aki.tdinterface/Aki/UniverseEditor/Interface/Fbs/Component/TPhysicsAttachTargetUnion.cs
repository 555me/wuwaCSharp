using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPhysicsAttachTargetUnion
{
	public TPhysicsAttachTarget Type { get; set; }

	public object Value { get; set; }

	public TPhysicsAttachTargetUnion()
	{
		Type = TPhysicsAttachTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorAttachTargetT AsIActorAttachTarget()
	{
		return As<IActorAttachTargetT>();
	}

	public static TPhysicsAttachTargetUnion FromIActorAttachTarget(IActorAttachTargetT _iactorattachtarget)
	{
		return new TPhysicsAttachTargetUnion
		{
			Type = TPhysicsAttachTarget.IActorAttachTarget,
			Value = _iactorattachtarget
		};
	}

	public IEntityAttachTargetT AsIEntityAttachTarget()
	{
		return As<IEntityAttachTargetT>();
	}

	public static TPhysicsAttachTargetUnion FromIEntityAttachTarget(IEntityAttachTargetT _ientityattachtarget)
	{
		return new TPhysicsAttachTargetUnion
		{
			Type = TPhysicsAttachTarget.IEntityAttachTarget,
			Value = _ientityattachtarget
		};
	}

	public IPointAttachTargetT AsIPointAttachTarget()
	{
		return As<IPointAttachTargetT>();
	}

	public static TPhysicsAttachTargetUnion FromIPointAttachTarget(IPointAttachTargetT _ipointattachtarget)
	{
		return new TPhysicsAttachTargetUnion
		{
			Type = TPhysicsAttachTarget.IPointAttachTarget,
			Value = _ipointattachtarget
		};
	}

	public IDynamicAttachTargetT AsIDynamicAttachTarget()
	{
		return As<IDynamicAttachTargetT>();
	}

	public static TPhysicsAttachTargetUnion FromIDynamicAttachTarget(IDynamicAttachTargetT _idynamicattachtarget)
	{
		return new TPhysicsAttachTargetUnion
		{
			Type = TPhysicsAttachTarget.IDynamicAttachTarget,
			Value = _idynamicattachtarget
		};
	}

	public IPlayerAttachTargetT AsIPlayerAttachTarget()
	{
		return As<IPlayerAttachTargetT>();
	}

	public static TPhysicsAttachTargetUnion FromIPlayerAttachTarget(IPlayerAttachTargetT _iplayerattachtarget)
	{
		return new TPhysicsAttachTargetUnion
		{
			Type = TPhysicsAttachTarget.IPlayerAttachTarget,
			Value = _iplayerattachtarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhysicsAttachTargetUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhysicsAttachTarget.IActorAttachTarget => IActorAttachTarget.Pack(builder, _o.AsIActorAttachTarget()).Value, 
			TPhysicsAttachTarget.IEntityAttachTarget => IEntityAttachTarget.Pack(builder, _o.AsIEntityAttachTarget()).Value, 
			TPhysicsAttachTarget.IPointAttachTarget => IPointAttachTarget.Pack(builder, _o.AsIPointAttachTarget()).Value, 
			TPhysicsAttachTarget.IDynamicAttachTarget => IDynamicAttachTarget.Pack(builder, _o.AsIDynamicAttachTarget()).Value, 
			TPhysicsAttachTarget.IPlayerAttachTarget => IPlayerAttachTarget.Pack(builder, _o.AsIPlayerAttachTarget()).Value, 
			_ => 0, 
		};
	}
}
