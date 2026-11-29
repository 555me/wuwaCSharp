using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcSpecialMarkIgnoreCameraHideNpc : INpcSpecialMarkBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkIgnoreCameraHideNpc Instance;

	public override ESpecialNpcMarkType Type => (ESpecialNpcMarkType)Instance.Type;

	public static INpcSpecialMarkIgnoreCameraHideNpc Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcSpecialMarkIgnoreCameraHideNpc? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcSpecialMarkIgnoreCameraHideNpc
		{
			Instance = instance.Value
		};
	}
}
