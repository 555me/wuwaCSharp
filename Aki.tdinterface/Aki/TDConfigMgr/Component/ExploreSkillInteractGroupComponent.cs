using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ExploreSkillInteractGroupComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ExploreSkillInteractGroupComponent? FbInstance;

	protected new ExploreSkillInteractGroupComponent_SetValue? PocoInterface;

	private List<IExploreSkillInteract> _ExploreSkillInteractListCache;

	private bool _ExploreSkillInteractListInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<IExploreSkillInteract> ExploreSkillInteractList
	{
		get
		{
			if (_ExploreSkillInteractListInited)
			{
				return _ExploreSkillInteractListCache;
			}
			_ExploreSkillInteractListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IExploreSkillInteract> exploreSkillInteractList = FbInstance.ExploreSkillInteractList;
				if (exploreSkillInteractList != null)
				{
					_ExploreSkillInteractListCache = new List<IExploreSkillInteract>(exploreSkillInteractList.Count);
					for (int i = 0; i < exploreSkillInteractList.Count; i++)
					{
						_ExploreSkillInteractListCache.Add(IExploreSkillInteract.Create(exploreSkillInteractList[i]));
					}
				}
			}
			else
			{
				_ExploreSkillInteractListCache = PocoInterface?.ExploreSkillInteractList;
			}
			return _ExploreSkillInteractListCache;
		}
		set
		{
			GetOrCreatePoco().ExploreSkillInteractList = value;
			_ExploreSkillInteractListInited = false;
		}
	}

	private ExploreSkillInteractGroupComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExploreSkillInteractGroupComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExploreSkillInteractGroupComponent_SetValue());
	}

	public static ExploreSkillInteractGroupComponent Create(Aki.TDConfigMgr.Component.Fb.ExploreSkillInteractGroupComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExploreSkillInteractGroupComponent
		{
			FbInstance = instance
		};
	}

	public static ExploreSkillInteractGroupComponent CreateFromSetValue(ExploreSkillInteractGroupComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExploreSkillInteractGroupComponent
		{
			PocoInterface = value
		};
	}

	public new ExploreSkillInteractGroupComponent_SetValue ToSetValue()
	{
		return new ExploreSkillInteractGroupComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ExploreSkillInteractList = ExploreSkillInteractList
		};
	}
}
