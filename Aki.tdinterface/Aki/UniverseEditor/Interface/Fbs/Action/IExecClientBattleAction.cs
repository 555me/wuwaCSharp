using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecClientBattleAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TExecClientBattleOption ClientBattleOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TExecClientBattleOption.NONE;
			}
			return (TExecClientBattleOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExecClientBattleAction GetRootAsIExecClientBattleAction(ByteBuffer _bb)
	{
		return GetRootAsIExecClientBattleAction(_bb, default);
	}

	public static IExecClientBattleAction GetRootAsIExecClientBattleAction(ByteBuffer _bb, IExecClientBattleAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecClientBattleAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ClientBattleOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChangeAnimalEmotionBubble ClientBattleOptionAsIChangeAnimalEmotionBubble()
	{
		return this.ClientBattleOption<IChangeAnimalEmotionBubble>().Value;
	}

	public IClientGroupAiCommunicate ClientBattleOptionAsIClientGroupAiCommunicate()
	{
		return this.ClientBattleOption<IClientGroupAiCommunicate>().Value;
	}

	public IClientSendTagEventToControlCharacter ClientBattleOptionAsIClientSendTagEventToControlCharacter()
	{
		return this.ClientBattleOption<IClientSendTagEventToControlCharacter>().Value;
	}

	public IClientSetMonsterMoveWithSpline ClientBattleOptionAsIClientSetMonsterMoveWithSpline()
	{
		return this.ClientBattleOption<IClientSetMonsterMoveWithSpline>().Value;
	}

	public IFollowShooterSkillSkill ClientBattleOptionAsIFollowShooterSkillSkill()
	{
		return this.ClientBattleOption<IFollowShooterSkillSkill>().Value;
	}

	public IMechExecute ClientBattleOptionAsIMechExecute()
	{
		return this.ClientBattleOption<IMechExecute>().Value;
	}

	public IMonsterNpcInteract ClientBattleOptionAsIMonsterNpcInteract()
	{
		return this.ClientBattleOption<IMonsterNpcInteract>().Value;
	}

	public IRoboSoldierSpecialTriggerHookSkill ClientBattleOptionAsIRoboSoldierSpecialTriggerHookSkill()
	{
		return this.ClientBattleOption<IRoboSoldierSpecialTriggerHookSkill>().Value;
	}

	public ITriggerHookPointSkill ClientBattleOptionAsITriggerHookPointSkill()
	{
		return this.ClientBattleOption<ITriggerHookPointSkill>().Value;
	}

	public ITriggerMotorSkill ClientBattleOptionAsITriggerMotorSkill()
	{
		return this.ClientBattleOption<ITriggerMotorSkill>().Value;
	}
}
