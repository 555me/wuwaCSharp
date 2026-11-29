using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractEntityPartBindBase_UnionUnion
{
	public IInteractEntityPartBindBase_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractEntityPartBindBase_UnionUnion()
	{
		Type = IInteractEntityPartBindBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractEntityPartBindBaseT AsIInteractEntityPartBindBase()
	{
		return As<IInteractEntityPartBindBaseT>();
	}

	public static IInteractEntityPartBindBase_UnionUnion FromIInteractEntityPartBindBase(IInteractEntityPartBindBaseT _iinteractentitypartbindbase)
	{
		return new IInteractEntityPartBindBase_UnionUnion
		{
			Type = IInteractEntityPartBindBase_Union.IInteractEntityPartBindBase,
			Value = _iinteractentitypartbindbase
		};
	}

	public IInteractEntityPartPrefabBindT AsIInteractEntityPartPrefabBind()
	{
		return As<IInteractEntityPartPrefabBindT>();
	}

	public static IInteractEntityPartBindBase_UnionUnion FromIInteractEntityPartPrefabBind(IInteractEntityPartPrefabBindT _iinteractentitypartprefabbind)
	{
		return new IInteractEntityPartBindBase_UnionUnion
		{
			Type = IInteractEntityPartBindBase_Union.IInteractEntityPartPrefabBind,
			Value = _iinteractentitypartprefabbind
		};
	}

	public IInteractEntityPartModelBindT AsIInteractEntityPartModelBind()
	{
		return As<IInteractEntityPartModelBindT>();
	}

	public static IInteractEntityPartBindBase_UnionUnion FromIInteractEntityPartModelBind(IInteractEntityPartModelBindT _iinteractentitypartmodelbind)
	{
		return new IInteractEntityPartBindBase_UnionUnion
		{
			Type = IInteractEntityPartBindBase_Union.IInteractEntityPartModelBind,
			Value = _iinteractentitypartmodelbind
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractEntityPartBindBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractEntityPartBindBase_Union.IInteractEntityPartBindBase => IInteractEntityPartBindBase.Pack(builder, _o.AsIInteractEntityPartBindBase()).Value, 
			IInteractEntityPartBindBase_Union.IInteractEntityPartPrefabBind => IInteractEntityPartPrefabBind.Pack(builder, _o.AsIInteractEntityPartPrefabBind()).Value, 
			IInteractEntityPartBindBase_Union.IInteractEntityPartModelBind => IInteractEntityPartModelBind.Pack(builder, _o.AsIInteractEntityPartModelBind()).Value, 
			_ => 0, 
		};
	}
}
