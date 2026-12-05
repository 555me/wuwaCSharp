using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPreloadMp4s : IPreloadCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPreloadMp4s Instance;

	private List<string> _Mp4sCache;

	private bool _Mp4sInited;

	public override EPreloadObjectType Type => (EPreloadObjectType)Instance.Type;

	public virtual List<string> Mp4s
	{
		get
		{
			if (_Mp4sInited)
			{
				return _Mp4sCache;
			}
			_Mp4sInited = true;
			int mp4sLength = Instance.Mp4sLength;
			_Mp4sCache = new List<string>(mp4sLength);
			for (int i = 0; i < mp4sLength; i++)
			{
				_Mp4sCache.Add(Instance.Mp4s(i));
			}
			return _Mp4sCache;
		}
	}

	public static IPreloadMp4s Create(Aki.UniverseEditor.Interface.Fbs.Action.IPreloadMp4s? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPreloadMp4s
		{
			Instance = instance.Value
		};
	}
}
