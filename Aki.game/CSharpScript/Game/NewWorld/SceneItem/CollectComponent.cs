using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class CollectComponent : EntityComponent
{
	private bool IsDisableOneClickCollection;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		CollectComponent val = (CollectComponent)args.GetP1<CreateEntityData>().GetParam<CollectComponent>();
		IsDisableOneClickCollection = val.IsDisableOneClickCollection == true;
		return true;
	}

	public bool GetIsDisableOneClickCollection()
	{
		return IsDisableOneClickCollection;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CollectComponent collectComponent = (CollectComponent)(object)componentTemplate;
		IsDisableOneClickCollection = collectComponent.IsDisableOneClickCollection;
		return true;
	}
}
