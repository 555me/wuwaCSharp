using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TDefaultLookAtTypeUnion
{
	public TDefaultLookAtType Type { get; set; }

	public object Value { get; set; }

	public TDefaultLookAtTypeUnion()
	{
		Type = TDefaultLookAtType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILookAtBubbleEntityT AsILookAtBubbleEntity()
	{
		return As<ILookAtBubbleEntityT>();
	}

	public static TDefaultLookAtTypeUnion FromILookAtBubbleEntity(ILookAtBubbleEntityT _ilookatbubbleentity)
	{
		return new TDefaultLookAtTypeUnion
		{
			Type = TDefaultLookAtType.ILookAtBubbleEntity,
			Value = _ilookatbubbleentity
		};
	}

	public ILookAtTargetT AsILookAtTarget()
	{
		return As<ILookAtTargetT>();
	}

	public static TDefaultLookAtTypeUnion FromILookAtTarget(ILookAtTargetT _ilookattarget)
	{
		return new TDefaultLookAtTypeUnion
		{
			Type = TDefaultLookAtType.ILookAtTarget,
			Value = _ilookattarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDefaultLookAtTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDefaultLookAtType.ILookAtBubbleEntity => ILookAtBubbleEntity.Pack(builder, _o.AsILookAtBubbleEntity()).Value, 
			TDefaultLookAtType.ILookAtTarget => ILookAtTarget.Pack(builder, _o.AsILookAtTarget()).Value, 
			_ => 0, 
		};
	}
}
