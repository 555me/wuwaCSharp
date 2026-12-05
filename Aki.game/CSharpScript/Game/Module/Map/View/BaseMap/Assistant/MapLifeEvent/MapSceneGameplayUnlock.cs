using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;

public class MapSceneGameplayUnlock : MapLifeEventListener
{
	private IMapSceneGameplayUnlockData? Data;

	public MapSceneGameplayUnlock(BaseMap map)
		: base(map)
	{
	}

	public override void OnWorldMapBeforeShow()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Data = MapModel.Instance.MapLifeEventListenerTriggerMap[EMapLifeEventListenerType.SceneGameplayUnlock].Data as IMapSceneGameplayUnlockData;
		List<MarkItem> list = new List<MarkItem>();
		Dictionary<int, MarkItem> markItemsByType = TargetExpressionMap.GetMarkItemsByType(EMarkType.FixedSceneGameplay);
		Dictionary<int, MarkItem> markItemsByType2 = TargetExpressionMap.GetMarkItemsByType(EMarkType.SceneGameplay);
		if (markItemsByType != null)
		{
			list.AddRange(markItemsByType.Values);
		}
		if (markItemsByType2 != null)
		{
			list.AddRange(markItemsByType2.Values);
		}
		foreach (MarkItem item in list)
		{
			if (item is ConfigMarkItem { MarkConfig: not null } configMarkItem)
			{
				configMarkItem.IsCanShowView = false;
				UniTaskExtensions.Forget(configMarkItem.ViewUpdateAsync(GeneralLogicTreeUtil.Instance.GetPlayerLocation()));
			}
		}
	}

	public override void OnWorldMapAfterShow()
	{
		TargetExpressionMap.HandleSceneGamePlayMarkItemOpen(EMarkType.FixedSceneGameplay, Data.RelativeType, Data.RelativeSubType);
		TargetExpressionMap.HandleSceneGamePlayMarkItemOpen(EMarkType.SceneGameplay, Data.RelativeType, Data.RelativeSubType);
		MapModel.Instance.MapLifeEventListenerTriggerMap[EMapLifeEventListenerType.SceneGameplayUnlock].State = false;
	}
}
