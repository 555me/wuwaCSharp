using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerChallengeTitleTypeBase_UnionUnion
{
	public IRoleTowerChallengeTitleTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRoleTowerChallengeTitleTypeBase_UnionUnion()
	{
		Type = IRoleTowerChallengeTitleTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleTowerChallengeTitleTypeBaseT AsIRoleTowerChallengeTitleTypeBase()
	{
		return As<IRoleTowerChallengeTitleTypeBaseT>();
	}

	public static IRoleTowerChallengeTitleTypeBase_UnionUnion FromIRoleTowerChallengeTitleTypeBase(IRoleTowerChallengeTitleTypeBaseT _iroletowerchallengetitletypebase)
	{
		return new IRoleTowerChallengeTitleTypeBase_UnionUnion
		{
			Type = IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleTypeBase,
			Value = _iroletowerchallengetitletypebase
		};
	}

	public IRoleTowerChallengeTitleKillProgressT AsIRoleTowerChallengeTitleKillProgress()
	{
		return As<IRoleTowerChallengeTitleKillProgressT>();
	}

	public static IRoleTowerChallengeTitleTypeBase_UnionUnion FromIRoleTowerChallengeTitleKillProgress(IRoleTowerChallengeTitleKillProgressT _iroletowerchallengetitlekillprogress)
	{
		return new IRoleTowerChallengeTitleTypeBase_UnionUnion
		{
			Type = IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleKillProgress,
			Value = _iroletowerchallengetitlekillprogress
		};
	}

	public IRoleTowerChallengeTitlePhantomExpT AsIRoleTowerChallengeTitlePhantomExp()
	{
		return As<IRoleTowerChallengeTitlePhantomExpT>();
	}

	public static IRoleTowerChallengeTitleTypeBase_UnionUnion FromIRoleTowerChallengeTitlePhantomExp(IRoleTowerChallengeTitlePhantomExpT _iroletowerchallengetitlephantomexp)
	{
		return new IRoleTowerChallengeTitleTypeBase_UnionUnion
		{
			Type = IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitlePhantomExp,
			Value = _iroletowerchallengetitlephantomexp
		};
	}

	public IRoleTowerChallengeTitleCurrentFloorT AsIRoleTowerChallengeTitleCurrentFloor()
	{
		return As<IRoleTowerChallengeTitleCurrentFloorT>();
	}

	public static IRoleTowerChallengeTitleTypeBase_UnionUnion FromIRoleTowerChallengeTitleCurrentFloor(IRoleTowerChallengeTitleCurrentFloorT _iroletowerchallengetitlecurrentfloor)
	{
		return new IRoleTowerChallengeTitleTypeBase_UnionUnion
		{
			Type = IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleCurrentFloor,
			Value = _iroletowerchallengetitlecurrentfloor
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRoleTowerChallengeTitleTypeBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleTypeBase => IRoleTowerChallengeTitleTypeBase.Pack(builder, _o.AsIRoleTowerChallengeTitleTypeBase()).Value, 
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleKillProgress => IRoleTowerChallengeTitleKillProgress.Pack(builder, _o.AsIRoleTowerChallengeTitleKillProgress()).Value, 
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitlePhantomExp => IRoleTowerChallengeTitlePhantomExp.Pack(builder, _o.AsIRoleTowerChallengeTitlePhantomExp()).Value, 
			IRoleTowerChallengeTitleTypeBase_Union.IRoleTowerChallengeTitleCurrentFloor => IRoleTowerChallengeTitleCurrentFloor.Pack(builder, _o.AsIRoleTowerChallengeTitleCurrentFloor()).Value, 
			_ => 0, 
		};
	}
}
