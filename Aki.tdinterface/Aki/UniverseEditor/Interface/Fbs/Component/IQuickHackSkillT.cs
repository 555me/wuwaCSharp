using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQuickHackSkillT
{
	public int Id { get; set; }

	public List<IQuickHackSkillContentT> Content { get; set; }

	public IQuickHackSkillT()
	{
		Id = 0;
		Content = null;
	}
}
