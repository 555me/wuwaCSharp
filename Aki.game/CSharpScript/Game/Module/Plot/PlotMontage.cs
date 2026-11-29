using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot;

public class PlotMontage
{
	private readonly HashSet<EntityHandle> EntitySet = new HashSet<EntityHandle>();

	public void StartPlayMontage(PlayMontage? inMontageData)
	{
		if (inMontageData == null || string.IsNullOrEmpty(inMontageData.ActionMontage.Path) || inMontageData.ActionMontage.Path == "Empty")
		{
			return;
		}
		EntityHandle entityHandle = ((inMontageData.EntityId == 0) ? PlotModel.Instance.CurrentInteractEntity : CreatureModel.Instance.GetEntityByPbDataId(inMontageData.EntityId));
		if (entityHandle != null && entityHandle.IsInit)
		{
			WorldEntity? entity = entityHandle.Entity;
			BasePerformComponent basePerformComponent = ((entity != null) ? ((Entity)entity).GetComponent<BasePerformComponent>() : null);
			if (basePerformComponent != null)
			{
				basePerformComponent.OnNpcInPlot(isInPlot: true);
				basePerformComponent.PlayPerformMontage(EPerformMode.Plot, new IPlayMontageParam
				{
					MontagePath = inMontageData.ActionMontage.Path,
					IsLoop = false
				});
				EntitySet.Add(entityHandle);
			}
		}
	}

	public void StopAllMontage()
	{
		foreach (EntityHandle item in EntitySet)
		{
			if (item.Valid)
			{
				WorldEntity? entity = item.Entity;
				CommonNpcPerformComponent commonNpcPerformComponent = ((entity != null) ? ((Entity)entity).GetComponent<CommonNpcPerformComponent>() : null);
				if (commonNpcPerformComponent == null)
				{
					return;
				}
				commonNpcPerformComponent.StopPerformMontage(EPerformMode.Plot, new IStopMontageParam
				{
					Method = EStopMethod.BlendOut
				});
				commonNpcPerformComponent.OnNpcInPlot(isInPlot: false);
			}
		}
		EntitySet.Clear();
	}
}
