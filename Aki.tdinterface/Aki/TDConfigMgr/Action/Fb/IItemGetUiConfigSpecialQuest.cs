using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IItemGetUiConfigSpecialQuest : IItemGetUiConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IItemGetUiConfigSpecialQuest Instance;

	public override EItemGetUiType Type => (EItemGetUiType)Instance.Type;

	public virtual string? Title => Instance.Title;

	public virtual bool? ShowDetail
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ShowDetail;
		}
	}

	public static IItemGetUiConfigSpecialQuest Create(Aki.UniverseEditor.Interface.Fbs.Action.IItemGetUiConfigSpecialQuest? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemGetUiConfigSpecialQuest
		{
			Instance = instance.Value
		};
	}
}
