using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQiuyuanLongPressQinggong : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanLongPressQinggong Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IQiuyuanLongPressQinggong Create(Aki.UniverseEditor.Interface.Fbs.Action.IQiuyuanLongPressQinggong? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQiuyuanLongPressQinggong
		{
			Instance = instance.Value
		};
	}
}
