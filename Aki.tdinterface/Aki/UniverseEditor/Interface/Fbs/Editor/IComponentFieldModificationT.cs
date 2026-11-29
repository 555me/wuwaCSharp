using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IComponentFieldModificationT
{
	public bool Enable { get; set; }

	public EComponent Type { get; set; }

	public string Field { get; set; }

	public string Value { get; set; }

	public IComponentFieldModificationT()
	{
		Enable = false;
		Type = EComponent.AirWallSpawnerComponent;
		Field = null;
		Value = null;
	}
}
