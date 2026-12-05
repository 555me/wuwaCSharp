using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMessageBoard : IPhoneBoardTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMessageBoard Instance;

	private IPhoneMessageBoardConfig? _MessageBoardConfigCache;

	private bool _MessageBoardConfigInited;

	public override EPhoneBoardType Type => (EPhoneBoardType)Instance.Type;

	public virtual IPhoneMessageBoardConfig MessageBoardConfig
	{
		get
		{
			if (_MessageBoardConfigInited)
			{
				return _MessageBoardConfigCache;
			}
			_MessageBoardConfigInited = true;
			_MessageBoardConfigCache = IPhoneMessageBoardConfig.Create(Instance.MessageBoardConfig);
			return _MessageBoardConfigCache;
		}
	}

	public static IMessageBoard Create(Aki.UniverseEditor.Interface.Fbs.Action.IMessageBoard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMessageBoard
		{
			Instance = instance.Value
		};
	}
}
