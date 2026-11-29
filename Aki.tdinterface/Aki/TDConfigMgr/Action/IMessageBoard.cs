using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMessageBoard : IPhoneBoardTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IMessageBoard? FbInstance;

	protected new IMessageBoard_SetValue? PocoInterface;

	private IPhoneMessageBoardConfig _MessageBoardConfigCache;

	private bool _MessageBoardConfigInited;

	public override EPhoneBoardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhoneBoardType.MessageBoard;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPhoneMessageBoardConfig MessageBoardConfig
	{
		get
		{
			if (_MessageBoardConfigInited)
			{
				return _MessageBoardConfigCache;
			}
			_MessageBoardConfigInited = true;
			if (FbInstance != null)
			{
				_MessageBoardConfigCache = IPhoneMessageBoardConfig.Create(FbInstance.MessageBoardConfig);
			}
			else
			{
				_MessageBoardConfigCache = PocoInterface?.MessageBoardConfig;
			}
			return _MessageBoardConfigCache;
		}
		set
		{
			GetOrCreatePoco().MessageBoardConfig = value;
			_MessageBoardConfigInited = false;
		}
	}

	private IMessageBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMessageBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMessageBoard_SetValue());
	}

	public static IMessageBoard Create(Aki.TDConfigMgr.Action.Fb.IMessageBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMessageBoard
		{
			FbInstance = instance
		};
	}

	public static IMessageBoard CreateFromSetValue(IMessageBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMessageBoard
		{
			PocoInterface = value
		};
	}

	public new IMessageBoard_SetValue ToSetValue()
	{
		return new IMessageBoard_SetValue
		{
			Type = Type,
			MessageBoardConfig = MessageBoardConfig
		};
	}
}
