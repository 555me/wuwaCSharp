using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerDialoguesT
{
	public EInteractEffectType Type { get; set; }

	public float DelayTime { get; set; }

	public List<string> Talks { get; set; }

	public IFocusObjectT FocusObject { get; set; }

	public byte NullMask { get; set; }

	public ITriggerDialoguesT()
	{
		Type = EInteractEffectType.ModifyTipText;
		DelayTime = 0f;
		Talks = null;
		FocusObject = null;
		NullMask = 0;
	}
}
