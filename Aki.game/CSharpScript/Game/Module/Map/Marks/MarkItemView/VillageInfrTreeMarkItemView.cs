using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class VillageInfrTreeMarkItemView : ConfigMarkItemView
{
	public VillageInfrTreeMarkItemView(VillageInfrTreeMarkItem markItem)
		: base(markItem)
	{
	}

	public override void RegisterEvents()
	{
		EventSystem.Instance.Add(EEventName.VillageInfrTreeDataUpdate, (Action)OnTreeDataChange);
	}

	public override void UnRegisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.VillageInfrTreeDataUpdate, (Action)OnTreeDataChange);
	}

	private void OnTreeDataChange()
	{
		MarkItemTopRightIconHandle.Update();
		MarkItemTopRightIconHandle.ApplyModified();
	}
}
