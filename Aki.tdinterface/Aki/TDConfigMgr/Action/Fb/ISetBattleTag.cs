using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetBattleTag : ISendBattleStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetBattleTag Instance;

	private List<ISetEntityTag> _SetTagsCache;

	private bool _SetTagsInited;

	public override ESetBattleStateType Type => (ESetBattleStateType)Instance.Type;

	public virtual List<ISetEntityTag> SetTags
	{
		get
		{
			if (_SetTagsInited)
			{
				return _SetTagsCache;
			}
			_SetTagsInited = true;
			int setTagsLength = Instance.SetTagsLength;
			_SetTagsCache = new List<ISetEntityTag>(setTagsLength);
			for (int i = 0; i < setTagsLength; i++)
			{
				_SetTagsCache.Add(ISetEntityTag.Create(Instance.SetTags(i)));
			}
			return _SetTagsCache;
		}
	}

	public static ISetBattleTag Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetBattleTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetBattleTag
		{
			Instance = instance.Value
		};
	}
}
