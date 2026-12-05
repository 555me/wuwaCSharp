using CSharpScript.Game.Common.Event;

public class PlayerVelocityFilter : EntityToLoadFilter
{
	private const long HIGH_SPEED_MAX_LOADING_ENTITY_COUNT = 1L;

	private const long HIGH_SPEED_LOADING_INTERVAL = 10L;

	public override string DebugName => "PlayerVelocityFilter";

	public override void Init()
	{
		base.Init();
		EventSystem.Instance.Add<bool>(EEventName.OnHighSpeedModeChanged, OnHighSpeedModeChanged);
	}

	public override void Cleanup()
	{
		EventSystem.Instance.Remove<bool>(EEventName.OnHighSpeedModeChanged, OnHighSpeedModeChanged);
		base.Cleanup();
	}

	private void OnHighSpeedModeChanged(bool isHighSpeed)
	{
		MaxLoadingCount = (isHighSpeed ? 1 : 4);
		LoadingInterval = (isHighSpeed ? 10 : 0);
	}
}
