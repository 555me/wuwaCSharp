using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackHandBookBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackHandBookBoardConfig? FbInstance;

	protected ITrackHandBookBoardConfig_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ITrackHandBookBoardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackHandBookBoardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackHandBookBoardConfig_SetValue());
	}

	public static ITrackHandBookBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.ITrackHandBookBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackHandBookBoardConfig
		{
			FbInstance = instance
		};
	}

	public static ITrackHandBookBoardConfig CreateFromSetValue(ITrackHandBookBoardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackHandBookBoardConfig
		{
			PocoInterface = value
		};
	}

	public ITrackHandBookBoardConfig_SetValue ToSetValue()
	{
		return new ITrackHandBookBoardConfig_SetValue
		{
			Id = Id
		};
	}
}
