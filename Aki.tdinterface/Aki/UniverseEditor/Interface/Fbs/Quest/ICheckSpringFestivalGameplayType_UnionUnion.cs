using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckSpringFestivalGameplayType_UnionUnion
{
	public ICheckSpringFestivalGameplayType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckSpringFestivalGameplayType_UnionUnion()
	{
		Type = ICheckSpringFestivalGameplayType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckSpringFestivalGameplayTypeT AsICheckSpringFestivalGameplayType()
	{
		return As<ICheckSpringFestivalGameplayTypeT>();
	}

	public static ICheckSpringFestivalGameplayType_UnionUnion FromICheckSpringFestivalGameplayType(ICheckSpringFestivalGameplayTypeT _icheckspringfestivalgameplaytype)
	{
		return new ICheckSpringFestivalGameplayType_UnionUnion
		{
			Type = ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalGameplayType,
			Value = _icheckspringfestivalgameplaytype
		};
	}

	public ICheckSpringFestivalMixDrinksCompletedT AsICheckSpringFestivalMixDrinksCompleted()
	{
		return As<ICheckSpringFestivalMixDrinksCompletedT>();
	}

	public static ICheckSpringFestivalGameplayType_UnionUnion FromICheckSpringFestivalMixDrinksCompleted(ICheckSpringFestivalMixDrinksCompletedT _icheckspringfestivalmixdrinkscompleted)
	{
		return new ICheckSpringFestivalGameplayType_UnionUnion
		{
			Type = ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalMixDrinksCompleted,
			Value = _icheckspringfestivalmixdrinkscompleted
		};
	}

	public ICheckSpringFestivalGuessJokerCompletedT AsICheckSpringFestivalGuessJokerCompleted()
	{
		return As<ICheckSpringFestivalGuessJokerCompletedT>();
	}

	public static ICheckSpringFestivalGameplayType_UnionUnion FromICheckSpringFestivalGuessJokerCompleted(ICheckSpringFestivalGuessJokerCompletedT _icheckspringfestivalguessjokercompleted)
	{
		return new ICheckSpringFestivalGameplayType_UnionUnion
		{
			Type = ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalGuessJokerCompleted,
			Value = _icheckspringfestivalguessjokercompleted
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckSpringFestivalGameplayType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalGameplayType => ICheckSpringFestivalGameplayType.Pack(builder, _o.AsICheckSpringFestivalGameplayType()).Value, 
			ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalMixDrinksCompleted => ICheckSpringFestivalMixDrinksCompleted.Pack(builder, _o.AsICheckSpringFestivalMixDrinksCompleted()).Value, 
			ICheckSpringFestivalGameplayType_Union.ICheckSpringFestivalGuessJokerCompleted => ICheckSpringFestivalGuessJokerCompleted.Pack(builder, _o.AsICheckSpringFestivalGuessJokerCompleted()).Value, 
			_ => 0, 
		};
	}
}
