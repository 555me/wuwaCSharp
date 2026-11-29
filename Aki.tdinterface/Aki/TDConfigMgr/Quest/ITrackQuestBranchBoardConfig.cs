using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackQuestBranchBoardConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackQuestBranchBoardConfig? FbInstance;

	protected ITrackQuestBranchBoardConfig_SetValue? PocoInterface;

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

	public virtual bool? EnableAnimation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableAnimation;
			}
			return PocoInterface?.EnableAnimation;
		}
		set
		{
			GetOrCreatePoco().EnableAnimation = value;
		}
	}

	private ITrackQuestBranchBoardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackQuestBranchBoardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackQuestBranchBoardConfig_SetValue());
	}

	public static ITrackQuestBranchBoardConfig Create(Aki.TDConfigMgr.Quest.Fb.ITrackQuestBranchBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackQuestBranchBoardConfig
		{
			FbInstance = instance
		};
	}

	public static ITrackQuestBranchBoardConfig CreateFromSetValue(ITrackQuestBranchBoardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackQuestBranchBoardConfig
		{
			PocoInterface = value
		};
	}

	public ITrackQuestBranchBoardConfig_SetValue ToSetValue()
	{
		return new ITrackQuestBranchBoardConfig_SetValue
		{
			Id = Id,
			EnableAnimation = EnableAnimation
		};
	}
}
