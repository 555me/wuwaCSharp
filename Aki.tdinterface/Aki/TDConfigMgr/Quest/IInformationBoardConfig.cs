using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IInformationBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IInformationBoardConfig? FbInstance;

	protected IInformationBoardConfig_SetValue? PocoInterface;

	private IDangoAbyssInformationBoard _InformationBoardCache;

	private bool _InformationBoardInited;

	public virtual IDangoAbyssInformationBoard InformationBoard
	{
		get
		{
			if (_InformationBoardInited)
			{
				return _InformationBoardCache;
			}
			_InformationBoardInited = true;
			if (FbInstance != null)
			{
				_InformationBoardCache = IDangoAbyssInformationBoard.Create(FbInstance.InformationBoard);
			}
			else
			{
				_InformationBoardCache = PocoInterface?.InformationBoard;
			}
			return _InformationBoardCache;
		}
		set
		{
			GetOrCreatePoco().InformationBoard = value;
			_InformationBoardInited = false;
		}
	}

	private IInformationBoardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInformationBoardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInformationBoardConfig_SetValue());
	}

	public static IInformationBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.IInformationBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInformationBoardConfig
		{
			FbInstance = instance
		};
	}

	public static IInformationBoardConfig CreateFromSetValue(IInformationBoardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInformationBoardConfig
		{
			PocoInterface = value
		};
	}

	public IInformationBoardConfig_SetValue ToSetValue()
	{
		return new IInformationBoardConfig_SetValue
		{
			InformationBoard = InformationBoard
		};
	}
}
