using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayLogic : IGameplayLogicContext
{
	private Ticker? TickId;

	public DropCatchGameplayProxy Proxy;

	private DropCatchGameplayTimeMgr? GameplayTimeMgr;

	private DropCatchGameplayRoleMgr? GameplayRoleMgr;

	private DropCatchGameplayDropItemMgr? GameplayDropItemMgr;

	private DropCatchGameplayCollisionMgr? GameplayCollisionMgr;

	private DropCatchGameplayCommandMgr? GameplayCommandMgr;

	private DropCatchGameplayModifierMgr? GameplayModifierMgr;

	private IDropCatchGameplayArea GameplayArea;

	private DropCatchGameplayAttribute AddScoreRate;

	private DropCatchGameplayAttribute EnergyGetRate;

	private EDropCatchGameplayState GameplayState = EDropCatchGameplayState.End;

	private EDropCatchGameplayState StateBeforePause = EDropCatchGameplayState.End;

	private DropCatchGameplayInputMgr? GameplayInputMgr;

	public void Init(DropCatchGameplayProxy proxy)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Proxy = proxy;
		End();
		Nullable gameplayConfig = Proxy.GetGameplayConfig();
		IDropCatchGameplayArea dropCatchGameplayArea = new IDropCatchGameplayArea();
		float num;
		DropCatchGameplay valueOrDefault;
		if (!gameplayConfig.HasValue)
		{
			num = 0f;
		}
		else
		{
			valueOrDefault = gameplayConfig.GetValueOrDefault();
			num = valueOrDefault.Area(0);
		}
		dropCatchGameplayArea.MinX = num;
		float num2;
		if (!gameplayConfig.HasValue)
		{
			num2 = 0f;
		}
		else
		{
			valueOrDefault = gameplayConfig.GetValueOrDefault();
			num2 = valueOrDefault.Area(1);
		}
		dropCatchGameplayArea.MinY = num2;
		float num3;
		if (!gameplayConfig.HasValue)
		{
			num3 = 0f;
		}
		else
		{
			valueOrDefault = gameplayConfig.GetValueOrDefault();
			num3 = valueOrDefault.Area(2);
		}
		dropCatchGameplayArea.MaxX = num3;
		float num4;
		if (!gameplayConfig.HasValue)
		{
			num4 = 0f;
		}
		else
		{
			valueOrDefault = gameplayConfig.GetValueOrDefault();
			num4 = valueOrDefault.Area(3);
		}
		dropCatchGameplayArea.MaxY = num4;
		GameplayArea = dropCatchGameplayArea;
		InitManagers();
		InitAttributes();
	}

	private void InitManagers()
	{
		if (GameplayModifierMgr == null)
		{
			GameplayModifierMgr = new DropCatchGameplayModifierMgr(this);
		}
		GameplayModifierMgr.Init();
		if (GameplayCommandMgr == null)
		{
			GameplayCommandMgr = new DropCatchGameplayCommandMgr(this);
		}
		GameplayCommandMgr.Init();
		if (GameplayTimeMgr == null)
		{
			GameplayTimeMgr = new DropCatchGameplayTimeMgr(this);
		}
		GameplayTimeMgr.Init();
		if (GameplayInputMgr == null)
		{
			GameplayInputMgr = new DropCatchGameplayInputMgr(this);
		}
		GameplayInputMgr.Init();
		if (GameplayRoleMgr == null)
		{
			GameplayRoleMgr = new DropCatchGameplayRoleMgr(this);
		}
		GameplayRoleMgr.Init();
		if (GameplayDropItemMgr == null)
		{
			GameplayDropItemMgr = new DropCatchGameplayDropItemMgr(this);
		}
		GameplayDropItemMgr.Init();
		if (GameplayCollisionMgr == null)
		{
			GameplayCollisionMgr = new DropCatchGameplayCollisionMgr(this);
		}
		GameplayCollisionMgr.Init();
	}

	private void InitAttributes()
	{
		AddScoreRate = new DropCatchGameplayAttribute("AddScoreRate", 1f);
		EnergyGetRate = new DropCatchGameplayAttribute("EnergyGetRate", 1f);
	}

	public DropCatchGameplayProxy GetProxy()
	{
		return Proxy;
	}

	public DropCatchGameplayTimeMgr GetGameplayTimeMgr()
	{
		return GameplayTimeMgr;
	}

	public DropCatchGameplayRoleMgr GetGameplayRoleMgr()
	{
		return GameplayRoleMgr;
	}

	public DropCatchGameplayDropItemMgr GetGameplayDropItemMgr()
	{
		return GameplayDropItemMgr;
	}

	public DropCatchGameplayCollisionMgr GetGameplayCollisionMgr()
	{
		return GameplayCollisionMgr;
	}

	public DropCatchGameplayCommandMgr GetGameplayCommandMgr()
	{
		return GameplayCommandMgr;
	}

	public DropCatchGameplayModifierMgr GetGameplayModifierMgr()
	{
		return GameplayModifierMgr;
	}

	public DropCatchGameplayInputMgr GetGameplayInputMgr()
	{
		return GameplayInputMgr;
	}

	public IDropCatchGameplayArea GetGameplayArea()
	{
		return GameplayArea;
	}

	public void Pause()
	{
		if (GameplayState != EDropCatchGameplayState.Pause)
		{
			if (TickId != null)
			{
				TickSystem.Instance.Pause(TickId.Id);
			}
			StateBeforePause = GameplayState;
			GameplayState = EDropCatchGameplayState.Pause;
		}
	}

	public void Resume()
	{
		if (GameplayState == EDropCatchGameplayState.Pause)
		{
			if (TickId != null)
			{
				TickSystem.Instance.Resume(TickId.Id);
			}
			GameplayState = StateBeforePause;
		}
	}

	public void Ready()
	{
		TickId = TickSystem.Instance.Add((Action<float>)OnTick, "DropCatchGameplayLogic", (ETickingGroup)0, true, 0, true);
		GameplayState = EDropCatchGameplayState.Ready;
	}

	public void Play()
	{
		GameplayState = EDropCatchGameplayState.Play;
		DropCatchGameplayView gameplayView = Proxy.GetGameplayView();
		if (gameplayView != null)
		{
			UiAudioSystem.Instance.PlayViewBgm(gameplayView, "play_ui_music_coincatch");
		}
	}

	public void End()
	{
		if (TickId != null)
		{
			TickSystem.Instance.Remove(TickId.Id);
			TickId = null;
		}
		GameplayState = EDropCatchGameplayState.End;
		DropCatchGameplayView gameplayView = Proxy.GetGameplayView();
		if (gameplayView != null)
		{
			UiAudioSystem.Instance.StopViewBgm(gameplayView);
		}
	}

	private void OnTick(float deltaTime)
	{
		if (GameplayState == EDropCatchGameplayState.Ready)
		{
			OnReadyTick(deltaTime);
		}
		else if (GameplayState == EDropCatchGameplayState.Play)
		{
			OnPlayTick(deltaTime);
		}
	}

	private void OnReadyTick(float deltaTime)
	{
		GameplayInputMgr?.OnReadyTick(deltaTime);
		GameplayRoleMgr?.OnReadyTick(deltaTime);
	}

	private void OnPlayTick(float deltaTime)
	{
		GameplayTimeMgr?.OnTick(deltaTime);
		GameplayModifierMgr?.OnTick(deltaTime);
		GameplayDropItemMgr?.OnTick(deltaTime);
		GameplayInputMgr?.OnTick(deltaTime);
		GameplayRoleMgr?.OnTick(deltaTime);
		GameplayCommandMgr?.OnTick(deltaTime);
		GameplayCollisionMgr?.OnTick(deltaTime);
	}

	public void UseRoleSkill()
	{
		DropCatchGameplayRoleMgr? gameplayRoleMgr = GameplayRoleMgr;
		if (gameplayRoleMgr != null && gameplayRoleMgr.GetRole()?.GetSkillState() == EDropCatchRoleSkillState.Enable)
		{
			GameplayRoleMgr?.GetRole()?.UseSkill();
			GameplayCommandMgr?.ExecuteSkillCommand();
		}
	}

	public float GetEnergyGetRate()
	{
		return EnergyGetRate.GetFinalValue();
	}

	public float GetAddScoreRate()
	{
		return AddScoreRate.GetFinalValue();
	}

	public IRoleInstance? GetRole()
	{
		return GameplayRoleMgr?.GetRole();
	}

	public float GetRemainingTime()
	{
		return GameplayTimeMgr?.GetRemainingTime() ?? 0f;
	}

	public DropCatchGameplayAttribute GetAddScoreRateAttr()
	{
		return AddScoreRate;
	}

	public DropCatchGameplayAttribute GetEnergyGetRateAttr()
	{
		return EnergyGetRate;
	}

	public EDropCatchGameplayState GetGameplayState()
	{
		return GameplayState;
	}

	public void Destroy()
	{
		End();
		GameplayTimeMgr?.Destroy();
		GameplayRoleMgr?.Destroy();
		GameplayDropItemMgr?.Destroy();
		GameplayCollisionMgr?.Destroy();
		GameplayCommandMgr?.Destroy();
		GameplayInputMgr?.Destroy();
		GameplayModifierMgr?.Destroy();
	}
}
