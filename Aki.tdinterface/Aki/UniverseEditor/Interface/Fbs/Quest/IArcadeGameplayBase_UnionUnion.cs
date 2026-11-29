using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IArcadeGameplayBase_UnionUnion
{
	public IArcadeGameplayBase_Union Type { get; set; }

	public object Value { get; set; }

	public IArcadeGameplayBase_UnionUnion()
	{
		Type = IArcadeGameplayBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IArcadeGameplayBaseT AsIArcadeGameplayBase()
	{
		return As<IArcadeGameplayBaseT>();
	}

	public static IArcadeGameplayBase_UnionUnion FromIArcadeGameplayBase(IArcadeGameplayBaseT _iarcadegameplaybase)
	{
		return new IArcadeGameplayBase_UnionUnion
		{
			Type = IArcadeGameplayBase_Union.IArcadeGameplayBase,
			Value = _iarcadegameplaybase
		};
	}

	public IArcadeGameplayDropCatchT AsIArcadeGameplayDropCatch()
	{
		return As<IArcadeGameplayDropCatchT>();
	}

	public static IArcadeGameplayBase_UnionUnion FromIArcadeGameplayDropCatch(IArcadeGameplayDropCatchT _iarcadegameplaydropcatch)
	{
		return new IArcadeGameplayBase_UnionUnion
		{
			Type = IArcadeGameplayBase_Union.IArcadeGameplayDropCatch,
			Value = _iarcadegameplaydropcatch
		};
	}

	public IArcadeGameplayTetrisBoardGameT AsIArcadeGameplayTetrisBoardGame()
	{
		return As<IArcadeGameplayTetrisBoardGameT>();
	}

	public static IArcadeGameplayBase_UnionUnion FromIArcadeGameplayTetrisBoardGame(IArcadeGameplayTetrisBoardGameT _iarcadegameplaytetrisboardgame)
	{
		return new IArcadeGameplayBase_UnionUnion
		{
			Type = IArcadeGameplayBase_Union.IArcadeGameplayTetrisBoardGame,
			Value = _iarcadegameplaytetrisboardgame
		};
	}

	public static int Pack(FlatBufferBuilder builder, IArcadeGameplayBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IArcadeGameplayBase_Union.IArcadeGameplayBase => IArcadeGameplayBase.Pack(builder, _o.AsIArcadeGameplayBase()).Value, 
			IArcadeGameplayBase_Union.IArcadeGameplayDropCatch => IArcadeGameplayDropCatch.Pack(builder, _o.AsIArcadeGameplayDropCatch()).Value, 
			IArcadeGameplayBase_Union.IArcadeGameplayTetrisBoardGame => IArcadeGameplayTetrisBoardGame.Pack(builder, _o.AsIArcadeGameplayTetrisBoardGame()).Value, 
			_ => 0, 
		};
	}
}
