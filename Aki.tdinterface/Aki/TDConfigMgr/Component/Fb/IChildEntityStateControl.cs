using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChildEntityStateControl
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChildEntityStateControl Instance;

	private List<IChildStateChangedConfig>? _OnChildStateChangedConfigsCache;

	private bool _OnChildStateChangedConfigsInited;

	public virtual ETemplateEntityGroupType GroupType => (ETemplateEntityGroupType)Instance.GroupType;

	public virtual string InitState => Instance.InitState;

	public virtual List<IChildStateChangedConfig>? OnChildStateChangedConfigs
	{
		get
		{
			if (_OnChildStateChangedConfigsInited)
			{
				return _OnChildStateChangedConfigsCache;
			}
			_OnChildStateChangedConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int onChildStateChangedConfigsLength = Instance.OnChildStateChangedConfigsLength;
			_OnChildStateChangedConfigsCache = new List<IChildStateChangedConfig>(onChildStateChangedConfigsLength);
			for (int i = 0; i < onChildStateChangedConfigsLength; i++)
			{
				_OnChildStateChangedConfigsCache.Add(IChildStateChangedConfig.Create(Instance.OnChildStateChangedConfigs(i)));
			}
			return _OnChildStateChangedConfigsCache;
		}
	}

	public static IChildEntityStateControl Create(Aki.UniverseEditor.Interface.Fbs.Component.IChildEntityStateControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChildEntityStateControl
		{
			Instance = instance.Value
		};
	}
}
