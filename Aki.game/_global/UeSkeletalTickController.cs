using System;
using System.Collections.Generic;
using UnrealEngine;

public class UeSkeletalTickController : IStaticVariableResetter
{
	protected static HashSet<UeSkeletalTickManageComponent> Managers;

	protected static HashSet<UeSkeletalTickManageComponent> NotParallelManagers;

	protected static List<UeSkeletalTickManageComponent> TickedManagers;

	static UeSkeletalTickController()
	{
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
			SetSkeletalMeshConfig(manager, UeTickManageDefine.EnabledNewSkelTickTiming, UeTickManageDefine.EnabledKuroParallel, UeTickManageDefine.EnabledKawaiiParallel);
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
		foreach (USkeletalMeshComponent skeletalComp in manager.SkeletalComps)
		{
			skeletalComp.SetUseProxyDataBuffer(false);
			skeletalComp.bUseDelayComplete = false;
			skeletalComp.bUseKuroParallel = false;
			skeletalComp.bUseParallelSkelCtrlNodeEval = false;
		}
	}

	public static void TickManagersStep1(float deltaSeconds)
	{
		if (UeTickManageDefine.EnabledNewSkelTickTiming)
		{
			TickedManagers.Clear();
			foreach (UeSkeletalTickManageComponent manager in Managers)
			{
				if (((EntityComponent)manager).Active)
				{
					TickedManagers.Add(manager);
					manager.TickStep1(deltaSeconds, delayCompleteParallel: true);
				}
			}
			{
				foreach (UeSkeletalTickManageComponent notParallelManager in NotParallelManagers)
				{
					if (((EntityComponent)notParallelManager).Active)
					{
						TickedManagers.Add(notParallelManager);
						notParallelManager.TickStep1(deltaSeconds, delayCompleteParallel: true);
					}
				}
				return;
			}
		}
		foreach (UeSkeletalTickManageComponent manager2 in Managers)
		{
			if (((EntityComponent)manager2).Active)
			{
				manager2.TickStep1(deltaSeconds);
			}
		}
		foreach (UeSkeletalTickManageComponent notParallelManager2 in NotParallelManagers)
		{
			if (((EntityComponent)notParallelManager2).Active)
			{
				notParallelManager2.TickStep1(deltaSeconds);
			}
		}
	}

	public static void TickManagersStep2()
	{
		foreach (UeSkeletalTickManageComponent tickedManager in TickedManagers)
		{
			if (tickedManager.TickMode == ESkeletalMeshTickMode.TsProxy || tickedManager.TickMode == ESkeletalMeshTickMode.TsProxyMainMeshNotParallel)
			{
				tickedManager.UnlockEvaluation();
			}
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

	public static void RefreshSkeletalMeshConfig()
	{
		foreach (UeSkeletalTickManageComponent manager in Managers)
		{
			SetSkeletalMeshConfig(manager, UeTickManageDefine.EnabledNewSkelTickTiming, UeTickManageDefine.EnabledKuroParallel, UeTickManageDefine.EnabledKawaiiParallel);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		Managers = new HashSet<UeSkeletalTickManageComponent>();
		NotParallelManagers = new HashSet<UeSkeletalTickManageComponent>();
		TickedManagers = new List<UeSkeletalTickManageComponent>();
		UeTickManageDefine.RegisterConfigChanged(RefreshSkeletalMeshConfig);
	}

	public static void ResetStaticDefaultValue()
	{
		UeTickManageDefine.UnregisterConfigChanged(RefreshSkeletalMeshConfig);
		Managers = null;
		NotParallelManagers = null;
		TickedManagers = null;
	}
}
