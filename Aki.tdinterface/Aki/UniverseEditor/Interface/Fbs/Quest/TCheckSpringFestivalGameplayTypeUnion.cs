using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TCheckSpringFestivalGameplayTypeUnion
{
	public TCheckSpringFestivalGameplayType Type { get; set; }

	public object Value { get; set; }

	public TCheckSpringFestivalGameplayTypeUnion()
	{
		Type = TCheckSpringFestivalGameplayType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckSpringFestivalGuessJokerCompletedT AsICheckSpringFestivalGuessJokerCompleted()
	{
		return As<ICheckSpringFestivalGuessJokerCompletedT>();
	}

	public static TCheckSpringFestivalGameplayTypeUnion FromICheckSpringFestivalGuessJokerCompleted(ICheckSpringFestivalGuessJokerCompletedT _icheckspringfestivalguessjokercompleted)
	{
		return new TCheckSpringFestivalGameplayTypeUnion
		{
			Type = TCheckSpringFestivalGameplayType.ICheckSpringFestivalGuessJokerCompleted,
			Value = _icheckspringfestivalguessjokercompleted
		};
	}

	public ICheckSpringFestivalMixDrinksCompletedT AsICheckSpringFestivalMixDrinksCompleted()
	{
		return As<ICheckSpringFestivalMixDrinksCompletedT>();
	}

	public static TCheckSpringFestivalGameplayTypeUnion FromICheckSpringFestivalMixDrinksCompleted(ICheckSpringFestivalMixDrinksCompletedT _icheckspringfestivalmixdrinkscompleted)
	{
		return new TCheckSpringFestivalGameplayTypeUnion
		{
			Type = TCheckSpringFestivalGameplayType.ICheckSpringFestivalMixDrinksCompleted,
			Value = _icheckspringfestivalmixdrinkscompleted
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckSpringFestivalGameplayTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckSpringFestivalGameplayType.ICheckSpringFestivalGuessJokerCompleted => ICheckSpringFestivalGuessJokerCompleted.Pack(builder, _o.AsICheckSpringFestivalGuessJokerCompleted()).Value, 
			TCheckSpringFestivalGameplayType.ICheckSpringFestivalMixDrinksCompleted => ICheckSpringFestivalMixDrinksCompleted.Pack(builder, _o.AsICheckSpringFestivalMixDrinksCompleted()).Value, 
			_ => 0, 
		};
	}
}
