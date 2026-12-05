using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITakePhoto2PosCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2PosCondition Instance;

	public virtual int RangeEntity => Instance.RangeEntity;

	public static ITakePhoto2PosCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITakePhoto2PosCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITakePhoto2PosCondition
		{
			Instance = instance.Value
		};
	}
}
