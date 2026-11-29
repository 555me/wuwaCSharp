using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalMatchBase_UnionUnion
{
	public IElementalMatchBase_Union Type { get; set; }

	public object Value { get; set; }

	public IElementalMatchBase_UnionUnion()
	{
		Type = IElementalMatchBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IElementalMatchBaseT AsIElementalMatchBase()
	{
		return As<IElementalMatchBaseT>();
	}

	public static IElementalMatchBase_UnionUnion FromIElementalMatchBase(IElementalMatchBaseT _ielementalmatchbase)
	{
		return new IElementalMatchBase_UnionUnion
		{
			Type = IElementalMatchBase_Union.IElementalMatchBase,
			Value = _ielementalmatchbase
		};
	}

	public IFireElementalMatchT AsIFireElementalMatch()
	{
		return As<IFireElementalMatchT>();
	}

	public static IElementalMatchBase_UnionUnion FromIFireElementalMatch(IFireElementalMatchT _ifireelementalmatch)
	{
		return new IElementalMatchBase_UnionUnion
		{
			Type = IElementalMatchBase_Union.IFireElementalMatch,
			Value = _ifireelementalmatch
		};
	}

	public IWaterElementalMatchT AsIWaterElementalMatch()
	{
		return As<IWaterElementalMatchT>();
	}

	public static IElementalMatchBase_UnionUnion FromIWaterElementalMatch(IWaterElementalMatchT _iwaterelementalmatch)
	{
		return new IElementalMatchBase_UnionUnion
		{
			Type = IElementalMatchBase_Union.IWaterElementalMatch,
			Value = _iwaterelementalmatch
		};
	}

	public IWoodElementalMatchT AsIWoodElementalMatch()
	{
		return As<IWoodElementalMatchT>();
	}

	public static IElementalMatchBase_UnionUnion FromIWoodElementalMatch(IWoodElementalMatchT _iwoodelementalmatch)
	{
		return new IElementalMatchBase_UnionUnion
		{
			Type = IElementalMatchBase_Union.IWoodElementalMatch,
			Value = _iwoodelementalmatch
		};
	}

	public static int Pack(FlatBufferBuilder builder, IElementalMatchBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IElementalMatchBase_Union.IElementalMatchBase => IElementalMatchBase.Pack(builder, _o.AsIElementalMatchBase()).Value, 
			IElementalMatchBase_Union.IFireElementalMatch => IFireElementalMatch.Pack(builder, _o.AsIFireElementalMatch()).Value, 
			IElementalMatchBase_Union.IWaterElementalMatch => IWaterElementalMatch.Pack(builder, _o.AsIWaterElementalMatch()).Value, 
			IElementalMatchBase_Union.IWoodElementalMatch => IWoodElementalMatch.Pack(builder, _o.AsIWoodElementalMatch()).Value, 
			_ => 0, 
		};
	}
}
