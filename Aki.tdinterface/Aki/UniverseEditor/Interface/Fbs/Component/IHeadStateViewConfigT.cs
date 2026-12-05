using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHeadStateViewConfigT
{
	public EHeadStateViewType HeadStateViewType { get; set; }

	public int ZOffset { get; set; }

	public int ForwardOffset { get; set; }

	public string HeadStateSocketName { get; set; }

	public IHeadStateViewConfigT()
	{
		HeadStateViewType = EHeadStateViewType.None;
		ZOffset = 0;
		ForwardOffset = 0;
		HeadStateSocketName = null;
	}
}
