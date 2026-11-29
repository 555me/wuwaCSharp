namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemLifeCycleComponentT
{
	public bool Disabled { get; set; }

	public ICreateStageConfigT CreateStageConfig { get; set; }

	public IDestroyStageConfigT DestroyStageConfig { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemLifeCycleComponentT()
	{
		Disabled = false;
		CreateStageConfig = null;
		DestroyStageConfig = null;
		NullMask = 0;
	}
}
