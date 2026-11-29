using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public class BulletCasterClassFactory : Singleton
{
	private readonly Dictionary<EBatchBulletMovementType, Type> BulletCasterClassRegistry = new Dictionary<EBatchBulletMovementType, Type>();

	private static BulletCasterClassFactory? _instance;

	public static BulletCasterClassFactory Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new BulletCasterClassFactory();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public BulletCasterClassFactory()
	{
		BulletCasterClassRegistry.TryAdd((EBatchBulletMovementType)1, typeof(BulletCasterStationary));
		BulletCasterClassRegistry.TryAdd((EBatchBulletMovementType)0, typeof(BulletCasterSprint));
	}

	public IBulletCaster? GetInstance(EBatchBulletMovementType type, BulletCasterInitParam initParam)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (BulletCasterClassRegistry.TryGetValue(type, out Type value))
		{
			return (IBulletCaster)Activator.CreateInstance(value, initParam);
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		BulletCasterClassFactory? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static BulletCasterClassFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
