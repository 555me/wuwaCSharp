using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanLongPressQinggong : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanLongPressQinggong? FbInstance;

	protected new IQiuyuanLongPressQinggong_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IQiuyuanLongPressQinggong_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanLongPressQinggong_SetValue());
	}

	public static IQiuyuanLongPressQinggong Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanLongPressQinggong? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanLongPressQinggong
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanLongPressQinggong CreateFromSetValue(IQiuyuanLongPressQinggong_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanLongPressQinggong
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanLongPressQinggong_SetValue ToSetValue()
	{
		return new IQiuyuanLongPressQinggong_SetValue
		{
			Type = Type
		};
	}
}
