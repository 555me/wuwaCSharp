using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class InterludeActions : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.InterludeActions? FbInstance;

	protected InterludeActions_SetValue? PocoInterface;

	private List<ActionInfo>? _InterludeActionListCache;

	private bool _InterludeActionListInited;

	public virtual List<ActionInfo>? InterludeActionList
	{
		get
		{
			if (_InterludeActionListInited)
			{
				return _InterludeActionListCache;
			}
			_InterludeActionListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> interludeActionList = FbInstance.InterludeActionList;
				if (interludeActionList != null)
				{
					_InterludeActionListCache = new List<ActionInfo>(interludeActionList.Count);
					for (int i = 0; i < interludeActionList.Count; i++)
					{
						_InterludeActionListCache.Add(ActionInfo.Create(interludeActionList[i]));
					}
				}
			}
			else
			{
				_InterludeActionListCache = PocoInterface?.InterludeActionList;
			}
			return _InterludeActionListCache;
		}
		set
		{
			GetOrCreatePoco().InterludeActionList = value;
			_InterludeActionListInited = false;
		}
	}

	public virtual List<int>? DestroyEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DestroyEntityIds;
			}
			return PocoInterface?.DestroyEntityIds;
		}
		set
		{
			GetOrCreatePoco().DestroyEntityIds = value;
		}
	}

	public virtual bool IsFadeIn
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFadeIn;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsFadeIn;
		}
		set
		{
			GetOrCreatePoco().IsFadeIn = value;
		}
	}

	public virtual bool IsFadeOut
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFadeOut;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsFadeOut;
		}
		set
		{
			GetOrCreatePoco().IsFadeOut = value;
		}
	}

	private InterludeActions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("InterludeActions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new InterludeActions_SetValue());
	}

	public static InterludeActions Create(Aki.TDConfigMgr.Action.Fb.InterludeActions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new InterludeActions
		{
			FbInstance = instance
		};
	}

	public static InterludeActions CreateFromSetValue(InterludeActions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new InterludeActions
		{
			PocoInterface = value
		};
	}

	public InterludeActions_SetValue ToSetValue()
	{
		return new InterludeActions_SetValue
		{
			InterludeActionList = InterludeActionList,
			DestroyEntityIds = DestroyEntityIds,
			IsFadeIn = IsFadeIn,
			IsFadeOut = IsFadeOut
		};
	}
}
