namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonComponentModel;

public abstract class RankTimeItemModelBase
{
	protected int InstanceId;

	public void RefreshInstance(int instanceId)
	{
		InstanceId = instanceId;
	}

	public void ButtonClick()
	{
		OnButtonClick();
	}

	public TableTextArgNew GetContent()
	{
		return OnGetContent();
	}

	protected abstract void OnButtonClick();

	protected abstract TableTextArgNew OnGetContent();
}
