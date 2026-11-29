using System;
using UnrealEngine;

public class UiModelSystem : Singleton
{
	private int UiModelIncrementId;

	private static UiModelSystem? _instance;

	public static UiModelSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiModelSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public UiModelBase CreateUiModelByUseWay(EUiModelUseWay useWay, AActor actor)
	{
		UiModelCreateData createData = UiModelCreateDataPreDefine.GetUiModelCreateDataPreDefine()[useWay];
		return CreateUiModelByCreateData(createData, actor, useWay);
	}

	public UiModelBase CreateUiModelByCreateData(UiModelCreateData createData, AActor actor, EUiModelUseWay useWay)
	{
		UiModelBase uiModelBase = new UiModelBase(UiModelIncrementId++, useWay);
		Type[] components = createData.Components;
		foreach (Type componentType in components)
		{
			uiModelBase.AddComponent(componentType);
		}
		UiModelDataComponent uiModelDataComponent = uiModelBase.CheckGetComponent<UiModelDataComponent>();
		if (uiModelDataComponent != null)
		{
			uiModelDataComponent.ModelType = createData.ModelType;
			uiModelDataComponent.ModelActorType = createData.ModelActorType;
			uiModelDataComponent.ModelUseWay = createData.ModelUseWay;
		}
		UiModelActorComponent uiModelActorComponent = uiModelBase.CheckGetComponent<UiModelActorComponent>();
		if (uiModelActorComponent != null)
		{
			uiModelActorComponent.Actor = actor;
		}
		return uiModelBase;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiModelSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiModelSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
