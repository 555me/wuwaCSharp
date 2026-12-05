using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAnimalModel : IModelConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IAnimalModel? FbInstance;

	protected new IAnimalModel_SetValue? PocoInterface;

	private IMeshAnimalModel _AnimalModelCache;

	private bool _AnimalModelInited;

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

	public virtual string BlueprintPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlueprintPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BlueprintPath;
		}
		set
		{
			GetOrCreatePoco().BlueprintPath = value;
		}
	}

	public virtual IMeshAnimalModel? AnimalModel
	{
		get
		{
			if (_AnimalModelInited)
			{
				return _AnimalModelCache;
			}
			_AnimalModelInited = true;
			if (FbInstance != null)
			{
				_AnimalModelCache = IMeshAnimalModel.Create(FbInstance.AnimalModel);
			}
			else
			{
				_AnimalModelCache = PocoInterface?.AnimalModel;
			}
			return _AnimalModelCache;
		}
		set
		{
			GetOrCreatePoco().AnimalModel = value;
			_AnimalModelInited = false;
		}
	}

	public virtual string Abp
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Abp;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Abp;
		}
		set
		{
			GetOrCreatePoco().Abp = value;
		}
	}

	private IAnimalModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAnimalModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAnimalModel_SetValue());
	}

	public static IAnimalModel Create(Aki.TDConfigMgr.Component.Fb.IAnimalModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAnimalModel
		{
			FbInstance = instance
		};
	}

	public static IAnimalModel CreateFromSetValue(IAnimalModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAnimalModel
		{
			PocoInterface = value
		};
	}

	public new IAnimalModel_SetValue ToSetValue()
	{
		return new IAnimalModel_SetValue
		{
			Type = Type,
			BlueprintPath = BlueprintPath,
			AnimalModel = AnimalModel,
			Abp = Abp
		};
	}
}
