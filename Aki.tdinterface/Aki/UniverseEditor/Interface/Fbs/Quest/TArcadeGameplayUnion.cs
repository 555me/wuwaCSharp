using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TArcadeGameplayUnion
{
	public TArcadeGameplay Type { get; set; }

	public object Value { get; set; }

	public TArcadeGameplayUnion()
	{
		Type = TArcadeGameplay.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IArcadeGameplayDropCatchT AsIArcadeGameplayDropCatch()
	{
		return As<IArcadeGameplayDropCatchT>();
	}

	public static TArcadeGameplayUnion FromIArcadeGameplayDropCatch(IArcadeGameplayDropCatchT _iarcadegameplaydropcatch)
	{
		return new TArcadeGameplayUnion
		{
			Type = TArcadeGameplay.IArcadeGameplayDropCatch,
			Value = _iarcadegameplaydropcatch
		};
	}

	public IArcadeGameplayTetrisBoardGameT AsIArcadeGameplayTetrisBoardGame()
	{
		return As<IArcadeGameplayTetrisBoardGameT>();
	}

	public static TArcadeGameplayUnion FromIArcadeGameplayTetrisBoardGame(IArcadeGameplayTetrisBoardGameT _iarcadegameplaytetrisboardgame)
	{
		return new TArcadeGameplayUnion
		{
			Type = TArcadeGameplay.IArcadeGameplayTetrisBoardGame,
			Value = _iarcadegameplaytetrisboardgame
		};
	}

	public static int Pack(FlatBufferBuilder builder, TArcadeGameplayUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TArcadeGameplay.IArcadeGameplayDropCatch => IArcadeGameplayDropCatch.Pack(builder, _o.AsIArcadeGameplayDropCatch()).Value, 
			TArcadeGameplay.IArcadeGameplayTetrisBoardGame => IArcadeGameplayTetrisBoardGame.Pack(builder, _o.AsIArcadeGameplayTetrisBoardGame()).Value, 
			_ => 0, 
		};
	}
}
