using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.Bubble.Structure;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public static class BubbleBarrierConfigProvider
{
	public const string DEFAULT_CONFIG_PATH = "/Game/Aki/GamePlay/Bubble/PDA_BubbleBarrierConfigDefault.PDA_BubbleBarrierConfigDefault";

	public static UniTask<PDA_BubbleBarrierConfig_C?> LoadAsync()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource<PDA_BubbleBarrierConfig_C?> completion = new UniTaskCompletionSource<PDA_BubbleBarrierConfig_C>();
		string typeName = EBpTypeNameExtensions.ToEnumString((EBpTypeName)14);
		ResourceSystem.Instance.LoadTypeAsync(typeName, (Action)(() =>
		{
			if (ResourceSystem.Instance.GetLoadedType(typeName) == null)
			{
				completion.TrySetResult((PDA_BubbleBarrierConfig_C)null);
			}
			else
			{
				ResourceSystem.Instance.LoadAsync<PDA_BubbleBarrierConfig_C>("/Game/Aki/GamePlay/Bubble/PDA_BubbleBarrierConfigDefault.PDA_BubbleBarrierConfigDefault", (Action<PDA_BubbleBarrierConfig_C, string>)((PDA_BubbleBarrierConfig_C? config, string _) =>
				{
					completion.TrySetResult((config != null && config.HasValidNumericValues()) ? config : null);
				}), 100, "js_undefined");
			}
		}), "js_undefined");
		return completion.Task;
	}

	public static SBubbleInfo? GetBubbleInfo(this PDA_BubbleBarrierConfig_C config, BPE_BubbleColor color)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		TEnumAsByte<BPE_BubbleColor> val = new TEnumAsByte<BPE_BubbleColor>((byte)color);
		SBubbleInfo result = default;
		if (!config.BubbleInfo.TryGetValue(val, ref result))
		{
			return null;
		}
		return result;
	}

	public static FLinearColor GetDebugColor(this PDA_BubbleBarrierConfig_C config, BPE_BubbleColor color)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		TEnumAsByte<BPE_BubbleColor> val = new TEnumAsByte<BPE_BubbleColor>((byte)color);
		FLinearColor result = default;
		if (!config.BubbleDebugColor.TryGetValue(val, ref result))
		{
			return new FLinearColor(1f, 1f, 1f, 1f);
		}
		return result;
	}

	public static bool HasValidMaterialSlots(this SBubbleInfo info, BPE_BubbleColor color)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		UStaticMesh bubbleMesh = info.BubbleMesh;
		if (bubbleMesh == null)
		{
			return false;
		}
		TArray<FStaticMaterial> staticMaterials = bubbleMesh.StaticMaterials;
		Enumerator<FName, UMaterialInterface> enumerator = info.MaterialSlots.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (slotName, _) = enumerator.Current;
				int num = NoLinq.Count<FStaticMaterial>((IEnumerable<FStaticMaterial>)staticMaterials, (Func<FStaticMaterial, bool>)((FStaticMaterial meshMaterial) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					return meshMaterial.MaterialSlotName == slotName;
				}));
				if (!(slotName != FName.NAME_None) || num != 1)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("color", color);
					buffer[1] = ("slotName", ((object)slotName/*cast due to constrained. prefix*/).ToString());
					buffer[2] = ("matches", num);
					instance.Error((ELogModule)109, (ELogAuthor)73, "[BubbleIsm] 材质槽配置无效：槽名须非空且在 Mesh 中唯一，并指定材质", (ReadOnlySpan<(string, object)>)buffer);
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	private static bool HasValidNumericValues(this PDA_BubbleBarrierConfig_C config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		FIntVector maxBubbleCoordinate = config.MaxBubbleCoordinate;
		BPE_BubbleColor bPE_BubbleColor = TEnumAsByte<BPE_BubbleColor>.op_Implicit(config.UniversalBubbleColor);
		BPE_BubbleColor bPE_BubbleColor2 = TEnumAsByte<BPE_BubbleColor>.op_Implicit(config.BlockBubbleColor);
		if (config == null || !(config.BubbleRadius > 0f) || !(config.RotateDuration >= 0f) || config.CoreChargeMax < 1 || config.PointModeThreshold <= 0 || config.MinSegments <= 0 || !(config.ManifestRevealDuration >= 0f) || !(config.EliminateMeshHideDelay >= 0f) || !(config.EliminateRotationDelay >= 0f) || !(config.EliminateAudioDelay >= 0f) || !(config.CoreHitScaleDelay >= 0f) || !float.IsFinite(config.BubbleRadius) || !float.IsFinite(config.RotateDuration) || maxBubbleCoordinate.X <= 0 || maxBubbleCoordinate.Y <= 0 || maxBubbleCoordinate.Z <= 0 || maxBubbleCoordinate.X > 31 || maxBubbleCoordinate.Y > 31 || maxBubbleCoordinate.Z > 31 || (int)bPE_BubbleColor >= 6 || (int)bPE_BubbleColor2 >= 6 || bPE_BubbleColor == bPE_BubbleColor2 || config == null || config.HighlightPointSize <= 0 || config.ProceduralShellHops <= 0 || !(config.AimRayLength > 0f))
		{
			return false;
		}
		for (int i = 0; i < 6; i++)
		{
			BPE_BubbleColor color = (BPE_BubbleColor)i;
			SBubbleInfo bubbleInfo = config.GetBubbleInfo(color);
			if ((UnrealScriptStructProxy)(object)bubbleInfo == (UnrealScriptStructProxy)null || bubbleInfo.BubbleMesh == null || !HasValidMeshTransform(bubbleInfo.BubbleMeshTransform) || !bubbleInfo.HasValidMaterialSlots(color))
			{
				return false;
			}
		}
		if (config.CoreMesh != null)
		{
			return HasValidMeshTransform(config.CoreMeshTransform);
		}
		return false;
	}

	private static bool HasValidMeshTransform(FTransform transform)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (transform.IsValid())
		{
			FVector scale3D = transform.Scale3D;
			if (scale3D.X > 0f && scale3D.Y > 0f)
			{
				return scale3D.Z > 0f;
			}
			return false;
		}
		return false;
	}
}
