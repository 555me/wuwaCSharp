using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.DeadRevive;

[Model(0)]
public class DeadReviveModel : ModelBase
{
	public EReviveMode ReviveMode;

	public bool IsAutoRevive;

	public bool IsShowRevive;

	public float ReviveLimitTime;

	public Nullable RevivePosition;

	public Nullable ReviveRotator;

	public Vector? ReviveGravity;

	public Nullable ReviveConfig;

	public TimerHandle? DeadDelayTimer;

	public Dictionary<long, ReviveCooldownData> ReviveCooldownCreatureMap = new Dictionary<long, ReviveCooldownData>();

	public int CurrentShareReviveTimes;

	public int MaxShareReviveTimes;

	public int ChangeRoleIdAfterRevive;

	public EUiViewName? OpenedViewName;

	public bool BlockAllInput;

	public bool BlockInputInDarkTideDying;

	private Dictionary<ESkipFallInjureReason, bool> SkipFallInjureMap = new Dictionary<ESkipFallInjureReason, bool>();

	public bool SkipDeathAnim;

	public long ReviveFlowIncId;

	public Action? HandleOnClickGiveUpExternal;

	private static DeadReviveModel? _Instance;

	public bool SkipFallInjure
	{
		get
		{
			foreach (bool value in SkipFallInjureMap.Values)
			{
				if (value)
				{
					return true;
				}
			}
			return false;
		}
	}

	public static DeadReviveModel Instance => _Instance;

	public void SetSkipFallInjure(ESkipFallInjureReason reason, bool skip)
	{
		SkipFallInjureMap[reason] = skip;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Reason", reason);
		buffer[1] = ("Skip", skip);
		buffer[2] = ("Result", SkipFallInjure);
		instance.Info((ELogModule)29, (ELogAuthor)80, "防跌落伤害状态变更", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void InitReviveConfig(int reviveId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (ReviveConfig.HasValue)
		{
			Revive value = ReviveConfig.Value;
			if (value.Id == reviveId)
			{
				return;
			}
		}
		ReviveConfig = ConfigReviveById.GetConfig(reviveId, true);
	}

	protected override bool OnClear()
	{
		ClearAll();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	protected override bool OnChangeMode()
	{
		ClearAll();
		return true;
	}

	private void ClearAll()
	{
		ClearReviveData();
		ClearExternalHandles();
		ReviveMode = EReviveMode.Common;
		CurrentShareReviveTimes = 0;
		MaxShareReviveTimes = 0;
		RevivePosition = null;
		ReviveRotator = null;
		ReviveGravity = null;
		ReviveFlowIncId = 0L;
		BlockAllInput = false;
		BlockInputInDarkTideDying = false;
		ChangeRoleIdAfterRevive = 0;
		foreach (var (creatureDataId, data) in ReviveCooldownCreatureMap)
		{
			EndCooldown(creatureDataId, data);
		}
		ReviveCooldownCreatureMap.Clear();
		SkipFallInjureMap.Clear();
	}

	public void ClearReviveData()
	{
		ReviveLimitTime = 0f;
		IsShowRevive = false;
		IsAutoRevive = false;
		if (DeadDelayTimer != null)
		{
			DeadDelayTimer.Remove();
			DeadDelayTimer = null;
		}
	}

	public void ClearExternalHandles()
	{
		HandleOnClickGiveUpExternal = null;
	}

	public void RegisterCooldown(long creatureDataId, long cdMilliseconds)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		if (ReviveCooldownCreatureMap.ContainsKey(creatureDataId))
		{
			return;
		}
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(creatureDataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId
		});
		if (teamItem == null)
		{
			return;
		}
		int playerId = teamItem.GetPlayerId();
		int? num = BattleUiModel.Instance.FormationPanelData?.GetRolePosition(playerId, teamItem.GetConfigId);
		if (!num.HasValue || num < 1)
		{
			return;
		}
		float cdSeconds = (float)cdMilliseconds * 0.001f;
		int index = num.Value - 1;
		TimerHandle handle = null;
		handle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			ReviveCooldownData value2 = null;
			ReviveCooldownCreatureMap.TryGetValue(creatureDataId, out value2);
			if (value2 == null)
			{
				EventSystem.Instance.Emit<int, int, float?, float?>(EEventName.OnRefreshFormationCooldownExternalInBattleView, playerId, teamItem.GetConfigId, null, null);
				EventSystem.Instance.Emit(EEventName.OnRoleReviveCooldownChange, creatureDataId, 0f);
				TimerHandle val = handle;
				if (val != null)
				{
					val.Remove();
				}
			}
			else
			{
				double serverStopTimeStamp = Time.Instance.ServerStopTimeStamp;
				double num2 = serverStopTimeStamp - value2.LastServerStopTimeStamp;
				value2.LastServerStopTimeStamp = serverStopTimeStamp;
				double num3 = value2.RemainMilliseconds - num2;
				if (num3 <= 0.0)
				{
					UnRegisterCooldown(creatureDataId);
				}
				else
				{
					value2.RemainMilliseconds = num3;
					float num4 = (float)num3 * 0.001f;
					EventSystem.Instance.Emit(EEventName.OnRefreshFormationCooldownExternalInBattleView, playerId, teamItem.GetConfigId, (float?)num4, (float?)cdSeconds);
					EventSystem.Instance.Emit(EEventName.OnRoleReviveCooldownChange, creatureDataId, num4);
				}
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
		if (handle != null)
		{
			ReviveCooldownData value = new ReviveCooldownData
			{
				Index = index,
				RemainMilliseconds = cdMilliseconds,
				TimerHandle = handle,
				LastServerStopTimeStamp = Time.Instance.ServerStopTimeStamp
			};
			ReviveCooldownCreatureMap[creatureDataId] = value;
		}
	}

	public void UnRegisterCooldown(long creatureDataId)
	{
		if (ReviveCooldownCreatureMap.TryGetValue(creatureDataId, out ReviveCooldownData value))
		{
			EndCooldown(creatureDataId, value);
			ReviveCooldownCreatureMap.Remove(creatureDataId);
		}
	}

	private void EndCooldown(long creatureDataId, ReviveCooldownData data)
	{
		TimerHandle? timerHandle = data.TimerHandle;
		if (timerHandle != null)
		{
			timerHandle.Remove();
		}
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(creatureDataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId
		});
		if (teamItem != null)
		{
			EventSystem.Instance.Emit<int, int, float?, float?>(EEventName.OnRefreshFormationCooldownExternalInBattleView, teamItem.GetPlayerId(), teamItem.GetConfigId, null, null);
		}
		EventSystem.Instance.Emit(EEventName.OnRoleReviveCooldownChange, creatureDataId, 0f);
	}

	public static DeadReviveModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DeadReviveModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DeadReviveModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
