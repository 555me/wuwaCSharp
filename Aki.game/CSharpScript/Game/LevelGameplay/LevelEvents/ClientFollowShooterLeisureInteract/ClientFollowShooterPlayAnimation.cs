using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.ClientFollowShooterLeisureInteract;

public sealed class ClientFollowShooterPlayAnimation : ClientFollowShooterLeisureInteractBase<IClientFollowShooterPlayAnimation>
{
	public ClientFollowShooterPlayAnimation(LevelEventClientFollowShooterLeisureInteract eventBase)
		: base(eventBase)
	{
	}

	protected override void Execute(IClientFollowShooterPlayAnimation parameters)
	{
		EntityHandle? followShooterHandle = FollowShooterHandle;
		if (followShooterHandle == null || !followShooterHandle.Valid || FollowShooterHandle.Entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", FollowShooterHandle?.Id);
			buffer[1] = ("MontagePath", parameters.Montage);
			instance.Info((ELogModule)122, (ELogAuthor)10, "辅助机播放动画跳过，当前辅助机不存在，视为执行成功", (ReadOnlySpan<(string, object)>)buffer);
			Finish(result: true);
		}
		else if (string.IsNullOrEmpty(parameters.Montage))
		{
			Log instance2 = Log.Instance;
			(string, object) reference = ("EntityId", FollowShooterHandle?.Id);
			instance2.Error((ELogModule)122, (ELogAuthor)10, "辅助机播放动画失败，Montage路径为空", new ReadOnlySpan<(string, object)>(in reference));
			Finish(result: false);
		}
		else
		{
			StartAnimation(parameters.Montage);
		}
	}

	private void StartAnimation(string montagePath)
	{
		WorldEntity worldEntity = FollowShooterHandle?.Entity;
		BaseAnimationComponent baseAnimationComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseAnimationComponent>() : null);
		EntityHandle? followShooterHandle = FollowShooterHandle;
		if (followShooterHandle == null || !followShooterHandle.Valid || worldEntity == null || baseAnimationComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", FollowShooterHandle?.Id);
			buffer[1] = ("MontagePath", montagePath);
			instance.Error((ELogModule)122, (ELogAuthor)10, "辅助机播放动画失败，BaseAnimationComponent缺失", (ReadOnlySpan<(string, object)>)buffer);
			Finish(result: false);
		}
		else if (baseAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
		{
			MontagePath = montagePath
		}) < 0)
		{
			Finish(result: false);
		}
		else
		{
			Finish(result: true);
		}
	}
}
