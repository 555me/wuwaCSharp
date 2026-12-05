using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IItemGetUiConfigSpecialQuest : IItemGetUiConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigSpecialQuest? FbInstance;

	protected new IItemGetUiConfigSpecialQuest_SetValue? PocoInterface;

	public override EItemGetUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EItemGetUiType)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? Title
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Title;
			}
			return PocoInterface?.Title;
		}
		set
		{
			GetOrCreatePoco().Title = value;
		}
	}

	public virtual bool? ShowDetail
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowDetail;
			}
			return PocoInterface?.ShowDetail;
		}
		set
		{
			GetOrCreatePoco().ShowDetail = value;
		}
	}

	private IItemGetUiConfigSpecialQuest_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemGetUiConfigSpecialQuest 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemGetUiConfigSpecialQuest_SetValue());
	}

	public static IItemGetUiConfigSpecialQuest Create(Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigSpecialQuest? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemGetUiConfigSpecialQuest
		{
			FbInstance = instance
		};
	}

	public static IItemGetUiConfigSpecialQuest CreateFromSetValue(IItemGetUiConfigSpecialQuest_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemGetUiConfigSpecialQuest
		{
			PocoInterface = value
		};
	}

	public new IItemGetUiConfigSpecialQuest_SetValue ToSetValue()
	{
		return new IItemGetUiConfigSpecialQuest_SetValue
		{
			Type = Type,
			Title = Title,
			ShowDetail = ShowDetail
		};
	}
}
