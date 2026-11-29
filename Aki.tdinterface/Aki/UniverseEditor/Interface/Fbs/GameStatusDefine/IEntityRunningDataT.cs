using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IEntityRunningDataT
{
	public int InstId { get; set; }

	public int ConfigID { get; set; }

	public bool IsProxy { get; set; }

	public EEntityProxyType ProxyState { get; set; }

	public bool IsAwake { get; set; }

	public bool IsVisable { get; set; }

	public bool IsLock { get; set; }

	public bool IsInAOI { get; set; }

	public bool IsInRange { get; set; }

	public string State { get; set; }

	public List<Record_String_StringT> Vars { get; set; }

	public List<int> Options { get; set; }

	public List<Record_Int_EActionStateT> AllActions { get; set; }

	public List<Record_Int_IntT> InRangeEntityStateInfo { get; set; }

	public byte NullMask { get; set; }

	public IEntityRunningDataT()
	{
		InstId = 0;
		ConfigID = 0;
		IsProxy = false;
		ProxyState = EEntityProxyType.None;
		IsAwake = false;
		IsVisable = false;
		IsLock = false;
		IsInAOI = false;
		IsInRange = false;
		State = null;
		Vars = null;
		Options = null;
		AllActions = null;
		InRangeEntityStateInfo = null;
		NullMask = 0;
	}
}
