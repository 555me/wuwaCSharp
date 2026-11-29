using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataMain
{
	private const float TRACE_SIZE_MAX = 600f;

	public SReBulletDataMain Data;

	public string BulletRowName;

	public FName BulletFName;

	public string BulletName;

	public readonly bool SimpleBullet;

	public readonly BulletDataBase Base;

	public readonly BulletDataLogic Logic;

	public readonly BulletDataAimed Aimed;

	public readonly BulletDataMove Move;

	public readonly BulletDataRender Render;

	public readonly BulletDataTimeScale TimeScale;

	public readonly BulletDataExecution Execution;

	public readonly BulletDataScale Scale;

	public readonly BulletDataSummon Summon;

	public readonly BulletDataChild[] Children;

	public readonly BulletDataObstacle Obstacle;

	public readonly BulletDataInteract Interact;

	public readonly List<BulletActionOverride>? SpecialActionOverrides;

	private static readonly string StrNone = "None";

	public BulletDataMain(SReBulletDataMain data, string bulletRowName, List<BulletActionOverride>? specialActionOverrides = null)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		BulletRowName = bulletRowName;
		BulletFName = data.子弹名称;
		BulletName = ((object)data.子弹名称/*cast due to constrained. prefix*/).ToString();
		Base = new BulletDataBase(data.基础设置);
		Logic = new BulletDataLogic(data.逻辑设置.预设);
		Aimed = new BulletDataAimed(data.瞄准设置);
		Move = new BulletDataMove(data.移动设置);
		Render = new BulletDataRender(data.表现效果设置);
		TimeScale = new BulletDataTimeScale(data.时间膨胀);
		Execution = new BulletDataExecution(data.执行逻辑);
		Scale = new BulletDataScale(data.缩放设置);
		Summon = new BulletDataSummon(data.召唤实体);
		Children = new BulletDataChild[data.子子弹设置.Num()];
		for (int i = 0; i < data.子子弹设置.Num(); i++)
		{
			SReBulletDataChildren data2 = data.子子弹设置.Get(i);
			Children[i] = new BulletDataChild(data2);
		}
		Obstacle = new BulletDataObstacle(data.障碍检测);
		Interact = new BulletDataInteract(data.环境交互);
		SpecialActionOverrides = specialActionOverrides;
		SimpleBullet = CheckSimpleBullet(this);
	}

	private static bool CheckSimpleBullet(BulletDataMain data)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		BulletDataBase bulletDataBase = data.Base;
		if (bulletDataBase.SpecialParams.Count > 0 || bulletDataBase.BornPositionStandard != EPositionStandard.发射者位置 || bulletDataBase.BlackboardKey != StrNone || !bulletDataBase.CenterOffset.IsZero() || !bulletDataBase.BornPositionRandom.IsZero() || !bulletDataBase.Rotator.IsNearlyZero() || !bulletDataBase.BornDistLimit.IsZero() || bulletDataBase.CollisionActiveDuration > 0f || bulletDataBase.CollisionActiveDelay > 0f || bulletDataBase.HitType != 2 || bulletDataBase.DaHitTypePreset != FName.op_Implicit(StrNone) || bulletDataBase.HitConditionTagId != 0 || bulletDataBase.BanHitTagId != 0 || bulletDataBase.VictimCount != -1 || bulletDataBase.HitCountPerVictim != -1 || bulletDataBase.HitCountMax != -1 || bulletDataBase.Interval > 0f || bulletDataBase.ShareCounter || bulletDataBase.HitEffectWeakness == FNameUtil.EMPTY || !bulletDataBase.AttackDirection.IsNearlyZero() || bulletDataBase.DestroyOnSkillEnd || bulletDataBase.BornRequireTagIds != null || bulletDataBase.BornForbidTagIds != null || bulletDataBase.ContinuesCollision || bulletDataBase.StickGround || bulletDataBase.IgnoreGradient || bulletDataBase.SyncType != EBulletSyncTypeTs.Local || bulletDataBase.TagId != 0)
		{
			return false;
		}
		if (data.Aimed.AimedCtrlDir)
		{
			return false;
		}
		if (data.Move.Speed > 0f || data.Move.FollowType != EBulletFollowType.固定位置)
		{
			return false;
		}
		BulletDataExecution execution = data.Execution;
		FGameplayTag sendGameplayEventTagToAttackerOnStart = execution.SendGameplayEventTagToAttackerOnStart;
		if (((object)sendGameplayEventTagToAttackerOnStart.TagName/*cast due to constrained. prefix*/).ToString().Length == 0)
		{
			sendGameplayEventTagToAttackerOnStart = execution.SendGameplayEventTagToAttacker;
			if (((object)sendGameplayEventTagToAttackerOnStart.TagName/*cast due to constrained. prefix*/).ToString().Length == 0)
			{
				sendGameplayEventTagToAttackerOnStart = execution.SendGameplayEventTagToVictim;
				if (((object)sendGameplayEventTagToAttackerOnStart.TagName/*cast due to constrained. prefix*/).ToString().Length == 0)
				{
					sendGameplayEventTagToAttackerOnStart = execution.SendGameplayEventTagToAttackerOnEnd;
					if (((object)sendGameplayEventTagToAttackerOnStart.TagName/*cast due to constrained. prefix*/).ToString().Length == 0 && execution.SendGeIdToAttacker.Length == 0 && execution.SendGeIdToVictim.Length == 0 && execution.EnergyRecoverGeIds.Length == 0 && execution.SendGeIdToRoleInGame.Length == 0 && execution.GeIdApplyToVictim.Length == 0 && (execution.GbDataList == null || execution.GbDataList.Count <= 0))
					{
						BulletDataScale scale = data.Scale;
						if (scale.SizeScale != Vector.OneVectorProxy || scale.ScaleCurve != null || scale.ShapeSwitch)
						{
							return false;
						}
						if (data.Summon.EntityId > 0)
						{
							return false;
						}
						if (data.Children.Length != 0)
						{
							return false;
						}
						if (!data.Obstacle.Center.IsZero() || data.Obstacle.Radius > 0f)
						{
							return false;
						}
						if (data.Interact.SceneInteract != FName.op_Implicit(StrNone))
						{
							return false;
						}
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool CheckValid()
	{
		if (Logic?.Data == null)
		{
			return false;
		}
		CheckIsOverSizeForTrace();
		return true;
	}

	private bool CheckIsOverSizeForTrace()
	{
		switch (Base.Shape)
		{
		case EBulletShape.Cube:
			Base.IsOversizeForTrace = Base.Size.GetMax() > 600.0;
			break;
		case EBulletShape.Sphere:
			Base.IsOversizeForTrace = Base.Size.X > 600.0;
			break;
		case EBulletShape.Sector:
		case EBulletShape.Cylinder:
			Base.IsOversizeForTrace = Base.Size.X > 600.0 || Base.Size.Z > 600.0;
			break;
		default:
			Base.IsOversizeForTrace = Base.Size.GetMax() > 600.0;
			break;
		case EBulletShape.Ray:
		case EBulletShape.BigCube:
		case EBulletShape.BigSphere:
		case EBulletShape.BigSector:
		case EBulletShape.BigCylinder:
			break;
		}
		return Base.IsOversizeForTrace;
	}

	public void Preload()
	{
		Base.Preload();
		Logic.Preload();
		Move.Preload();
		Execution.Preload();
		Scale.Preload();
		Obstacle.Preload();
		Render.Preload();
		Interact.Preload();
	}
}
