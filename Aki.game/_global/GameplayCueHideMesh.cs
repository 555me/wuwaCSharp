using System;
using UnrealEngine;

public class GameplayCueHideMesh : GameplayCueBase
{
	protected override void OnCreate()
	{
		HideMesh(bStart: true);
	}

	protected override void OnDestroy()
	{
		HideMesh(bStart: false);
	}

	private void HideMesh(bool bStart)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (CueConfig.ParametersLength == 0)
		{
			return;
		}
		Enumerator<UActorComponent> enumerator = ((AActor)ActorInternal).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass())).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				if (((UnrealUObject)current).GetName() == CueConfig.Parameters(0))
				{
					bool flag = ((CueConfig.ParametersLength > 1) ? CueConfig.Parameters(1) : "1") == "1";
					if (!bStart)
					{
						flag = !flag;
					}
					bool flag2 = ((CueConfig.ParametersLength > 2) ? CueConfig.Parameters(2) : "1") == "1";
					((USceneComponent)(UMeshComponent)current).SetHiddenInGame(flag, flag2);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
