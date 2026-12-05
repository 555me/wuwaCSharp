using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFrequencyDetectionTip : ICommonTipType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyDetectionTip Instance;

	private ICommonTalkMessage? _ContentCache;

	private bool _ContentInited;

	public override ECommonTipType Type => (ECommonTipType)Instance.Type;

	public virtual ICommonTalkMessage Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			_ContentCache = ICommonTalkMessage.Create(Instance.Content);
			return _ContentCache;
		}
	}

	public static IFrequencyDetectionTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyDetectionTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyDetectionTip
		{
			Instance = instance.Value
		};
	}
}
