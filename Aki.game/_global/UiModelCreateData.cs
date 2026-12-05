using System;

public class UiModelCreateData
{
	public EUiModelType ModelType;

	public EUiModelActorType ModelActorType;

	public EUiModelUseWay ModelUseWay;

	public Type[] Components;

	public UiModelCreateData(EUiModelType modelType, EUiModelActorType modelActorType, EUiModelUseWay modelUseWay, Type[] components)
	{
		ModelType = modelType;
		ModelActorType = modelActorType;
		ModelUseWay = modelUseWay;
		Components = components;
	}
}
