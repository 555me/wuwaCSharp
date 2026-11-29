using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFightMusicsSwitchByTagList : IFightMusicsSwitchType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFightMusicsSwitchByTagList Instance;

	private List<IFightMusicSwitchByTag> _ElementCache;

	private bool _ElementInited;

	public override EFightMusicsSwitchType Type => (EFightMusicsSwitchType)Instance.Type;

	public virtual List<IFightMusicSwitchByTag> Element
	{
		get
		{
			if (_ElementInited)
			{
				return _ElementCache;
			}
			_ElementInited = true;
			int elementLength = Instance.ElementLength;
			_ElementCache = new List<IFightMusicSwitchByTag>(elementLength);
			for (int i = 0; i < elementLength; i++)
			{
				_ElementCache.Add(IFightMusicSwitchByTag.Create(Instance.Element(i)));
			}
			return _ElementCache;
		}
	}

	public static IFightMusicsSwitchByTagList Create(Aki.UniverseEditor.Interface.Fbs.Component.IFightMusicsSwitchByTagList? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFightMusicsSwitchByTagList
		{
			Instance = instance.Value
		};
	}
}
