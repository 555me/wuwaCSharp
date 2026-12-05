using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class CalculateComponent : IComponentBase
{
	private ICalculateComponent Instance;

	private List<INumberVar> _VarsCache;

	private bool _VarsInited;

	private List<IFunction> _FunctionsCache;

	private bool _FunctionsInited;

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

	public virtual List<INumberVar> Vars
	{
		get
		{
			if (_VarsInited)
			{
				return _VarsCache;
			}
			_VarsInited = true;
			int varsLength = Instance.VarsLength;
			_VarsCache = new List<INumberVar>(varsLength);
			for (int i = 0; i < varsLength; i++)
			{
				_VarsCache.Add(INumberVar.Create(Instance.Vars(i)));
			}
			return _VarsCache;
		}
	}

	public virtual List<IFunction> Functions
	{
		get
		{
			if (_FunctionsInited)
			{
				return _FunctionsCache;
			}
			_FunctionsInited = true;
			int functionsLength = Instance.FunctionsLength;
			_FunctionsCache = new List<IFunction>(functionsLength);
			for (int i = 0; i < functionsLength; i++)
			{
				_FunctionsCache.Add(IFunction.Create(Instance.Functions(i)));
			}
			return _FunctionsCache;
		}
	}

	public static CalculateComponent Create(ICalculateComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CalculateComponent
		{
			Instance = instance.Value
		};
	}
}
