using System;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Core.Model;

public class JsModelManager : Singleton
{
	public bool HasInitialized;

	private static JsModelManager? _instance;

	public static JsModelManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new JsModelManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void InitializeEnvironment()
	{
		UWorld world = Info.Instance.World;
		if (world == null)
		{
			Log.Instance.Info((ELogModule)8, (ELogAuthor)37, "JsModelManager.InitializeEnvironment Fail!!!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKuroJsModelFunctionLibrary.InitializeEnvironment(world);
		HasInitialized = true;
	}

	public void DestroyEnvironment()
	{
		HasInitialized = false;
		UKuroJsModelFunctionLibrary.DestroyEnvironment();
	}

	public void AddEntity(int entityId)
	{
		if (HasInitialized)
		{
			UKuroJsModelFunctionLibrary.AddEntity(entityId);
		}
	}

	public void UpdateEntityActor(int entityId, AActor? actor)
	{
		if (HasInitialized)
		{
			UKuroJsModelFunctionLibrary.UpdateEntityActor(entityId, actor);
		}
	}

	public void RemoveEntity(int entityId)
	{
		if (HasInitialized)
		{
			UKuroJsModelFunctionLibrary.RemoveEntity(entityId);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		JsModelManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static JsModelManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
