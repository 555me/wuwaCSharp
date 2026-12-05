using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicTeleportComponentT
{
	public bool Disabled { get; set; }

	public IPosAT Offset { get; set; }

	public int PhantomSkillId { get; set; }

	public byte NullMask { get; set; }

	public IDynamicTeleportComponentT()
	{
		Disabled = false;
		Offset = null;
		PhantomSkillId = 0;
		NullMask = 0;
	}
}
