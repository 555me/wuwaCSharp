using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelContext
{
	public string? EffectPath;

	public float EffectExpandTime;

	public float EffectCollapseTime;

	public float LeastTime;

	public SeamlessTravelFloorParams? FloorParams;

	public bool IsTeleportInPlace;

	public string? TransitionWeatherDaPath;

	public string? SceneEffectDaPath;

	public KeepMovementStateFeatures? KeepMovementStateFeatures;

	public SeamlessTravelFinishParams? FinishParams;

	public void ParseParamsByProto(TransitionInSeamlessPb config)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		EffectPath = config.EffectDaPath;
		EffectExpandTime = config.EffectExpandTime;
		EffectCollapseTime = Math.Max(config.EffectCollapseTime, 0.5f);
		LeastTime = config.LeastTime;
		IsTeleportInPlace = config.IsTeleportInPlace;
		TransitionWeatherDaPath = config.TransitionWeatherDaPath;
		SceneEffectDaPath = config.SceneEffectDaPath;
		if (config.KeepStates.Count > 0)
		{
			KeepMovementStateFeatures = new KeepMovementStateFeatures();
			foreach (KeepMovementState keepState in config.KeepStates)
			{
				if ((int)keepState != 1)
				{
					if ((int)keepState == 2)
					{
						KeepMovementStateFeatures.KeepSoar = true;
					}
				}
				else
				{
					KeepMovementStateFeatures.KeepKite = true;
				}
			}
		}
		if (config.HasFloorSettings)
		{
			FloorParams = new SeamlessTravelFloorParams();
			FloorParams.ParseFloorParamsByProto(config.FloorSettings);
		}
		if (config.SeamlessTeleportFinishConfig != null)
		{
			FinishParams = new SeamlessTravelFinishParams();
			FinishParams.ParseFinishParamsByProto(config.SeamlessTeleportFinishConfig);
		}
	}

	public void ParseParamsByConfig(ITeleportTransitionInSeamlessType config)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		EffectPath = config.EffectDaPath;
		EffectExpandTime = config.EffectExpandTime;
		EffectCollapseTime = Math.Max(config.EffectCollapseTime, 0.5f);
		LeastTime = config.LeastTime;
		IsTeleportInPlace = config.IsTeleportInPlace == true;
		TransitionWeatherDaPath = config.TransitionWeatherDaPath;
		SceneEffectDaPath = config.SceneEffectDaPath;
		if (config.KeepMovementStates != null && config.KeepMovementStates.Count > 0)
		{
			KeepMovementStateFeatures = new KeepMovementStateFeatures();
			foreach (EKeepMovementState keepMovementState in config.KeepMovementStates)
			{
				if ((int)keepMovementState != 0)
				{
					if ((int)keepMovementState == 1)
					{
						KeepMovementStateFeatures.KeepSoar = true;
					}
				}
				else
				{
					KeepMovementStateFeatures.KeepKite = true;
				}
			}
		}
		if (config.FloorSettings != null)
		{
			FloorParams = new SeamlessTravelFloorParams();
			FloorParams.ParseFloorParamsByConfig(config.FloorSettings);
		}
		if (config.SeamlessTeleportFinishConfig != null)
		{
			FinishParams = new SeamlessTravelFinishParams();
			FinishParams.ParseFinishParamsByConfig(config.SeamlessTeleportFinishConfig);
		}
	}
}
