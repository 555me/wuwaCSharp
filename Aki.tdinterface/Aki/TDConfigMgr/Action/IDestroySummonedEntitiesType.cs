using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDestroySummonedEntitiesType
{
	protected Aki.TDConfigMgr.Action.Fb.IDestroySummonedEntitiesType? FbInstance;

	protected IDestroySummonedEntitiesType_SetValue? PocoInterface;

	public virtual ESummonEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESummonEntityType.Vehicle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TemplateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TemplateId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TemplateId;
		}
		set
		{
			GetOrCreatePoco().TemplateId = value;
		}
	}

	private IDestroySummonedEntitiesType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroySummonedEntitiesType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroySummonedEntitiesType_SetValue());
	}

	public static IDestroySummonedEntitiesType Create(Aki.TDConfigMgr.Action.Fb.IDestroySummonedEntitiesType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroySummonedEntitiesType
		{
			FbInstance = instance
		};
	}

	public static IDestroySummonedEntitiesType CreateFromSetValue(IDestroySummonedEntitiesType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroySummonedEntitiesType
		{
			PocoInterface = value
		};
	}

	public IDestroySummonedEntitiesType_SetValue ToSetValue()
	{
		return new IDestroySummonedEntitiesType_SetValue
		{
			Type = Type,
			TemplateId = TemplateId
		};
	}
}
