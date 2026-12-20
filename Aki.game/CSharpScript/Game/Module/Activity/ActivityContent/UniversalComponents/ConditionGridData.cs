namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

internal class ConditionGridData : MultiTemplateGridDataBase<IActivityConditionData, ActivityConditionItem>
{
	public ConditionGridData(IActivityConditionData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return Data.IsChild ? 1 : 0;
	}

	public override ActivityConditionItem CreateProxy()
	{
		return new ActivityConditionItem();
	}
}
