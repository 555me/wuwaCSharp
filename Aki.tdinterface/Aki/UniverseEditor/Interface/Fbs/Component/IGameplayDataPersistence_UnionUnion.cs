using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGameplayDataPersistence_UnionUnion
{
	public IGameplayDataPersistence_Union Type { get; set; }

	public object Value { get; set; }

	public IGameplayDataPersistence_UnionUnion()
	{
		Type = IGameplayDataPersistence_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGameplayDataPersistenceT AsIGameplayDataPersistence()
	{
		return As<IGameplayDataPersistenceT>();
	}

	public static IGameplayDataPersistence_UnionUnion FromIGameplayDataPersistence(IGameplayDataPersistenceT _igameplaydatapersistence)
	{
		return new IGameplayDataPersistence_UnionUnion
		{
			Type = IGameplayDataPersistence_Union.IGameplayDataPersistence,
			Value = _igameplaydatapersistence
		};
	}

	public IGameplayDataPersistenceTetrisBoardGameT AsIGameplayDataPersistenceTetrisBoardGame()
	{
		return As<IGameplayDataPersistenceTetrisBoardGameT>();
	}

	public static IGameplayDataPersistence_UnionUnion FromIGameplayDataPersistenceTetrisBoardGame(IGameplayDataPersistenceTetrisBoardGameT _igameplaydatapersistencetetrisboardgame)
	{
		return new IGameplayDataPersistence_UnionUnion
		{
			Type = IGameplayDataPersistence_Union.IGameplayDataPersistenceTetrisBoardGame,
			Value = _igameplaydatapersistencetetrisboardgame
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGameplayDataPersistence_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGameplayDataPersistence_Union.IGameplayDataPersistence => IGameplayDataPersistence.Pack(builder, _o.AsIGameplayDataPersistence()).Value, 
			IGameplayDataPersistence_Union.IGameplayDataPersistenceTetrisBoardGame => IGameplayDataPersistenceTetrisBoardGame.Pack(builder, _o.AsIGameplayDataPersistenceTetrisBoardGame()).Value, 
			_ => 0, 
		};
	}
}
