using CSharpScript.Game.Module.Inventory;

public abstract class AttributeItemData : ItemDataBase
{
	private const int ATTRIBUTE_ITEM_DEFAULT_COUNT = 1;

	protected readonly int UniqueId;

	private int FunctionValue;

	public AttributeItemData(int configId, int uniqueId, int functionValue, InventoryDefine.EItemDataType itemDataType)
		: base(configId, 1, itemDataType)
	{
		UniqueId = uniqueId;
		FunctionValue = functionValue;
	}

	public override int GetUniqueId()
	{
		return UniqueId;
	}

	public void SetFunctionValue(int functionValue)
	{
		FunctionValue = functionValue;
		OnSetFunctionValue(functionValue);
	}

	protected virtual void OnSetFunctionValue(int functionValue)
	{
	}

	public bool IsFunctionValue(InventoryDefine.EItemDataFunctionType functionType)
	{
		return (FunctionValue & (1 << (int)functionType)) > 0;
	}

	public override bool GetIsLock()
	{
		return IsFunctionValue(InventoryDefine.EItemDataFunctionType.Lock);
	}

	public override bool GetIsDeprecated()
	{
		return IsFunctionValue(InventoryDefine.EItemDataFunctionType.Deprecate);
	}

	public InventoryDefine.EItemDataFunctionValue GetFunctionValueType()
	{
		return (InventoryDefine.EItemDataFunctionValue)FunctionValue;
	}

	public virtual string GetDefaultDownText()
	{
		return "";
	}

	public override int GetUseCountLimit()
	{
		return 1;
	}

	public override bool HasRedDot()
	{
		int uniqueId = GetUniqueId();
		return InventoryModel.Instance.IsAttributeItemHasRedDot(uniqueId);
	}

	public override bool IsValid()
	{
		return true;
	}
}
