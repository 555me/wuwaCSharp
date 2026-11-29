using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveStartInteractDanmakuConfig : ILiveDanmakuOperation
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveStartInteractDanmakuConfig? FbInstance;

	protected new ILiveStartInteractDanmakuConfig_SetValue? PocoInterface;

	private List<ILiveInteractDanmakuListenerGroup> _ListenerGroupsCache;

	private bool _ListenerGroupsInited;

	public override ELiveDanmakuOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILiveInteractDanmakuListenerGroup> ListenerGroups
	{
		get
		{
			if (_ListenerGroupsInited)
			{
				return _ListenerGroupsCache;
			}
			_ListenerGroupsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILiveInteractDanmakuListenerGroup> listenerGroups = FbInstance.ListenerGroups;
				if (listenerGroups != null)
				{
					_ListenerGroupsCache = new List<ILiveInteractDanmakuListenerGroup>(listenerGroups.Count);
					for (int i = 0; i < listenerGroups.Count; i++)
					{
						_ListenerGroupsCache.Add(ILiveInteractDanmakuListenerGroup.Create(listenerGroups[i]));
					}
				}
			}
			else
			{
				_ListenerGroupsCache = PocoInterface?.ListenerGroups;
			}
			return _ListenerGroupsCache;
		}
		set
		{
			GetOrCreatePoco().ListenerGroups = value;
			_ListenerGroupsInited = false;
		}
	}

	private ILiveStartInteractDanmakuConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveStartInteractDanmakuConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveStartInteractDanmakuConfig_SetValue());
	}

	public static ILiveStartInteractDanmakuConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveStartInteractDanmakuConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveStartInteractDanmakuConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveStartInteractDanmakuConfig CreateFromSetValue(ILiveStartInteractDanmakuConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveStartInteractDanmakuConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveStartInteractDanmakuConfig_SetValue ToSetValue()
	{
		return new ILiveStartInteractDanmakuConfig_SetValue
		{
			Type = Type,
			ListenerGroups = ListenerGroups
		};
	}
}
