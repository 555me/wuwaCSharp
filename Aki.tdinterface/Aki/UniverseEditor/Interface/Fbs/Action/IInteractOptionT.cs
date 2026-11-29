using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractOptionT
{
	public string Guid { get; set; }

	public TInteractOptionUnion Type { get; set; }

	public EInteractIcon Icon { get; set; }

	public string TidContent { get; set; }

	public IVectorInfoT InteractPointOffset { get; set; }

	public IConditionGroupT Condition { get; set; }

	public IInteractOptionConfirmBoxT ConfirmBox { get; set; }

	public EInteractUniqueness UniquenessTest { get; set; }

	public EDoInteract DoIntactType { get; set; }

	public float Range { get; set; }

	public IDurationInteractT Duration { get; set; }

	public IOptionLockTipT OptionLockTip { get; set; }

	public List<EOptionLockType> OptionLockTypeList { get; set; }

	public List<EOptionUnlockType> OptionUnlockTypeList { get; set; }

	public ILongPressInteractConfigT LongPressInteractConfig { get; set; }

	public bool KeepInRecall { get; set; }

	public byte NullMask { get; set; }

	public IInteractOptionT()
	{
		Guid = null;
		Type = null;
		Icon = EInteractIcon.Dialog;
		TidContent = null;
		InteractPointOffset = null;
		Condition = null;
		ConfirmBox = null;
		UniquenessTest = EInteractUniqueness.Closest;
		DoIntactType = EDoInteract.Direct;
		Range = 0f;
		Duration = null;
		OptionLockTip = null;
		OptionLockTypeList = null;
		OptionUnlockTypeList = null;
		LongPressInteractConfig = null;
		KeepInRecall = false;
		NullMask = 0;
	}
}
