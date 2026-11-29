using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITemplateEntitySpawnerComponentT
{
	public bool Disabled { get; set; }

	public IConditionGroupT SpawnConditions { get; set; }

	public IConditionGroupT ClearConditions { get; set; }

	public ITemplateMatrixT SpawnConfig { get; set; }

	public byte NullMask { get; set; }

	public ITemplateEntitySpawnerComponentT()
	{
		Disabled = false;
		SpawnConditions = null;
		ClearConditions = null;
		SpawnConfig = null;
		NullMask = 0;
	}
}
