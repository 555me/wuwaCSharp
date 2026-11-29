using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbPlayerOperationType_UnionUnion
{
	public IBvbPlayerOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public IBvbPlayerOperationType_UnionUnion()
	{
		Type = IBvbPlayerOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbPlayerOperationTypeT AsIBvbPlayerOperationType()
	{
		return As<IBvbPlayerOperationTypeT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbPlayerOperationType(IBvbPlayerOperationTypeT _ibvbplayeroperationtype)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbPlayerOperationType,
			Value = _ibvbplayeroperationtype
		};
	}

	public IBvbDeployT AsIBvbDeploy()
	{
		return As<IBvbDeployT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbDeploy(IBvbDeployT _ibvbdeploy)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbDeploy,
			Value = _ibvbdeploy
		};
	}

	public IBvbEvolutionT AsIBvbEvolution()
	{
		return As<IBvbEvolutionT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbEvolution(IBvbEvolutionT _ibvbevolution)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbEvolution,
			Value = _ibvbevolution
		};
	}

	public IBvbChangeHandCardT AsIBvbChangeHandCard()
	{
		return As<IBvbChangeHandCardT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbChangeHandCard(IBvbChangeHandCardT _ibvbchangehandcard)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbChangeHandCard,
			Value = _ibvbchangehandcard
		};
	}

	public IBvbChangeBoardCardT AsIBvbChangeBoardCard()
	{
		return As<IBvbChangeBoardCardT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbChangeBoardCard(IBvbChangeBoardCardT _ibvbchangeboardcard)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbChangeBoardCard,
			Value = _ibvbchangeboardcard
		};
	}

	public IBvbRecycleHandCardT AsIBvbRecycleHandCard()
	{
		return As<IBvbRecycleHandCardT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbRecycleHandCard(IBvbRecycleHandCardT _ibvbrecyclehandcard)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbRecycleHandCard,
			Value = _ibvbrecyclehandcard
		};
	}

	public IBvbRecycleBoardCardT AsIBvbRecycleBoardCard()
	{
		return As<IBvbRecycleBoardCardT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbRecycleBoardCard(IBvbRecycleBoardCardT _ibvbrecycleboardcard)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbRecycleBoardCard,
			Value = _ibvbrecycleboardcard
		};
	}

	public IBvbUseItemCardSkillT AsIBvbUseItemCardSkill()
	{
		return As<IBvbUseItemCardSkillT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbUseItemCardSkill(IBvbUseItemCardSkillT _ibvbuseitemcardskill)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbUseItemCardSkill,
			Value = _ibvbuseitemcardskill
		};
	}

	public IBvbSelectCardT AsIBvbSelectCard()
	{
		return As<IBvbSelectCardT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbSelectCard(IBvbSelectCardT _ibvbselectcard)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbSelectCard,
			Value = _ibvbselectcard
		};
	}

	public IBvbUseFieldCardSkillT AsIBvbUseFieldCardSkill()
	{
		return As<IBvbUseFieldCardSkillT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbUseFieldCardSkill(IBvbUseFieldCardSkillT _ibvbusefieldcardskill)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbUseFieldCardSkill,
			Value = _ibvbusefieldcardskill
		};
	}

	public IBvbEndTurnT AsIBvbEndTurn()
	{
		return As<IBvbEndTurnT>();
	}

	public static IBvbPlayerOperationType_UnionUnion FromIBvbEndTurn(IBvbEndTurnT _ibvbendturn)
	{
		return new IBvbPlayerOperationType_UnionUnion
		{
			Type = IBvbPlayerOperationType_Union.IBvbEndTurn,
			Value = _ibvbendturn
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBvbPlayerOperationType_UnionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBvbPlayerOperationType_Union.IBvbPlayerOperationType => IBvbPlayerOperationType.Pack(builder, _o.AsIBvbPlayerOperationType()).Value, 
			IBvbPlayerOperationType_Union.IBvbDeploy => IBvbDeploy.Pack(builder, _o.AsIBvbDeploy()).Value, 
			IBvbPlayerOperationType_Union.IBvbEvolution => IBvbEvolution.Pack(builder, _o.AsIBvbEvolution()).Value, 
			IBvbPlayerOperationType_Union.IBvbChangeHandCard => IBvbChangeHandCard.Pack(builder, _o.AsIBvbChangeHandCard()).Value, 
			IBvbPlayerOperationType_Union.IBvbChangeBoardCard => IBvbChangeBoardCard.Pack(builder, _o.AsIBvbChangeBoardCard()).Value, 
			IBvbPlayerOperationType_Union.IBvbRecycleHandCard => IBvbRecycleHandCard.Pack(builder, _o.AsIBvbRecycleHandCard()).Value, 
			IBvbPlayerOperationType_Union.IBvbRecycleBoardCard => IBvbRecycleBoardCard.Pack(builder, _o.AsIBvbRecycleBoardCard()).Value, 
			IBvbPlayerOperationType_Union.IBvbUseItemCardSkill => IBvbUseItemCardSkill.Pack(builder, _o.AsIBvbUseItemCardSkill()).Value, 
			IBvbPlayerOperationType_Union.IBvbSelectCard => IBvbSelectCard.Pack(builder, _o.AsIBvbSelectCard()).Value, 
			IBvbPlayerOperationType_Union.IBvbUseFieldCardSkill => IBvbUseFieldCardSkill.Pack(builder, _o.AsIBvbUseFieldCardSkill()).Value, 
			IBvbPlayerOperationType_Union.IBvbEndTurn => IBvbEndTurn.Pack(builder, _o.AsIBvbEndTurn()).Value, 
			_ => 0, 
		};
	}
}
