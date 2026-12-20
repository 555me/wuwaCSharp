using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGameplayDataPersistenceTetrisBoardGame : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDataPersistenceGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDataPersistenceGameplayType.TetrisBoardGame;
			}
			return (EDataPersistenceGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef HighestScoreSyncVarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IGameplayDataPersistenceTetrisBoardGame GetRootAsIGameplayDataPersistenceTetrisBoardGame(ByteBuffer _bb)
	{
		return GetRootAsIGameplayDataPersistenceTetrisBoardGame(_bb, default);
	}

	public static IGameplayDataPersistenceTetrisBoardGame GetRootAsIGameplayDataPersistenceTetrisBoardGame(ByteBuffer _bb, IGameplayDataPersistenceTetrisBoardGame obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameplayDataPersistenceTetrisBoardGame __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HighestScoreSyncVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef HighestScoreSyncVarAsIConstVarRef()
	{
		return this.HighestScoreSyncVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef HighestScoreSyncVarAsIGlobalVarRef()
	{
		return this.HighestScoreSyncVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef HighestScoreSyncVarAsIOtherVarRef()
	{
		return this.HighestScoreSyncVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef HighestScoreSyncVarAsISelfVarRef()
	{
		return this.HighestScoreSyncVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef HighestScoreSyncVarAsISystemVarRef()
	{
		return this.HighestScoreSyncVar<ISystemVarRef>().Value;
	}
}
