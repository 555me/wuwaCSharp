using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISaveConfigT
{
	public bool IsTemp { get; set; }

	public bool EnableRollbackWhileSwitchOnlineMode { get; set; }

	public bool DisableRollbackWhileReconnect { get; set; }

	public IPosRollbackConfigT PosRollbackCfg { get; set; }

	public List<IActionInfoT> EnterActions { get; set; }

	public List<IInitConditionActionsT> InitConditionActions { get; set; }

	public byte NullMask { get; set; }

	public ISaveConfigT()
	{
		IsTemp = false;
		EnableRollbackWhileSwitchOnlineMode = false;
		DisableRollbackWhileReconnect = false;
		PosRollbackCfg = null;
		EnterActions = null;
		InitConditionActions = null;
		NullMask = 0;
	}
}
