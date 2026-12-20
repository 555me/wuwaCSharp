using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

internal sealed class BubbleBarrierRenderContext : IClear
{
	internal const int COLOR_COUNT = 6;

	internal const int CORE_INDEX = 6;

	internal const int RENDER_TYPE_COUNT = 7;

	internal readonly UInstancedStaticMeshComponent?[] Isms = new UInstancedStaticMeshComponent[7];

	internal readonly FTransform[] MeshRelativeTransforms = new FTransform[7];

	internal readonly List<int> HandleIsm = new List<int>();

	internal readonly List<int> HandleInstance = new List<int>();

	internal readonly List<double> HandleX = new List<double>();

	internal readonly List<double> HandleY = new List<double>();

	internal readonly List<double> HandleZ = new List<double>();

	internal FVector CoreRootPosition;

	internal bool HasCorePosition;

	internal float ManifestRevealRadius;

	internal float ManifestMaskAlpha;

	internal BubbleGhostRequest? Ghost;

	internal readonly HashSet<int> BlinkHandles = new HashSet<int>();

	internal float? AimPreviewBlinkSpeed;

	internal readonly HashSet<ELevelEntityAbilityType> ConstantTickRequests = new HashSet<ELevelEntityAbilityType>();

	public bool ClearObject()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Array.Clear(Isms);
		HandleIsm.Clear();
		HandleInstance.Clear();
		HandleX.Clear();
		HandleY.Clear();
		HandleZ.Clear();
		CoreRootPosition = default;
		HasCorePosition = false;
		ManifestRevealRadius = 0f;
		ManifestMaskAlpha = 0f;
		Ghost = null;
		BlinkHandles.Clear();
		AimPreviewBlinkSpeed = null;
		ConstantTickRequests.Clear();
		return true;
	}
}
