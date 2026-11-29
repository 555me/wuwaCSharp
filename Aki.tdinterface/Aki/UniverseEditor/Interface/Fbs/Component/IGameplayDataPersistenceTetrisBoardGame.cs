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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IGameplayDataPersistenceTetrisBoardGame> CreateIGameplayDataPersistenceTetrisBoardGame(FlatBufferBuilder builder, EDataPersistenceGameplayType Type = EDataPersistenceGameplayType.TetrisBoardGame, TVarRef HighestScoreSyncVar_type = TVarRef.NONE, int HighestScoreSyncVarOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddHighestScoreSyncVar(builder, HighestScoreSyncVarOffset);
		AddHighestScoreSyncVarType(builder, HighestScoreSyncVar_type);
		AddType(builder, Type);
		return EndIGameplayDataPersistenceTetrisBoardGame(builder);
	}

	public static void StartIGameplayDataPersistenceTetrisBoardGame(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EDataPersistenceGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHighestScoreSyncVarType(FlatBufferBuilder builder, TVarRef highestScoreSyncVarType)
	{
		builder.AddByte(1, (byte)highestScoreSyncVarType, (byte)0);
	}

	public static void AddHighestScoreSyncVar(FlatBufferBuilder builder, int highestScoreSyncVarOffset)
	{
		builder.AddOffset(2, highestScoreSyncVarOffset, 0);
	}

	public static Offset<IGameplayDataPersistenceTetrisBoardGame> EndIGameplayDataPersistenceTetrisBoardGame(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameplayDataPersistenceTetrisBoardGame>(builder.EndTable());
	}

	public IGameplayDataPersistenceTetrisBoardGameT UnPack()
	{
		IGameplayDataPersistenceTetrisBoardGameT gameplayDataPersistenceTetrisBoardGameT = new IGameplayDataPersistenceTetrisBoardGameT();
		UnPackTo(gameplayDataPersistenceTetrisBoardGameT);
		return gameplayDataPersistenceTetrisBoardGameT;
	}

	public void UnPackTo(IGameplayDataPersistenceTetrisBoardGameT _o)
	{
		_o.Type = Type;
		_o.HighestScoreSyncVar = new TVarRefUnion();
		_o.HighestScoreSyncVar.Type = HighestScoreSyncVarType;
		switch (HighestScoreSyncVarType)
		{
		case TVarRef.IConstVarRef:
			_o.HighestScoreSyncVar.Value = (this.HighestScoreSyncVar<IConstVarRef>().HasValue ? this.HighestScoreSyncVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.HighestScoreSyncVar.Value = (this.HighestScoreSyncVar<IGlobalVarRef>().HasValue ? this.HighestScoreSyncVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.HighestScoreSyncVar.Value = (this.HighestScoreSyncVar<IOtherVarRef>().HasValue ? this.HighestScoreSyncVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.HighestScoreSyncVar.Value = (this.HighestScoreSyncVar<ISelfVarRef>().HasValue ? this.HighestScoreSyncVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.HighestScoreSyncVar.Value = (this.HighestScoreSyncVar<ISystemVarRef>().HasValue ? this.HighestScoreSyncVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IGameplayDataPersistenceTetrisBoardGame> Pack(FlatBufferBuilder builder, IGameplayDataPersistenceTetrisBoardGameT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef highestScoreSyncVar_type = ((_o.HighestScoreSyncVar != null) ? _o.HighestScoreSyncVar.Type : TVarRef.NONE);
		int highestScoreSyncVarOffset = ((_o.HighestScoreSyncVar != null) ? TVarRefUnion.Pack(builder, _o.HighestScoreSyncVar) : 0);
		return CreateIGameplayDataPersistenceTetrisBoardGame(builder, _o.Type, highestScoreSyncVar_type, highestScoreSyncVarOffset);
	}
}
