using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dEffectBase_UnionUnion
{
	public IGraph3dEffectBase_Union Type { get; set; }

	public object Value { get; set; }

	public IGraph3dEffectBase_UnionUnion()
	{
		Type = IGraph3dEffectBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGraph3dEffectBaseT AsIGraph3dEffectBase()
	{
		return As<IGraph3dEffectBaseT>();
	}

	public static IGraph3dEffectBase_UnionUnion FromIGraph3dEffectBase(IGraph3dEffectBaseT _igraph3deffectbase)
	{
		return new IGraph3dEffectBase_UnionUnion
		{
			Type = IGraph3dEffectBase_Union.IGraph3dEffectBase,
			Value = _igraph3deffectbase
		};
	}

	public IFireBoxFishEffectT AsIFireBoxFishEffect()
	{
		return As<IFireBoxFishEffectT>();
	}

	public static IGraph3dEffectBase_UnionUnion FromIFireBoxFishEffect(IFireBoxFishEffectT _ifireboxfisheffect)
	{
		return new IGraph3dEffectBase_UnionUnion
		{
			Type = IGraph3dEffectBase_Union.IFireBoxFishEffect,
			Value = _ifireboxfisheffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGraph3dEffectBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGraph3dEffectBase_Union.IGraph3dEffectBase => IGraph3dEffectBase.Pack(builder, _o.AsIGraph3dEffectBase()).Value, 
			IGraph3dEffectBase_Union.IFireBoxFishEffect => IFireBoxFishEffect.Pack(builder, _o.AsIFireBoxFishEffect()).Value, 
			_ => 0, 
		};
	}
}
