using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityMatchSpecificBp : IEntityMatchConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchSpecificBp Instance;

	private List<string> _SpecificBpListCache;

	private bool _SpecificBpListInited;

	public override EEntityMatchType Type => (EEntityMatchType)Instance.Type;

	public virtual List<string> SpecificBpList
	{
		get
		{
			if (_SpecificBpListInited)
			{
				return _SpecificBpListCache;
			}
			_SpecificBpListInited = true;
			int specificBpListLength = Instance.SpecificBpListLength;
			_SpecificBpListCache = new List<string>(specificBpListLength);
			for (int i = 0; i < specificBpListLength; i++)
			{
				_SpecificBpListCache.Add(Instance.SpecificBpList(i));
			}
			return _SpecificBpListCache;
		}
	}

	public static IEntityMatchSpecificBp Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatchSpecificBp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityMatchSpecificBp
		{
			Instance = instance.Value
		};
	}
}
