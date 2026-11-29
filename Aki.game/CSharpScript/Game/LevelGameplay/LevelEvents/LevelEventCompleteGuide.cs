using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCompleteGuide : LevelEventBase
{
	private int GuideGroupId;

	public LevelEventCompleteGuide(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext? context = null, int? actionId = null)
	{
		CompleteGuide val = (CompleteGuide)(object)((inParams is CompleteGuide) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "行为缺少参数", new ReadOnlySpan<(string, object)>(("actionIndex", (object)ActionIndex)));
			FinishExecute(value: false);
		}
		else
		{
			FinishGuide(((GuideTrigger)val).GuideId);
		}
	}

	private void FinishGuide(int groupId)
	{
		if (!GuideController.Instance.TryFinishGuide(groupId))
		{
			Log.Instance.Info((ELogModule)52, (ELogAuthor)16, "行为完成的引导组执行完毕 [执行前已经完成]", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
			FinishExecute(value: true);
			return;
		}
		Log.Instance.Info((ELogModule)52, (ELogAuthor)96, "行为完成的引导组执行完毕 [成功完成]", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
		GuideGroupId = groupId;
		EventSystem.Instance.Add(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideFinish));
		EventSystem.Instance.Add(EEventName.GuideGroupBreak, (Delegate)new Action<int>(OnGuideFinish));
		EventSystem.Instance.Add(EEventName.GuideGroupRest, (Delegate)new Action<int>(OnGuideFinish));
	}

	private void OnGuideFinish(int groupId)
	{
		if (groupId == GuideGroupId)
		{
			GuideGroupId = 0;
			EventSystem.Instance.Remove(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideFinish));
			EventSystem.Instance.Remove(EEventName.GuideGroupBreak, (Delegate)new Action<int>(OnGuideFinish));
			EventSystem.Instance.Remove(EEventName.GuideGroupRest, (Delegate)new Action<int>(OnGuideFinish));
			FinishExecute(value: true);
			Log.Instance.Info((ELogModule)52, (ELogAuthor)16, "行为完成的引导组执行完毕[成功完成]", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
		}
	}
}
