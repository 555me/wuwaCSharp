using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Point;

public class ItemInspectPoint
{
	public bool IsActive;

	public bool IsValid;

	public bool IsChecked;

	public int TagId;

	public bool CancelTrace;

	public List<IInteractEffect>? EffectConfigs;

	public float ProtectTime;

	public IInteractPointInteraction? InteractionConfig;
}
