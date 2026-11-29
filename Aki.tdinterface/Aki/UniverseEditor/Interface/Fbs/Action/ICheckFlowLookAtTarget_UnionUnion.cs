using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckFlowLookAtTarget_UnionUnion
{
	public ICheckFlowLookAtTarget_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckFlowLookAtTarget_UnionUnion()
	{
		Type = ICheckFlowLookAtTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckFlowLookAtTargetT AsICheckFlowLookAtTarget()
	{
		return As<ICheckFlowLookAtTargetT>();
	}

	public static ICheckFlowLookAtTarget_UnionUnion FromICheckFlowLookAtTarget(ICheckFlowLookAtTargetT _icheckflowlookattarget)
	{
		return new ICheckFlowLookAtTarget_UnionUnion
		{
			Type = ICheckFlowLookAtTarget_Union.ICheckFlowLookAtTarget,
			Value = _icheckflowlookattarget
		};
	}

	public ICheckFlowLookAtEntityT AsICheckFlowLookAtEntity()
	{
		return As<ICheckFlowLookAtEntityT>();
	}

	public static ICheckFlowLookAtTarget_UnionUnion FromICheckFlowLookAtEntity(ICheckFlowLookAtEntityT _icheckflowlookatentity)
	{
		return new ICheckFlowLookAtTarget_UnionUnion
		{
			Type = ICheckFlowLookAtTarget_Union.ICheckFlowLookAtEntity,
			Value = _icheckflowlookatentity
		};
	}

	public ICheckFlowLookAtPlayerT AsICheckFlowLookAtPlayer()
	{
		return As<ICheckFlowLookAtPlayerT>();
	}

	public static ICheckFlowLookAtTarget_UnionUnion FromICheckFlowLookAtPlayer(ICheckFlowLookAtPlayerT _icheckflowlookatplayer)
	{
		return new ICheckFlowLookAtTarget_UnionUnion
		{
			Type = ICheckFlowLookAtTarget_Union.ICheckFlowLookAtPlayer,
			Value = _icheckflowlookatplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckFlowLookAtTarget_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckFlowLookAtTarget_Union.ICheckFlowLookAtTarget => ICheckFlowLookAtTarget.Pack(builder, _o.AsICheckFlowLookAtTarget()).Value, 
			ICheckFlowLookAtTarget_Union.ICheckFlowLookAtEntity => ICheckFlowLookAtEntity.Pack(builder, _o.AsICheckFlowLookAtEntity()).Value, 
			ICheckFlowLookAtTarget_Union.ICheckFlowLookAtPlayer => ICheckFlowLookAtPlayer.Pack(builder, _o.AsICheckFlowLookAtPlayer()).Value, 
			_ => 0, 
		};
	}
}
