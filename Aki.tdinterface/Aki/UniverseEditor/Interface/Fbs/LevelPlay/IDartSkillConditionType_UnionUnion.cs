using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartSkillConditionType_UnionUnion
{
	public IDartSkillConditionType_Union Type { get; set; }

	public object Value { get; set; }

	public IDartSkillConditionType_UnionUnion()
	{
		Type = IDartSkillConditionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDartSkillConditionTypeT AsIDartSkillConditionType()
	{
		return As<IDartSkillConditionTypeT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIDartSkillConditionType(IDartSkillConditionTypeT _idartskillconditiontype)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IDartSkillConditionType,
			Value = _idartskillconditiontype
		};
	}

	public IRemainScoreGeConditionT AsIRemainScoreGeCondition()
	{
		return As<IRemainScoreGeConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIRemainScoreGeCondition(IRemainScoreGeConditionT _iremainscoregecondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IRemainScoreGeCondition,
			Value = _iremainscoregecondition
		};
	}

	public IRemainScoreLeConditionT AsIRemainScoreLeCondition()
	{
		return As<IRemainScoreLeConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIRemainScoreLeCondition(IRemainScoreLeConditionT _iremainscorelecondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IRemainScoreLeCondition,
			Value = _iremainscorelecondition
		};
	}

	public IBehindScoreGeConditionT AsIBehindScoreGeCondition()
	{
		return As<IBehindScoreGeConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIBehindScoreGeCondition(IBehindScoreGeConditionT _ibehindscoregecondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IBehindScoreGeCondition,
			Value = _ibehindscoregecondition
		};
	}

	public IBehindScoreLeConditionT AsIBehindScoreLeCondition()
	{
		return As<IBehindScoreLeConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIBehindScoreLeCondition(IBehindScoreLeConditionT _ibehindscorelecondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IBehindScoreLeCondition,
			Value = _ibehindscorelecondition
		};
	}

	public IRemainScoreCanWinConditionT AsIRemainScoreCanWinCondition()
	{
		return As<IRemainScoreCanWinConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIRemainScoreCanWinCondition(IRemainScoreCanWinConditionT _iremainscorecanwincondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IRemainScoreCanWinCondition,
			Value = _iremainscorecanwincondition
		};
	}

	public IRoundIndexConditionT AsIRoundIndexCondition()
	{
		return As<IRoundIndexConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIRoundIndexCondition(IRoundIndexConditionT _iroundindexcondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IRoundIndexCondition,
			Value = _iroundindexcondition
		};
	}

	public IFirstRoundsConditionT AsIFirstRoundsCondition()
	{
		return As<IFirstRoundsConditionT>();
	}

	public static IDartSkillConditionType_UnionUnion FromIFirstRoundsCondition(IFirstRoundsConditionT _ifirstroundscondition)
	{
		return new IDartSkillConditionType_UnionUnion
		{
			Type = IDartSkillConditionType_Union.IFirstRoundsCondition,
			Value = _ifirstroundscondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IDartSkillConditionType_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IDartSkillConditionType_Union.IDartSkillConditionType => IDartSkillConditionType.Pack(builder, _o.AsIDartSkillConditionType()).Value, 
			IDartSkillConditionType_Union.IRemainScoreGeCondition => IRemainScoreGeCondition.Pack(builder, _o.AsIRemainScoreGeCondition()).Value, 
			IDartSkillConditionType_Union.IRemainScoreLeCondition => IRemainScoreLeCondition.Pack(builder, _o.AsIRemainScoreLeCondition()).Value, 
			IDartSkillConditionType_Union.IBehindScoreGeCondition => IBehindScoreGeCondition.Pack(builder, _o.AsIBehindScoreGeCondition()).Value, 
			IDartSkillConditionType_Union.IBehindScoreLeCondition => IBehindScoreLeCondition.Pack(builder, _o.AsIBehindScoreLeCondition()).Value, 
			IDartSkillConditionType_Union.IRemainScoreCanWinCondition => IRemainScoreCanWinCondition.Pack(builder, _o.AsIRemainScoreCanWinCondition()).Value, 
			IDartSkillConditionType_Union.IRoundIndexCondition => IRoundIndexCondition.Pack(builder, _o.AsIRoundIndexCondition()).Value, 
			IDartSkillConditionType_Union.IFirstRoundsCondition => IFirstRoundsCondition.Pack(builder, _o.AsIFirstRoundsCondition()).Value, 
			_ => 0, 
		};
	}
}
