using System.Collections.Generic;

public class GameBudgetAllocatorConfig
{
	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Default;

	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Normal_Render;

	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Normal_NotRendered;

	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Normal_Fighting;

	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Fighting_Rendered;

	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Fighting_NotRendered;

	private TsGameBudgetAllocatorTickIntervalDetailConfig? _Fighting_Fighting;

	public TsGameBudgetAllocatorTickIntervalDetailConfig? _Cutscene_Rendered;

	public TsGameBudgetAllocatorTickIntervalDetailConfig? _Cutscene_NotRendered;

	public TsGameBudgetAllocatorTickIntervalDetailConfig? _Cutscene_Fighting;

	private readonly Dictionary<string, TsGameBudgetAllocatorTickIntervalDetailConfig> ConfigMap = new Dictionary<string, TsGameBudgetAllocatorTickIntervalDetailConfig>();

	public TsGameBudgetAllocatorTickIntervalDetailConfig Default
	{
		get
		{
			return _Default;
		}
		set
		{
			_Default = value;
			ConfigMap["Default"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Normal_Render
	{
		get
		{
			return _Normal_Render;
		}
		set
		{
			_Normal_Render = value;
			ConfigMap["Normal_Render"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Normal_NotRendered
	{
		get
		{
			return _Normal_NotRendered;
		}
		set
		{
			_Normal_NotRendered = value;
			ConfigMap["Normal_NotRendered"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Normal_Fighting
	{
		get
		{
			return _Normal_Fighting;
		}
		set
		{
			_Normal_Fighting = value;
			ConfigMap["Normal_Fighting"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Fighting_Rendered
	{
		get
		{
			return _Fighting_Rendered;
		}
		set
		{
			_Fighting_Rendered = value;
			ConfigMap["Fighting_Rendered"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Fighting_NotRendered
	{
		get
		{
			return _Fighting_NotRendered;
		}
		set
		{
			_Fighting_NotRendered = value;
			ConfigMap["Fighting_NotRendered"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Fighting_Fighting
	{
		get
		{
			return _Fighting_Fighting;
		}
		set
		{
			_Fighting_Fighting = value;
			ConfigMap["Fighting_Fighting"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Cutscene_Rendered
	{
		get
		{
			return _Cutscene_Rendered;
		}
		set
		{
			_Cutscene_Rendered = value;
			ConfigMap["Cutscene_Rendered"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Cutscene_NotRendered
	{
		get
		{
			return _Cutscene_NotRendered;
		}
		set
		{
			_Cutscene_NotRendered = value;
			ConfigMap["Cutscene_NotRendered"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig Cutscene_Fighting
	{
		get
		{
			return _Cutscene_Fighting;
		}
		set
		{
			_Cutscene_Fighting = value;
			ConfigMap["Cutscene_Fighting"] = value;
		}
	}

	public TsGameBudgetAllocatorTickIntervalDetailConfig this[string key] => ConfigMap[key];

	public Dictionary<string, TsGameBudgetAllocatorTickIntervalDetailConfig>.KeyCollection Keys => ConfigMap.Keys;
}
