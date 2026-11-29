using Aki.Config;

public class RoleBreakPreviewContext
{
	private readonly RoleBreakPreviewViewModel? Vm;

	private readonly RoleBreakPreviewView? CachedView;

	private int LevelContentCore = -1;

	private ILevelLayoutGridData[] LevelLayoutCore = new ILevelLayoutGridData[0];

	private ISelectedData[]? ItemLayoutCore;

	private int ChosenLevelCore = -1;

	public int LevelContent
	{
		get
		{
			return LevelContentCore;
		}
		set
		{
			LevelContentCore = value;
			CachedView.RefreshLevelContent(value);
		}
	}

	public ILevelLayoutGridData[] LevelLayout
	{
		get
		{
			return LevelLayoutCore;
		}
		set
		{
			LevelLayoutCore = value;
			CachedView.RefreshLevelLayout(value);
		}
	}

	public ISelectedData[]? ItemLayout
	{
		get
		{
			return ItemLayoutCore;
		}
		set
		{
			ItemLayoutCore = value;
			if (value != null)
			{
				CachedView.RefreshItemLayout(value);
			}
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
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			ChosenLevelCore = value;
			RoleLevelData levelData = Vm.CachedRoleInstance.GetLevelData();
			int breachLevel = levelData.GetBreachLevel();
			int maxBreachLevel = levelData.GetMaxBreachLevel();
			RoleBreach value2 = levelData.GetBreachConfig(value).Value;
			int maxLevel = value2.MaxLevel;
			if (breachLevel >= value)
			{
				CachedView.RefreshLevelContentItem(active: false);
				CachedView.RefreshHasBrokenTip(active: true);
			}
			else
			{
				CachedView.RefreshLevelContentItem(active: true);
				CachedView.RefreshHasBrokenTip(active: false);
				LevelContent = maxLevel;
			}
			CachedView.RefreshLeftButton(value != 1);
			CachedView.RefreshRightButton(value != maxBreachLevel);
			LevelLayout = Vm.BuildLevelLayoutData(value);
			ItemLayout = Vm.BuildItemLayoutData(value);
		}
	}

	public RoleBreakPreviewContext(RoleBreakPreviewViewModel vm, RoleBreakPreviewView view)
	{
		Vm = vm;
		CachedView = view;
	}

	public void Dispose()
	{
	}
}
