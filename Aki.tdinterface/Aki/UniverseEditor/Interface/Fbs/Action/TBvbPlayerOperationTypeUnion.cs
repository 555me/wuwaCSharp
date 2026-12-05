using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TBvbPlayerOperationTypeUnion
{
	public TBvbPlayerOperationType Type { get; set; }

	public object Value { get; set; }

	public TBvbPlayerOperationTypeUnion()
	{
		Type = TBvbPlayerOperationType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBvbChangeBoardCardT AsIBvbChangeBoardCard()
	{
		return As<IBvbChangeBoardCardT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbChangeBoardCard(IBvbChangeBoardCardT _ibvbchangeboardcard)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbChangeBoardCard,
			Value = _ibvbchangeboardcard
		};
	}

	public IBvbChangeHandCardT AsIBvbChangeHandCard()
	{
		return As<IBvbChangeHandCardT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbChangeHandCard(IBvbChangeHandCardT _ibvbchangehandcard)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbChangeHandCard,
			Value = _ibvbchangehandcard
		};
	}

	public IBvbDeployT AsIBvbDeploy()
	{
		return As<IBvbDeployT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbDeploy(IBvbDeployT _ibvbdeploy)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbDeploy,
			Value = _ibvbdeploy
		};
	}

	public IBvbEndTurnT AsIBvbEndTurn()
	{
		return As<IBvbEndTurnT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbEndTurn(IBvbEndTurnT _ibvbendturn)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbEndTurn,
			Value = _ibvbendturn
		};
	}

	public IBvbEvolutionT AsIBvbEvolution()
	{
		return As<IBvbEvolutionT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbEvolution(IBvbEvolutionT _ibvbevolution)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbEvolution,
			Value = _ibvbevolution
		};
	}

	public IBvbRecycleBoardCardT AsIBvbRecycleBoardCard()
	{
		return As<IBvbRecycleBoardCardT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbRecycleBoardCard(IBvbRecycleBoardCardT _ibvbrecycleboardcard)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbRecycleBoardCard,
			Value = _ibvbrecycleboardcard
		};
	}

	public IBvbRecycleHandCardT AsIBvbRecycleHandCard()
	{
		return As<IBvbRecycleHandCardT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbRecycleHandCard(IBvbRecycleHandCardT _ibvbrecyclehandcard)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbRecycleHandCard,
			Value = _ibvbrecyclehandcard
		};
	}

	public IBvbSelectCardT AsIBvbSelectCard()
	{
		return As<IBvbSelectCardT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbSelectCard(IBvbSelectCardT _ibvbselectcard)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbSelectCard,
			Value = _ibvbselectcard
		};
	}

	public IBvbUseFieldCardSkillT AsIBvbUseFieldCardSkill()
	{
		return As<IBvbUseFieldCardSkillT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbUseFieldCardSkill(IBvbUseFieldCardSkillT _ibvbusefieldcardskill)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbUseFieldCardSkill,
			Value = _ibvbusefieldcardskill
		};
	}

	public IBvbUseItemCardSkillT AsIBvbUseItemCardSkill()
	{
		return As<IBvbUseItemCardSkillT>();
	}

	public static TBvbPlayerOperationTypeUnion FromIBvbUseItemCardSkill(IBvbUseItemCardSkillT _ibvbuseitemcardskill)
	{
		return new TBvbPlayerOperationTypeUnion
		{
			Type = TBvbPlayerOperationType.IBvbUseItemCardSkill,
			Value = _ibvbuseitemcardskill
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBvbPlayerOperationTypeUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBvbPlayerOperationType.IBvbChangeBoardCard => IBvbChangeBoardCard.Pack(builder, _o.AsIBvbChangeBoardCard()).Value, 
			TBvbPlayerOperationType.IBvbChangeHandCard => IBvbChangeHandCard.Pack(builder, _o.AsIBvbChangeHandCard()).Value, 
			TBvbPlayerOperationType.IBvbDeploy => IBvbDeploy.Pack(builder, _o.AsIBvbDeploy()).Value, 
			TBvbPlayerOperationType.IBvbEndTurn => IBvbEndTurn.Pack(builder, _o.AsIBvbEndTurn()).Value, 
			TBvbPlayerOperationType.IBvbEvolution => IBvbEvolution.Pack(builder, _o.AsIBvbEvolution()).Value, 
			TBvbPlayerOperationType.IBvbRecycleBoardCard => IBvbRecycleBoardCard.Pack(builder, _o.AsIBvbRecycleBoardCard()).Value, 
			TBvbPlayerOperationType.IBvbRecycleHandCard => IBvbRecycleHandCard.Pack(builder, _o.AsIBvbRecycleHandCard()).Value, 
			TBvbPlayerOperationType.IBvbSelectCard => IBvbSelectCard.Pack(builder, _o.AsIBvbSelectCard()).Value, 
			TBvbPlayerOperationType.IBvbUseFieldCardSkill => IBvbUseFieldCardSkill.Pack(builder, _o.AsIBvbUseFieldCardSkill()).Value, 
			TBvbPlayerOperationType.IBvbUseItemCardSkill => IBvbUseItemCardSkill.Pack(builder, _o.AsIBvbUseItemCardSkill()).Value, 
			_ => 0, 
		};
	}
}
