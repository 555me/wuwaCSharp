using System;
using System.Collections.Generic;
using CSharpScript.Typing;

public class BulletActionRunner : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly Stat RunStat;

	private static List<Stat?>? _actionStatList;

	private readonly BulletActionCenter ActionCenter = new BulletActionCenter();

	private EBulletActionRunnerState State;

	private List<BulletInfo> BulletInfoList = new List<BulletInfo>();

	private List<BulletInfo> NextBulletInfoList = new List<BulletInfo>();

	private BulletInfo? CurRunningBulletInfo;

	private static List<Stat?> ActionStatList => _actionStatList;

	static BulletActionRunner()
	{
		RunStat = Stat.Create("BulletActionRunner", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Init()
	{
		ActionCenter.Init();
	}

	public void Clear()
	{
		ActionCenter.Clear();
	}

	public BulletActionCenter GetActionCenter()
	{
		return ActionCenter;
	}

	public void Pause()
	{
		if (State != EBulletActionRunnerState.Idle)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)17, "当前不是空闲状态，不允许暂停", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			State = EBulletActionRunnerState.Pause;
		}
	}

	public void Resume()
	{
		if (State != EBulletActionRunnerState.Pause)
		{
			Log.Instance.Error((ELogModule)4, (ELogAuthor)17, "当前不是暂停状态", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			State = EBulletActionRunnerState.Idle;
		}
	}

	public void Run(float delta = 0f, bool isAfterTick = false)
	{
		if (State != EBulletActionRunnerState.Idle)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "当前不是空闲状态，不允许切换到运行状态", default(ReadOnlySpan<(string, object)>));
			return;
		}
		State = EBulletActionRunnerState.Running;
		OrderedDictionary<int, BulletEntity> bulletEntityMap = BulletModel.Instance.GetBulletEntityMap();
		if (delta > 0f)
		{
			BulletInfoList.Clear();
			NextBulletInfoList.Clear();
			foreach (BulletEntity value in bulletEntityMap.Values)
			{
				BulletInfo bulletInfo = value.GetBulletInfo();
				BulletInfoList.Add(bulletInfo);
			}
		}
		RunCurBulletInfoList(delta, isAfterTick);
		BulletInfoList.Clear();
		while (NextBulletInfoList.Count > 0)
		{
			List<BulletInfo> bulletInfoList = BulletInfoList;
			BulletInfoList = NextBulletInfoList;
			NextBulletInfoList = bulletInfoList;
			RunCurBulletInfoList();
			BulletInfoList.Clear();
		}
		State = EBulletActionRunnerState.ClearBullet;
		BulletModel.Instance.ClearDestroyedBullets();
		State = EBulletActionRunnerState.Idle;
	}

	private void RunCurBulletInfoList(float delta = 0f, bool isAfterTick = false)
	{
		double num = 0.0;
		foreach (BulletInfo bulletInfo in BulletInfoList)
		{
			if (PerformanceController.Instance.IsEntityTickPerformanceTest)
			{
				num = KuroTime.GetMilliseconds64();
			}
			try
			{
				CurRunningBulletInfo = bulletInfo;
				BulletActionCenter actionCenter = bulletInfo.ActionCenter;
				if (delta > 0f)
				{
					List<BulletActionBase> persistentActionList = bulletInfo.PersistentActionList;
					if (!isAfterTick)
					{
						foreach (BulletActionBase item in persistentActionList)
						{
							item.Tick(delta);
						}
					}
					else
					{
						foreach (BulletActionBase item2 in persistentActionList)
						{
							item2.AfterTick(delta);
						}
					}
					for (int num2 = persistentActionList.Count - 1; num2 >= 0; num2--)
					{
						BulletActionBase bulletActionBase = persistentActionList[num2];
						if (bulletActionBase.IsFinish)
						{
							persistentActionList.RemoveAt(num2);
							actionCenter.RecycleBulletAction(bulletActionBase);
						}
					}
				}
				while (bulletInfo.ActionInfoList.Count > 0 || bulletInfo.NextActionInfoList.Count > 0)
				{
					foreach (BulletActionInfoBase actionInfo in bulletInfo.ActionInfoList)
					{
						BulletActionBase bulletActionBase2 = actionCenter.CreateBulletAction(actionInfo.Type);
						if (BulletConstant.Instance.OpenActionStat)
						{
							bulletActionBase2.Execute(bulletInfo, actionInfo);
						}
						else
						{
							bulletActionBase2.Execute(bulletInfo, actionInfo);
						}
						if (!bulletActionBase2.IsInPool)
						{
							if (bulletActionBase2.IsFinish)
							{
								actionCenter.RecycleBulletAction(bulletActionBase2);
							}
							else
							{
								bulletInfo.PersistentActionList.Add(bulletActionBase2);
							}
						}
						else
						{
							actionCenter.RecycleBulletAction(bulletActionBase2);
						}
					}
					bulletInfo.SwapActionInfoList();
				}
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("BulletEntityId", bulletInfo.BulletEntityId);
				buffer[1] = ("BulletRowName", bulletInfo.BulletRowName);
				buffer[2] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)74, (ELogAuthor)17, "Run BulletAction Error", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
			if (PerformanceController.Instance.IsEntityTickPerformanceTest)
			{
				PerformanceController.Instance.CollectTickPerformanceInfo("Bullet", false, KuroTime.GetMilliseconds64() - num, (EMeasureMode)1, bulletInfo.BornFrameCount);
			}
		}
		CurRunningBulletInfo = null;
	}

	public void AddAction(BulletInfo bulletInfo, BulletActionInfoBase actionInfo)
	{
		switch (State)
		{
		case EBulletActionRunnerState.Idle:
			bulletInfo.ActionInfoList.Add(actionInfo);
			BulletInfoList.Add(bulletInfo);
			Run();
			break;
		case EBulletActionRunnerState.Pause:
			bulletInfo.ActionInfoList.Add(actionInfo);
			break;
		case EBulletActionRunnerState.Running:
			bulletInfo.NextActionInfoList.Add(actionInfo);
			if (bulletInfo != CurRunningBulletInfo)
			{
				NextBulletInfoList.Add(bulletInfo);
			}
			break;
		case EBulletActionRunnerState.ClearBullet:
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "清理子弹数据期间不允许有新的行为进来，请检查代码逻辑", default(ReadOnlySpan<(string, object)>));
			break;
		default:
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "当前状态异常", default(ReadOnlySpan<(string, object)>));
			break;
		}
	}

	public bool IsRunning()
	{
		return State == EBulletActionRunnerState.Running;
	}

	public static void InitStat()
	{
		if (!BulletConstant.Instance.OpenActionStat || ActionStatList.Count > 0)
		{
			return;
		}
		for (int i = 0; i < 21; i++)
		{
			switch (i)
			{
			case 6:
				ActionStatList.Add(Stat.Create("BulletActionInitCollision", "", ""));
				continue;
			case 3:
				ActionStatList.Add(Stat.Create("BulletActionInitMove", "", ""));
				continue;
			case 7:
				ActionStatList.Add(Stat.Create("BulletActionUpdateEffect", "", ""));
				continue;
			case 13:
				ActionStatList.Add(Stat.Create("BulletActionDestroyBullet", "", ""));
				continue;
			case 11:
				ActionStatList.Add(Stat.Create("BulletActionSummonBullet", "", ""));
				continue;
			}
			if (BulletConstant.Instance.OpenAllActionStat)
			{
				Stat item = null;
				ActionStatList.Add(item);
			}
			else
			{
				ActionStatList.Add(null);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_actionStatList = new List<Stat>();
	}

	public static void ResetStaticDefaultValue()
	{
		_actionStatList = null;
	}
}
