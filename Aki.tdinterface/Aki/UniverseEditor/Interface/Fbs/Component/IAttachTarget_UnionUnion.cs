using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTarget_UnionUnion
{
	public IAttachTarget_Union Type { get; set; }

	public object Value { get; set; }

	public IAttachTarget_UnionUnion()
	{
		Type = IAttachTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAttachTargetT AsIAttachTarget()
	{
		return As<IAttachTargetT>();
	}

	public static IAttachTarget_UnionUnion FromIAttachTarget(IAttachTargetT _iattachtarget)
	{
		return new IAttachTarget_UnionUnion
		{
			Type = IAttachTarget_Union.IAttachTarget,
			Value = _iattachtarget
		};
	}

	public IActorAttachTargetT AsIActorAttachTarget()
	{
		return As<IActorAttachTargetT>();
	}

	public static IAttachTarget_UnionUnion FromIActorAttachTarget(IActorAttachTargetT _iactorattachtarget)
	{
		return new IAttachTarget_UnionUnion
		{
			Type = IAttachTarget_Union.IActorAttachTarget,
			Value = _iactorattachtarget
		};
	}

	public IEntityAttachTargetT AsIEntityAttachTarget()
	{
		return As<IEntityAttachTargetT>();
	}

	public static IAttachTarget_UnionUnion FromIEntityAttachTarget(IEntityAttachTargetT _ientityattachtarget)
	{
		return new IAttachTarget_UnionUnion
		{
			Type = IAttachTarget_Union.IEntityAttachTarget,
			Value = _ientityattachtarget
		};
	}

	public IDynamicAttachTargetT AsIDynamicAttachTarget()
	{
		return As<IDynamicAttachTargetT>();
	}

	public static IAttachTarget_UnionUnion FromIDynamicAttachTarget(IDynamicAttachTargetT _idynamicattachtarget)
	{
		return new IAttachTarget_UnionUnion
		{
			Type = IAttachTarget_Union.IDynamicAttachTarget,
			Value = _idynamicattachtarget
		};
	}

	public IPlayerAttachTargetT AsIPlayerAttachTarget()
	{
		return As<IPlayerAttachTargetT>();
	}

	public static IAttachTarget_UnionUnion FromIPlayerAttachTarget(IPlayerAttachTargetT _iplayerattachtarget)
	{
		return new IAttachTarget_UnionUnion
		{
			Type = IAttachTarget_Union.IPlayerAttachTarget,
			Value = _iplayerattachtarget
		};
	}

	public IPointAttachTargetT AsIPointAttachTarget()
	{
		return As<IPointAttachTargetT>();
	}

	public static IAttachTarget_UnionUnion FromIPointAttachTarget(IPointAttachTargetT _ipointattachtarget)
	{
		return new IAttachTarget_UnionUnion
		{
			Type = IAttachTarget_Union.IPointAttachTarget,
			Value = _ipointattachtarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAttachTarget_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAttachTarget_Union.IAttachTarget => IAttachTarget.Pack(builder, _o.AsIAttachTarget()).Value, 
			IAttachTarget_Union.IActorAttachTarget => IActorAttachTarget.Pack(builder, _o.AsIActorAttachTarget()).Value, 
			IAttachTarget_Union.IEntityAttachTarget => IEntityAttachTarget.Pack(builder, _o.AsIEntityAttachTarget()).Value, 
			IAttachTarget_Union.IDynamicAttachTarget => IDynamicAttachTarget.Pack(builder, _o.AsIDynamicAttachTarget()).Value, 
			IAttachTarget_Union.IPlayerAttachTarget => IPlayerAttachTarget.Pack(builder, _o.AsIPlayerAttachTarget()).Value, 
			IAttachTarget_Union.IPointAttachTarget => IPointAttachTarget.Pack(builder, _o.AsIPointAttachTarget()).Value, 
			_ => 0, 
		};
	}
}
