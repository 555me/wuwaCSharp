using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IUndergroundComponentT
{
	public bool Disabled { get; set; }

	public int TestState { get; set; }

	public bool IsRestartPlayer { get; set; }

	public List<string> DestroyTag { get; set; }

	public List<IUndergroundStateInfoT> StateInfo { get; set; }

	public byte NullMask { get; set; }

	public IUndergroundComponentT()
	{
		Disabled = false;
		TestState = 0;
		IsRestartPlayer = false;
		DestroyTag = null;
		StateInfo = null;
		NullMask = 0;
	}
}
