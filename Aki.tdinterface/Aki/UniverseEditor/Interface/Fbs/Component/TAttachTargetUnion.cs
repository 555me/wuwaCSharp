using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAttachTargetUnion
{
	public TAttachTarget Type { get; set; }

	public object Value { get; set; }

	public TAttachTargetUnion()
	{
		Type = TAttachTarget.NONE;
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

	public static TAttachTargetUnion FromIActorAttachTarget(IActorAttachTargetT _iactorattachtarget)
	{
		return new TAttachTargetUnion
		{
			Type = TAttachTarget.IActorAttachTarget,
			Value = _iactorattachtarget
		};
	}

	public IDynamicAttachTargetT AsIDynamicAttachTarget()
	{
		return As<IDynamicAttachTargetT>();
	}

	public static TAttachTargetUnion FromIDynamicAttachTarget(IDynamicAttachTargetT _idynamicattachtarget)
	{
		return new TAttachTargetUnion
		{
			Type = TAttachTarget.IDynamicAttachTarget,
			Value = _idynamicattachtarget
		};
	}

	public IEntityAttachTargetT AsIEntityAttachTarget()
	{
		return As<IEntityAttachTargetT>();
	}

	public static TAttachTargetUnion FromIEntityAttachTarget(IEntityAttachTargetT _ientityattachtarget)
	{
		return new TAttachTargetUnion
		{
			Type = TAttachTarget.IEntityAttachTarget,
			Value = _ientityattachtarget
		};
	}

	public IPlayerAttachTargetT AsIPlayerAttachTarget()
	{
		return As<IPlayerAttachTargetT>();
	}

	public static TAttachTargetUnion FromIPlayerAttachTarget(IPlayerAttachTargetT _iplayerattachtarget)
	{
		return new TAttachTargetUnion
		{
			Type = TAttachTarget.IPlayerAttachTarget,
			Value = _iplayerattachtarget
		};
	}

	public IPointAttachTargetT AsIPointAttachTarget()
	{
		return As<IPointAttachTargetT>();
	}

	public static TAttachTargetUnion FromIPointAttachTarget(IPointAttachTargetT _ipointattachtarget)
	{
		return new TAttachTargetUnion
		{
			Type = TAttachTarget.IPointAttachTarget,
			Value = _ipointattachtarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAttachTargetUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAttachTarget.IActorAttachTarget => IActorAttachTarget.Pack(builder, _o.AsIActorAttachTarget()).Value, 
			TAttachTarget.IDynamicAttachTarget => IDynamicAttachTarget.Pack(builder, _o.AsIDynamicAttachTarget()).Value, 
			TAttachTarget.IEntityAttachTarget => IEntityAttachTarget.Pack(builder, _o.AsIEntityAttachTarget()).Value, 
			TAttachTarget.IPlayerAttachTarget => IPlayerAttachTarget.Pack(builder, _o.AsIPlayerAttachTarget()).Value, 
			TAttachTarget.IPointAttachTarget => IPointAttachTarget.Pack(builder, _o.AsIPointAttachTarget()).Value, 
			_ => 0, 
		};
	}
}
