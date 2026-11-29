using System;
using System.Collections.Generic;

public class UeMovementTickController : IStaticVariableResetter
{
	protected static List<HashSet<IUeMovementComp>> Managers;

	protected static List<IUeMovementComp> PreTickedManagers;

	protected static EMovementManageMode ManageMode;

	private static bool EnabledMovementParallelInternal;

	[StaticVariableRuleIgnore]
	public static bool EnabledMovementParallel
	{
		get
		{
			return EnabledMovementParallelInternal;
		}
		set
		{
			EnabledMovementParallelInternal = value;
		}
	}

	static UeMovementTickController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void SetTickManageMode(EMovementManageMode mode)
	{
		ManageMode = mode;
	}

	public static void AddManager(IUeMovementComp manager, int priority)
	{
		while (Managers.Count <= priority)
		{
			Managers.Add(new HashSet<IUeMovementComp>());
		}
		Managers[priority].Add(manager);
	}

	public static void DeleteManager(IUeMovementComp manager, int priority)
	{
		while (Managers.Count <= priority)
		{
			Managers.Add(new HashSet<IUeMovementComp>());
		}
		Managers[priority].Remove(manager);
	}

	public static bool CanTickManager(IUeMovementComp manager)
	{
		if (ManageMode != EMovementManageMode.Default || !manager.CanTickDefault())
		{
			if (ManageMode == EMovementManageMode.TickWithDistance)
			{
				return manager.CanTickWithDistance();
			}
			return false;
		}
		return true;
	}

	public static void TickManagersPriority1(float delta)
	{
		if (ManageMode == EMovementManageMode.None)
		{
			return;
		}
		PreTickedManagers.Clear();
		if (!UeSkeletalTickController.EnabledNewSkelTickTiming)
		{
			for (int num = Managers.Count - 1; num >= 0; num--)
			{
				foreach (IUeMovementComp item in Managers[num])
				{
					if (CanTickManager(item))
					{
						PreTickedManagers.Add(item);
						item.PreProxyTick(delta);
					}
				}
			}
			return;
		}
		for (int num2 = Managers.Count - 1; num2 >= 0; num2--)
		{
			List<IUeMovementComp> list = new List<IUeMovementComp>();
			foreach (IUeMovementComp item2 in Managers[num2])
			{
				if (CanTickManager(item2))
				{
					if (item2.SkelTickMgr?.MainSkelComp == null || item2.SkelTickMgr.MainSkelComp.GetAnimInstanceUpdateState() > 1)
					{
						PreTickedManagers.Add(item2);
						item2.PreProxyTick(delta);
					}
					else
					{
						list.Add(item2);
					}
				}
			}
			List<IUeMovementComp> list2 = new List<IUeMovementComp>();
			int num3 = list.Count + 1;
			while (list.Count > 0 && list.Count < num3)
			{
				num3 = list.Count;
				foreach (IUeMovementComp item3 in list)
				{
					if (item3.SkelTickMgr.MainSkelComp.GetAnimInstanceUpdateState() != 1)
					{
						PreTickedManagers.Add(item3);
						item3.PreProxyTick(delta);
					}
					else
					{
						list2.Add(item3);
					}
				}
				List<IUeMovementComp> list3 = list;
				list = list2;
				list2 = list3;
				list2.Clear();
			}
			if (list.Count > 0)
			{
				foreach (IUeMovementComp item4 in list)
				{
					PreTickedManagers.Add(item4);
					item4.PreProxyTick(delta);
				}
			}
		}
	}

	public static void TickManagers()
	{
		foreach (IUeMovementComp preTickedManager in PreTickedManagers)
		{
			preTickedManager.ProxyTick();
		}
		PreTickedManagers.Clear();
	}

	public static void CreateStaticDefaultValue()
	{
		EnabledMovementParallelInternal = true;
		Managers = new List<HashSet<IUeMovementComp>>();
		PreTickedManagers = new List<IUeMovementComp>();
		ManageMode = EMovementManageMode.Default;
	}

	public static void ResetStaticDefaultValue()
	{
		EnabledMovementParallelInternal = false;
		Managers = null;
		PreTickedManagers = null;
		ManageMode = EMovementManageMode.Default;
	}
}
