using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.World.Controller;

public class PlayerVelocityFilter : EntityToLoadFilter
{
	private const long HIGH_SPEED_MAX_LOADING_ENTITY_COUNT = 1L;

	private const long HIGH_SPEED_LOADING_INTERVAL = 10L;

	private bool IsHighSpeed;

	private bool IsRealTimeLoadEntity;

	public override string DebugName => "PlayerVelocityFilter";

	public override void Init()
	{
		base.Init();
		IsHighSpeed = PlayerVelocityController.Instance.IsHighSpeedMode();
		IsRealTimeLoadEntity = AreaModel.Instance.IsRealTimeLoadEntity;
		EventSystem.Instance.Add<bool>(EEventName.OnHighSpeedModeChanged, OnHighSpeedModeChanged);
		EventSystem.Instance.Add<bool>(EEventName.OnRealTimeLoadEntityChanged, OnRealTimeLoadEntityChanged);
	}

	public override void Cleanup()
	{
		EventSystem.Instance.Remove<bool>(EEventName.OnHighSpeedModeChanged, OnHighSpeedModeChanged);
		EventSystem.Instance.Remove<bool>(EEventName.OnRealTimeLoadEntityChanged, OnRealTimeLoadEntityChanged);
		base.Cleanup();
	}

	private void OnHighSpeedModeChanged(bool isHighSpeed)
	{
		IsHighSpeed = isHighSpeed;
		UpdateChanges();
	}

	private void OnRealTimeLoadEntityChanged(bool isRealTimeLoadEntity)
	{
		IsRealTimeLoadEntity = isRealTimeLoadEntity;
		UpdateChanges();
	}

	private void UpdateChanges()
	{
		bool flag = !IsRealTimeLoadEntity && IsHighSpeed;
		MaxLoadingCount = (flag ? 1 : 4);
		LoadingInterval = (flag ? 10 : 0);
	}
}
