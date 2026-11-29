using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundUiPrefabConverter))]
public class IFadeBackgroundUiPrefab : IFadeBackgroundType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundUiPrefab? FbInstance;

	protected new IFadeBackgroundUiPrefab_SetValue? PocoInterface;

	private IFadeBackgroundUiPrefabBlackScreenWhiteText _PrefabTypeCache;

	private bool _PrefabTypeInited;

	public override EFadeBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFadeBackgroundType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IFadeBackgroundUiPrefabBlackScreenWhiteText PrefabType
	{
		get
		{
			if (_PrefabTypeInited)
			{
				return _PrefabTypeCache;
			}
			_PrefabTypeInited = true;
			if (FbInstance != null)
			{
				_PrefabTypeCache = IFadeBackgroundUiPrefabBlackScreenWhiteText.Create(FbInstance.PrefabType);
			}
			else
			{
				_PrefabTypeCache = PocoInterface?.PrefabType;
			}
			return _PrefabTypeCache;
		}
		set
		{
			GetOrCreatePoco().PrefabType = value;
			_PrefabTypeInited = false;
		}
	}

	private IFadeBackgroundUiPrefab_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundUiPrefab 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundUiPrefab_SetValue());
	}

	public static IFadeBackgroundUiPrefab Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundUiPrefab? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefab
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundUiPrefab CreateFromSetValue(IFadeBackgroundUiPrefab_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundUiPrefab
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundUiPrefab_SetValue ToSetValue()
	{
		return new IFadeBackgroundUiPrefab_SetValue
		{
			Type = Type,
			PrefabType = PrefabType
		};
	}
}
