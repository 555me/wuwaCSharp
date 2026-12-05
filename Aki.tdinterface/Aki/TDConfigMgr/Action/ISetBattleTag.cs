using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetBattleTag : ISendBattleStateType
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetBattleTag? FbInstance;

	protected new ISetBattleTag_SetValue? PocoInterface;

	private List<ISetEntityTag> _SetTagsCache;

	private bool _SetTagsInited;

	public override ESetBattleStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISetEntityTag> SetTags
	{
		get
		{
			if (_SetTagsInited)
			{
				return _SetTagsCache;
			}
			_SetTagsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISetEntityTag> setTags = FbInstance.SetTags;
				if (setTags != null)
				{
					_SetTagsCache = new List<ISetEntityTag>(setTags.Count);
					for (int i = 0; i < setTags.Count; i++)
					{
						_SetTagsCache.Add(ISetEntityTag.Create(setTags[i]));
					}
				}
			}
			else
			{
				_SetTagsCache = PocoInterface?.SetTags;
			}
			return _SetTagsCache;
		}
		set
		{
			GetOrCreatePoco().SetTags = value;
			_SetTagsInited = false;
		}
	}

	private ISetBattleTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetBattleTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetBattleTag_SetValue());
	}

	public static ISetBattleTag Create(Aki.TDConfigMgr.Action.Fb.ISetBattleTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetBattleTag
		{
			FbInstance = instance
		};
	}

	public static ISetBattleTag CreateFromSetValue(ISetBattleTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetBattleTag
		{
			PocoInterface = value
		};
	}

	public new ISetBattleTag_SetValue ToSetValue()
	{
		return new ISetBattleTag_SetValue
		{
			Type = Type,
			SetTags = SetTags
		};
	}
}
