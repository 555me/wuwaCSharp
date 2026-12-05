using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkCommonEffect : ITalkEffectType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkCommonEffect? FbInstance;

	protected new ITalkCommonEffect_SetValue? PocoInterface;

	private IAbsolutePos2 _Pos2Cache;

	private bool _Pos2Inited;

	public override ETalkEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkEffectType.Effect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Path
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

	public virtual IAbsolutePos2 Pos2
	{
		get
		{
			if (_Pos2Inited)
			{
				return _Pos2Cache;
			}
			_Pos2Inited = true;
			if (FbInstance != null)
			{
				_Pos2Cache = IAbsolutePos2.Create(FbInstance.Pos2);
			}
			else
			{
				_Pos2Cache = PocoInterface?.Pos2;
			}
			return _Pos2Cache;
		}
		set
		{
			GetOrCreatePoco().Pos2 = value;
			_Pos2Inited = false;
		}
	}

	public virtual bool? StartFromLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartFromLoop;
			}
			return PocoInterface?.StartFromLoop;
		}
		set
		{
			GetOrCreatePoco().StartFromLoop = value;
		}
	}

	private ITalkCommonEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkCommonEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkCommonEffect_SetValue());
	}

	public static ITalkCommonEffect Create(Aki.TDConfigMgr.Action.Fb.ITalkCommonEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkCommonEffect
		{
			FbInstance = instance
		};
	}

	public static ITalkCommonEffect CreateFromSetValue(ITalkCommonEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkCommonEffect
		{
			PocoInterface = value
		};
	}

	public new ITalkCommonEffect_SetValue ToSetValue()
	{
		return new ITalkCommonEffect_SetValue
		{
			Type = Type,
			Path = Path,
			Pos2 = Pos2,
			StartFromLoop = StartFromLoop
		};
	}
}
