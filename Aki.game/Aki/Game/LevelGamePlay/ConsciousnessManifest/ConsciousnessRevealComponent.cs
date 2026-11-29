using System;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessRevealComponent : EntityComponent
{
	private LevelEntityAbilityContainer? _abilityContainerInternal;

	private int _ownedManifestStateTagId;

	private int _inRangeStateTagId;

	private int _outOfRangeStateTagId;

	private IConsciousnessRevealPresentation? _presentation;

	private bool _initialStateRestored;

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
		_presentation = presentation ?? NullConsciousnessRevealPresentation.Instance;
		_initialStateRestored = false;
		_presentation.CaptureInitialState();
		if (_abilityContainerInternal == null)
		{
			_abilityContainerInternal = new LevelEntityAbilityContainer(((EntityComponent)this).Entity);
		}
		return _abilityContainerInternal.AddAbility(ELevelEntityAbilityType.ConsciousnessManifestReveal);
	}

	public void Disable()
	{
		_abilityContainerInternal?.RemoveAbility(ELevelEntityAbilityType.ConsciousnessManifestReveal);
		RestoreInitialState();
		ClearManifestRangeState();
		RevealType = null;
		IsSpecificScanRegistration = false;
		IsManifestVisible = false;
		_presentation = null;
	}

	public void SetManifestRangeState(bool inRange, FGameplayTag inRangeTag, FGameplayTag outOfRangeTag)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSpecificScanRegistration)
		{
			return;
		}
		LevelTagComponent component = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (component == null)
		{
			return;
		}
		int tagId = GetTagId(inRange ? inRangeTag : outOfRangeTag);
		int tagId2 = GetTagId(inRange ? outOfRangeTag : inRangeTag);
		if (tagId == 0 || tagId == tagId2)
		{
			return;
		}
		int tagId3 = GetTagId(inRangeTag);
		int tagId4 = GetTagId(outOfRangeTag);
		if ((_inRangeStateTagId != 0 && _inRangeStateTagId != tagId3) || (_outOfRangeStateTagId != 0 && _outOfRangeStateTagId != tagId4))
		{
			ClearManifestRangeState();
		}
		_inRangeStateTagId = tagId3;
		_outOfRangeStateTagId = tagId4;
		if (_ownedManifestStateTagId == tagId && component.HasExactTag(tagId) && !component.HasExactTag(tagId2))
		{
			return;
		}
		component.NotifyLock++;
		try
		{
			if (_ownedManifestStateTagId != 0 && _ownedManifestStateTagId != tagId)
			{
				component.RemoveTag(_ownedManifestStateTagId);
				_ownedManifestStateTagId = 0;
			}
			if (component.HasExactTag(tagId2) || (_ownedManifestStateTagId == 0 && component.HasExactTag(tagId)))
			{
				if (_ownedManifestStateTagId != 0)
				{
					component.RemoveTag(_ownedManifestStateTagId);
					_ownedManifestStateTagId = 0;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("desiredTagId", tagId);
				buffer[2] = ("oppositeTagId", tagId2);
				instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 范围状态 Tag 已由其他系统持有", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (_ownedManifestStateTagId == 0)
			{
				component.AddTag(tagId);
				_ownedManifestStateTagId = tagId;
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
		if (_ownedManifestStateTagId != 0)
		{
			component?.RemoveTag(_ownedManifestStateTagId);
		}
		_ownedManifestStateTagId = 0;
		_inRangeStateTagId = 0;
		_outOfRangeStateTagId = 0;
	}

	private static int GetTagId(FGameplayTag tag)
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
		_presentation?.SetVisible(visible);
	}

	public void RestoreInitialState()
	{
		if (!_initialStateRestored)
		{
			_initialStateRestored = true;
			IsManifestVisible = _presentation?.RestoreInitialState() ?? false;
		}
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		_abilityContainerInternal?.Tick(deltaMilliseconds);
	}

	protected override void OnAfterTick(float deltaMilliseconds)
	{
		_abilityContainerInternal?.AfterTick(deltaMilliseconds);
	}

	protected override bool OnEnd()
	{
		_abilityContainerInternal?.Destroy();
		ClearManifestRangeState();
		RestoreInitialState();
		_abilityContainerInternal = null;
		RevealType = null;
		IsSpecificScanRegistration = false;
		IsManifestVisible = false;
		_presentation = NullConsciousnessRevealPresentation.Instance;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		ConsciousnessRevealComponent consciousnessRevealComponent = (ConsciousnessRevealComponent)(object)componentTemplate;
		if (consciousnessRevealComponent._abilityContainerInternal == null)
		{
			_abilityContainerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_abilityContainerInternal), "_abilityContainerInternal"))
		{
			return false;
		}
		RevealType = consciousnessRevealComponent.RevealType;
		IsSpecificScanRegistration = consciousnessRevealComponent.IsSpecificScanRegistration;
		IsManifestVisible = consciousnessRevealComponent.IsManifestVisible;
		_ownedManifestStateTagId = consciousnessRevealComponent._ownedManifestStateTagId;
		_inRangeStateTagId = consciousnessRevealComponent._inRangeStateTagId;
		_outOfRangeStateTagId = consciousnessRevealComponent._outOfRangeStateTagId;
		if (consciousnessRevealComponent._presentation == null)
		{
			_presentation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)_presentation), "_presentation"))
		{
			return false;
		}
		_initialStateRestored = consciousnessRevealComponent._initialStateRestored;
		return true;
	}
}
