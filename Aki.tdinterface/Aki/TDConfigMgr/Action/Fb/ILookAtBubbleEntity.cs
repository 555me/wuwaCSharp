using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILookAtBubbleEntity : IDefaultLookAtType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILookAtBubbleEntity Instance;

	private List<ILookAtBubbleEntityConfig> _BubbleEntityConfigCache;

	private bool _BubbleEntityConfigInited;

	public override EDefaultLookAtType Type => (EDefaultLookAtType)Instance.Type;

	public virtual List<ILookAtBubbleEntityConfig> BubbleEntityConfig
	{
		get
		{
			if (_BubbleEntityConfigInited)
			{
				return _BubbleEntityConfigCache;
			}
			_BubbleEntityConfigInited = true;
			int bubbleEntityConfigLength = Instance.BubbleEntityConfigLength;
			_BubbleEntityConfigCache = new List<ILookAtBubbleEntityConfig>(bubbleEntityConfigLength);
			for (int i = 0; i < bubbleEntityConfigLength; i++)
			{
				_BubbleEntityConfigCache.Add(ILookAtBubbleEntityConfig.Create(Instance.BubbleEntityConfig(i)));
			}
			return _BubbleEntityConfigCache;
		}
	}

	public static ILookAtBubbleEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.ILookAtBubbleEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtBubbleEntity
		{
			Instance = instance.Value
		};
	}
}
