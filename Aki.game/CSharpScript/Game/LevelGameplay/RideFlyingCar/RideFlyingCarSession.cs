using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.RideFlyingCar;

internal sealed class RideFlyingCarSession(IEnableRideFlyingCarUiGameplay config, Action<RideFlyingCarSession> onEnded)
{
	public SpeedingCarView? View;

	public bool CloseRequested;

	private Action<RideFlyingCarSession>? OnEnded = onEnded;

	public IEnableRideFlyingCarUiGameplay Config { get; } = config;

	public void End()
	{
		View = null;
		Action<RideFlyingCarSession>? onEnded = OnEnded;
		OnEnded = null;
		onEnded?.Invoke(this);
	}
}
