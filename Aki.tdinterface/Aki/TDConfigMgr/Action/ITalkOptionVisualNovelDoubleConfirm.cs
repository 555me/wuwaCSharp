using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionVisualNovelDoubleConfirm
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOptionVisualNovelDoubleConfirm? FbInstance;

	protected ITalkOptionVisualNovelDoubleConfirm_SetValue? PocoInterface;

	public virtual int ConfirmBoxId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConfirmBoxId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ConfirmBoxId;
		}
		set
		{
			GetOrCreatePoco().ConfirmBoxId = value;
		}
	}

	private ITalkOptionVisualNovelDoubleConfirm_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionVisualNovelDoubleConfirm 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionVisualNovelDoubleConfirm_SetValue());
	}

	public static ITalkOptionVisualNovelDoubleConfirm Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionVisualNovelDoubleConfirm? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionVisualNovelDoubleConfirm
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionVisualNovelDoubleConfirm CreateFromSetValue(ITalkOptionVisualNovelDoubleConfirm_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionVisualNovelDoubleConfirm
		{
			PocoInterface = value
		};
	}

	public ITalkOptionVisualNovelDoubleConfirm_SetValue ToSetValue()
	{
		return new ITalkOptionVisualNovelDoubleConfirm_SetValue
		{
			ConfirmBoxId = ConfirmBoxId
		};
	}
}
