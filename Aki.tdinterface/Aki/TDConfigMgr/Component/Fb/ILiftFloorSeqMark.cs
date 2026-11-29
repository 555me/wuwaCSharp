using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILiftFloorSeqMark
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILiftFloorSeqMark Instance;

	public virtual int Floor => Instance.Floor;

	public virtual string Mark => Instance.Mark;

	public static ILiftFloorSeqMark Create(Aki.UniverseEditor.Interface.Fbs.Component.ILiftFloorSeqMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftFloorSeqMark
		{
			Instance = instance.Value
		};
	}
}
