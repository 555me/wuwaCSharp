using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneBulletComponentT
{
	public bool Disabled { get; set; }

	public bool DisableGenerateByRange { get; set; }

	public List<ISceneBulletGroupT> BulletGroups { get; set; }

	public byte NullMask { get; set; }

	public ISceneBulletComponentT()
	{
		Disabled = false;
		DisableGenerateByRange = false;
		BulletGroups = null;
		NullMask = 0;
	}
}
