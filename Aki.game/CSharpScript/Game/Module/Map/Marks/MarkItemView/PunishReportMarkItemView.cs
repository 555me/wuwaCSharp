using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class PunishReportMarkItemView : ConfigMarkItemView
{
	private readonly PunishReportMarkItem? PunishReportMarkItem;

	public PunishReportMarkItemView(PunishReportMarkItem holder)
		: base(holder)
	{
		PunishReportMarkItem = holder;
	}

	protected override void OnViewRefresh()
	{
		PunishReportMarkItem.UpdateIconPath();
		OnIconPathChanged(Holder.IconPath);
	}

	public override void RegisterEvents()
	{
		EventSystem.Instance.Add(EEventName.OnPunishMarkStateChanged, (Action)OnPunishMarkStateChanged);
	}

	public override void UnRegisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnPunishMarkStateChanged, (Action)OnPunishMarkStateChanged);
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		PunishReportMarkItem.UpdateIconPath();
		OnIconPathChanged(Holder.IconPath);
	}

	private void OnPunishMarkStateChanged()
	{
		PunishReportMarkItem.UpdateIconPath();
		OnIconPathChanged(Holder.IconPath);
	}
}
