using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.World.Model;
using UnrealEngine;

public class BulletLogicShieldController : BulletLogicController<LogicDataShield, BulletInfo>
{
	[StaticVariableRuleIgnore]
	private static readonly int[] CampTypeBitMask = new int[6] { 0, 1, 4, 2, 3, 5 };

	private BulletInfo? BulletInfo;

	private readonly string[]? NotDefenseBulletId;

	private readonly string[]? DefenseBulletId;

	private readonly long[]? AddBuffToEnemy;

	private readonly long[]? AddBuffToSelf;

	private readonly int[]? SelfCalcTypes;

	private readonly int[]? FriendCalcTypes;

	private readonly int[]? EnemyCalcTypes;

	public BulletLogicShieldController(LogicDataShield logicData, Entity bullet)
		: base(logicData, bullet)
	{
		TArray<string> notDefenseBulletIdList = logicData.NotDefenseBulletIdList;
		if (notDefenseBulletIdList != null && notDefenseBulletIdList.Num() > 0)
		{
			NotDefenseBulletId = new string[notDefenseBulletIdList.Num()];
			for (int i = 0; i < notDefenseBulletIdList.Num(); i++)
			{
				NotDefenseBulletId[i] = notDefenseBulletIdList.Get(i);
			}
		}
		TArray<string> defenseBulletIdList = logicData.DefenseBulletIdList;
		if (defenseBulletIdList != null && defenseBulletIdList.Num() > 0)
		{
			DefenseBulletId = new string[defenseBulletIdList.Num()];
			for (int j = 0; j < defenseBulletIdList.Num(); j++)
			{
				DefenseBulletId[j] = defenseBulletIdList.Get(j);
			}
		}
		TArray<long> addBuffToEnemy = logicData.AddBuffToEnemy;
		if (addBuffToEnemy != null && addBuffToEnemy.Num() > 0)
		{
			AddBuffToEnemy = new long[addBuffToEnemy.Num()];
			for (int k = 0; k < addBuffToEnemy.Num(); k++)
			{
				AddBuffToEnemy[k] = addBuffToEnemy.Get(k);
			}
		}
		TArray<long> addBuffToSelf = logicData.AddBuffToSelf;
		if (addBuffToSelf != null && addBuffToSelf.Num() > 0)
		{
			AddBuffToSelf = new long[addBuffToSelf.Num()];
			for (int l = 0; l < addBuffToSelf.Num(); l++)
			{
				AddBuffToSelf[l] = addBuffToSelf.Get(l);
			}
		}
		TArray<int> selfCalcTypeArray = logicData.SelfCalcTypeArray;
		int num = selfCalcTypeArray?.Num() ?? 0;
		if (num > 0)
		{
			SelfCalcTypes = new int[num];
			for (int m = 0; m < num; m++)
			{
				SelfCalcTypes[m] = selfCalcTypeArray.Get(m);
			}
		}
		TArray<int> friendCalcTypeArray = logicData.FriendCalcTypeArray;
		int num2 = friendCalcTypeArray?.Num() ?? 0;
		if (num2 > 0)
		{
			FriendCalcTypes = new int[num2];
			for (int n = 0; n < num2; n++)
			{
				FriendCalcTypes[n] = friendCalcTypeArray.Get(n);
			}
		}
		TArray<int> enemyCalcTypeArray = logicData.EnemyCalcTypeArray;
		int num3 = enemyCalcTypeArray?.Num() ?? 0;
		if (num3 > 0)
		{
			EnemyCalcTypes = new int[num3];
			for (int num4 = 0; num4 < num3; num4++)
			{
				EnemyCalcTypes[num4] = enemyCalcTypeArray.Get(num4);
			}
		}
	}

	public override void OnInit()
	{
		BulletInfo = Bullet.GetBulletInfo();
		BulletInfo.IsShield = true;
	}

	public override void BulletLogicAction(BulletInfo? otherBulletInfo = null)
	{
		if (!CheckCanDefense(otherBulletInfo))
		{
			return;
		}
		if (AddBuffToEnemy != null)
		{
			BaseBuffComponent attackerBuffComp = otherBulletInfo.AttackerBuffComp;
			BaseBuffComponent attackerBuffComp2 = BulletInfo.AttackerBuffComp;
			if (attackerBuffComp != null && attackerBuffComp2 != null)
			{
				long[] addBuffToEnemy = AddBuffToEnemy;
				foreach (long buffId in addBuffToEnemy)
				{
					attackerBuffComp.AddBuff(buffId, new AddBuffParam
					{
						InstigatorId = attackerBuffComp2.CreatureDataId,
						Level = BulletInfo.SkillLevel,
						Reason = "ShieldDefense-AddBuffToEnemy",
						PreMessageId = BulletInfo.ContextId
					});
				}
			}
		}
		if (AddBuffToSelf != null)
		{
			BaseBuffComponent attackerBuffComp3 = BulletInfo.AttackerBuffComp;
			if (attackerBuffComp3 != null)
			{
				long[] addBuffToEnemy = AddBuffToSelf;
				foreach (long buffId2 in addBuffToEnemy)
				{
					attackerBuffComp3.AddBuff(buffId2, new AddBuffParam
					{
						InstigatorId = attackerBuffComp3.CreatureDataId,
						Level = BulletInfo.SkillLevel,
						Reason = "ShieldDefense-AddBuffToSelf",
						PreMessageId = BulletInfo.ContextId
					});
				}
			}
		}
		int decreaseBulletHitCount = LogicController.DecreaseBulletHitCount;
		if (decreaseBulletHitCount > 0)
		{
			Entity attacker = BulletInfo.Attacker;
			for (int j = 0; j < decreaseBulletHitCount; j++)
			{
				BulletHitCountUtil.AddHitCount(otherBulletInfo, attacker);
			}
		}
		BulletHitCountUtil.AddHitCount(BulletInfo, otherBulletInfo.Attacker);
	}

	public bool CheckCanDefense(BulletInfo otherBulletInfo)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (LogicController.DefenseCanDodgeBullet)
		{
			BulletDataMain? bulletDataMain = otherBulletInfo.BulletDataMain;
			if (bulletDataMain == null || !bulletDataMain.Logic.CanDodge)
			{
				return false;
			}
		}
		bool flag = LogicController.DefenseCaughtTrigger && otherBulletInfo.HasTagId(GameplayTagDefine.EGameplayTagId["子弹.通用标识.抓取判定"]);
		string otherBulletId = otherBulletInfo.BulletRowName;
		if (DefenseBulletId != null && !Array.Exists(DefenseBulletId, (string id) => id == otherBulletId))
		{
			return false;
		}
		if (NotDefenseBulletId != null && Array.Exists(NotDefenseBulletId, (string id) => id == otherBulletId))
		{
			return false;
		}
		long damageId = otherBulletInfo.CollisionInfo.DamageId;
		Nullable val = ((damageId > 0) ? DamageModel.Instance.GetDamageConfigById(damageId) : ((Nullable)null));
		int otherBulletCalcType = -1;
		if (val.HasValue)
		{
			Damage value = val.Value;
			otherBulletCalcType = value.CalculateType;
		}
		if (otherBulletInfo.AttackerId == BulletInfo.AttackerId)
		{
			if (!CheckBulletCampType(LogicController.SelfCampType, otherBulletInfo.BulletCamp) || (!flag && !CheckBulletCalcType(SelfCalcTypes, otherBulletCalcType)))
			{
				return false;
			}
		}
		else
		{
			ECamp attackerCamp = BulletInfo.AttackerCamp;
			ECamp attackerCamp2 = otherBulletInfo.AttackerCamp;
			switch (CampUtils.GetCampRelationship(attackerCamp, attackerCamp2))
			{
			case ERelation.Friend:
				if (!CheckBulletCampType(LogicController.FriendCampType, otherBulletInfo.BulletCamp) || (!flag && !CheckBulletCalcType(FriendCalcTypes, otherBulletCalcType)))
				{
					return false;
				}
				break;
			case ERelation.Enemy:
				if (!CheckBulletCampType(LogicController.EnemyCampType, otherBulletInfo.BulletCamp) || (!flag && !CheckBulletCalcType(EnemyCalcTypes, otherBulletCalcType)))
				{
					return false;
				}
				break;
			default:
				return false;
			}
		}
		if (LogicController.DefenseAngle > 0)
		{
			Vector actorLocation = BulletInfo.GetActorLocation();
			Vector actorLocation2 = otherBulletInfo.GetActorLocation();
			Vector val2 = BulletPool.CreateVector();
			actorLocation2.Subtraction(actorLocation, val2);
			val2.Z = 0.0;
			if (!val2.IsZero())
			{
				val2.Normalize(9.99999993922529E-09);
				Vector val3 = BulletPool.CreateVector();
				BulletInfo.GetActorForward(val3);
				double num = val3.DotProduct(val2);
				BulletPool.RecycleVector(val2);
				BulletPool.RecycleVector(val3);
				double num2 = Math.Cos((float)LogicController.DefenseAngle * ((float)Math.PI / 180f));
				if (num < num2)
				{
					_ = BulletConstant.Instance.OpenHitActorLog;
					return false;
				}
			}
			else
			{
				BulletPool.RecycleVector(val2);
			}
		}
		return true;
	}

	private bool CheckBulletCampType(ECampType campTypeNeedCheck, int bulletCamp)
	{
		switch (campTypeNeedCheck)
		{
		case ECampType.全部:
			return true;
		case ECampType.不生效:
			return false;
		default:
		{
			int num = CampTypeBitMask[(uint)campTypeNeedCheck];
			if ((bulletCamp & num) == 0)
			{
				return false;
			}
			return true;
		}
		}
	}

	private bool CheckBulletCalcType(int[]? needCheck, int otherBulletCalcType)
	{
		if (needCheck == null)
		{
			return true;
		}
		int num = needCheck.Length;
		for (int i = 0; i < num; i++)
		{
			int num2 = needCheck[i];
			if (MathUtils.Instance.IsNearlyEqual((double)otherBulletCalcType, (double)num2, (double?)null))
			{
				return true;
			}
		}
		return false;
	}
}
