using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenMechaStuntTrackChallengeResultWithReturn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemType.Shop;
			}
			return (ESystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef ScoreType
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

	public int RankS
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RankA
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RankB
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TVarRef ReturnVarType
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IOpenMechaStuntTrackChallengeResultWithReturn GetRootAsIOpenMechaStuntTrackChallengeResultWithReturn(ByteBuffer _bb)
	{
		return GetRootAsIOpenMechaStuntTrackChallengeResultWithReturn(_bb, default);
	}

	public static IOpenMechaStuntTrackChallengeResultWithReturn GetRootAsIOpenMechaStuntTrackChallengeResultWithReturn(ByteBuffer _bb, IOpenMechaStuntTrackChallengeResultWithReturn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenMechaStuntTrackChallengeResultWithReturn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Score<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ScoreAsIConstVarRef()
	{
		return this.Score<IConstVarRef>().Value;
	}

	public IGlobalVarRef ScoreAsIGlobalVarRef()
	{
		return this.Score<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ScoreAsIOtherVarRef()
	{
		return this.Score<IOtherVarRef>().Value;
	}

	public ISelfVarRef ScoreAsISelfVarRef()
	{
		return this.Score<ISelfVarRef>().Value;
	}

	public ISystemVarRef ScoreAsISystemVarRef()
	{
		return this.Score<ISystemVarRef>().Value;
	}

	public TTable? ReturnVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ReturnVarAsIConstVarRef()
	{
		return this.ReturnVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef ReturnVarAsIGlobalVarRef()
	{
		return this.ReturnVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ReturnVarAsIOtherVarRef()
	{
		return this.ReturnVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef ReturnVarAsISelfVarRef()
	{
		return this.ReturnVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef ReturnVarAsISystemVarRef()
	{
		return this.ReturnVar<ISystemVarRef>().Value;
	}

	public static Offset<IOpenMechaStuntTrackChallengeResultWithReturn> CreateIOpenMechaStuntTrackChallengeResultWithReturn(FlatBufferBuilder builder, ESystemType Type = ESystemType.Shop, TVarRef Score_type = TVarRef.NONE, int ScoreOffset = 0, int RankS = 0, int RankA = 0, int RankB = 0, TVarRef ReturnVar_type = TVarRef.NONE, int ReturnVarOffset = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddReturnVar(builder, ReturnVarOffset);
		AddRankB(builder, RankB);
		AddRankA(builder, RankA);
		AddRankS(builder, RankS);
		AddScore(builder, ScoreOffset);
		AddReturnVarType(builder, ReturnVar_type);
		AddScoreType(builder, Score_type);
		AddType(builder, Type);
		return EndIOpenMechaStuntTrackChallengeResultWithReturn(builder);
	}

	public static void StartIOpenMechaStuntTrackChallengeResultWithReturn(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScoreType(FlatBufferBuilder builder, TVarRef scoreType)
	{
		builder.AddByte(1, (byte)scoreType, (byte)0);
	}

	public static void AddScore(FlatBufferBuilder builder, int scoreOffset)
	{
		builder.AddOffset(2, scoreOffset, 0);
	}

	public static void AddRankS(FlatBufferBuilder builder, int rankS)
	{
		builder.AddInt(3, rankS, 0);
	}

	public static void AddRankA(FlatBufferBuilder builder, int rankA)
	{
		builder.AddInt(4, rankA, 0);
	}

	public static void AddRankB(FlatBufferBuilder builder, int rankB)
	{
		builder.AddInt(5, rankB, 0);
	}

	public static void AddReturnVarType(FlatBufferBuilder builder, TVarRef returnVarType)
	{
		builder.AddByte(6, (byte)returnVarType, (byte)0);
	}

	public static void AddReturnVar(FlatBufferBuilder builder, int returnVarOffset)
	{
		builder.AddOffset(7, returnVarOffset, 0);
	}

	public static Offset<IOpenMechaStuntTrackChallengeResultWithReturn> EndIOpenMechaStuntTrackChallengeResultWithReturn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenMechaStuntTrackChallengeResultWithReturn>(builder.EndTable());
	}

	public IOpenMechaStuntTrackChallengeResultWithReturnT UnPack()
	{
		IOpenMechaStuntTrackChallengeResultWithReturnT openMechaStuntTrackChallengeResultWithReturnT = new IOpenMechaStuntTrackChallengeResultWithReturnT();
		UnPackTo(openMechaStuntTrackChallengeResultWithReturnT);
		return openMechaStuntTrackChallengeResultWithReturnT;
	}

	public void UnPackTo(IOpenMechaStuntTrackChallengeResultWithReturnT _o)
	{
		_o.Type = Type;
		_o.Score = new TVarRefUnion();
		_o.Score.Type = ScoreType;
		switch (ScoreType)
		{
		case TVarRef.IConstVarRef:
			_o.Score.Value = (this.Score<IConstVarRef>().HasValue ? this.Score<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Score.Value = (this.Score<IGlobalVarRef>().HasValue ? this.Score<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Score.Value = (this.Score<IOtherVarRef>().HasValue ? this.Score<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Score.Value = (this.Score<ISelfVarRef>().HasValue ? this.Score<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Score.Value = (this.Score<ISystemVarRef>().HasValue ? this.Score<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.RankS = RankS;
		_o.RankA = RankA;
		_o.RankB = RankB;
		_o.ReturnVar = new TVarRefUnion();
		_o.ReturnVar.Type = ReturnVarType;
		switch (ReturnVarType)
		{
		case TVarRef.IConstVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<IConstVarRef>().HasValue ? this.ReturnVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<IGlobalVarRef>().HasValue ? this.ReturnVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<IOtherVarRef>().HasValue ? this.ReturnVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<ISelfVarRef>().HasValue ? this.ReturnVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.ReturnVar.Value = (this.ReturnVar<ISystemVarRef>().HasValue ? this.ReturnVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IOpenMechaStuntTrackChallengeResultWithReturn> Pack(FlatBufferBuilder builder, IOpenMechaStuntTrackChallengeResultWithReturnT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef score_type = ((_o.Score != null) ? _o.Score.Type : TVarRef.NONE);
		int scoreOffset = ((_o.Score != null) ? TVarRefUnion.Pack(builder, _o.Score) : 0);
		TVarRef returnVar_type = ((_o.ReturnVar != null) ? _o.ReturnVar.Type : TVarRef.NONE);
		int returnVarOffset = ((_o.ReturnVar != null) ? TVarRefUnion.Pack(builder, _o.ReturnVar) : 0);
		return CreateIOpenMechaStuntTrackChallengeResultWithReturn(builder, _o.Type, score_type, scoreOffset, _o.RankS, _o.RankA, _o.RankB, returnVar_type, returnVarOffset);
	}
}
