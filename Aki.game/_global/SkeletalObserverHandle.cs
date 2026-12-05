using System;
using UnrealEngine;

public class SkeletalObserverHandle
{
	private TsSkeletalObserver? SkeletalObserver;

	public UiModelBase? Model => SkeletalObserver?.Model;

	public void CreateSkeletalObserverHandle(EUiModelUseWay useWay)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		SkeletalObserver = ActorSystem.Instance.Get<TsSkeletalObserver>(TsSkeletalObserver.StaticClass(), new FTransformDouble(), (AActor)null, true);
		if (SkeletalObserver == null)
		{
			Log.Instance.Error((ELogModule)40, (ELogAuthor)28, "创建SkeletalObserver失败", new ReadOnlySpan<(string, object)>(("useWay", (object)useWay)));
		}
		else
		{
			SkeletalObserver.Init(useWay);
		}
	}

	public void ResetSkeletalObserverHandle()
	{
		SkeletalObserver?.Destroy();
		SkeletalObserver = null;
	}

	public void AddUiShowRoomShowActor(bool includeFromChildActors)
	{
		AActor skeletalObserver = (AActor)(object)SkeletalObserver;
		UiSceneManager.Instance.AddUiShowRoomShowActor(skeletalObserver, includeFromChildActors);
	}
}
