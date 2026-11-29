using System;
using System.Collections.Generic;
using CSharpScript.Typing;
using UnrealEngine;

public class TickSystem : Singleton
{
	private const int SECOND_TO_MILLISECOND = 1000;

	public const int InvalidId = -1;

	private bool IsPausedInternal;

	public int PausedFrame = -1;

	private int Increment;

	private UKuroTickManager? KuroTickManager;

	private readonly Dictionary<int, Ticker> Tickers = new Dictionary<int, Ticker>();

	private readonly Dictionary<ETickingGroup, Action<float>> Delegates = new Dictionary<ETickingGroup, Action<float>>();

	private readonly Dictionary<ETickingGroup, List<List<Ticker>?>> Groups = new Dictionary<ETickingGroup, List<List<Ticker>>>();

	private readonly HashSet<int> PendingRemoveIds = new HashSet<int>();

	private bool IsIterating;

	private ETickingGroup IteratingGroup;

	private int IteratingPriority;

	private static TickSystem? _instance;

	public bool IsPaused
	{
		get
		{
			if (IsPausedInternal)
			{
				return Time.Instance.Frame > PausedFrame;
			}
			return false;
		}
		set
		{
			IsPausedInternal = value;
			if (value)
			{
				PausedFrame = Time.Instance.Frame;
			}
		}
	}

	public bool IsSetPaused => IsPausedInternal;

	public static TickSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TickSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize(UGameInstance gameInstance)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		KuroTickManager = new UKuroTickManager((UnrealUObject)(object)gameInstance, (string)null, (EObjectFlags)0);
		Tickers.Clear();
		Groups.Clear();
	}

	public void Destroy()
	{
		foreach (KeyValuePair<ETickingGroup, Action<float>> @delegate in Delegates)
		{
			@delegate.Deconstruct(out var _, out var value);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)value);
		}
		KuroTickManager.ClearTick();
	}

	public bool Has(int id)
	{
		if (id > 0)
		{
			return Tickers.ContainsKey(id);
		}
		return false;
	}

	public Ticker? Add(Action<float>? handle, string name, ETickingGroup group = (ETickingGroup)0, bool tickEvenPaused = false, int priority = 0, bool ignoreSelfCenterMode = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		if (handle == null)
		{
			Log.Instance.Error((ELogModule)21, (ELogAuthor)1, "处理方法不存在", ("handle", (object)handle));
			return null;
		}
		int num = ++Increment;
		Ticker ticker = new Ticker(num, handle, group, priority, name, 0, tickEvenPaused, ignoreSelfCenterMode);
		Tickers[num] = ticker;
		Groups.TryGetValue(group, out List<List<Ticker>> value);
		if (value == null)
		{
			value = new List<List<Ticker>>();
			Groups[group] = value;
		}
		while (value.Count <= priority)
		{
			value.Add(null);
		}
		List<Ticker> set = value[priority];
		if (set != null)
		{
			set.Add(ticker);
			return ticker;
		}
		set = new List<Ticker>();
		set.Add(ticker);
		value[priority] = set;
		Action<float> action = (float delta) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			IsIterating = true;
			IteratingGroup = group;
			IteratingPriority = priority;
			float num2 = delta * 1000f;
			for (int i = 0; i < set.Count; i++)
			{
				Ticker ticker2 = set[i];
				if (!ticker2.PendingRemove && (!IsPaused || ticker2.TickEvenPaused))
				{
					float delta2 = (ticker2.IgnoreSelfCenterMode ? (num2 * Time.Instance.InverseSelfCenteredTimeDilation) : num2);
					Handle(ticker2, delta2);
				}
			}
			IsIterating = false;
			foreach (int pendingRemoveId in PendingRemoveIds)
			{
				Remove(pendingRemoveId);
			}
			PendingRemoveIds.Clear();
		};
		Delegates[group] = action;
		KuroTickManager.AddTick(group, DelegateUtils.ToManualReleaseDelegate<FTickHandler>((Delegate)action), priority);
		return ticker;
	}

	public bool Remove(int id)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		Tickers.TryGetValue(id, out Ticker value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)21, (ELogAuthor)1, "编号不存在", ("id", (object)id));
			return false;
		}
		if (IsIterating && IteratingGroup == value.Group && IteratingPriority == value.Priority)
		{
			value.PendingRemove = true;
			PendingRemoveIds.Add(id);
			return true;
		}
		Tickers.Remove(id);
		Groups.TryGetValue(value.Group, out List<List<Ticker>> value2);
		if (value2 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", id);
			buffer[1] = ("group", value.Group);
			instance.Error((ELogModule)21, (ELogAuthor)1, "分组不存在", buffer);
			return false;
		}
		if (value2.Count <= value.Priority || value2[value.Priority] == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("id", id);
			buffer2[1] = ("group", value.Group);
			buffer2[2] = ("priority", value.Priority);
			instance2.Error((ELogModule)21, (ELogAuthor)6, "优先级不存在", buffer2);
			return false;
		}
		List<Ticker> list = value2[value.Priority];
		list.Remove(value);
		if (list.Count == 0)
		{
			Groups.Remove(value.Group);
			Delegates.TryGetValue(value.Group, out Action<float> value3);
			Delegates.Remove(value.Group);
			KuroTickManager.RemoveTick(value.Group);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)value3);
		}
		return true;
	}

	public bool Pause(int id)
	{
		Tickers.TryGetValue(id, out Ticker value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)21, (ELogAuthor)1, "编号不存在", ("id", (object)id));
			return false;
		}
		value.Pause = true;
		return true;
	}

	public bool Resume(int id)
	{
		Tickers.TryGetValue(id, out Ticker value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)21, (ELogAuthor)1, "编号不存在", ("id", (object)id));
			return false;
		}
		value.Pause = false;
		return true;
	}

	private void Handle(Ticker ticker, float delta)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (ticker.Pause)
		{
			return;
		}
		float obj = delta;
		if (ticker.TickIntervalMs > 0)
		{
			ticker.CoolDown += delta;
			if (ticker.CoolDown < (float)ticker.TickIntervalMs)
			{
				return;
			}
			float num = ticker.CoolDown % (float)ticker.TickIntervalMs;
			obj = ticker.CoolDown - num;
			ticker.CoolDown = num;
		}
		ticker.Count++;
		double milliseconds = KuroTime.GetMilliseconds64();
		try
		{
			ticker.Handle(obj);
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", ticker.Id);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)21, (ELogAuthor)1, "处理方法执行异常", ex, buffer);
		}
		if (!PerfSight.Instance.IsEnable || (int)ticker.Group != 0)
		{
			return;
		}
		int maxFps = UKuroRenderingRuntimeBPPluginBPLibrary.GetMaxFps();
		double num2 = 1000.0 / (double)maxFps;
		float gameThreadTime = UKuroRenderingRuntimeBPPluginBPLibrary.GetGameThreadTime();
		float renderThreadTime = UKuroRenderingRuntimeBPPluginBPLibrary.GetRenderThreadTime();
		if ((double)gameThreadTime > num2 * 2.0 || (double)renderThreadTime > num2 * 2.0)
		{
			double num3 = KuroTime.GetMilliseconds64() - milliseconds;
			if (ticker.Name == "Core")
			{
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "[PrePhysics]TickSystem_Core", (float)num3);
			}
			else if (ticker.Name == "Game")
			{
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "[PrePhysics]TickSystem_Game", (float)num3);
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "[PrePhysics]TickSystem_GameThreadTime", gameThreadTime);
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "[PrePhysics]TickSystem_RenderThreadTime", renderThreadTime);
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "[PrePhysics]TickSystem_RHIThreadTime", UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIThreadTime());
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "[PrePhysics]TickSystem_PresentTime", UKuroRenderingRuntimeBPPluginBPLibrary.GetSwapBufferTime());
			}
		}
	}

	public void AddTickPrerequisiteActor(ETickingGroup group, AActor actor, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.AddPrerequisiteActor(group, actor, priority);
	}

	public void RemoveTickPrerequisiteActor(ETickingGroup group, AActor actor, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.RemovePrerequisiteActor(group, actor, priority);
	}

	public void AddTickPrerequisiteActorComp(ETickingGroup group, UActorComponent comp, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.AddPrerequisiteActorComponent(group, comp, priority);
	}

	public void RemoveTickPrerequisiteActorComp(ETickingGroup group, UActorComponent comp, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.RemovePrerequisiteActorComponent(group, comp, priority);
	}

	public void SetSkeletalMeshProxyTickFunction(ETickingGroup group, USkeletalMeshComponent comp, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.SetSkeletalMeshProxyTickFunction(group, comp, priority);
	}

	public void CleanSkeletalMeshProxyTickFunction(USkeletalMeshComponent comp)
	{
		KuroTickManager.CleanSkeletalMeshProxyTickFunction(comp);
	}

	public void SetMovementProxyTickFunction(ETickingGroup group, UCharacterMovementComponent comp, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.SetCharacterMovementProxyTickFunction(group, comp, priority);
	}

	public void CleanMovementProxyTickFunction(UCharacterMovementComponent comp)
	{
		KuroTickManager.CleanCharacterMovementProxyTickFunction(comp);
	}

	public void SetTickFunctionCompletionCallbackInMainThread(ETickingGroup group, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.SetTickFunctionCompletionCallbackInMainThread(group, priority);
	}

	public void SetGamePrerequisiteTickFunction(ETickingGroup group, int priority)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		KuroTickManager.SetGamePrerequisiteTickFunction(group, priority);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TickSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TickSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
