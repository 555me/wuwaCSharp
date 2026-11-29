using System;
using System.Collections.Generic;
using UnrealEngine;

public class UeSkeletalTickController : IStaticVariableResetter
{
	protected static HashSet<UeSkeletalTickManageComponent> Managers;

	protected static HashSet<UeSkeletalTickManageComponent> NotParallelManagers;

	private static HashSet<UeSkeletalTickManageComponent> AfterMovementManagers;

	protected static List<UeSkeletalTickManageComponent> TickedManagers;

	private static bool EnabledNewSkelTickTimingInternal;

	[StaticVariableRuleIgnore]
	private static bool EnabledKuroParallelInternal;

	[StaticVariableRuleIgnore]
	private static bool EnabledKawaiiParallelInternal;

	[StaticVariableRuleIgnore]
	private static bool IsInit;

	[StaticVariableRuleIgnore]
	private static bool MainRoleParallelInternal;

	[StaticVariableRuleIgnore]
	public static bool EnabledNewSkelTickTiming
	{
		get
		{
			return EnabledNewSkelTickTimingInternal;
		}
		set
		{
			if (EnabledNewSkelTickTimingInternal != value)
			{
				EnabledNewSkelTickTimingInternal = value;
				RefreshSkeletalMeshConfig();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledKuroParallel
	{
		get
		{
			if (EnabledKuroParallelInternal)
			{
				return !UeTickManageDefine.MovementPredictMode;
			}
			return false;
		}
		set
		{
			if (EnabledKuroParallelInternal != value)
			{
				EnabledKuroParallelInternal = value;
				RefreshSkeletalMeshConfig();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledKawaiiParallel
	{
		get
		{
			return EnabledKawaiiParallelInternal;
		}
		set
		{
			if (EnabledKawaiiParallelInternal != value)
			{
				EnabledKawaiiParallelInternal = value;
				RefreshSkeletalMeshConfig();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool MainRoleParallel
	{
		get
		{
			if (!IsInit)
			{
				MainRoleParallel = true;
			}
			return MainRoleParallelInternal;
		}
		set
		{
			MainRoleParallelInternal = value;
			IsInit = true;
		}
	}

	static UeSkeletalTickController()
	{
		EnabledKuroParallelInternal = true;
		EnabledKawaiiParallelInternal = false;
		IsInit = false;
		MainRoleParallelInternal = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static void SetSkeletalMeshConfig(UeSkeletalTickManageComponent manager, bool useNewAnimUpdate, bool useKuroParallel, bool useKawaiiParallel)
	{
		foreach (USkeletalMeshComponent skeletalComp in manager.SkeletalComps)
		{
			skeletalComp.SetUseProxyDataBuffer(useNewAnimUpdate);
			skeletalComp.bUseDelayComplete = useNewAnimUpdate;
			skeletalComp.bUseKuroParallel = useKuroParallel;
			skeletalComp.bUseParallelSkelCtrlNodeEval = useKawaiiParallel;
		}
	}

	public static void AddManager(UeSkeletalTickManageComponent manager)
	{
		if (manager.TickMode == ESkeletalMeshTickMode.TsProxy)
		{
			Managers.Add(manager);
			SetSkeletalMeshConfig(manager, EnabledNewSkelTickTiming, EnabledKuroParallel, EnabledKawaiiParallel);
		}
		else if (manager.TickMode == ESkeletalMeshTickMode.TsAfterMovement)
		{
			AfterMovementManagers.Add(manager);
		}
		else
		{
			NotParallelManagers.Add(manager);
		}
	}

	public static void DeleteManager(UeSkeletalTickManageComponent manager)
	{
		Managers.Remove(manager);
		NotParallelManagers.Remove(manager);
		AfterMovementManagers.Remove(manager);
		foreach (USkeletalMeshComponent skeletalComp in manager.SkeletalComps)
		{
			skeletalComp.SetUseProxyDataBuffer(false);
			skeletalComp.bUseDelayComplete = false;
			skeletalComp.bUseKuroParallel = false;
			skeletalComp.bUseParallelSkelCtrlNodeEval = false;
		}
	}

	public static void TickManagers(float deltaSeconds)
	{
		if (EnabledNewSkelTickTiming)
		{
			TickedManagers.Clear();
			foreach (UeSkeletalTickManageComponent manager in Managers)
			{
				if (((EntityComponent)manager).Active)
				{
					TickedManagers.Add(manager);
					manager.ProxyTick(deltaSeconds, delayCompleteParallel: true);
				}
			}
			{
				foreach (UeSkeletalTickManageComponent notParallelManager in NotParallelManagers)
				{
					if (((EntityComponent)notParallelManager).Active)
					{
						TickedManagers.Add(notParallelManager);
						notParallelManager.ProxyTick(deltaSeconds, delayCompleteParallel: true);
					}
				}
				return;
			}
		}
		foreach (UeSkeletalTickManageComponent manager2 in Managers)
		{
			if (((EntityComponent)manager2).Active)
			{
				manager2.ProxyTick(deltaSeconds);
			}
		}
		foreach (UeSkeletalTickManageComponent notParallelManager2 in NotParallelManagers)
		{
			if (((EntityComponent)notParallelManager2).Active)
			{
				notParallelManager2.ProxyTick(deltaSeconds);
			}
		}
	}

	public static void TickManagersStep2()
	{
		foreach (UeSkeletalTickManageComponent tickedManager in TickedManagers)
		{
			tickedManager.UnlockEvaluation();
		}
	}

	public static void DealCompleteSkeletalComp()
	{
		foreach (UeSkeletalTickManageComponent tickedManager in TickedManagers)
		{
			tickedManager.DealComplete();
		}
		TickedManagers.Clear();
	}

	public static void AfterTickManagers(float deltaSeconds)
	{
		foreach (UeSkeletalTickManageComponent manager in Managers)
		{
			if (((EntityComponent)manager).Active)
			{
				manager.AfterProxyTick(deltaSeconds);
			}
		}
		foreach (UeSkeletalTickManageComponent notParallelManager in NotParallelManagers)
		{
			if (((EntityComponent)notParallelManager).Active)
			{
				notParallelManager.AfterProxyTick(deltaSeconds);
			}
		}
	}

	public static void TickAfterMovement(float deltaSeconds)
	{
		UeSkeletalTickManageComponent[] array = NoLinq.ToArray<UeSkeletalTickManageComponent>((IEnumerable<UeSkeletalTickManageComponent>)AfterMovementManagers);
		foreach (UeSkeletalTickManageComponent ueSkeletalTickManageComponent in array)
		{
			if (((EntityComponent)ueSkeletalTickManageComponent).Active && AfterMovementManagers.Contains(ueSkeletalTickManageComponent))
			{
				ueSkeletalTickManageComponent.TickAfterMovement(deltaSeconds);
			}
		}
	}

	public static void RefreshSkeletalMeshConfig()
	{
		foreach (UeSkeletalTickManageComponent manager in Managers)
		{
			SetSkeletalMeshConfig(manager, EnabledNewSkelTickTiming, EnabledKuroParallel, EnabledKawaiiParallel);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		EnabledNewSkelTickTimingInternal = true;
		EnabledKuroParallelInternal = true;
		EnabledKawaiiParallelInternal = false;
		Managers = new HashSet<UeSkeletalTickManageComponent>();
		NotParallelManagers = new HashSet<UeSkeletalTickManageComponent>();
		AfterMovementManagers = new HashSet<UeSkeletalTickManageComponent>();
		TickedManagers = new List<UeSkeletalTickManageComponent>();
		UeTickManageDefine.RegisterConfigChanged(RefreshSkeletalMeshConfig);
	}

	public static void ResetStaticDefaultValue()
	{
		UeTickManageDefine.UnregisterConfigChanged(RefreshSkeletalMeshConfig);
		EnabledKawaiiParallelInternal = false;
		EnabledNewSkelTickTimingInternal = false;
		EnabledKuroParallelInternal = false;
		IsInit = false;
		MainRoleParallelInternal = false;
		Managers = null;
		NotParallelManagers = null;
		AfterMovementManagers = null;
		TickedManagers = null;
	}
}
