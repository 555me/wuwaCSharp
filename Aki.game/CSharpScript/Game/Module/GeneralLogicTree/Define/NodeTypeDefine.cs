using Aki.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

namespace CSharpScript.Game.Module.GeneralLogicTree.Define;

public class NodeTypeDefine
{
	private static ChildQuestNodeBase? CreateChildQuestBtNode(int nodeId, EChildQuest type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected I4, but got Unknown
		return (int)type switch
		{
			0 => (ChildQuestNodeBase?)new InteractBehaviorNode(nodeId), 
			2 => new KillBehaviorNode(nodeId), 
			1 => new ReachAreaBehaviorNode(nodeId), 
			6 => new PlayFlowBehaviorNode(nodeId), 
			3 => new ServerAchieveChildQuestNode(nodeId), 
			4 => new ServerAchieveChildQuestNode(nodeId), 
			5 => new ServerAchieveChildQuestNode(nodeId), 
			7 => new CheckCombatStateBehaviorNode(nodeId), 
			9 => new TimerNode(nodeId), 
			8 => new ParkourBehaviorNode(nodeId), 
			12 => new MonsterCreatorBehaviorNode(nodeId), 
			10 => new DeliverBehaviorNode(nodeId), 
			13 => new ServerAchieveChildQuestNode(nodeId), 
			14 => new UseItemBehaviorNode(nodeId), 
			16 => new CheckLevelPlayBehaviorNode(nodeId), 
			15 => new CheckEntityStateNode(nodeId), 
			18 => new ServerAchieveChildQuestNode(nodeId), 
			19 => new ServerAchieveChildQuestNode(nodeId), 
			20 => new ServerAchieveChildQuestNode(nodeId), 
			21 => new ReadMailBehaviorNode(nodeId), 
			22 => new GuideFinishBehaviorNode(nodeId), 
			23 => new ServerAchieveChildQuestNode(nodeId), 
			24 => new ServerAchieveChildQuestNode(nodeId), 
			25 => new ServerAchieveChildQuestNode(nodeId), 
			27 => new ServerAchieveChildQuestNode(nodeId), 
			17 => new ServerAchieveChildQuestNode(nodeId), 
			29 => new CommunicateNode(nodeId), 
			30 => new ShowUiBehaviorNode(nodeId), 
			26 => new ServerAchieveChildQuestNode(nodeId), 
			31 => new EntityPhotoBehaviorNode(nodeId), 
			32 => new EntityPhotoBehaviorNode(nodeId), 
			33 => new ServerAchieveChildQuestNode(nodeId), 
			34 => new ParallaxBehaviorNode(nodeId), 
			35 => new ServerAchieveChildQuestNode(nodeId), 
			36 => new ClientConditionGroupChildQuestNode(nodeId), 
			37 => new ServerAchieveChildQuestNode(nodeId), 
			38 => new CheckPlayerInputBehaviorNode(nodeId), 
			39 => new AwakeAndLoadEntityNode(nodeId), 
			40 => new WalkingPatternBehaviorNode(nodeId), 
			41 => new ServerAchieveChildQuestNode(nodeId), 
			42 => new ServerAchieveChildQuestNode(nodeId), 
			43 => new ServerAchieveChildQuestNode(nodeId), 
			44 => new ServerAchieveChildQuestNode(nodeId), 
			28 => new CompareDemoActorVarChildQuestNode(nodeId), 
			45 => new ServerAchieveChildQuestNode(nodeId), 
			46 => new WaitSceneReferenceEntityPlaySequenceNode(nodeId), 
			47 => new ServerAchieveChildQuestNode(nodeId), 
			48 => new TakePicturesWithTimeScaleChildQuestNode(nodeId), 
			52 => new AtomicProcessBehaviorNode(nodeId), 
			49 => new ServerAchieveChildQuestNode(nodeId), 
			50 => new ReadPhoneMessageBehaviorNode(nodeId), 
			53 => new ServerAchieveChildQuestNode(nodeId), 
			58 => new SpringManorGameplayCloseNode(nodeId), 
			54 => new RhythmGameNode(nodeId), 
			55 => new ServerAchieveChildQuestNode(nodeId), 
			56 => new ServerAchieveChildQuestNode(nodeId), 
			59 => new SlidingBlocksNode(nodeId), 
			60 => new FinishArcadeGameplayNode(nodeId), 
			11 => new ServerAchieveChildQuestNode(nodeId), 
			51 => new ServerAchieveChildQuestNode(nodeId), 
			61 => new KuroSimpleCombatKillMonsterNode(nodeId), 
			62 => new ServerAchieveChildQuestNode(nodeId), 
			63 => new PlaybackShowTimelineBehaviorNode(nodeId), 
			64 => new FinishJellyfishReturnNode(nodeId), 
			57 => new ServerAchieveChildQuestNode(nodeId), 
			_ => null, 
		};
	}

	public static BehaviorNodeBase? NewNodeObj(IBtNode? nodeConfig)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (nodeConfig == null)
		{
			return null;
		}
		int id = nodeConfig.Id;
		EBtNode type = nodeConfig.Type;
		if ((int)type <= 6)
		{
			if ((int)type == 2)
			{
				return new QuestFailedBehaviorNode(id);
			}
			if ((int)type == 6)
			{
				return new SequenceNode(id);
			}
		}
		else
		{
			if ((int)type == 8)
			{
				return new ParallelSelectNode(id);
			}
			if ((int)type == 11)
			{
				ChildQuestNodeBase childQuestNodeBase = null;
				IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
				if (val != null)
				{
					EChildQuest type2 = val.Condition.Type;
					childQuestNodeBase = CreateChildQuestBtNode(id, type2);
				}
				if (childQuestNodeBase == null)
				{
					childQuestNodeBase = new ServerAchieveChildQuestNode(id);
				}
				return childQuestNodeBase;
			}
		}
		return null;
	}
}
