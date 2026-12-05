using System;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Operation;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

[Model(0)]
public class DangoBrawlModel : ModelBase
{
	private DangoBrawlRollbackController? RollbackController;

	private DangoBrawlTouchController? TouchController;

	private DangoBrawlDataController? DataController;

	private DangoBrawlOperationDispatcher? OperationDispatcher;

	private DangoBrawlItemViewRegistry? ViewRegistry;

	protected DangoBrawlBattleManager? BattleManager;

	private int PlayRateIndex;

	private static DangoBrawlModel? _Instance;

	public static DangoBrawlModel Instance => _Instance;

	public void SetPlayRate()
	{
		PlayRateIndex++;
		if (PlayRateIndex >= DangoBrawlConst.DangoBrawlPlayRateList.Count)
		{
			PlayRateIndex = 0;
		}
		float playRate = GetPlayRate();
		AudioSystem.Instance.SetRtpcValue("sys_game_3_7_tuanzi_timescale", (float)((playRate == 1f) ? 1 : 2), (Nullable)null);
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, playRate);
	}

	public float GetPlayRate()
	{
		return DangoBrawlConst.DangoBrawlPlayRateList[PlayRateIndex];
	}

	public void ApplyPlayRate()
	{
		float playRate = GetPlayRate();
		AudioSystem.Instance.SetRtpcValue("sys_game_3_7_tuanzi_timescale", (float)((playRate == 1f) ? 1 : 2), (Nullable)null);
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, playRate);
	}

	public void ResetPlayRate()
	{
		AudioSystem.Instance.SetRtpcValue("sys_game_3_7_tuanzi_timescale", 1f, (Nullable)null);
		UGameplayStatics.SetGlobalTimeDilation((UObject)(object)GlobalData.World, 1f);
	}

	public void CreateViewData(ActivityDangoBrawlData data)
	{
		CleanViewData();
		RollbackController = new DangoBrawlRollbackController(data);
		TouchController = new DangoBrawlTouchController(data);
		DataController = new DangoBrawlDataController(data);
		OperationDispatcher = new DangoBrawlOperationDispatcher();
		ViewRegistry = new DangoBrawlItemViewRegistry();
		RollbackController.Start();
		TouchController.Start();
		DataController.Start();
		OperationDispatcher.Start();
		ViewRegistry.Start();
	}

	public void CleanViewData()
	{
		RollbackController?.Stop();
		TouchController?.Stop();
		DataController?.Stop();
		OperationDispatcher?.Stop();
		ViewRegistry?.Stop();
		TouchController = null;
		DataController = null;
		OperationDispatcher = null;
		ViewRegistry = null;
		RollbackController = null;
	}

	public DangoBrawlTouchController? GetTouchController()
	{
		return TouchController;
	}

	public DangoBrawlDataController? GetDataController()
	{
		return DataController;
	}

	public DangoBrawlOperationDispatcher? GetOperationDispatcher()
	{
		return OperationDispatcher;
	}

	public DangoBrawlItemViewRegistry? GetViewRegistry()
	{
		return ViewRegistry;
	}

	public DangoBrawlRollbackController? GetRollbackController()
	{
		return RollbackController;
	}

	public void InitBattleManager()
	{
		DestroyBattleManager();
		BattleManager = new DangoBrawlBattleManager();
		BattleManager.Init();
	}

	public void DestroyBattleManager()
	{
		BattleManager?.Destroy();
		BattleManager = null;
	}

	public DangoBrawlBattleManager? GetBattleManager(bool needCheck = true)
	{
		if ((BattleManager == null) & needCheck)
		{
			Log.Instance.Error((ELogModule)345, (ELogAuthor)78, "[GetBattleManager] : BattleManager为空", default(ReadOnlySpan<(string, object)>));
		}
		return BattleManager;
	}

	public static DangoBrawlModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DangoBrawlModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoBrawlModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
