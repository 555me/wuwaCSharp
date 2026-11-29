using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILongPressInteractConfigT
{
	public float PressDuration { get; set; }

	public ILongPressEffectConfigT PressEffect { get; set; }

	public TLongPressInteractStyleConfigUnion Style { get; set; }

	public bool ResetFromCurrentProgress { get; set; }

	public ILongPressButtonActionMappingT LongPressButtonActionMapping { get; set; }

	public List<IActionInfoT> LongPressStartActions { get; set; }

	public List<IActionInfoT> LongPressInterruptedActions { get; set; }

	public List<IActionInfoT> LongPressSuccessActions { get; set; }

	public List<ILongPressProgressActionT> LongPressProgressActions { get; set; }

	public byte NullMask { get; set; }

	public ILongPressInteractConfigT()
	{
		PressDuration = 0f;
		PressEffect = null;
		Style = null;
		ResetFromCurrentProgress = false;
		LongPressButtonActionMapping = null;
		LongPressStartActions = null;
		LongPressInterruptedActions = null;
		LongPressSuccessActions = null;
		LongPressProgressActions = null;
		NullMask = 0;
	}
}
