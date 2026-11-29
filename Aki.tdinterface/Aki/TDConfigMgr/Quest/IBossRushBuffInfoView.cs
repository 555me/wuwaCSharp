using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IBossRushBuffInfoView : IInformationViewType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IBossRushBuffInfoView? FbInstance;

	protected new IBossRushBuffInfoView_SetValue? PocoInterface;

	public override EInformationViewType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInformationViewType.LevelPlay;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBossRushBuffInfoView_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBossRushBuffInfoView 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBossRushBuffInfoView_SetValue());
	}

	public static IBossRushBuffInfoView Create(Aki.TDConfigMgr.Quest.Fb.IBossRushBuffInfoView? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBossRushBuffInfoView
		{
			FbInstance = instance
		};
	}

	public static IBossRushBuffInfoView CreateFromSetValue(IBossRushBuffInfoView_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBossRushBuffInfoView
		{
			PocoInterface = value
		};
	}

	public new IBossRushBuffInfoView_SetValue ToSetValue()
	{
		return new IBossRushBuffInfoView_SetValue
		{
			Type = Type
		};
	}
}
