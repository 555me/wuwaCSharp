public class MotorcycleConditionGridData : MultiTemplateGridDataBase<IMotorLevelConditionData, MotorcycleConditionItem>
{
	public MotorcycleConditionGridData(IMotorLevelConditionData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override MotorcycleConditionItem CreateProxy()
	{
		return new MotorcycleConditionItem();
	}
}
