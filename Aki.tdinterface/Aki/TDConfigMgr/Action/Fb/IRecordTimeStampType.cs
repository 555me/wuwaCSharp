using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRecordTimeStampType : IDungeonEventType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRecordTimeStampType Instance;

	public override EDungeonEventType Type => (EDungeonEventType)Instance.Type;

	public virtual ETimeStampType TimeStampType => (ETimeStampType)Instance.TimeStampType;

	public static IRecordTimeStampType Create(Aki.UniverseEditor.Interface.Fbs.Action.IRecordTimeStampType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecordTimeStampType
		{
			Instance = instance.Value
		};
	}
}
