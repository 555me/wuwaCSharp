using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILevelPlayInformation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayInformation Instance;

	private List<IInformationSubTitle> _SubTitlesCache;

	private bool _SubTitlesInited;

	public virtual string TidMainTitle => Instance.TidMainTitle;

	public virtual List<IInformationSubTitle> SubTitles
	{
		get
		{
			if (_SubTitlesInited)
			{
				return _SubTitlesCache;
			}
			_SubTitlesInited = true;
			int subTitlesLength = Instance.SubTitlesLength;
			_SubTitlesCache = new List<IInformationSubTitle>(subTitlesLength);
			for (int i = 0; i < subTitlesLength; i++)
			{
				_SubTitlesCache.Add(IInformationSubTitle.Create(Instance.SubTitles(i)));
			}
			return _SubTitlesCache;
		}
	}

	public virtual string? EdTidMainTitle => null;

	public static ILevelPlayInformation Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayInformation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPlayInformation
		{
			Instance = instance.Value
		};
	}
}
