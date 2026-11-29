using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayMpcEffect : PlayEffect2
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayMpcEffect Instance;

	private Aki.TDConfigMgr.Action.IBasePos2 _Pos2Cache;

	private bool _Pos2Inited;

	private List<IPostProcessVolumeCenterPosition> _ParamsCache;

	private bool _ParamsInited;

	public override EEffectType Type => (EEffectType)Instance.Type;

	public override string Path => Instance.Path;

	public virtual Aki.TDConfigMgr.Action.IBasePos2 Pos2
	{
		get
		{
			if (_Pos2Inited)
			{
				return _Pos2Cache;
			}
			_Pos2Inited = true;
			_Pos2Cache = ActionReadHelper.ReadIPlayMpcEffect_Pos2(Instance);
			return _Pos2Cache;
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
			int paramsLength = Instance.ParamsLength;
			_ParamsCache = new List<IPostProcessVolumeCenterPosition>(paramsLength);
			for (int i = 0; i < paramsLength; i++)
			{
				_ParamsCache.Add(IPostProcessVolumeCenterPosition.Create(Instance.Params(i)));
			}
			return _ParamsCache;
		}
	}

	public static IPlayMpcEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayMpcEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayMpcEffect
		{
			Instance = instance.Value
		};
	}
}
