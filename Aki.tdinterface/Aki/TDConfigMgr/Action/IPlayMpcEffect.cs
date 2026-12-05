using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayMpcEffect : PlayEffect2
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayMpcEffect? FbInstance;

	protected new IPlayMpcEffect_SetValue? PocoInterface;

	private List<IPostProcessVolumeCenterPosition> _ParamsCache;

	private bool _ParamsInited;

	public override EEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEffectType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	public virtual IBasePos2 Pos2
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pos2;
			}
			return PocoInterface?.Pos2;
		}
		set
		{
			GetOrCreatePoco().Pos2 = value;
		}
	}

	public virtual List<IPostProcessVolumeCenterPosition> Params
	{
		get
		{
			if (_ParamsInited)
			{
				return _ParamsCache;
			}
			_ParamsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IPostProcessVolumeCenterPosition> list = FbInstance.Params;
				if (list != null)
				{
					_ParamsCache = new List<IPostProcessVolumeCenterPosition>(list.Count);
					for (int i = 0; i < list.Count; i++)
					{
						_ParamsCache.Add(IPostProcessVolumeCenterPosition.Create(list[i]));
					}
				}
			}
			else
			{
				_ParamsCache = PocoInterface?.Params;
			}
			return _ParamsCache;
		}
		set
		{
			GetOrCreatePoco().Params = value;
			_ParamsInited = false;
		}
	}

	private IPlayMpcEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayMpcEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayMpcEffect_SetValue());
	}

	public static IPlayMpcEffect Create(Aki.TDConfigMgr.Action.Fb.IPlayMpcEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayMpcEffect
		{
			FbInstance = instance
		};
	}

	public static IPlayMpcEffect CreateFromSetValue(IPlayMpcEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayMpcEffect
		{
			PocoInterface = value
		};
	}

	public new IPlayMpcEffect_SetValue ToSetValue()
	{
		return new IPlayMpcEffect_SetValue
		{
			Type = Type,
			Path = Path,
			Pos2 = Pos2,
			Params = Params
		};
	}
}
