using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpecialCustomLoadingOption_UnionUnion
{
	public ISpecialCustomLoadingOption_Union Type { get; set; }

	public object Value { get; set; }

	public ISpecialCustomLoadingOption_UnionUnion()
	{
		Type = ISpecialCustomLoadingOption_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpecialCustomLoadingOptionT AsISpecialCustomLoadingOption()
	{
		return As<ISpecialCustomLoadingOptionT>();
	}

	public static ISpecialCustomLoadingOption_UnionUnion FromISpecialCustomLoadingOption(ISpecialCustomLoadingOptionT _ispecialcustomloadingoption)
	{
		return new ISpecialCustomLoadingOption_UnionUnion
		{
			Type = ISpecialCustomLoadingOption_Union.ISpecialCustomLoadingOption,
			Value = _ispecialcustomloadingoption
		};
	}

	public IHonamiStoryCustomLoadingT AsIHonamiStoryCustomLoading()
	{
		return As<IHonamiStoryCustomLoadingT>();
	}

	public static ISpecialCustomLoadingOption_UnionUnion FromIHonamiStoryCustomLoading(IHonamiStoryCustomLoadingT _ihonamistorycustomloading)
	{
		return new ISpecialCustomLoadingOption_UnionUnion
		{
			Type = ISpecialCustomLoadingOption_Union.IHonamiStoryCustomLoading,
			Value = _ihonamistorycustomloading
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpecialCustomLoadingOption_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpecialCustomLoadingOption_Union.ISpecialCustomLoadingOption => ISpecialCustomLoadingOption.Pack(builder, _o.AsISpecialCustomLoadingOption()).Value, 
			ISpecialCustomLoadingOption_Union.IHonamiStoryCustomLoading => IHonamiStoryCustomLoading.Pack(builder, _o.AsIHonamiStoryCustomLoading()).Value, 
			_ => 0, 
		};
	}
}
