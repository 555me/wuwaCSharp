using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TElementalMatchConfigUnion
{
	public TElementalMatchConfig Type { get; set; }

	public object Value { get; set; }

	public TElementalMatchConfigUnion()
	{
		Type = TElementalMatchConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFireElementalMatchT AsIFireElementalMatch()
	{
		return As<IFireElementalMatchT>();
	}

	public static TElementalMatchConfigUnion FromIFireElementalMatch(IFireElementalMatchT _ifireelementalmatch)
	{
		return new TElementalMatchConfigUnion
		{
			Type = TElementalMatchConfig.IFireElementalMatch,
			Value = _ifireelementalmatch
		};
	}

	public IWaterElementalMatchT AsIWaterElementalMatch()
	{
		return As<IWaterElementalMatchT>();
	}

	public static TElementalMatchConfigUnion FromIWaterElementalMatch(IWaterElementalMatchT _iwaterelementalmatch)
	{
		return new TElementalMatchConfigUnion
		{
			Type = TElementalMatchConfig.IWaterElementalMatch,
			Value = _iwaterelementalmatch
		};
	}

	public IWoodElementalMatchT AsIWoodElementalMatch()
	{
		return As<IWoodElementalMatchT>();
	}

	public static TElementalMatchConfigUnion FromIWoodElementalMatch(IWoodElementalMatchT _iwoodelementalmatch)
	{
		return new TElementalMatchConfigUnion
		{
			Type = TElementalMatchConfig.IWoodElementalMatch,
			Value = _iwoodelementalmatch
		};
	}

	public static int Pack(FlatBufferBuilder builder, TElementalMatchConfigUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TElementalMatchConfig.IFireElementalMatch => IFireElementalMatch.Pack(builder, _o.AsIFireElementalMatch()).Value, 
			TElementalMatchConfig.IWaterElementalMatch => IWaterElementalMatch.Pack(builder, _o.AsIWaterElementalMatch()).Value, 
			TElementalMatchConfig.IWoodElementalMatch => IWoodElementalMatch.Pack(builder, _o.AsIWoodElementalMatch()).Value, 
			_ => 0, 
		};
	}
}
