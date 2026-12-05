using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSpawnComponentT
{
	public bool Disabled { get; set; }

	public TPasserbyNpcMoveUnion MoveConfig { get; set; }

	public TPasserbyNpcSpawnUnion SpawnConfig { get; set; }

	public IPasserbyNpcTemplateSourceT SourceConfig { get; set; }

	public string NpcMaterialDa { get; set; }

	public IPasserbyNpcPerformanceT BornPerformance { get; set; }

	public IPasserbyNpcPerformanceT DestroyPerformance { get; set; }

	public IPasserbyNpcDeviceGradeConfigT DeviceGradeConfig { get; set; }

	public IConditionGroupT VisibleConditions { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcSpawnComponentT()
	{
		Disabled = false;
		MoveConfig = null;
		SpawnConfig = null;
		SourceConfig = null;
		NpcMaterialDa = null;
		BornPerformance = null;
		DestroyPerformance = null;
		DeviceGradeConfig = null;
		VisibleConditions = null;
		NullMask = 0;
	}
}
