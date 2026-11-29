using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierGhostAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly int[] _instances = NoLinq.RepeatToArray<int>(-1, 6);

	private int _activeColor = -1;

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.AddWithTarget(entity, EEventName.BubbleBarrierPreviewChanged, UpdateGhost);
		UpdateGhost();
	}

	private void UpdateGhost()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		BubbleBarrierRenderContext runtimeRenderContext = Component.RuntimeRenderContext;
		BubbleGhostRequest? ghost = runtimeRenderContext.Ghost;
		if (!ghost.HasValue)
		{
			HideGhost();
			return;
		}
		BubbleGhostRequest value = ghost.Value;
		int color = (int)value.Color;
		if ((color < 0 || color >= 6) ? true : false)
		{
			HideGhost();
			return;
		}
		if (_activeColor != color)
		{
			HideGhost();
		}
		UInstancedStaticMeshComponent val = runtimeRenderContext.Isms[color];
		if (val != null && ((UnrealObject)val).IsValid())
		{
			FRotator val2 = new FRotator(0f, 0f, 0f);
			FVector val3 = new FVector((float)value.X, (float)value.Y, (float)value.Z);
			FVector val4 = new FVector(1f, 1f, 1f);
			FTransform val5 = new FTransform(ref val2, ref val3, ref val4);
			FTransform val6 = default;
			FTransform.Multiply(ref val6, ref runtimeRenderContext.MeshRelativeTransforms[color], ref val5);
			if (_instances[color] < 0)
			{
				_instances[color] = val.AddInstance(ref val6);
			}
			else
			{
				val.UpdateInstanceTransform(_instances[color], ref val6, false, true, false);
			}
			int num = _instances[color];
			FVector val7 = (runtimeRenderContext.HasCorePosition ? val6.InverseTransformPosition(ref runtimeRenderContext.CoreRootPosition) : default(FVector));
			val.SetCustomDataValue(num, 0, Component.RuntimeBubbleConfig.GhostTransparency, false);
			val.SetCustomDataValue(num, 2, val7.X, false);
			val.SetCustomDataValue(num, 3, val7.Y, false);
			val.SetCustomDataValue(num, 4, val7.Z, true);
			_activeColor = color;
		}
	}

	private void HideGhost()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (_activeColor >= 0)
		{
			UInstancedStaticMeshComponent val = Component.RuntimeRenderContext.Isms[_activeColor];
			if (val != null && ((UnrealObject)val).IsValid() && _instances[_activeColor] >= 0)
			{
				int num = _instances[_activeColor];
				FRotator val2 = new FRotator(0f, 0f, 0f);
				FVector val3 = new FVector(0f, 0f, 0f);
				FVector val4 = new FVector(0f, 0f, 0f);
				FTransform val5 = new FTransform(ref val2, ref val3, ref val4);
				val.UpdateInstanceTransform(num, ref val5, false, true, false);
			}
			_activeColor = -1;
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.BubbleBarrierPreviewChanged, UpdateGhost);
		HideGhost();
	}
}
