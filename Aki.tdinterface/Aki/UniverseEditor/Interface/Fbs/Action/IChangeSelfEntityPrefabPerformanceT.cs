namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeSelfEntityPrefabPerformanceT
{
	public EChangeEntityPrefabPerformanceType Type { get; set; }

	public string PerformanceTag { get; set; }

	public IChangeSelfEntityPrefabPerformanceT()
	{
		Type = EChangeEntityPrefabPerformanceType.Target;
		PerformanceTag = null;
	}
}
