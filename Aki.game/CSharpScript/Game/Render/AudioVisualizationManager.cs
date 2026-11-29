using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.AudioVisualization;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class AudioVisualizationManager : IStaticVariableResetter
{
	private static AudioVisualizationManager? Singleton;

	public PDA_AudioVisualizationGlobalConfigs_C? GlobalConfig;

	public UMaterialParameterCollection? MaterialParametersCollectionFile;

	private static Stat StatTick;

	protected Dictionary<string, AudioVisualizationInstanceBase>? InstanceActors;

	public static AudioVisualizationManager Get()
	{
		if (Singleton == null)
		{
			Singleton = new AudioVisualizationManager();
			Singleton.Initialize();
		}
		return Singleton;
	}

	protected void LoadAssets()
	{
		ResourceSystem.Instance.LoadAsync<PDA_AudioVisualizationGlobalConfigs_C>("/Game/Aki/Audio/AudioVisualization/Data/DA_AudioVisualizationGlobalConfigs.DA_AudioVisualizationGlobalConfigs", (Action<PDA_AudioVisualizationGlobalConfigs_C, string>)((PDA_AudioVisualizationGlobalConfigs_C? result, string _) =>
		{
			if (result == null || !((UnrealObject)result).IsValid())
			{
				Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "音频可视化未找到全局配置文件", new ReadOnlySpan<(string, object)>(("path", (object)"/Game/Aki/Audio/AudioVisualization/Data/DA_AudioVisualizationGlobalConfigs.DA_AudioVisualizationGlobalConfigs")));
			}
			else
			{
				GlobalConfig = result;
				MaterialParametersCollectionFile = result.MPCFile;
				if (MaterialParametersCollectionFile == null || !((UnrealObject)MaterialParametersCollectionFile).IsValid())
				{
					Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "音频可视化缺失MPC文件", default(ReadOnlySpan<(string, object)>));
				}
			}
		}), 100, "js_undefined");
	}

	protected void Initialize()
	{
		InstanceActors = new Dictionary<string, AudioVisualizationInstanceBase>();
		LoadAssets();
	}

	public void Register(AudioVisualizationInstanceBase instance)
	{
		InstanceActors[instance.Identifier] = instance;
		instance.ActorEndPlayCallback = (AudioVisualizationInstanceBase ins) =>
		{
			Unregister(ins);
		};
		instance.Start();
	}

	public void Unregister(AudioVisualizationInstanceBase instance)
	{
		InstanceActors.Remove(instance.Identifier);
		instance.End();
	}

	public void NotifyCallBackToAll(UAkCallbackInfo? callbackInfo, EAkCallbackType callbackType, string state)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, AudioVisualizationInstanceBase> instanceActor in InstanceActors)
		{
			instanceActor.Value.CallBack(callbackInfo, callbackType, state);
		}
	}

	public void Tick(double deltaSeconds)
	{
	}

	static AudioVisualizationManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Singleton = null;
		StatTick = Stat.Create("AudioVisualizationManager.Tick", "", "");
	}

	public static void ResetStaticDefaultValue()
	{
		Singleton = null;
		StatTick = null;
	}
}
