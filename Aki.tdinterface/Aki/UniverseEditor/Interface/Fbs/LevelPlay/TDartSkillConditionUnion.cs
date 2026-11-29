using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TDartSkillConditionUnion
{
	public TDartSkillCondition Type { get; set; }

	public object Value { get; set; }

	public TDartSkillConditionUnion()
	{
		Type = TDartSkillCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBehindScoreGeConditionT AsIBehindScoreGeCondition()
	{
		return As<IBehindScoreGeConditionT>();
	}

	public static TDartSkillConditionUnion FromIBehindScoreGeCondition(IBehindScoreGeConditionT _ibehindscoregecondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IBehindScoreGeCondition,
			Value = _ibehindscoregecondition
		};
	}

	public IBehindScoreLeConditionT AsIBehindScoreLeCondition()
	{
		return As<IBehindScoreLeConditionT>();
	}

	public static TDartSkillConditionUnion FromIBehindScoreLeCondition(IBehindScoreLeConditionT _ibehindscorelecondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IBehindScoreLeCondition,
			Value = _ibehindscorelecondition
		};
	}

	public IFirstRoundsConditionT AsIFirstRoundsCondition()
	{
		return As<IFirstRoundsConditionT>();
	}

	public static TDartSkillConditionUnion FromIFirstRoundsCondition(IFirstRoundsConditionT _ifirstroundscondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IFirstRoundsCondition,
			Value = _ifirstroundscondition
		};
	}

	public IRemainScoreCanWinConditionT AsIRemainScoreCanWinCondition()
	{
		return As<IRemainScoreCanWinConditionT>();
	}

	public static TDartSkillConditionUnion FromIRemainScoreCanWinCondition(IRemainScoreCanWinConditionT _iremainscorecanwincondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IRemainScoreCanWinCondition,
			Value = _iremainscorecanwincondition
		};
	}

	public IRemainScoreGeConditionT AsIRemainScoreGeCondition()
	{
		return As<IRemainScoreGeConditionT>();
	}

	public static TDartSkillConditionUnion FromIRemainScoreGeCondition(IRemainScoreGeConditionT _iremainscoregecondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IRemainScoreGeCondition,
			Value = _iremainscoregecondition
		};
	}

	public IRemainScoreLeConditionT AsIRemainScoreLeCondition()
	{
		return As<IRemainScoreLeConditionT>();
	}

	public static TDartSkillConditionUnion FromIRemainScoreLeCondition(IRemainScoreLeConditionT _iremainscorelecondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IRemainScoreLeCondition,
			Value = _iremainscorelecondition
		};
	}

	public IRoundIndexConditionT AsIRoundIndexCondition()
	{
		return As<IRoundIndexConditionT>();
	}

	public static TDartSkillConditionUnion FromIRoundIndexCondition(IRoundIndexConditionT _iroundindexcondition)
	{
		return new TDartSkillConditionUnion
		{
			Type = TDartSkillCondition.IRoundIndexCondition,
			Value = _iroundindexcondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TDartSkillConditionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TDartSkillCondition.IBehindScoreGeCondition => IBehindScoreGeCondition.Pack(builder, _o.AsIBehindScoreGeCondition()).Value, 
			TDartSkillCondition.IBehindScoreLeCondition => IBehindScoreLeCondition.Pack(builder, _o.AsIBehindScoreLeCondition()).Value, 
			TDartSkillCondition.IFirstRoundsCondition => IFirstRoundsCondition.Pack(builder, _o.AsIFirstRoundsCondition()).Value, 
			TDartSkillCondition.IRemainScoreCanWinCondition => IRemainScoreCanWinCondition.Pack(builder, _o.AsIRemainScoreCanWinCondition()).Value, 
			TDartSkillCondition.IRemainScoreGeCondition => IRemainScoreGeCondition.Pack(builder, _o.AsIRemainScoreGeCondition()).Value, 
			TDartSkillCondition.IRemainScoreLeCondition => IRemainScoreLeCondition.Pack(builder, _o.AsIRemainScoreLeCondition()).Value, 
			TDartSkillCondition.IRoundIndexCondition => IRoundIndexCondition.Pack(builder, _o.AsIRoundIndexCondition()).Value, 
			_ => 0, 
		};
	}
}
