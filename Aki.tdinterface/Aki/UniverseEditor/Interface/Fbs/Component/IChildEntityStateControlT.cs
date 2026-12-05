using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChildEntityStateControlT
{
	public ETemplateEntityGroupType GroupType { get; set; }

	public string InitState { get; set; }

	public List<IChildStateChangedConfigT> OnChildStateChangedConfigs { get; set; }

	public byte NullMask { get; set; }

	public IChildEntityStateControlT()
	{
		GroupType = ETemplateEntityGroupType.None;
		InitState = null;
		OnChildStateChangedConfigs = null;
		NullMask = 0;
	}
}
