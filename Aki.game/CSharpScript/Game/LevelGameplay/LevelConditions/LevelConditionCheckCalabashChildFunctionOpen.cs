using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckCalabashChildFunctionOpen : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		string limitParams = inConditionInfo.GetLimitParams("ChildViewName");
		if (limitParams == null)
		{
			return false;
		}
		UiDynamicTab[] viewTabList = CalabashModel.Instance.GetViewTabList();
		bool flag = false;
		UiDynamicTab[] array = viewTabList;
		for (int i = 0; i < array.Length; i++)
		{
			UiDynamicTab val = array[i];
			if (val.ChildViewName == limitParams)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (!(UiManager.Instance.GetViewByName(EUiViewName.VisionIntensifyView) is VisionIntensifyView visionIntensifyView))
		{
			return false;
		}
		int currentUniqueId = visionIntensifyView.GetCurrentUniqueId();
		return PhantomBattleModel.Instance.GetPhantomBattleData(currentUniqueId)?.GetVisionIfCanRefine(EVisionRefineRefineType.Main) ?? false;
	}
}
