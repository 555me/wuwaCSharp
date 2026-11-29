using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TInteractEntityPartBindUnion
{
	public TInteractEntityPartBind Type { get; set; }

	public object Value { get; set; }

	public TInteractEntityPartBindUnion()
	{
		Type = TInteractEntityPartBind.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractEntityPartModelBindT AsIInteractEntityPartModelBind()
	{
		return As<IInteractEntityPartModelBindT>();
	}

	public static TInteractEntityPartBindUnion FromIInteractEntityPartModelBind(IInteractEntityPartModelBindT _iinteractentitypartmodelbind)
	{
		return new TInteractEntityPartBindUnion
		{
			Type = TInteractEntityPartBind.IInteractEntityPartModelBind,
			Value = _iinteractentitypartmodelbind
		};
	}

	public IInteractEntityPartPrefabBindT AsIInteractEntityPartPrefabBind()
	{
		return As<IInteractEntityPartPrefabBindT>();
	}

	public static TInteractEntityPartBindUnion FromIInteractEntityPartPrefabBind(IInteractEntityPartPrefabBindT _iinteractentitypartprefabbind)
	{
		return new TInteractEntityPartBindUnion
		{
			Type = TInteractEntityPartBind.IInteractEntityPartPrefabBind,
			Value = _iinteractentitypartprefabbind
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInteractEntityPartBindUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInteractEntityPartBind.IInteractEntityPartModelBind => IInteractEntityPartModelBind.Pack(builder, _o.AsIInteractEntityPartModelBind()).Value, 
			TInteractEntityPartBind.IInteractEntityPartPrefabBind => IInteractEntityPartPrefabBind.Pack(builder, _o.AsIInteractEntityPartPrefabBind()).Value, 
			_ => 0, 
		};
	}
}
