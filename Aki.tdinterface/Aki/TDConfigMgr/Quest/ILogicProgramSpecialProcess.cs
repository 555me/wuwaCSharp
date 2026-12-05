using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILogicProgramSpecialProcess
{
	protected Aki.TDConfigMgr.Quest.Fb.ILogicProgramSpecialProcess? FbInstance;

	protected ILogicProgramSpecialProcess_SetValue? PocoInterface;

	private List<IDisableUro> _SpecialProcessListCache;

	private bool _SpecialProcessListInited;

	public virtual List<IDisableUro> SpecialProcessList
	{
		get
		{
			if (_SpecialProcessListInited)
			{
				return _SpecialProcessListCache;
			}
			_SpecialProcessListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IDisableUro> specialProcessList = FbInstance.SpecialProcessList;
				if (specialProcessList != null)
				{
					_SpecialProcessListCache = new List<IDisableUro>(specialProcessList.Count);
					for (int i = 0; i < specialProcessList.Count; i++)
					{
						_SpecialProcessListCache.Add(IDisableUro.Create(specialProcessList[i]));
					}
				}
			}
			else
			{
				_SpecialProcessListCache = PocoInterface?.SpecialProcessList;
			}
			return _SpecialProcessListCache;
		}
		set
		{
			GetOrCreatePoco().SpecialProcessList = value;
			_SpecialProcessListInited = false;
		}
	}

	private ILogicProgramSpecialProcess_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILogicProgramSpecialProcess 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILogicProgramSpecialProcess_SetValue());
	}

	public static ILogicProgramSpecialProcess Create(Aki.TDConfigMgr.Quest.Fb.ILogicProgramSpecialProcess? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILogicProgramSpecialProcess
		{
			FbInstance = instance
		};
	}

	public static ILogicProgramSpecialProcess CreateFromSetValue(ILogicProgramSpecialProcess_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILogicProgramSpecialProcess
		{
			PocoInterface = value
		};
	}

	public ILogicProgramSpecialProcess_SetValue ToSetValue()
	{
		return new ILogicProgramSpecialProcess_SetValue
		{
			SpecialProcessList = SpecialProcessList
		};
	}
}
