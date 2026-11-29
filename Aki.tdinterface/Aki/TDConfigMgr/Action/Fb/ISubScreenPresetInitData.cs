using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenPresetInitData : ISubScreenInitData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenPresetInitData Instance;

	public override ESubScreenInitDataType Type => (ESubScreenInitDataType)Instance.Type;

	public override string SubScreenKey => Instance.SubScreenKey;

	public virtual ESubScreenInitPreset AnchorType => (ESubScreenInitPreset)Instance.AnchorType;

	public static ISubScreenPresetInitData Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenPresetInitData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenPresetInitData
		{
			Instance = instance.Value
		};
	}
}
