using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechHookInteractType_UnionUnion
{
	public IMechHookInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IMechHookInteractType_UnionUnion()
	{
		Type = IMechHookInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechHookInteractTypeT AsIMechHookInteractType()
	{
		return As<IMechHookInteractTypeT>();
	}

	public static IMechHookInteractType_UnionUnion FromIMechHookInteractType(IMechHookInteractTypeT _imechhookinteracttype)
	{
		return new IMechHookInteractType_UnionUnion
		{
			Type = IMechHookInteractType_Union.IMechHookInteractType,
			Value = _imechhookinteracttype
		};
	}

	public IMechBurrowHookInteractT AsIMechBurrowHookInteract()
	{
		return As<IMechBurrowHookInteractT>();
	}

	public static IMechHookInteractType_UnionUnion FromIMechBurrowHookInteract(IMechBurrowHookInteractT _imechburrowhookinteract)
	{
		return new IMechHookInteractType_UnionUnion
		{
			Type = IMechHookInteractType_Union.IMechBurrowHookInteract,
			Value = _imechburrowhookinteract
		};
	}

	public IMechFixedPointHookInteractT AsIMechFixedPointHookInteract()
	{
		return As<IMechFixedPointHookInteractT>();
	}

	public static IMechHookInteractType_UnionUnion FromIMechFixedPointHookInteract(IMechFixedPointHookInteractT _imechfixedpointhookinteract)
	{
		return new IMechHookInteractType_UnionUnion
		{
			Type = IMechHookInteractType_Union.IMechFixedPointHookInteract,
			Value = _imechfixedpointhookinteract
		};
	}

	public IMechPullHookInteractT AsIMechPullHookInteract()
	{
		return As<IMechPullHookInteractT>();
	}

	public static IMechHookInteractType_UnionUnion FromIMechPullHookInteract(IMechPullHookInteractT _imechpullhookinteract)
	{
		return new IMechHookInteractType_UnionUnion
		{
			Type = IMechHookInteractType_Union.IMechPullHookInteract,
			Value = _imechpullhookinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMechHookInteractType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMechHookInteractType_Union.IMechHookInteractType => IMechHookInteractType.Pack(builder, _o.AsIMechHookInteractType()).Value, 
			IMechHookInteractType_Union.IMechBurrowHookInteract => IMechBurrowHookInteract.Pack(builder, _o.AsIMechBurrowHookInteract()).Value, 
			IMechHookInteractType_Union.IMechFixedPointHookInteract => IMechFixedPointHookInteract.Pack(builder, _o.AsIMechFixedPointHookInteract()).Value, 
			IMechHookInteractType_Union.IMechPullHookInteract => IMechPullHookInteract.Pack(builder, _o.AsIMechPullHookInteract()).Value, 
			_ => 0, 
		};
	}
}
