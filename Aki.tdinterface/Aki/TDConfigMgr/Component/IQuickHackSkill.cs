using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IQuickHackSkill
{
	protected Aki.TDConfigMgr.Component.Fb.IQuickHackSkill? FbInstance;

	protected IQuickHackSkill_SetValue? PocoInterface;

	private List<IQuickHackSkillContent> _ContentCache;

	private bool _ContentInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual List<IQuickHackSkillContent> Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IQuickHackSkillContent> content = FbInstance.Content;
				if (content != null)
				{
					_ContentCache = new List<IQuickHackSkillContent>(content.Count);
					for (int i = 0; i < content.Count; i++)
					{
						_ContentCache.Add(IQuickHackSkillContent.Create(content[i]));
					}
				}
			}
			else
			{
				_ContentCache = PocoInterface?.Content;
			}
			return _ContentCache;
		}
		set
		{
			GetOrCreatePoco().Content = value;
			_ContentInited = false;
		}
	}

	private IQuickHackSkill_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuickHackSkill 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuickHackSkill_SetValue());
	}

	public static IQuickHackSkill Create(Aki.TDConfigMgr.Component.Fb.IQuickHackSkill? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuickHackSkill
		{
			FbInstance = instance
		};
	}

	public static IQuickHackSkill CreateFromSetValue(IQuickHackSkill_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuickHackSkill
		{
			PocoInterface = value
		};
	}

	public IQuickHackSkill_SetValue ToSetValue()
	{
		return new IQuickHackSkill_SetValue
		{
			Id = Id,
			Content = Content
		};
	}
}
