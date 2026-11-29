using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class InfrRoadMarkItemView : ConfigMarkItemView
{
	public InfrRoadMarkItemView(InfrRoadMarkItem markItem)
		: base(markItem)
	{
	}

	public override void RegisterEvents()
	{
		EventSystem.Instance.Add(EEventName.InfrastructureRoadDataUpdate, (Action)OnRoadDataChange);
	}

	public override void UnRegisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.InfrastructureRoadDataUpdate, (Action)OnRoadDataChange);
	}

	private void OnRoadDataChange()
	{
		MarkItemTopRightIconHandle.Update();
		MarkItemTopRightIconHandle.ApplyModified();
	}
}
