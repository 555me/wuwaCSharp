using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallData
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallData Instance;

	public virtual ERecallDataType Type => (ERecallDataType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IRecallData Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallData
		{
			Instance = instance.Value
		};
	}
}
