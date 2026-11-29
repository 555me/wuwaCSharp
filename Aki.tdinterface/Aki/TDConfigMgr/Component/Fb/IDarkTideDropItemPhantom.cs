using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideDropItemPhantom : IDarkTideDropItemBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemPhantom Instance;

	public override EDarkTideDropItemType Type => (EDarkTideDropItemType)Instance.Type;

	public static IDarkTideDropItemPhantom Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideDropItemPhantom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideDropItemPhantom
		{
			Instance = instance.Value
		};
	}
}
