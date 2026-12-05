using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IModelId : IModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IModelId? FbInstance;

	protected new IModelId_SetValue? PocoInterface;

	public override EModelType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EModelType.LevelPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int ModelId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ModelId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ModelId;
		}
		set
		{
			GetOrCreatePoco().ModelId = value;
		}
	}

	private IModelId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModelId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModelId_SetValue());
	}

	public static IModelId Create(Aki.TDConfigMgr.Component.Fb.IModelId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModelId
		{
			FbInstance = instance
		};
	}

	public static IModelId CreateFromSetValue(IModelId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModelId
		{
			PocoInterface = value
		};
	}

	public new IModelId_SetValue ToSetValue()
	{
		return new IModelId_SetValue
		{
			Type = Type,
			ModelId = ModelId
		};
	}
}
