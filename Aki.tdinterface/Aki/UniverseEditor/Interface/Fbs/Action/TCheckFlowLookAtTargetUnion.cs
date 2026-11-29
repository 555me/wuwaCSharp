using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCheckFlowLookAtTargetUnion
{
	public TCheckFlowLookAtTarget Type { get; set; }

	public object Value { get; set; }

	public TCheckFlowLookAtTargetUnion()
	{
		Type = TCheckFlowLookAtTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckFlowLookAtEntityT AsICheckFlowLookAtEntity()
	{
		return As<ICheckFlowLookAtEntityT>();
	}

	public static TCheckFlowLookAtTargetUnion FromICheckFlowLookAtEntity(ICheckFlowLookAtEntityT _icheckflowlookatentity)
	{
		return new TCheckFlowLookAtTargetUnion
		{
			Type = TCheckFlowLookAtTarget.ICheckFlowLookAtEntity,
			Value = _icheckflowlookatentity
		};
	}

	public ICheckFlowLookAtPlayerT AsICheckFlowLookAtPlayer()
	{
		return As<ICheckFlowLookAtPlayerT>();
	}

	public static TCheckFlowLookAtTargetUnion FromICheckFlowLookAtPlayer(ICheckFlowLookAtPlayerT _icheckflowlookatplayer)
	{
		return new TCheckFlowLookAtTargetUnion
		{
			Type = TCheckFlowLookAtTarget.ICheckFlowLookAtPlayer,
			Value = _icheckflowlookatplayer
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckFlowLookAtTargetUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckFlowLookAtTarget.ICheckFlowLookAtEntity => ICheckFlowLookAtEntity.Pack(builder, _o.AsICheckFlowLookAtEntity()).Value, 
			TCheckFlowLookAtTarget.ICheckFlowLookAtPlayer => ICheckFlowLookAtPlayer.Pack(builder, _o.AsICheckFlowLookAtPlayer()).Value, 
			_ => 0, 
		};
	}
}
