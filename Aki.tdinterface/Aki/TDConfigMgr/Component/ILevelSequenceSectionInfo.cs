using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILevelSequenceSectionInfo
{
	protected Aki.TDConfigMgr.Component.Fb.ILevelSequenceSectionInfo? FbInstance;

	protected ILevelSequenceSectionInfo_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionListCache;

	private bool _ActionListInited;

	public virtual ELevelSequenceSectionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELevelSequenceSectionType.Mark;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Key
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Key;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Key;
		}
		set
		{
			GetOrCreatePoco().Key = value;
		}
	}

	public virtual int FrameId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FrameId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FrameId;
		}
		set
		{
			GetOrCreatePoco().FrameId = value;
		}
	}

	public virtual string? State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			return PocoInterface?.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual List<string>? LoopStates
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoopStates;
			}
			return PocoInterface?.LoopStates;
		}
		set
		{
			GetOrCreatePoco().LoopStates = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? ActionList
	{
		get
		{
			if (_ActionListInited)
			{
				return _ActionListCache;
			}
			_ActionListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actionList = FbInstance.ActionList;
				if (actionList != null)
				{
					_ActionListCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actionList.Count);
					for (int i = 0; i < actionList.Count; i++)
					{
						_ActionListCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actionList[i]));
					}
				}
			}
			else
			{
				_ActionListCache = PocoInterface?.ActionList;
			}
			return _ActionListCache;
		}
		set
		{
			GetOrCreatePoco().ActionList = value;
			_ActionListInited = false;
		}
	}

	private ILevelSequenceSectionInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelSequenceSectionInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelSequenceSectionInfo_SetValue());
	}

	public static ILevelSequenceSectionInfo Create(Aki.TDConfigMgr.Component.Fb.ILevelSequenceSectionInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelSequenceSectionInfo
		{
			FbInstance = instance
		};
	}

	public static ILevelSequenceSectionInfo CreateFromSetValue(ILevelSequenceSectionInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelSequenceSectionInfo
		{
			PocoInterface = value
		};
	}

	public ILevelSequenceSectionInfo_SetValue ToSetValue()
	{
		return new ILevelSequenceSectionInfo_SetValue
		{
			Type = Type,
			Key = Key,
			FrameId = FrameId,
			State = State,
			LoopStates = LoopStates,
			ActionList = ActionList
		};
	}
}
