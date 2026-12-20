using System;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessRevealComponent : EntityComponent
{
	private LevelEntityAbilityContainer? AbilityContainerInternal;

	private int OwnedManifestStateTagId;

	private int InRangeStateTagId;

	private int OutOfRangeStateTagId;

	private IConsciousnessRevealPresentation? Presentation;

	private bool InitialStateRestored;

	public EConsciousnessRevealType? RevealType { get; private set; }

	public bool IsSpecificScanRegistration { get; private set; }

	private bool IsManifestVisible { get; set; }

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	public bool Configure(EConsciousnessRevealType type, bool specificScanRegistration = false)
	{
		return Configure(type, specificScanRegistration, null);
	}

	public bool Configure(EConsciousnessRevealType type, bool specificScanRegistration, IConsciousnessRevealPresentation? presentation)
	{
		RevealType = type;
		IsSpecificScanRegistration = specificScanRegistration;
		Presentation = presentation ?? NullConsciousnessRevealPresentation.Instance;
		InitialStateRestored = false;
		Presentation.CaptureInitialState();
		if (AbilityContainerInternal == null)
		{
			AbilityContainerInternal = new LevelEntityAbilityContainer(((EntityComponent)this).Entity);
		}
		return AbilityContainerInternal.AddAbility(ELevelEntityAbilityType.ConsciousnessManifestReveal);
	}

	public void Disable()
	{
		AbilityContainerInternal?.RemoveAbility(ELevelEntityAbilityType.ConsciousnessManifestReveal);
		RestoreInitialState();
		ClearManifestRangeState();
		RevealType = null;
		IsSpecificScanRegistration = false;
		IsManifestVisible = false;
		Presentation = null;
	}

	public void SetManifestRangeState(bool inRange, FGameplayTag inRangeTag, FGameplayTag outOfRangeTag)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SetManifestRangeState(inRange, GetTagId(inRangeTag), GetTagId(outOfRangeTag));
	}

	public void SetManifestRangeState(bool inRange, int inRangeTagId, int outOfRangeTagId)
	{
		if (!IsSpecificScanRegistration)
		{
			return;
		}
		LevelTagComponent component = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (component == null)
		{
			return;
		}
		int num = (inRange ? inRangeTagId : outOfRangeTagId);
		int num2 = (inRange ? outOfRangeTagId : inRangeTagId);
		if (num == 0 || num == num2)
		{
			return;
		}
		if ((InRangeStateTagId != 0 && InRangeStateTagId != inRangeTagId) || (OutOfRangeStateTagId != 0 && OutOfRangeStateTagId != outOfRangeTagId))
		{
			ClearManifestRangeState();
		}
		InRangeStateTagId = inRangeTagId;
		OutOfRangeStateTagId = outOfRangeTagId;
		if (OwnedManifestStateTagId == num && component.HasExactTag(num) && !component.HasExactTag(num2))
		{
			return;
		}
		component.NotifyLock++;
		try
		{
			if (OwnedManifestStateTagId != 0 && OwnedManifestStateTagId != num)
			{
				component.RemoveTag(OwnedManifestStateTagId);
				OwnedManifestStateTagId = 0;
			}
			if (component.HasExactTag(num2) || (OwnedManifestStateTagId == 0 && component.HasExactTag(num)))
			{
				if (OwnedManifestStateTagId != 0)
				{
					component.RemoveTag(OwnedManifestStateTagId);
					OwnedManifestStateTagId = 0;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("desiredTagId", num);
				buffer[2] = ("oppositeTagId", num2);
				instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 范围状态 Tag 已由其他系统持有", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (OwnedManifestStateTagId == 0)
			{
				component.AddTag(num);
				OwnedManifestStateTagId = num;
			}
		}
		finally
		{
			component.NotifyLock--;
		}
	}

	internal bool TryGetScanBounds(PDA_ConsciousnessManifestProfile_C profile, out ConsciousnessRevealBounds bounds)
	{
		bounds = default;
		if (!((EntityComponent)this).Valid || !((ObjectBase)((EntityComponent)this).Entity).Valid)
		{
			return false;
		}
		BubbleBarrierComponent component = ((EntityComponent)this).Entity.GetComponent<BubbleBarrierComponent>();
		if (component != null)
		{
			return ConsciousnessRevealBoundsUtils.TryGetBubbleBounds(component, profile, out bounds);
		}
		if (RevealType != EConsciousnessRevealType.FishCluster)
		{
			return ConsciousnessRevealBoundsUtils.TryGetPoint(((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.ActorLocationProxy, out bounds);
		}
		return ConsciousnessRevealBoundsUtils.TryGetFishBounds(((EntityComponent)this).Entity, profile, out bounds);
	}

	public void ClearManifestRangeState()
	{
		LevelTagComponent component = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (OwnedManifestStateTagId != 0)
		{
			component?.RemoveTag(OwnedManifestStateTagId);
		}
		OwnedManifestStateTagId = 0;
		InRangeStateTagId = 0;
		OutOfRangeStateTagId = 0;
	}

	internal static int GetTagId(FGameplayTag tag)
	{
		if (!tag.TagName.IsNone())
		{
			return GameplayTagUtils.GetTagIdByName(((object)tag.TagName/*cast due to constrained. prefix*/).ToString());
		}
		return 0;
	}

	public void SetManifestVisible(bool visible)
	{
		IsManifestVisible = visible;
		Presentation?.SetVisible(visible);
	}

	public void RestoreInitialState()
	{
		if (!InitialStateRestored)
		{
			InitialStateRestored = true;
			IsManifestVisible = Presentation?.RestoreInitialState() ?? false;
		}
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		AbilityContainerInternal?.Tick(deltaMilliseconds);
	}

	protected override void OnAfterTick(float deltaMilliseconds)
	{
		AbilityContainerInternal?.AfterTick(deltaMilliseconds);
	}

	protected override bool OnEnd()
	{
		AbilityContainerInternal?.Destroy();
		ClearManifestRangeState();
		RestoreInitialState();
		AbilityContainerInternal = null;
		RevealType = null;
		IsSpecificScanRegistration = false;
		IsManifestVisible = false;
		Presentation = NullConsciousnessRevealPresentation.Instance;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		ConsciousnessRevealComponent consciousnessRevealComponent = (ConsciousnessRevealComponent)(object)componentTemplate;
		if (consciousnessRevealComponent.AbilityContainerInternal == null)
		{
			AbilityContainerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityContainerInternal), "AbilityContainerInternal"))
		{
			return false;
		}
		RevealType = consciousnessRevealComponent.RevealType;
		IsSpecificScanRegistration = consciousnessRevealComponent.IsSpecificScanRegistration;
		IsManifestVisible = consciousnessRevealComponent.IsManifestVisible;
		OwnedManifestStateTagId = consciousnessRevealComponent.OwnedManifestStateTagId;
		InRangeStateTagId = consciousnessRevealComponent.InRangeStateTagId;
		OutOfRangeStateTagId = consciousnessRevealComponent.OutOfRangeStateTagId;
		if (consciousnessRevealComponent.Presentation == null)
		{
			Presentation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Presentation), "Presentation"))
		{
			return false;
		}
		InitialStateRestored = consciousnessRevealComponent.InitialStateRestored;
		return true;
	}
}
