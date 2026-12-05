using System;
using System.Collections.Generic;

public class BulletActionContainer
{
	private EBulletAction Type;

	private Type? ActionInfoClass;

	private Type? ActionClass;

	private bool IsPersistentAction;

	private List<BulletActionInfoBase>? AllActionInfoList;

	private List<BulletActionInfoBase>? ActionInfoList;

	private List<BulletActionBase>? AllActionList;

	private List<BulletActionBase>? ActionList;

	private bool IsSimpleActionInfo;

	public EBulletAction ActionType => Type;

	public void Init(EBulletAction type, Type actionInfoClass, Type actionClass, bool isPersistentAction = false)
	{
		Type = type;
		ActionInfoClass = actionInfoClass;
		ActionClass = actionClass;
		IsPersistentAction = isPersistentAction;
		IsSimpleActionInfo = ActionInfoClass == typeof(BulletActionInfoSimple);
		AllActionInfoList = new List<BulletActionInfoBase>();
		ActionInfoList = new List<BulletActionInfoBase>();
		BulletActionInfoBase bulletActionInfoBase = CreateActionInfo();
		bulletActionInfoBase.IsInPool = true;
		ActionInfoList.Add(bulletActionInfoBase);
		AllActionList = new List<BulletActionBase>();
		ActionList = new List<BulletActionBase>();
		BulletActionBase bulletActionBase = CreateAction();
		bulletActionBase.IsInPool = true;
		ActionList.Add(bulletActionBase);
	}

	public void InitAsOverride(BulletActionContainer baseContainer, Type actionClass, bool isPersistentAction)
	{
		Type = baseContainer.Type;
		ActionInfoClass = baseContainer.ActionInfoClass;
		ActionClass = actionClass;
		IsPersistentAction = isPersistentAction;
		IsSimpleActionInfo = baseContainer.IsSimpleActionInfo;
		AllActionInfoList = baseContainer.AllActionInfoList;
		ActionInfoList = baseContainer.ActionInfoList;
		AllActionList = new List<BulletActionBase>();
		ActionList = new List<BulletActionBase>();
		BulletActionBase bulletActionBase = CreateAction();
		bulletActionBase.IsInPool = true;
		ActionList.Add(bulletActionBase);
	}

	private BulletActionInfoBase CreateActionInfo()
	{
		BulletActionInfoBase bulletActionInfoBase = (BulletActionInfoBase)Activator.CreateInstance(ActionInfoClass, Type);
		bulletActionInfoBase.Index = AllActionInfoList.Count;
		AllActionInfoList.Add(bulletActionInfoBase);
		return bulletActionInfoBase;
	}

	public BulletActionInfoBase GetActionInfo()
	{
		if (IsSimpleActionInfo)
		{
			return ActionInfoList[0];
		}
		if (ActionInfoList.Count <= 0)
		{
			return CreateActionInfo();
		}
		BulletActionInfoBase bulletActionInfoBase = ActionInfoList[ActionInfoList.Count - 1];
		ActionInfoList.RemoveAt(ActionInfoList.Count - 1);
		bulletActionInfoBase.IsInPool = false;
		return bulletActionInfoBase;
	}

	private BulletActionBase CreateAction()
	{
		BulletActionBase bulletActionBase = (BulletActionBase)Activator.CreateInstance(ActionClass, Type);
		bulletActionBase.Index = AllActionList.Count;
		AllActionList.Add(bulletActionBase);
		return bulletActionBase;
	}

	public BulletActionBase GetAction()
	{
		if (!IsPersistentAction)
		{
			return ActionList[0];
		}
		if (ActionList.Count <= 0)
		{
			return CreateAction();
		}
		BulletActionBase bulletActionBase = ActionList[ActionList.Count - 1];
		ActionList.RemoveAt(ActionList.Count - 1);
		bulletActionBase.IsInPool = false;
		return bulletActionBase;
	}

	public void RecycleActionInfo(BulletActionInfoBase actionInfo)
	{
		if (!IsSimpleActionInfo)
		{
			if (actionInfo.IsInPool)
			{
				Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletActionInfo重复入池", default(ReadOnlySpan<(string, object)>));
				return;
			}
			actionInfo.Clear();
			actionInfo.IsInPool = true;
			ActionInfoList.Add(AllActionInfoList[actionInfo.Index]);
		}
	}

	public void RecycleAction(BulletActionBase action)
	{
		BulletActionInfoBase actionInfo = action.GetActionInfo();
		RecycleActionInfo(actionInfo);
		action.Clear();
		if (IsPersistentAction)
		{
			if (action.IsInPool)
			{
				Log.Instance.Error((ELogModule)72, (ELogAuthor)17, "BulletAction重复入池", default(ReadOnlySpan<(string, object)>));
				return;
			}
			action.IsInPool = true;
			ActionList.Add(AllActionList[action.Index]);
		}
	}
}
