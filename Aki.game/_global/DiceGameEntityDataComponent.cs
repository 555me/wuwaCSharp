using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

public abstract class DiceGameEntityDataComponent : ActivityGameplayComponentBase<DiceGameEntityCreateData>
{
	private readonly List<DiceGameMatchEffect> EffectsInternal = new List<DiceGameMatchEffect>();

	internal int IncId { get; private set; }

	internal DiceGameMatchUnitType Type
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal int ConfId { get; private set; }

	internal int OwnerIncId { get; private set; }

	internal DiceGamePlayerDataComponent? OwnerPlayer { get; private set; }

	internal IReadOnlyList<DiceGameMatchEffect> Effects => EffectsInternal;

	protected override void OnCreate(DiceGameEntityCreateData? args = null)
	{
		if (args == null)
		{
			throw new InvalidOperationException("DiceGame entity data is required.");
		}
		Refresh(args.Entity);
	}

	internal virtual void Refresh(DiceGameMatchUnit entityData)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		IncId = entityData.IncId;
		Type = entityData.Type;
		ConfId = entityData.ConfId;
		OwnerIncId = entityData.OwnerIncId;
		EffectsInternal.Clear();
		foreach (DiceGameMatchEffect effect in entityData.Effects)
		{
			EffectsInternal.Add(effect.Clone());
		}
	}

	internal ActivityGameplayEntity? GetEntity()
	{
		return OwnerEntity;
	}

	internal void BindOwnerPlayer(DiceGamePlayerDataComponent? player)
	{
		OwnerPlayer = player;
	}

	internal abstract string GetIcon();

	internal virtual string GetEntryScoreIcon()
	{
		return string.Empty;
	}

	internal bool IsPlayer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Type == 0;
	}

	internal bool IsDice()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Type == 1;
	}

	internal bool IsBadge()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Type == 2;
	}

	internal bool IsWeather()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Type == 3;
	}

	internal virtual bool IsNpc()
	{
		return false;
	}

	internal virtual bool IsCore()
	{
		return false;
	}

	internal DiceGamePlayerDataComponent? GetPlayerData()
	{
		return this as DiceGamePlayerDataComponent;
	}

	internal DiceGameBadgeDataComponent? GetBadgeData()
	{
		return this as DiceGameBadgeDataComponent;
	}

	internal virtual DiceGameBadgeMarkInfo? GetBadgeMarkInfo()
	{
		return null;
	}

	internal virtual DiceGameBadgeTrialTaskInfo? GetBadgeTask()
	{
		return null;
	}

	internal virtual Nullable GetActiveMarkType()
	{
		return null;
	}

	internal virtual int GetBadgeLevel()
	{
		return 0;
	}

	protected override void OnEnd()
	{
		DiceGamePlayerDataComponent ownerPlayer = OwnerPlayer;
		OwnerPlayer = null;
		if (ownerPlayer != null && ownerPlayer != this)
		{
			ownerPlayer.UnbindOwnedEntity(this);
		}
		EffectsInternal.Clear();
	}
}
