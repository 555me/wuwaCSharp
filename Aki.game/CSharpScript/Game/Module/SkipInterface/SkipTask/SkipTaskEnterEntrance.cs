using System;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskEnterEntrance : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string s = (string)data[0];
		string markType = (string)data[1];
		string markId = (string)data[2];
		int entranceId = int.Parse(s);
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.InstEntranceDetailRequest(entranceId), (Action<bool>)((bool isSuccess) =>
		{
			if (!isSuccess)
			{
				Finish();
			}
			if (InstanceDungeonEntranceModel.Instance.EntranceInstanceIdList.Count <= 0)
			{
				GenericPromptController.Instance.ShowPromptByCode("InstanceTime");
				Finish();
			}
			else
			{
				EMarkType eMarkType = (EMarkType)int.Parse(markType);
				int num = int.Parse(markId);
				if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
				{
					WorldMapModel instance = WorldMapModel.Instance;
					if (instance.CurrentFocalMarkType == eMarkType && instance.CurrentFocalMarkId == num)
					{
						GenericPromptController.Instance.ShowPromptByCode("IsInView");
					}
					else
					{
						WorldMapController.Instance.FocalMarkItem(eMarkType, num);
					}
					Finish();
				}
				else
				{
					WorldMapController.Instance.FocalMarkItem(eMarkType, num);
					Finish();
				}
			}
		}));
	}
}
