public class PerformActionChangeMaterial : PerformAction
{
	public new EPerformActionType Type = EPerformActionType.ChangeMaterial;

	public string DaPath = "";

	public int Handle;

	public NpcMaterialController? NpcMatController;

	public override void Register(Entity entity)
	{
		base.Register(entity);
		CommonNpcPerformComponent component = entity.GetComponent<CommonNpcPerformComponent>();
		NpcMatController = component.MaterialController;
	}

	public override void UnRegister()
	{
		NpcMatController = null;
		base.UnRegister();
	}

	public override void Begin()
	{
		if (Entity != null && !(DaPath == ""))
		{
			Handle = NpcMatController.ApplyMaterialEffect(DaPath);
		}
	}

	public override void End()
	{
		if (Entity != null && !(DaPath == ""))
		{
			NpcMatController.RemoveMaterialEffect(Handle);
			Handle = 0;
		}
	}
}
