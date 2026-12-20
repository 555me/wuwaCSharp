using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public sealed class DiceGamePlayerDataComponent : DiceGameEntityDataComponent
{
	private bool IsNpcInternal;

	private readonly Dictionary<int, (int DirectDamage, int RealDamage)> DirectDamagePreviews = new Dictionary<int, (int, int)>();

	private long OtherDamagePreview;

	private readonly HashSet<int> BountyPoints = new HashSet<int>();

	private readonly List<DiceGameEntityDataComponent> OwnedEntitiesInternal = new List<DiceGameEntityDataComponent>();

	private readonly List<DiceGameBadgeDataComponent> CoreBadgesInternal = new List<DiceGameBadgeDataComponent>();

	private readonly List<DiceGameBadgeDataComponent> BadgesInternal = new List<DiceGameBadgeDataComponent>();

	private readonly List<DiceGameDiceDataComponent> DiceInternal = new List<DiceGameDiceDataComponent>();

	internal int Hp { get; private set; }

	internal int? PreviewHp { get; private set; }

	internal int? PreviewRecoveryHp { get; private set; }

	internal int HpMax { get; private set; }

	internal int HpBarLeft { get; private set; }

	internal DiceGameBadgeDataComponent? CoreBadge { get; private set; }

	internal IReadOnlyList<DiceGameBadgeDataComponent> Badges => BadgesInternal;

	internal IReadOnlyList<DiceGameDiceDataComponent> Dice => DiceInternal;

	internal override string GetIcon()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (IsNpcInternal)
		{
			Nullable npc = DiceGameConfig.Instance.GetNpc(ConfId);
			object obj;
			if (!npc.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
				obj = valueOrDefault.NpcHeadIcon;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			return (string)obj;
		}
		return DiceGameUtil.GetPlayerHead();
	}

	internal string GetPortrait()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (IsNpcInternal)
		{
			Nullable npc = DiceGameConfig.Instance.GetNpc(ConfId);
			object obj;
			if (!npc.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
				obj = valueOrDefault.NpcPose;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			text = (string)obj;
		}
		else
		{
			text = DiceGameUtil.GetPlayerPortrait(DiceGameEntryState.Current?.ActivityId ?? 0);
		}
		if (string.IsNullOrEmpty(text))
		{
			return GetIcon();
		}
		return text;
	}

	internal void SetPreviewHp(int? hp)
	{
		DirectDamagePreviews.Clear();
		OtherDamagePreview = (long)Hp - (long)(hp ?? Hp);
		PreviewHp = hp;
	}

	internal void ApplyHealth(int hp, int max, int bars)
	{
		Hp = hp;
		HpMax = max;
		HpBarLeft = bars;
		ClearHealthPreview();
	}

	internal void ClearHealthPreview()
	{
		DirectDamagePreviews.Clear();
		OtherDamagePreview = 0L;
		PreviewHp = null;
		PreviewRecoveryHp = null;
	}

	internal bool AddRecoveryPreview(int recover)
	{
		long num = (long)(PreviewRecoveryHp ?? Hp) + (long)recover;
		if (recover < 0 || num > HpMax)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][HpRecover] invalid recovery preview Entity={IncId} Hp={Hp} HpMax={HpMax} Recover={recover}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		PreviewRecoveryHp = (int)num;
		return true;
	}

	internal bool ApplyRecovery(int recover)
	{
		long num = (long)Hp + (long)recover;
		if (recover < 0 || num > HpMax)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][HpRecover] invalid server recovery Entity={IncId} Hp={Hp} HpMax={HpMax} Recover={recover}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		ApplyHealth((int)num, HpMax, HpBarLeft);
		return true;
	}

	internal void AddDamagePreview(int realDamage)
	{
		checked
		{
			OtherDamagePreview += realDamage;
			RefreshDamagePreviewHp();
		}
	}

	internal int SetDirectDamagePreview(int producerIncId, int directDamage, int realDamage)
	{
		DirectDamagePreviews.TryGetValue(producerIncId, out (int, int) value);
		if (directDamage == 0)
		{
			DirectDamagePreviews.Remove(producerIncId);
		}
		else
		{
			DirectDamagePreviews[producerIncId] = (directDamage, realDamage);
		}
		RefreshDamagePreviewHp();
		return checked(directDamage - value.Item1);
	}

	private void RefreshDamagePreviewHp()
	{
		long num = OtherDamagePreview;
		foreach (var value in DirectDamagePreviews.Values)
		{
			num += value.RealDamage;
		}
		PreviewHp = ((DirectDamagePreviews.Count == 0 && OtherDamagePreview == 0L) ? ((int?)null) : new int?((int)Math.Max(0L, Hp - num)));
	}

	internal bool ApplyWantedDamage(int realDamage, bool hpBarBroken)
	{
		if (realDamage < 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WantedDamage] negative actual damage Entity={IncId} RealDamage={realDamage}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int bars;
		int num;
		if (hpBarBroken)
		{
			if (HpBarLeft > 1)
			{
				bars = HpBarLeft - 1;
				num = HpMax;
			}
			else
			{
				bars = 0;
				num = 0;
			}
		}
		else
		{
			num = (int)Math.Max(0L, (long)Hp - (long)realDamage);
			bars = ((num != 0 || HpBarLeft > 1) ? HpBarLeft : 0);
		}
		ApplyHealth(num, HpMax, bars);
		return true;
	}

	internal int GetRankLevel()
	{
		DiceGameEntryContext current = DiceGameEntryState.Current;
		if (IsNpcInternal)
		{
			return current?.NpcRankLevel ?? 0;
		}
		int activityId = current?.ActivityId ?? 0;
		return (DiceGameModel.Instance.GetViewData(activityId)?.RankInfo?.RankLevel).GetValueOrDefault();
	}

	internal int GetBadgeSlotCount()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		int badgeMaxNum = DiceGameMatchModel.Instance.BadgeMaxNum;
		if (badgeMaxNum > 0)
		{
			return Math.Max(badgeMaxNum, BadgesInternal.Count);
		}
		int num = DiceGameEntryState.Current?.ActivityId ?? 0;
		int val;
		if (IsNpcInternal)
		{
			Nullable activity = DiceGameConfig.Instance.GetActivity(num);
			int num2;
			if (!activity.HasValue)
			{
				num2 = BadgesInternal.Count;
			}
			else
			{
				DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
				num2 = valueOrDefault.BadgeEquipMaxCount;
			}
			val = num2;
		}
		else
		{
			val = DiceGameEntryController.GetUnlockedBadgeSlots(num, GetRankLevel());
		}
		return Math.Max(val, BadgesInternal.Count);
	}

	internal IReadOnlyList<DiceGameBadgeDataComponent?> GetBadgeSlotData()
	{
		int badgeSlotCount = GetBadgeSlotCount();
		List<DiceGameBadgeDataComponent> list = new List<DiceGameBadgeDataComponent>(badgeSlotCount);
		list.AddRange(BadgesInternal);
		while (list.Count < badgeSlotCount)
		{
			list.Add(null);
		}
		return list;
	}

	internal void AddBountyPoint(int point)
	{
		BountyPoints.Add(point);
	}

	internal int GetBountyDisplayPoint()
	{
		if (BountyPoints.Count == 1)
		{
			using HashSet<int>.Enumerator enumerator = BountyPoints.GetEnumerator();
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return 0;
	}

	internal bool IsBountyPoint(int point)
	{
		return BountyPoints.Contains(point);
	}

	internal void ClearBountyPoints()
	{
		BountyPoints.Clear();
		foreach (DiceGameEntityDataComponent item in OwnedEntitiesInternal)
		{
			if (item is DiceGameBadgeDataComponent diceGameBadgeDataComponent)
			{
				diceGameBadgeDataComponent.SetBountyPoint(null);
			}
		}
	}

	internal void BindOwnedEntity(DiceGameEntityDataComponent entityData)
	{
		if (entityData == this || OwnedEntitiesInternal.Contains(entityData))
		{
			return;
		}
		DiceGamePlayerDataComponent ownerPlayer = entityData.OwnerPlayer;
		if (ownerPlayer != null && ownerPlayer != this)
		{
			ownerPlayer.UnbindOwnedEntity(entityData);
		}
		OwnedEntitiesInternal.Add(entityData);
		entityData.BindOwnerPlayer(this);
		if (entityData is DiceGameDiceDataComponent item)
		{
			DiceInternal.Add(item);
		}
		else if (entityData is DiceGameBadgeDataComponent diceGameBadgeDataComponent)
		{
			if (diceGameBadgeDataComponent.IsCore())
			{
				CoreBadgesInternal.Add(diceGameBadgeDataComponent);
			}
			else
			{
				BadgesInternal.Add(diceGameBadgeDataComponent);
			}
			RefreshCoreBadgeReference();
		}
	}

	internal void UnbindOwnedEntity(DiceGameEntityDataComponent entityData)
	{
		OwnedEntitiesInternal.Remove(entityData);
		if (entityData is DiceGameDiceDataComponent item)
		{
			DiceInternal.Remove(item);
		}
		else if (entityData is DiceGameBadgeDataComponent item2)
		{
			BadgesInternal.Remove(item2);
			CoreBadgesInternal.Remove(item2);
			RefreshCoreBadgeReference();
		}
		if (entityData.OwnerPlayer == this)
		{
			entityData.BindOwnerPlayer(null);
		}
	}

	internal void ClearOwnedEntities()
	{
		foreach (DiceGameEntityDataComponent item in OwnedEntitiesInternal)
		{
			if (item.OwnerPlayer == this)
			{
				item.BindOwnerPlayer(null);
			}
		}
		OwnedEntitiesInternal.Clear();
		CoreBadgesInternal.Clear();
		BadgesInternal.Clear();
		DiceInternal.Clear();
		CoreBadge = null;
	}

	internal void CompleteEntityBinding()
	{
		BadgesInternal.Sort((DiceGameBadgeDataComponent left, DiceGameBadgeDataComponent right) => left.IncId.CompareTo(right.IncId));
		DiceInternal.Sort((DiceGameDiceDataComponent left, DiceGameDiceDataComponent right) => left.IncId.CompareTo(right.IncId));
	}

	private void RefreshCoreBadgeReference()
	{
		CoreBadge = null;
		if (CoreBadgesInternal.Count == 1)
		{
			CoreBadge = CoreBadgesInternal[0];
		}
	}

	protected override void OnEnd()
	{
		DirectDamagePreviews.Clear();
		OtherDamagePreview = 0L;
		PreviewHp = null;
		ClearBountyPoints();
		ClearOwnedEntities();
		base.OnEnd();
	}

	internal override void Refresh(DiceGameMatchUnit entityData)
	{
		DiceGamePlayerUnitInfo playerInfo = entityData.PlayerInfo;
		if (playerInfo == null)
		{
			throw new InvalidOperationException("DiceGame player data is required.");
		}
		base.Refresh(entityData);
		IsNpcInternal = playerInfo.IsNpc;
		DirectDamagePreviews.Clear();
		OtherDamagePreview = 0L;
		PreviewHp = null;
		Hp = playerInfo.Hp;
		HpMax = playerInfo.HpMax;
		HpBarLeft = playerInfo.HpBarLeft;
	}

	internal override bool IsNpc()
	{
		return IsNpcInternal;
	}
}
