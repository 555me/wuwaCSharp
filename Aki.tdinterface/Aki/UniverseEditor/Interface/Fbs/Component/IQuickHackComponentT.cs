using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQuickHackComponentT
{
	public bool Disabled { get; set; }

	public float Time { get; set; }

	public IVectorInfoT IconOffset { get; set; }

	public List<IQuickHackSkillT> Skills { get; set; }

	public EQuickHackAutoCloseType AutoClose { get; set; }

	public IQuickHackLinkEffectT LinkEffect { get; set; }

	public byte NullMask { get; set; }

	public IQuickHackComponentT()
	{
		Disabled = false;
		Time = 0f;
		IconOffset = null;
		Skills = null;
		AutoClose = EQuickHackAutoCloseType.OnSkillSelected;
		LinkEffect = null;
		NullMask = 0;
	}
}
