using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupAiMonsterEcologyT
{
	public EGroupAiMode Type { get; set; }

	public int Leader { get; set; }

	public List<IGroupAiMonsterMemberT> Members { get; set; }

	public IGroupAiMonsterEcologyT()
	{
		Type = EGroupAiMode.Default;
		Leader = 0;
		Members = null;
	}
}
