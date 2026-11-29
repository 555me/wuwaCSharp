using System;
using System.Collections.Generic;

public class SkeletalObserverManager : IStaticVariableResetter
{
	private static List<SkeletalObserverHandle> SkeletalObserverHandleList;

	static SkeletalObserverManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SkeletalObserverHandleList = new List<SkeletalObserverHandle>();
	}

	public static void ResetStaticDefaultValue()
	{
		SkeletalObserverHandleList = null;
	}

	public static SkeletalObserverHandle NewSkeletalObserver(EUiModelUseWay useWay)
	{
		SkeletalObserverHandle skeletalObserverHandle = new SkeletalObserverHandle();
		skeletalObserverHandle.CreateSkeletalObserverHandle(useWay);
		SkeletalObserverHandleList.Add(skeletalObserverHandle);
		return skeletalObserverHandle;
	}

	public static void DestroySkeletalObserver(SkeletalObserverHandle skeletalObserverHandle)
	{
		if (SkeletalObserverHandleList.Contains(skeletalObserverHandle))
		{
			skeletalObserverHandle.ResetSkeletalObserverHandle();
			SkeletalObserverHandleList.Remove(skeletalObserverHandle);
		}
	}

	public static void ClearAllSkeletalObserver()
	{
		foreach (SkeletalObserverHandle skeletalObserverHandle in SkeletalObserverHandleList)
		{
			skeletalObserverHandle.ResetSkeletalObserverHandle();
		}
		SkeletalObserverHandleList.Clear();
	}

	public static SkeletalObserverHandle? GetLastSkeletalObserver()
	{
		int num = SkeletalObserverHandleList.Count - 1;
		if (num < 0)
		{
			return null;
		}
		return SkeletalObserverHandleList[num];
	}
}
