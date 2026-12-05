using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILevelPlayInformationView : IInformationViewType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayInformationView Instance;

	private List<ILevelPlayInformation> _InformationConfigCache;

	private bool _InformationConfigInited;

	public override EInformationViewType Type => (EInformationViewType)Instance.Type;

	public virtual List<ILevelPlayInformation> InformationConfig
	{
		get
		{
			if (_InformationConfigInited)
			{
				return _InformationConfigCache;
			}
			_InformationConfigInited = true;
			int informationConfigLength = Instance.InformationConfigLength;
			_InformationConfigCache = new List<ILevelPlayInformation>(informationConfigLength);
			for (int i = 0; i < informationConfigLength; i++)
			{
				_InformationConfigCache.Add(ILevelPlayInformation.Create(Instance.InformationConfig(i)));
			}
			return _InformationConfigCache;
		}
	}

	public static ILevelPlayInformationView Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayInformationView? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPlayInformationView
		{
			Instance = instance.Value
		};
	}
}
