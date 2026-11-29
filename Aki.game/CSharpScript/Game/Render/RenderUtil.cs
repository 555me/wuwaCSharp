using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class RenderUtil : IStaticVariableResetter
{
	private static int PsoSyncModeDepth;

	static RenderUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PsoSyncModeDepth = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		PsoSyncModeDepth = 0;
	}

	public static CharRenderBase[] GetRenderComps(ECharacterRenderingType renderType, bool useMaterialContainerV2, bool monsterUseBodyEffect)
	{
		List<CharRenderBase> list = new List<CharRenderBase>();
		if (useMaterialContainerV2)
		{
			list.Add(new CharMaterialControllerV2());
			list.Add(new CharMaterialContainerV2());
		}
		else
		{
			list.Add(new CharMaterialController());
			list.Add(new CharMaterialContainer());
		}
		switch (renderType)
		{
		case ECharacterRenderingType.LocalPlayer:
			list.Add(new CharDitherEffect());
			list.Add(new CharSceneInteraction());
			list.Add(new CharPropertyModifier());
			list.Add(new CharBodyEffect());
			list.Add(new CharDecalShadow());
			list.Add(new CharGrassInteraction());
			list.Add(new CharEnviInteractionEffect());
			list.Add(new CharJaegerParameterModify());
			break;
		case ECharacterRenderingType.RemotePlayer:
			list.Add(new CharDitherEffect());
			list.Add(new CharSceneInteraction());
			list.Add(new CharPropertyModifier());
			list.Add(new CharBodyEffect());
			list.Add(new CharDecalShadow());
			list.Add(new CharGrassInteraction());
			list.Add(new CharEnviInteractionEffect());
			list.Add(new CharJaegerParameterModify());
			break;
		case ECharacterRenderingType.Npc:
			list.Add(new CharDitherEffect());
			list.Add(new CharDecalShadow());
			list.Add(new CharGrassInteraction());
			break;
		case ECharacterRenderingType.Monster:
			list.Add(new CharDitherEffect());
			list.Add(new CharSceneInteraction());
			list.Add(new CharPropertyModifier());
			list.Add(new CharDecalShadow());
			list.Add(new CharGrassInteraction());
			if (monsterUseBodyEffect)
			{
				list.Add(new CharBodyEffect());
			}
			break;
		case ECharacterRenderingType.Pet:
			list.Add(new CharDitherEffect());
			list.Add(new CharSceneInteraction());
			list.Add(new CharDecalShadow());
			break;
		case ECharacterRenderingType.UI:
			list.Add(new CharDitherEffect());
			list.Add(new CharJaegerParameterModify());
			break;
		case ECharacterRenderingType.Effect:
			list.Add(new CharDitherEffect());
			break;
		case ECharacterRenderingType.Default:
			list.Add(new CharDitherEffect());
			list.Add(new CharJaegerParameterModify());
			break;
		}
		return list.ToArray();
	}

	public static float GetFloat(FKuroCurveFloat curveFloat, float factor)
	{
		return UKuroCurveLibrary.GetValue_Float(ref curveFloat, factor);
	}

	public static FLinearColor GetColor(FKuroCurveLinearColor curveColor, float factor)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return UKuroCurveLibrary.GetValue_LinearColor(ref curveColor, factor);
	}

	public static float GetFloatFromGroup(CharMaterialControlFloatGroup floatInfo, InterpolateFactor factor)
	{
		switch (factor.Type)
		{
		case EInterpolateRangeType.Start:
			if (floatInfo.StartConstant.HasValue)
			{
				return floatInfo.StartConstant.Value;
			}
			return GetFloat(floatInfo.Start, factor.Factor);
		case EInterpolateRangeType.Loop:
			if (floatInfo.LoopConstant.HasValue)
			{
				return floatInfo.LoopConstant.Value;
			}
			return GetFloat(floatInfo.Loop, factor.Factor);
		case EInterpolateRangeType.End:
			if (floatInfo.EndConstant.HasValue)
			{
				return floatInfo.EndConstant.Value;
			}
			return GetFloat(floatInfo.End, factor.Factor);
		default:
			return floatInfo.Loop.Constant;
		}
	}

	public static FLinearColor GetColorFromGroup(CharMaterialControlColorGroup colorInfo, InterpolateFactor factor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		switch (factor.Type)
		{
		case EInterpolateRangeType.Start:
			if (colorInfo.StartConstant.HasValue)
			{
				return colorInfo.StartConstant.Value;
			}
			return GetColor(colorInfo.Start, factor.Factor);
		case EInterpolateRangeType.Loop:
			if (colorInfo.LoopConstant.HasValue)
			{
				return colorInfo.LoopConstant.Value;
			}
			return GetColor(colorInfo.Loop, factor.Factor);
		case EInterpolateRangeType.End:
			if (colorInfo.EndConstant.HasValue)
			{
				return colorInfo.EndConstant.Value;
			}
			return GetColor(colorInfo.End, factor.Factor);
		default:
			return colorInfo.Loop.Constant;
		}
	}

	public static UTexture2D? GetTextureFromGroup(CharMaterialControlTextureGroup textureInfo, InterpolateFactor factor)
	{
		return factor.Type switch
		{
			EInterpolateRangeType.Start => textureInfo.Start, 
			EInterpolateRangeType.Loop => textureInfo.Loop, 
			EInterpolateRangeType.End => textureInfo.End, 
			_ => (UTexture2D?)null, 
		};
	}

	public static double Lerp(double a, double b, double alpha)
	{
		return a + alpha * (b - a);
	}

	public static double Max(double a, double b)
	{
		if (!(a > b))
		{
			return b;
		}
		return a;
	}

	public static double Min(double a, double b)
	{
		if (!(a < b))
		{
			return b;
		}
		return a;
	}

	public static double Clamp(double value, double min, double max)
	{
		double num = value;
		if (num <= min)
		{
			num = min;
		}
		if (num >= max)
		{
			num = max;
		}
		return num;
	}

	public static void LerpVector(FVectorDouble from, FVectorDouble to, double alpha, double[] ret)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		double alpha2 = Clamp(alpha, 0.0, 1.0);
		ret[0] = Lerp(from.X, to.X, alpha2);
		ret[1] = Lerp(from.Y, to.Y, alpha2);
		ret[2] = Lerp(from.Z, to.Z, alpha2);
	}

	public static bool StringIsNullOrEmpty(string value)
	{
		return string.IsNullOrEmpty(value);
	}

	public static FLinearColor GetSelectedChannel(ECharacterControllerChannelSwitch channel)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		return channel switch
		{
			ECharacterControllerChannelSwitch.RGB => new FLinearColor(-1f, 0f, 0f, 0f), 
			ECharacterControllerChannelSwitch.R => new FLinearColor(1f, 0f, 0f, 0f), 
			ECharacterControllerChannelSwitch.G => new FLinearColor(0f, 1f, 0f, 0f), 
			ECharacterControllerChannelSwitch.B => new FLinearColor(0f, 0f, 1f, 0f), 
			ECharacterControllerChannelSwitch.A => new FLinearColor(0f, 0f, 0f, 1f), 
			_ => new FLinearColor(0f, 0f, 0f, 0f), 
		};
	}

	public static void OpenToonSceneShadow()
	{
		if (GlobalData.World != null)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.ToonSceneShadowIntensity 1", (APlayerController)null);
		}
	}

	public static void CloseToonSceneShadow()
	{
		if (GlobalData.World != null)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.ToonSceneShadowIntensity 0", (APlayerController)null);
		}
	}

	public static void OpenMobileSpotLightShadow()
	{
		if (GlobalData.World != null)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.EnableKuroSpotlightsShadow 1", (APlayerController)null);
		}
	}

	public static void CloseMobileSpotLightShadow()
	{
		if (GlobalData.World != null)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.EnableKuroSpotlightsShadow 0", (APlayerController)null);
		}
	}

	public static void CloseVelocityScreenSizeCull()
	{
		if (GlobalData.World != null)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.VelocityScreenSizeCull 0", (APlayerController)null);
		}
	}

	public static void EnableVelocityScreenSizeCull()
	{
		if (GlobalData.World != null)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.VelocityScreenSizeCull 0.01", (APlayerController)null);
		}
	}

	public static void BeginPSOSyncMode()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		if (GlobalData.World == null)
		{
			return;
		}
		PsoSyncModeDepth++;
		if (PsoSyncModeDepth <= 1)
		{
			Log.Instance.Info((ELogModule)82, (ELogAuthor)47, "Begin pso sync mode", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.PSO.CompilationMode 1", (APlayerController)null);
			if ((int)Info.Instance.PlatformType == 2)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.OpenGL.ProgramBinarySyncCreate 1", (APlayerController)null);
			}
			else if ((int)Info.Instance.PlatformType == 3)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DX11AsyncCompileShader 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DX12PSOStreaming 0", (APlayerController)null);
			}
		}
	}

	public static void EndPSOSyncMode()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		if (PsoSyncModeDepth <= 0)
		{
			return;
		}
		PsoSyncModeDepth--;
		if (PsoSyncModeDepth <= 0 && GlobalData.World != null)
		{
			Log.Instance.Info((ELogModule)82, (ELogAuthor)47, "End pso sync mode", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.PSO.CompilationMode 3", (APlayerController)null);
			if ((int)Info.Instance.PlatformType == 2)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.OpenGL.ProgramBinarySyncCreate 0", (APlayerController)null);
			}
			else if ((int)Info.Instance.PlatformType == 3)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DX11AsyncCompileShader 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DX12PSOStreaming 1", (APlayerController)null);
			}
		}
	}

	public static void SetNeedRenderKuroToonDepth()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.NeedRenderKuroToonDepth 1", (APlayerController)null);
	}

	public static void UnsetNeedRenderKuroToonDepth()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.NeedRenderKuroToonDepth 0", (APlayerController)null);
	}
}
