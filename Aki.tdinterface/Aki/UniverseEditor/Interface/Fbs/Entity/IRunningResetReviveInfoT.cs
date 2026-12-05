using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IRunningResetReviveInfoT
{
	public List<IInstEntityDataT> ResetDatas { get; set; }

	public List<IInstEntityDataT> ReviveDatas { get; set; }

	public byte NullMask { get; set; }

	public IRunningResetReviveInfoT()
	{
		ResetDatas = null;
		ReviveDatas = null;
		NullMask = 0;
	}
}
