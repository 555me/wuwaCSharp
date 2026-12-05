namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeTargetEntityPrefabPerformanceT
{
	public EChangeEntityPrefabPerformanceType Type { get; set; }

	public int EntityId { get; set; }

	public string PerformanceTag { get; set; }

	public IChangeTargetEntityPrefabPerformanceT()
	{
		Type = EChangeEntityPrefabPerformanceType.Target;
		EntityId = 0;
		PerformanceTag = null;
	}
}
