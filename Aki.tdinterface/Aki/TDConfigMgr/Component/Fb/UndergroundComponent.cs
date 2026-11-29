using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class UndergroundComponent : IComponentBase
{
	private IUndergroundComponent Instance;

	private List<string> _DestroyTagCache;

	private bool _DestroyTagInited;

	private List<IUndergroundStateInfo> _StateInfoCache;

	private bool _StateInfoInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual int TestState => Instance.TestState;

	public virtual bool IsRestartPlayer => Instance.IsRestartPlayer;

	public virtual List<string> DestroyTag
	{
		get
		{
			if (_DestroyTagInited)
			{
				return _DestroyTagCache;
			}
			_DestroyTagInited = true;
			int destroyTagLength = Instance.DestroyTagLength;
			_DestroyTagCache = new List<string>(destroyTagLength);
			for (int i = 0; i < destroyTagLength; i++)
			{
				_DestroyTagCache.Add(Instance.DestroyTag(i));
			}
			return _DestroyTagCache;
		}
	}

	public virtual List<IUndergroundStateInfo> StateInfo
	{
		get
		{
			if (_StateInfoInited)
			{
				return _StateInfoCache;
			}
			_StateInfoInited = true;
			int stateInfoLength = Instance.StateInfoLength;
			_StateInfoCache = new List<IUndergroundStateInfo>(stateInfoLength);
			for (int i = 0; i < stateInfoLength; i++)
			{
				_StateInfoCache.Add(IUndergroundStateInfo.Create(Instance.StateInfo(i)));
			}
			return _StateInfoCache;
		}
	}

	public static UndergroundComponent Create(IUndergroundComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new UndergroundComponent
		{
			Instance = instance.Value
		};
	}
}
