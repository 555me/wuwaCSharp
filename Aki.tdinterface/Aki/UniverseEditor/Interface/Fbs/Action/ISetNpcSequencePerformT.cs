using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNpcSequencePerformT
{
	public ENpcGroupPerformType Type { get; set; }

	public string Sequence { get; set; }

	public List<INpcGroupSequencePlaySettingT> PlaySettings { get; set; }

	public INpcGroupSequenceStaticEntityBindingT Binding { get; set; }

	public List<INpcGroupSequenceBlendAnimT> BlendOutAnim { get; set; }

	public byte NullMask { get; set; }

	public ISetNpcSequencePerformT()
	{
		Type = ENpcGroupPerformType.HandInHand;
		Sequence = null;
		PlaySettings = null;
		Binding = null;
		BlendOutAnim = null;
		NullMask = 0;
	}
}
