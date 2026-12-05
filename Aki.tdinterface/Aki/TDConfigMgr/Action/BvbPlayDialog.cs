using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class BvbPlayDialog : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.BvbPlayDialog? FbInstance;

	protected BvbPlayDialog_SetValue? PocoInterface;

	public virtual EBvbPlayDialogType DialogType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DialogType;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayDialogType.DungeonBegin;
			}
			return PocoInterface.DialogType;
		}
		set
		{
			GetOrCreatePoco().DialogType = value;
		}
	}

	private BvbPlayDialog_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BvbPlayDialog 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BvbPlayDialog_SetValue());
	}

	public static BvbPlayDialog Create(Aki.TDConfigMgr.Action.Fb.BvbPlayDialog? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BvbPlayDialog
		{
			FbInstance = instance
		};
	}

	public static BvbPlayDialog CreateFromSetValue(BvbPlayDialog_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BvbPlayDialog
		{
			PocoInterface = value
		};
	}

	public BvbPlayDialog_SetValue ToSetValue()
	{
		return new BvbPlayDialog_SetValue
		{
			DialogType = DialogType
		};
	}
}
