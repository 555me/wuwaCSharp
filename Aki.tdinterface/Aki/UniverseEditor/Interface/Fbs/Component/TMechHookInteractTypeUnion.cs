using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TMechHookInteractTypeUnion
{
	public TMechHookInteractType Type { get; set; }

	public object Value { get; set; }

	public TMechHookInteractTypeUnion()
	{
		Type = TMechHookInteractType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechBurrowHookInteractT AsIMechBurrowHookInteract()
	{
		return As<IMechBurrowHookInteractT>();
	}

	public static TMechHookInteractTypeUnion FromIMechBurrowHookInteract(IMechBurrowHookInteractT _imechburrowhookinteract)
	{
		return new TMechHookInteractTypeUnion
		{
			Type = TMechHookInteractType.IMechBurrowHookInteract,
			Value = _imechburrowhookinteract
		};
	}

	public IMechFixedPointHookInteractT AsIMechFixedPointHookInteract()
	{
		return As<IMechFixedPointHookInteractT>();
	}

	public static TMechHookInteractTypeUnion FromIMechFixedPointHookInteract(IMechFixedPointHookInteractT _imechfixedpointhookinteract)
	{
		return new TMechHookInteractTypeUnion
		{
			Type = TMechHookInteractType.IMechFixedPointHookInteract,
			Value = _imechfixedpointhookinteract
		};
	}

	public IMechPullHookInteractT AsIMechPullHookInteract()
	{
		return As<IMechPullHookInteractT>();
	}

	public static TMechHookInteractTypeUnion FromIMechPullHookInteract(IMechPullHookInteractT _imechpullhookinteract)
	{
		return new TMechHookInteractTypeUnion
		{
			Type = TMechHookInteractType.IMechPullHookInteract,
			Value = _imechpullhookinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMechHookInteractTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMechHookInteractType.IMechBurrowHookInteract => IMechBurrowHookInteract.Pack(builder, _o.AsIMechBurrowHookInteract()).Value, 
			TMechHookInteractType.IMechFixedPointHookInteract => IMechFixedPointHookInteract.Pack(builder, _o.AsIMechFixedPointHookInteract()).Value, 
			TMechHookInteractType.IMechPullHookInteract => IMechPullHookInteract.Pack(builder, _o.AsIMechPullHookInteract()).Value, 
			_ => 0, 
		};
	}
}
