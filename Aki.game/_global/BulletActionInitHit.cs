using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class BulletActionInitHit : BulletActionBase
{
	public const int SELF_NUMBER = 1;

	public const int FRIEND_NUMBER = 2;

	public const int TEAM_NUMBER = 3;

	public const int ENEMY_NUMBER = 4;

	public const int PLAYER_GROUP_NUMBER = 11;

	[StaticVariableRuleIgnore]
	private static readonly int[] campNumbers = new int[5] { 1, 2, 4, 3, 11 };

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECollisionChannel, EObjectTypeQuery> CollisionChannelToObjectTypeQueryMap = new Dictionary<ECollisionChannel, EObjectTypeQuery>
	{
		{
			KuroCollisionChannel.Pawn,
			KuroObjectTypeQuery.Pawn
		},
		{
			KuroCollisionChannel.PawnPlayer,
			KuroObjectTypeQuery.PawnPlayer
		},
		{
			KuroCollisionChannel.PawnMonster,
			KuroObjectTypeQuery.PawnMonster
		}
	};

	public BulletActionInitHit(EBulletAction type)
		: base(type)
	{
	}

	protected override void OnExecute()
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		BulletDataMain bulletDataMain = BulletInfo.BulletDataMain;
		BulletInfo.CountByParent = bulletDataMain.Base.ShareCounter;
		if (BulletInfo.CountByParent)
		{
			BulletEntity bulletEntityById = BulletModel.Instance.GetBulletEntityById(BulletInfo.ParentEntityId);
			if (bulletEntityById == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("BulletEntityId", BulletInfo.BulletEntityId);
				buffer[1] = ("BulletRowName", BulletInfo.BulletRowName);
				instance.Error((ELogModule)74, (ELogAuthor)17, "子弹勾选了共享父子弹次数，但是生成时没有父子弹", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				BulletInfo bulletInfo = bulletEntityById.GetBulletInfo();
				if (bulletInfo != null)
				{
					BulletInfo.ParentBulletInfo = bulletInfo;
					bulletInfo.NeedNotifyChildrenWhenDestroy = true;
					if (bulletInfo.ChildEntityIds == null)
					{
						bulletInfo.ChildEntityIds = new List<int>();
					}
					bulletInfo.ChildEntityIds.Add(BulletInfo.BulletEntityId);
				}
			}
		}
		if (bulletDataMain.Base.DaHitTypePreset != FName.NAME_None)
		{
			BulletInfo.BulletCamp = bulletDataMain.Base.BulletCamp.Value;
		}
		else
		{
			BulletInfo.BulletCamp = campNumbers[bulletDataMain.Base.HitType];
		}
		InitIgnoreChannels();
	}

	private void InitIgnoreChannels()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		ECollisionChannel attackerCollisionChannel = GetAttackerCollisionChannel();
		if (attackerCollisionChannel != KuroCollisionChannel.Pawn)
		{
			BulletCollisionInfo collisionInfo = BulletInfo.CollisionInfo;
			if ((BulletInfo.BulletCamp & 4) == 0)
			{
				ECollisionChannel val = (ECollisionChannel)(KuroCollisionChannel.PawnPlayer + KuroCollisionChannel.PawnMonster - attackerCollisionChannel);
				collisionInfo.IgnoreChannels.Add(val);
				collisionInfo.IgnoreQueries.Add(CollisionChannelToObjectTypeQueryMap[val]);
			}
			if ((BulletInfo.BulletCamp & 3) == 0)
			{
				collisionInfo.IgnoreChannels.Add(attackerCollisionChannel);
				collisionInfo.IgnoreQueries.Add(CollisionChannelToObjectTypeQueryMap[attackerCollisionChannel]);
			}
			if (BulletInfo.BulletCamp == 1)
			{
				ECollisionChannel pawn = KuroCollisionChannel.Pawn;
				collisionInfo.IgnoreChannels.Add(pawn);
				collisionInfo.IgnoreQueries.Add(CollisionChannelToObjectTypeQueryMap[pawn]);
			}
		}
	}

	private ECollisionChannel GetAttackerCollisionChannel()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (BulletInfo.AttackerCamp == ECamp.Player)
		{
			return KuroCollisionChannel.PawnPlayer;
		}
		if (BulletInfo.AttackerCamp == ECamp.Monster)
		{
			return KuroCollisionChannel.PawnMonster;
		}
		return KuroCollisionChannel.Pawn;
	}

	static BulletActionInitHit()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
	}
}
