using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public class DragActorPlayComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private DragActorPlayComponent? CompConfig;

	private Dictionary<string, IDragActorPlayConfig>? ActorKeyToConfig;

	private SceneItemReferenceComponent? RefComp;

	private readonly Dictionary<string, ISequenceProgressController> SeqControllers = new Dictionary<string, ISequenceProgressController>();

	private readonly Dictionary<string, IKuroSplineConstrainedDrag> RegisteredDrags = new Dictionary<string, IKuroSplineConstrainedDrag>();

	private readonly Dictionary<int, IEffectVisibilityRecord> EffectVisibilityRecords = new Dictionary<int, IEffectVisibilityRecord>();

	private GeneralContext? CachedEntityContext;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CreatureDataComponent),
		typeof(SceneItemReferenceComponent)
	};

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object? param = args.GetP1<CreateEntityData>().GetParam<DragActorPlayComponent>();
		DragActorPlayComponent compConfig = (DragActorPlayComponent)((param is DragActorPlayComponent) ? param : null);
		CompConfig = compConfig;
		if (CompConfig == null)
		{
			return false;
		}
		ActorKeyToConfig = new Dictionary<string, IDragActorPlayConfig>();
		foreach (IDragActorPlayConfig config in CompConfig.Configs)
		{
			string[] array = config.DraggableActor.PathName.Split('.');
			if (array.Length < 3)
			{
				Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[DragActorPlayComponent] OnInitData: Invalid DraggableActor PathName", new ReadOnlySpan<(string, object)>(("PathName", (object)config.DraggableActor.PathName)));
				continue;
			}
			string key = array[1] + "." + array[2];
			ActorKeyToConfig[key] = config;
		}
		List<string> list = new List<string>();
		foreach (IDragActorPlayConfig config2 in CompConfig.Configs)
		{
			list.Add(config2.DraggableActorEffectDa);
		}
		SplineConstrainedDragController.Instance.PreloadSelectionMaterials(CreatureDataComp.GetPbDataId(), list);
		return true;
	}

	protected override bool OnInit()
	{
		RefComp = ((EntityComponent)this).Entity.GetComponent<SceneItemReferenceComponent>();
		if (RefComp == null)
		{
			return false;
		}
		foreach (IDragActorPlayConfig config in CompConfig.Configs)
		{
			RefComp.RegisterCustomRefActor(config.DraggableActor);
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroActorSubsystem.StaticClass()));
		UKuroActorSubsystem val = (UKuroActorSubsystem)(object)((subsystem is UKuroActorSubsystem) ? subsystem : null);
		if (RefComp != null)
		{
			RefComp.AddOnRefActorReadyCallback(OnRefActorReady);
		}
		foreach (IDragActorPlayConfig config in CompConfig.Configs)
		{
			string[] array = config.DraggableActor.PathName.Split('.');
			if (array.Length >= 3)
			{
				string text = array[1] + "." + array[2];
				AActor val2 = ((val != null) ? val.GetActor(FNameUtil.GetDynamicFName(text) ?? FNameUtil.NONE) : null);
				if (val2 != null)
				{
					RegisterKuroSplineConstrainedDrag(text, val2, config);
				}
			}
		}
		InstallEffectVisibilityProviders();
		return true;
	}

	protected override bool OnClear()
	{
		if (RefComp != null)
		{
			RefComp.RemoveOnRefActorReadyCallback(OnRefActorReady);
		}
		RefComp = null;
		UninstallEffectVisibilityProviders();
		string key;
		foreach (KeyValuePair<string, IKuroSplineConstrainedDrag> registeredDrag in RegisteredDrags)
		{
			registeredDrag.Deconstruct(out key, out var value);
			IKuroSplineConstrainedDrag drag = value;
			SplineConstrainedDragController.Instance.OnDraggableUnregistered(drag);
		}
		RegisteredDrags.Clear();
		foreach (KeyValuePair<string, ISequenceProgressController> seqController in SeqControllers)
		{
			seqController.Deconstruct(out key, out var value2);
			value2.Destroy();
		}
		SeqControllers.Clear();
		if (CreatureDataComp != null)
		{
			SplineConstrainedDragController.Instance.ReleaseSelectionMaterialsByHolder(CreatureDataComp.GetPbDataId());
		}
		CachedEntityContext = null;
		return true;
	}

	private void InstallEffectVisibilityProviders()
	{
		if (CompConfig == null)
		{
			return;
		}
		foreach (IDragActorPlayConfig config in CompConfig.Configs)
		{
			int targetPbDataId = config.EffectSplineEntityId.GetValueOrDefault();
			if (targetPbDataId <= 0 || EffectVisibilityRecords.ContainsKey(targetPbDataId))
			{
				continue;
			}
			string[] array = config.DraggableActor.PathName.Split('.');
			string ownerActorKey = ((array.Length >= 3) ? (array[1] + "." + array[2]) : null);
			DragPlayEffectVisibilityProvider provider = new DragPlayEffectVisibilityProvider(config.Condition, GetEntityContext, ownerActorKey);
			IEffectVisibilityRecord record = new EffectVisibilityRecord
			{
				Provider = provider
			};
			EffectVisibilityRecords[targetPbDataId] = record;
			Action action = LevelGamePlayModel.Instance.RegisterPendingGuidePathHandler(targetPbDataId, (IGuidePathVisibilityHost host) =>
			{
				if (EffectVisibilityRecords.ContainsKey(targetPbDataId))
				{
					record.Attached = host;
					record.CancelPending = null;
					host.SetExternalVisibilityProvider(provider, EGuidePathProviderRemovedBehavior.RestoreDefault);
					provider.AttachTo(host);
				}
			});
			if (action != null)
			{
				record.CancelPending = action;
			}
		}
	}

	private void UninstallEffectVisibilityProviders()
	{
		foreach (var (_, effectVisibilityRecord2) in EffectVisibilityRecords)
		{
			if (effectVisibilityRecord2.CancelPending != null)
			{
				effectVisibilityRecord2.CancelPending();
				effectVisibilityRecord2.CancelPending = null;
			}
			if (effectVisibilityRecord2.Attached != null)
			{
				effectVisibilityRecord2.Attached.ClearExternalVisibilityProvider(effectVisibilityRecord2.Provider);
				effectVisibilityRecord2.Attached = null;
			}
			effectVisibilityRecord2.Provider.OnDetached();
		}
		EffectVisibilityRecords.Clear();
	}

	private GeneralContext? GetEntityContext()
	{
		if (CachedEntityContext == null)
		{
			CachedEntityContext = EntityContext.Create(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
		return CachedEntityContext;
	}

	private ISequenceProgressController? GetOrCreateSeqController(string actorKey, IDragActorPlayConfig config)
	{
		if (RefComp == null)
		{
			return null;
		}
		if (SeqControllers.TryGetValue(actorKey, out ISequenceProgressController value))
		{
			value.Destroy();
		}
		ISequenceProgressController sequenceProgressController = RefComp.CreateSequenceProgressController(config.Sequence);
		if (sequenceProgressController == null)
		{
			return null;
		}
		SeqControllers[actorKey] = sequenceProgressController;
		return sequenceProgressController;
	}

	private void OnRefActorReady(string actorKey, AActor actor)
	{
		IDragActorPlayConfig value = null;
		ActorKeyToConfig?.TryGetValue(actorKey, out value);
		if (value == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PathName", actorKey);
			buffer[1] = ("ActorKeyToConfig", ActorKeyToConfig);
			instance.Error((ELogModule)109, (ELogAuthor)73, "[DragActorPlayComponent] OnRefActorReady: Invalid DraggableActor PathName", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			RegisterKuroSplineConstrainedDrag(actorKey, actor, value);
		}
	}

	private void RegisterKuroSplineConstrainedDrag(string actorKey, AActor actor, IDragActorPlayConfig config)
	{
		int pbDataId = CreatureDataComp.GetPbDataId();
		long creatureDataId = CreatureDataComp.GetCreatureDataId();
		USplineComponent constraintSpline = GameSplineModel.Instance.LoadAndGetSplineComponent(config.SplineEntityId, pbDataId);
		TsKuroSplineConstrainedDragImpl tsKuroSplineConstrainedDragImpl = KuroSplineConstrainedDragFactory.Create(new KuroSplineConstrainedDragParam
		{
			ActorKey = actorKey,
			ConstraintSpline = constraintSpline,
			Actor = actor,
			SequenceProgressController = GetOrCreateSeqController(actorKey, config),
			KeyPoints = config.KeyPoints,
			CreatureDataId = creatureDataId,
			MaxPlaySpeed = config.MaxPlaySpeed,
			Stiffness = config.Stiffness,
			Damping = config.Damping,
			DraggableActorEffectDa = config.DraggableActorEffectDa,
			Condition = config.Condition,
			IgnoreRotation = config.IgnoreRotation,
			AkEvent = ((!string.IsNullOrEmpty(config.DragAkEvent)) ? AudioSystem.Instance.parseAudioEventPath(config.DragAkEvent) : null),
			DragHintType = config.DragHintType
		});
		IKuroSplineConstrainedDrag valueOrDefault = RegisteredDrags.GetValueOrDefault(actorKey);
		if (valueOrDefault != null)
		{
			SplineConstrainedDragController.Instance.OnDraggableUnregistered(valueOrDefault);
		}
		RegisteredDrags[actorKey] = tsKuroSplineConstrainedDragImpl;
		SplineConstrainedDragController.Instance.OnDraggableRegistered(tsKuroSplineConstrainedDragImpl);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		DragActorPlayComponent dragActorPlayComponent = (DragActorPlayComponent)(object)componentTemplate;
		if (dragActorPlayComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (dragActorPlayComponent.CompConfig == null)
		{
			CompConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CompConfig), "CompConfig"))
		{
			return false;
		}
		if (dragActorPlayComponent.ActorKeyToConfig == null)
		{
			ActorKeyToConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorKeyToConfig), "ActorKeyToConfig"))
		{
			return false;
		}
		if (dragActorPlayComponent.RefComp == null)
		{
			RefComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefComp), "RefComp"))
		{
			return false;
		}
		if (dragActorPlayComponent.SeqControllers != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SeqControllers), "SeqControllers"))
		{
			return false;
		}
		if (dragActorPlayComponent.RegisteredDrags != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RegisteredDrags), "RegisteredDrags"))
		{
			return false;
		}
		if (dragActorPlayComponent.EffectVisibilityRecords != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EffectVisibilityRecords), "EffectVisibilityRecords"))
		{
			return false;
		}
		if (dragActorPlayComponent.CachedEntityContext == null)
		{
			CachedEntityContext = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedEntityContext), "CachedEntityContext"))
		{
			return false;
		}
		return true;
	}
}
