using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetNpcSequencePerform_SetValue
{
	public ENpcGroupPerformType Type;

	public string Sequence;

	public List<INpcGroupSequencePlaySetting> PlaySettings;

	public INpcGroupSequenceStaticEntityBinding Binding;

	public List<INpcGroupSequenceBlendAnim>? BlendOutAnim;
}
