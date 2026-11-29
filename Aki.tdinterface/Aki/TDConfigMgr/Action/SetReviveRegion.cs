using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetReviveRegion : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetReviveRegion? FbInstance;

	protected SetReviveRegion_SetValue? PocoInterface;

	public virtual ESetReviveType SetReviveType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetReviveType;
			}
			if (PocoInterface == null)
			{
				return ESetReviveType.Add;
			}
			return PocoInterface.SetReviveType;
		}
		set
		{
			GetOrCreatePoco().SetReviveType = value;
		}
	}

	public virtual int ReviveId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReviveId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ReviveId;
		}
		set
		{
			GetOrCreatePoco().ReviveId = value;
		}
	}

	private SetReviveRegion_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetReviveRegion 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetReviveRegion_SetValue());
	}

	public static SetReviveRegion Create(Aki.TDConfigMgr.Action.Fb.SetReviveRegion? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetReviveRegion
		{
			FbInstance = instance
		};
	}

	public static SetReviveRegion CreateFromSetValue(SetReviveRegion_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetReviveRegion
		{
			PocoInterface = value
		};
	}

	public SetReviveRegion_SetValue ToSetValue()
	{
		return new SetReviveRegion_SetValue
		{
			SetReviveType = SetReviveType,
			ReviveId = ReviveId
		};
	}
}
