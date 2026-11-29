using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TRoleTowerChallengeTitleTypeUnion
{
	public TRoleTowerChallengeTitleType Type { get; set; }

	public object Value { get; set; }

	public TRoleTowerChallengeTitleTypeUnion()
	{
		Type = TRoleTowerChallengeTitleType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoleTowerChallengeTitleCurrentFloorT AsIRoleTowerChallengeTitleCurrentFloor()
	{
		return As<IRoleTowerChallengeTitleCurrentFloorT>();
	}

	public static TRoleTowerChallengeTitleTypeUnion FromIRoleTowerChallengeTitleCurrentFloor(IRoleTowerChallengeTitleCurrentFloorT _iroletowerchallengetitlecurrentfloor)
	{
		return new TRoleTowerChallengeTitleTypeUnion
		{
			Type = TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleCurrentFloor,
			Value = _iroletowerchallengetitlecurrentfloor
		};
	}

	public IRoleTowerChallengeTitleKillProgressT AsIRoleTowerChallengeTitleKillProgress()
	{
		return As<IRoleTowerChallengeTitleKillProgressT>();
	}

	public static TRoleTowerChallengeTitleTypeUnion FromIRoleTowerChallengeTitleKillProgress(IRoleTowerChallengeTitleKillProgressT _iroletowerchallengetitlekillprogress)
	{
		return new TRoleTowerChallengeTitleTypeUnion
		{
			Type = TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleKillProgress,
			Value = _iroletowerchallengetitlekillprogress
		};
	}

	public IRoleTowerChallengeTitlePhantomExpT AsIRoleTowerChallengeTitlePhantomExp()
	{
		return As<IRoleTowerChallengeTitlePhantomExpT>();
	}

	public static TRoleTowerChallengeTitleTypeUnion FromIRoleTowerChallengeTitlePhantomExp(IRoleTowerChallengeTitlePhantomExpT _iroletowerchallengetitlephantomexp)
	{
		return new TRoleTowerChallengeTitleTypeUnion
		{
			Type = TRoleTowerChallengeTitleType.IRoleTowerChallengeTitlePhantomExp,
			Value = _iroletowerchallengetitlephantomexp
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRoleTowerChallengeTitleTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleCurrentFloor => IRoleTowerChallengeTitleCurrentFloor.Pack(builder, _o.AsIRoleTowerChallengeTitleCurrentFloor()).Value, 
			TRoleTowerChallengeTitleType.IRoleTowerChallengeTitleKillProgress => IRoleTowerChallengeTitleKillProgress.Pack(builder, _o.AsIRoleTowerChallengeTitleKillProgress()).Value, 
			TRoleTowerChallengeTitleType.IRoleTowerChallengeTitlePhantomExp => IRoleTowerChallengeTitlePhantomExp.Pack(builder, _o.AsIRoleTowerChallengeTitlePhantomExp()).Value, 
			_ => 0, 
		};
	}
}
