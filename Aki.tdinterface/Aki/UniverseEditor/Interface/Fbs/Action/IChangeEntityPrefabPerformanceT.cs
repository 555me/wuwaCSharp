namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityPrefabPerformanceT
{
	public EChangeEntityPrefabPerformanceType Type { get; set; }

	public IChangeEntityPrefabPerformanceT()
	{
		Type = EChangeEntityPrefabPerformanceType.Target;
	}
}
