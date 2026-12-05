namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public class BulletCasterUtils
{
	public static void SetTimerHandleTimeDilation(TimerHandle timerHandle, float timeDilation)
	{
		if (!timerHandle.Valid())
		{
			return;
		}
		if (timeDilation == 0f)
		{
			if (!timerHandle.IsPause())
			{
				timerHandle.Pause();
			}
		}
		else if (timeDilation > 0f)
		{
			if (timerHandle.IsPause())
			{
				timerHandle.Resume();
			}
			timerHandle.ChangeDilation(timeDilation);
		}
	}
}
