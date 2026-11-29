public class CostContentItemContext
{
	private readonly RoleBreakPreviewViewModel? Vm;

	private readonly CostContentItem? CachedPanel;

	private int CostNumberCore;

	private EItemId MoneyIconCore = EItemId.Gold;

	private int ChosenLevelCore = -1;

	public int CostNumber
	{
		get
		{
			return CostNumberCore;
		}
		set
		{
			CostNumberCore = value;
			CachedPanel.RefreshCostNumber(value.ToString());
		}
	}

	public EItemId MoneyIcon
	{
		get
		{
			return MoneyIconCore;
		}
		set
		{
			MoneyIconCore = value;
			CachedPanel.RefreshMoneyIcon(value);
		}
	}

	public int ChosenLevel
	{
		get
		{
			return ChosenLevelCore;
		}
		set
		{
			ChosenLevelCore = value;
			ICostContentItemData costContentItemData = Vm.BuildCostContentItemData(value);
			if (costContentItemData != null)
			{
				CostNumber = costContentItemData.CostNum;
				MoneyIcon = costContentItemData.CostType;
				CachedPanel.Show();
			}
			else
			{
				CachedPanel.Hide();
			}
		}
	}

	public CostContentItemContext(RoleBreakPreviewViewModel vm, CostContentItem item)
	{
		Vm = vm;
		CachedPanel = item;
	}

	public void Dispose()
	{
	}
}
