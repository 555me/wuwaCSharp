using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.AdventureGuide;

public class AdventureTaskRecord
{
	public AdventureTask AdventureTaskBase;

	public AdventreTaskSate Status;

	public int Progress;

	public AdventureTaskRecord(AdventureTask adventureBase, AdventreTaskSate status)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AdventureTaskBase = adventureBase;
		Status = status;
	}

	public int GetTotalNum()
	{
		return AdventureTaskBase.NeedProgress;
	}
}
