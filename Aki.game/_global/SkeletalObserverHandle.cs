using System;
using UnrealEngine;

public class SkeletalObserverHandle
{
	private TsSkeletalObserver? SkeletalObserver;

	public int ReferenceCount { get; internal set; }

	public UiModelBase? Model => SkeletalObserver?.Model;

	public void CreateSkeletalObserverHandle(EUiModelUseWay useWay)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ReferenceCount = 0;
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
		ReferenceCount = 0;
		SkeletalObserver?.Destroy();
		SkeletalObserver = null;
	}

	public void AddUiShowRoomShowActor(bool includeFromChildActors)
	{
		AActor skeletalObserver = (AActor)(object)SkeletalObserver;
		UiSceneManager.Instance.AddUiShowRoomShowActor(skeletalObserver, includeFromChildActors);
	}
}
