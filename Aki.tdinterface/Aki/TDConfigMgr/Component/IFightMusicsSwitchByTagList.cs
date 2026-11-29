using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFightMusicsSwitchByTagList : IFightMusicsSwitchType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFightMusicsSwitchByTagList? FbInstance;

	protected new IFightMusicsSwitchByTagList_SetValue? PocoInterface;

	private List<IFightMusicSwitchByTag> _ElementCache;

	private bool _ElementInited;

	public override EFightMusicsSwitchType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFightMusicsSwitchType.SwitchByTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IFightMusicSwitchByTag> Element
	{
		get
		{
			if (_ElementInited)
			{
				return _ElementCache;
			}
			_ElementInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IFightMusicSwitchByTag> element = FbInstance.Element;
				if (element != null)
				{
					_ElementCache = new List<IFightMusicSwitchByTag>(element.Count);
					for (int i = 0; i < element.Count; i++)
					{
						_ElementCache.Add(IFightMusicSwitchByTag.Create(element[i]));
					}
				}
			}
			else
			{
				_ElementCache = PocoInterface?.Element;
			}
			return _ElementCache;
		}
		set
		{
			GetOrCreatePoco().Element = value;
			_ElementInited = false;
		}
	}

	private IFightMusicsSwitchByTagList_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFightMusicsSwitchByTagList 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFightMusicsSwitchByTagList_SetValue());
	}

	public static IFightMusicsSwitchByTagList Create(Aki.TDConfigMgr.Component.Fb.IFightMusicsSwitchByTagList? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFightMusicsSwitchByTagList
		{
			FbInstance = instance
		};
	}

	public static IFightMusicsSwitchByTagList CreateFromSetValue(IFightMusicsSwitchByTagList_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFightMusicsSwitchByTagList
		{
			PocoInterface = value
		};
	}

	public new IFightMusicsSwitchByTagList_SetValue ToSetValue()
	{
		return new IFightMusicsSwitchByTagList_SetValue
		{
			Type = Type,
			Element = Element
		};
	}
}
