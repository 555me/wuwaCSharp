using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Entity;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IRunningTreeConfigT
{
	public int TreeId { get; set; }

	public List<IRunningNodeStatusT> Nodes { get; set; }

	public List<Record_String_StringT> Vars { get; set; }

	public List<Record_String_StringT> SystemVars { get; set; }

	public IGameCurrBreakNodeInfoT BreakNodeInfo { get; set; }

	public bool OnSave { get; set; }

	public List<int> Saves { get; set; }

	public List<string> OptionGuids { get; set; }

	public List<Record_Int_EActionStateT> AllActions { get; set; }

	public IInstEntityDataT ResetEntityData { get; set; }

	public IInstEntityDataT ResurrectionEntityData { get; set; }

	public byte NullMask { get; set; }

	public IRunningTreeConfigT()
	{
		TreeId = 0;
		Nodes = null;
		Vars = null;
		SystemVars = null;
		BreakNodeInfo = null;
		OnSave = false;
		Saves = null;
		OptionGuids = null;
		AllActions = null;
		ResetEntityData = null;
		ResurrectionEntityData = null;
		NullMask = 0;
	}
}
