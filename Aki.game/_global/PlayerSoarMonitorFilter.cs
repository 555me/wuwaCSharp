using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.World.Controller;

public class PlayerSoarMonitorFilter : EntityToLoadFilter
{
	private const long SOAR_MAX_LOADING_ENTITY_COUNT = 1L;

	private const long SOAR_LOADING_INTERVAL = 10L;

	private bool IsPlayerSoar;

	private bool IsRealTimeLoadEntity;

	private bool EnableSlowStreamingBySoar;

	public override string DebugName => "PlayerSoarMonitorFilter";

	private static bool PlayerSoarMonitorCriteria(EntityHandle entityHandle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		EEntityType val = (EEntityType)entityHandle.EntityType;
		if ((int)val != 0 && (int)val != 5 && (int)val != 11)
		{
			return (int)val == 12;
		}
		return true;
	}

	public override void Init()
	{
		base.Init();
		IsPlayerSoar = PlayerSoarMonitorController.Instance.IsPlayerSoar;
		IsRealTimeLoadEntity = AreaModel.Instance.IsRealTimeLoadEntity;
		EnableSlowStreamingBySoar = PlayerSoarMonitorController.Instance.EnableSlowStreaming;
		EventSystem.Instance.Add<bool>(EEventName.PlayerSoarChanged, OnPlayerSoarChanged);
		EventSystem.Instance.Add<bool>(EEventName.SlowStreamingBySoar, OnSlowStreamingBySoar);
		EventSystem.Instance.Add<bool>(EEventName.OnRealTimeLoadEntityChanged, OnRealTimeLoadEntityChanged);
	}

	public override void Cleanup()
	{
		EventSystem.Instance.Remove<bool>(EEventName.PlayerSoarChanged, OnPlayerSoarChanged);
		EventSystem.Instance.Remove<bool>(EEventName.SlowStreamingBySoar, OnSlowStreamingBySoar);
		EventSystem.Instance.Remove<bool>(EEventName.OnRealTimeLoadEntityChanged, OnRealTimeLoadEntityChanged);
		base.Cleanup();
	}

	private void OnSlowStreamingBySoar(bool enableSlowStreaming)
	{
		EnableSlowStreamingBySoar = enableSlowStreaming;
		ApplyCriteria();
	}

	private void OnPlayerSoarChanged(bool isPlayerSoar)
	{
		IsPlayerSoar = isPlayerSoar;
		UpdateChanges();
	}

	private void OnRealTimeLoadEntityChanged(bool isRealTimeLoadEntity)
	{
		IsRealTimeLoadEntity = isRealTimeLoadEntity;
		UpdateChanges();
		ApplyCriteria();
	}

	private void ApplyCriteria()
	{
		Func<EntityHandle, bool> func = ((EnableSlowStreamingBySoar && !IsRealTimeLoadEntity) ? new Func<EntityHandle, bool>(PlayerSoarMonitorCriteria) : new Func<EntityHandle, bool>(CriteriaDefine.AlwaysTrueCriteria));
		if ((Delegate?)Criteria != (Delegate?)func)
		{
			Criteria = func;
		}
	}

	private void UpdateChanges()
	{
		bool flag = !IsRealTimeLoadEntity && IsPlayerSoar;
		MaxLoadingCount = (flag ? 1 : 4);
		LoadingInterval = (flag ? 10 : 0);
	}
}
