using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Aki.Protocol.Summon;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityComponentPb : IMessage<EntityComponentPb>, IMessage, IEquatable<EntityComponentPb>, IDeepCloneable<EntityComponentPb>, IBufferMessage
{
	public enum ComponentOneofCase
	{
		None = 0,
		AttributeComponent = 1,
		TagComponent = 2,
		TriggerComponent = 3,
		SummonerComponent = 4,
		PartComponent = 5,
		VisionSkillComponent = 6,
		AnimationStateComponent = 7,
		BlackboardParamComponent = 8,
		SysBuffComponent = 10,
		ClientDataComponent = 11,
		MonsterWeaponComponentPb = 12,
		MonsterAiComponentPb = 13,
		FightBuffComponent = 15,
		NearbyTrackingComponentPb = 16,
		DropComponentPb = 17,
		MonsterCaptureComponent = 18,
		LogicStateComponentPb = 19,
		AdviceComponentPb = 20,
		LiftComponentPb = 21,
		InteractComponent = 22,
		EquipComponent = 23,
		BeControlledComponentPb = 24,
		ConcomitantsComponentPb = 25,
		TimelineTrackComponentPb = 26,
		SummonsComponentPb = 27,
		EntityFsmComponentPb = 28,
		BoardPb = 29,
		PlacementItemPb = 30,
		StateTagComponentPb = 31,
		MonsterGachaDataPb = 32,
		FanComponentPb = 33,
		NpcPb = 34,
		BubbleComponent = 35,
		PatrolComponent = 36,
		RangeComponent = 37,
		PassiveSkillComponentPb = 38,
		SkillComponentPb = 39,
		DynamicAttachComponentPb = 40,
		VarComponentPb = 41,
		PlayerFollowerSelfComponentPb = 42,
		SceneItemLifeCycleComponentPb = 43,
		EntityBulletComponentPb = 44,
		BuffProducerComponentPb = 45,
		BuffConsumerComponentPb = 46,
		SceneItemComponentPb = 47,
		ShieldComponentPb = 48,
		NpcPerformComponentPb = 49,
		DependenceComponentPb = 50,
		RenjuDataPb = 51,
		AiRoleComponentPb = 52,
		PlayerFollowersComponentPb = 53,
		SceneItemAttributeComponentPb = 54,
		PullingFoundationComponentPb = 55,
		BatchBulletCastComponentPb = 56,
		RoleWeaponSkinComponent = 57,
		CombineEntityInfoPb = 58,
		SceneItemAiComponentPb = 59,
		AnimalCollectComponentPb = 60,
		VehiclePassengerComponentPb = 61,
		HookLockPointComponentPb = 62,
		HackingComponentPb = 63,
		HackTargetComponentPb = 64,
		GravityFlipComponentPb = 65,
		EntityMoveSplineComponentPb = 66,
		EntityRewardItemPb = 67,
		TemplateEntitySpawnerComponentPb = 68,
		GridObjectComponentPb = 69,
		SimpleCombatComponentPb = 70,
		TrapDefenseComponentPb = 71,
		HoldHandComponentPb = 72,
		ListenerComponentPb = 73,
		ActivityComponentPb = 74,
		CalabashSkinComponentPb = 75,
		HonamiStoryDropItemComponentPb = 76,
		HonamiStoryEnhanceLevelComponentPb = 77,
		MoveToPointComponentPb = 78,
		RbBlockComponentPb = 79,
		SpiritGearComponentPb = 80,
		VehiclePb = 81,
		RbFloorComponentPb = 82,
		RbItemComponentPb = 83,
		RoadNetworkComponentPb = 84,
		FollowEntityComponentPb = 85,
		MotorOutlookComponentPb = 86,
		MotorDaCtxComponentPb = 87,
		ExhibitionComponentPb = 88,
		FurnitureComponentPb = 89,
		OrnamentComponentPb = 90,
		FlowerPollutionComponentPb = 91,
		DollGrabMachineComponentPb = 92,
		DollGrabShowcaseComponentPb = 93,
		GpuEntityComponentPb = 94,
		RoverRoguePortalComponentPb = 95,
		ElementalHolderComponentPb = 97,
		SkillAvatarComponentPb = 98,
		EntityFoundationComponentPb = 99,
		ContactShareBlackboardPb = 100,
		SquadPropComponentPb = 101,
		MechaComponentPb = 102,
		ConnectorComponentPb = 103,
		ExploreSkillInteractGroupComponentPb = 104,
		EntityDecorationComponentPb = 105
	}

	private static readonly MessageParser<EntityComponentPb> _parser = new MessageParser<EntityComponentPb>((Func<EntityComponentPb>)(() => new EntityComponentPb()));

	private UnknownFieldSet _unknownFields;

	public const int AttributeComponentFieldNumber = 1;

	public const int TagComponentFieldNumber = 2;

	public const int TriggerComponentFieldNumber = 3;

	public const int SummonerComponentFieldNumber = 4;

	public const int PartComponentFieldNumber = 5;

	public const int VisionSkillComponentFieldNumber = 6;

	public const int AnimationStateComponentFieldNumber = 7;

	public const int BlackboardParamComponentFieldNumber = 8;

	public const int SysBuffComponentFieldNumber = 10;

	public const int ClientDataComponentFieldNumber = 11;

	public const int MonsterWeaponComponentPbFieldNumber = 12;

	public const int MonsterAiComponentPbFieldNumber = 13;

	public const int FightBuffComponentFieldNumber = 15;

	public const int NearbyTrackingComponentPbFieldNumber = 16;

	public const int DropComponentPbFieldNumber = 17;

	public const int MonsterCaptureComponentFieldNumber = 18;

	public const int LogicStateComponentPbFieldNumber = 19;

	public const int AdviceComponentPbFieldNumber = 20;

	public const int LiftComponentPbFieldNumber = 21;

	public const int InteractComponentFieldNumber = 22;

	public const int EquipComponentFieldNumber = 23;

	public const int BeControlledComponentPbFieldNumber = 24;

	public const int ConcomitantsComponentPbFieldNumber = 25;

	public const int TimelineTrackComponentPbFieldNumber = 26;

	public const int SummonsComponentPbFieldNumber = 27;

	public const int EntityFsmComponentPbFieldNumber = 28;

	public const int BoardPbFieldNumber = 29;

	public const int PlacementItemPbFieldNumber = 30;

	public const int StateTagComponentPbFieldNumber = 31;

	public const int MonsterGachaDataPbFieldNumber = 32;

	public const int FanComponentPbFieldNumber = 33;

	public const int NpcPbFieldNumber = 34;

	public const int BubbleComponentFieldNumber = 35;

	public const int PatrolComponentFieldNumber = 36;

	public const int RangeComponentFieldNumber = 37;

	public const int PassiveSkillComponentPbFieldNumber = 38;

	public const int SkillComponentPbFieldNumber = 39;

	public const int DynamicAttachComponentPbFieldNumber = 40;

	public const int VarComponentPbFieldNumber = 41;

	public const int PlayerFollowerSelfComponentPbFieldNumber = 42;

	public const int SceneItemLifeCycleComponentPbFieldNumber = 43;

	public const int EntityBulletComponentPbFieldNumber = 44;

	public const int BuffProducerComponentPbFieldNumber = 45;

	public const int BuffConsumerComponentPbFieldNumber = 46;

	public const int SceneItemComponentPbFieldNumber = 47;

	public const int ShieldComponentPbFieldNumber = 48;

	public const int NpcPerformComponentPbFieldNumber = 49;

	public const int DependenceComponentPbFieldNumber = 50;

	public const int RenjuDataPbFieldNumber = 51;

	public const int AiRoleComponentPbFieldNumber = 52;

	public const int PlayerFollowersComponentPbFieldNumber = 53;

	public const int SceneItemAttributeComponentPbFieldNumber = 54;

	public const int PullingFoundationComponentPbFieldNumber = 55;

	public const int BatchBulletCastComponentPbFieldNumber = 56;

	public const int RoleWeaponSkinComponentFieldNumber = 57;

	public const int CombineEntityInfoPbFieldNumber = 58;

	public const int SceneItemAiComponentPbFieldNumber = 59;

	public const int AnimalCollectComponentPbFieldNumber = 60;

	public const int VehiclePassengerComponentPbFieldNumber = 61;

	public const int HookLockPointComponentPbFieldNumber = 62;

	public const int HackingComponentPbFieldNumber = 63;

	public const int HackTargetComponentPbFieldNumber = 64;

	public const int GravityFlipComponentPbFieldNumber = 65;

	public const int EntityMoveSplineComponentPbFieldNumber = 66;

	public const int EntityRewardItemPbFieldNumber = 67;

	public const int TemplateEntitySpawnerComponentPbFieldNumber = 68;

	public const int GridObjectComponentPbFieldNumber = 69;

	public const int SimpleCombatComponentPbFieldNumber = 70;

	public const int TrapDefenseComponentPbFieldNumber = 71;

	public const int HoldHandComponentPbFieldNumber = 72;

	public const int ListenerComponentPbFieldNumber = 73;

	public const int ActivityComponentPbFieldNumber = 74;

	public const int CalabashSkinComponentPbFieldNumber = 75;

	public const int HonamiStoryDropItemComponentPbFieldNumber = 76;

	public const int HonamiStoryEnhanceLevelComponentPbFieldNumber = 77;

	public const int MoveToPointComponentPbFieldNumber = 78;

	public const int RbBlockComponentPbFieldNumber = 79;

	public const int SpiritGearComponentPbFieldNumber = 80;

	public const int VehiclePbFieldNumber = 81;

	public const int RbFloorComponentPbFieldNumber = 82;

	public const int RbItemComponentPbFieldNumber = 83;

	public const int RoadNetworkComponentPbFieldNumber = 84;

	public const int FollowEntityComponentPbFieldNumber = 85;

	public const int MotorOutlookComponentPbFieldNumber = 86;

	public const int MotorDaCtxComponentPbFieldNumber = 87;

	public const int ExhibitionComponentPbFieldNumber = 88;

	public const int FurnitureComponentPbFieldNumber = 89;

	public const int OrnamentComponentPbFieldNumber = 90;

	public const int FlowerPollutionComponentPbFieldNumber = 91;

	public const int DollGrabMachineComponentPbFieldNumber = 92;

	public const int DollGrabShowcaseComponentPbFieldNumber = 93;

	public const int GpuEntityComponentPbFieldNumber = 94;

	public const int RoverRoguePortalComponentPbFieldNumber = 95;

	public const int ElementalHolderComponentPbFieldNumber = 97;

	public const int SkillAvatarComponentPbFieldNumber = 98;

	public const int EntityFoundationComponentPbFieldNumber = 99;

	public const int ContactShareBlackboardPbFieldNumber = 100;

	public const int SquadPropComponentPbFieldNumber = 101;

	public const int MechaComponentPbFieldNumber = 102;

	public const int ConnectorComponentPbFieldNumber = 103;

	public const int ExploreSkillInteractGroupComponentPbFieldNumber = 104;

	public const int EntityDecorationComponentPbFieldNumber = 105;

	private object component_;

	private ComponentOneofCase componentCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EntityComponentPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeComponentPb AttributeComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.AttributeComponent)
			{
				return null;
			}
			return (AttributeComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.AttributeComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TagComponentPb TagComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.TagComponent)
			{
				return null;
			}
			return (TagComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.TagComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TriggerComponentPb TriggerComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.TriggerComponent)
			{
				return null;
			}
			return (TriggerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.TriggerComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonerComponentPb SummonerComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SummonerComponent)
			{
				return null;
			}
			return (SummonerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SummonerComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentPb PartComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PartComponent)
			{
				return null;
			}
			return (PartComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PartComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisionSkillComponentPb VisionSkillComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.VisionSkillComponent)
			{
				return null;
			}
			return (VisionSkillComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.VisionSkillComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateComponentPb AnimationStateComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.AnimationStateComponent)
			{
				return null;
			}
			return (AnimationStateComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.AnimationStateComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackboardParamComponentPb BlackboardParamComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BlackboardParamComponent)
			{
				return null;
			}
			return (BlackboardParamComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BlackboardParamComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SysBuffComponentPb SysBuffComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SysBuffComponent)
			{
				return null;
			}
			return (SysBuffComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SysBuffComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientDataComponentPb ClientDataComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ClientDataComponent)
			{
				return null;
			}
			return (ClientDataComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ClientDataComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterWeaponComponentPb MonsterWeaponComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MonsterWeaponComponentPb)
			{
				return null;
			}
			return (MonsterWeaponComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MonsterWeaponComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAiComponentPb MonsterAiComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MonsterAiComponentPb)
			{
				return null;
			}
			return (MonsterAiComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MonsterAiComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffComponentPb FightBuffComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.FightBuffComponent)
			{
				return null;
			}
			return (FightBuffComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.FightBuffComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NearbyTrackingComponentPb NearbyTrackingComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.NearbyTrackingComponentPb)
			{
				return null;
			}
			return (NearbyTrackingComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.NearbyTrackingComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropComponentPb DropComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.DropComponentPb)
			{
				return null;
			}
			return (DropComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.DropComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCaptureComponentPb MonsterCaptureComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MonsterCaptureComponent)
			{
				return null;
			}
			return (MonsterCaptureComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MonsterCaptureComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateComponentPb LogicStateComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.LogicStateComponentPb)
			{
				return null;
			}
			return (LogicStateComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.LogicStateComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceComponentPb AdviceComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.AdviceComponentPb)
			{
				return null;
			}
			return (AdviceComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.AdviceComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftComponentPb LiftComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.LiftComponentPb)
			{
				return null;
			}
			return (LiftComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.LiftComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InteractComponentPb InteractComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.InteractComponent)
			{
				return null;
			}
			return (InteractComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.InteractComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipComponentPb EquipComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EquipComponent)
			{
				return null;
			}
			return (EquipComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EquipComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledComponentPb BeControlledComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BeControlledComponentPb)
			{
				return null;
			}
			return (BeControlledComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BeControlledComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcomitantsComponentPb ConcomitantsComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ConcomitantsComponentPb)
			{
				return null;
			}
			return (ConcomitantsComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ConcomitantsComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTrackComponentPb TimelineTrackComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.TimelineTrackComponentPb)
			{
				return null;
			}
			return (TimelineTrackComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.TimelineTrackComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonsComponentPb SummonsComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SummonsComponentPb)
			{
				return null;
			}
			return (SummonsComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SummonsComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFsmComponentPb EntityFsmComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EntityFsmComponentPb)
			{
				return null;
			}
			return (EntityFsmComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EntityFsmComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardPb BoardPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BoardPb)
			{
				return null;
			}
			return (BoardPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BoardPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlacementItemPb PlacementItemPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PlacementItemPb)
			{
				return null;
			}
			return (PlacementItemPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PlacementItemPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StateTagComponentPb StateTagComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.StateTagComponentPb)
			{
				return null;
			}
			return (StateTagComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.StateTagComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterGachaDataPb MonsterGachaDataPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MonsterGachaDataPb)
			{
				return null;
			}
			return (MonsterGachaDataPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MonsterGachaDataPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FanComponentPb FanComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.FanComponentPb)
			{
				return null;
			}
			return (FanComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.FanComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPb NpcPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.NpcPb)
			{
				return null;
			}
			return (NpcPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.NpcPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BubbleComponentPb BubbleComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BubbleComponent)
			{
				return null;
			}
			return (BubbleComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BubbleComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatrolComponentPb PatrolComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PatrolComponent)
			{
				return null;
			}
			return (PatrolComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PatrolComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RangeComponentPb RangeComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RangeComponent)
			{
				return null;
			}
			return (RangeComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RangeComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PassiveSkillComponentPb PassiveSkillComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PassiveSkillComponentPb)
			{
				return null;
			}
			return (PassiveSkillComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PassiveSkillComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillComponentPb SkillComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SkillComponentPb)
			{
				return null;
			}
			return (SkillComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SkillComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicAttachComponentPb DynamicAttachComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.DynamicAttachComponentPb)
			{
				return null;
			}
			return (DynamicAttachComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.DynamicAttachComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarComponentPb VarComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.VarComponentPb)
			{
				return null;
			}
			return (VarComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.VarComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFollowerSelfComponentPb PlayerFollowerSelfComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PlayerFollowerSelfComponentPb)
			{
				return null;
			}
			return (PlayerFollowerSelfComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PlayerFollowerSelfComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemLifeCycleComponentPb SceneItemLifeCycleComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SceneItemLifeCycleComponentPb)
			{
				return null;
			}
			return (SceneItemLifeCycleComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SceneItemLifeCycleComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBulletComponentPb EntityBulletComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EntityBulletComponentPb)
			{
				return null;
			}
			return (EntityBulletComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EntityBulletComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffProducerComponentPb BuffProducerComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BuffProducerComponentPb)
			{
				return null;
			}
			return (BuffProducerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BuffProducerComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffConsumerComponentPb BuffConsumerComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BuffConsumerComponentPb)
			{
				return null;
			}
			return (BuffConsumerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BuffConsumerComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemComponentPb SceneItemComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SceneItemComponentPb)
			{
				return null;
			}
			return (SceneItemComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SceneItemComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldComponentPb ShieldComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ShieldComponentPb)
			{
				return null;
			}
			return (ShieldComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ShieldComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPerformComponentPb NpcPerformComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.NpcPerformComponentPb)
			{
				return null;
			}
			return (NpcPerformComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.NpcPerformComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DependenceComponentPb DependenceComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.DependenceComponentPb)
			{
				return null;
			}
			return (DependenceComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.DependenceComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenjuDataPb RenjuDataPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RenjuDataPb)
			{
				return null;
			}
			return (RenjuDataPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RenjuDataPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AiRoleComponentPb AiRoleComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.AiRoleComponentPb)
			{
				return null;
			}
			return (AiRoleComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.AiRoleComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFollowersComponentPb PlayerFollowersComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PlayerFollowersComponentPb)
			{
				return null;
			}
			return (PlayerFollowersComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PlayerFollowersComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAttributeComponentPb SceneItemAttributeComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SceneItemAttributeComponentPb)
			{
				return null;
			}
			return (SceneItemAttributeComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SceneItemAttributeComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PullingFoundationComponentPb PullingFoundationComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.PullingFoundationComponentPb)
			{
				return null;
			}
			return (PullingFoundationComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.PullingFoundationComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchBulletCastComponentPb BatchBulletCastComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.BatchBulletCastComponentPb)
			{
				return null;
			}
			return (BatchBulletCastComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.BatchBulletCastComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleWeaponSkinComponentPb RoleWeaponSkinComponent
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RoleWeaponSkinComponent)
			{
				return null;
			}
			return (RoleWeaponSkinComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RoleWeaponSkinComponent : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombineEntityInfoPb CombineEntityInfoPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.CombineEntityInfoPb)
			{
				return null;
			}
			return (CombineEntityInfoPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.CombineEntityInfoPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemAiComponentPb SceneItemAiComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SceneItemAiComponentPb)
			{
				return null;
			}
			return (SceneItemAiComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SceneItemAiComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimalCollectComponentPb AnimalCollectComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.AnimalCollectComponentPb)
			{
				return null;
			}
			return (AnimalCollectComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.AnimalCollectComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehiclePassengerComponentPb VehiclePassengerComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.VehiclePassengerComponentPb)
			{
				return null;
			}
			return (VehiclePassengerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.VehiclePassengerComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockPointComponentPb HookLockPointComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.HookLockPointComponentPb)
			{
				return null;
			}
			return (HookLockPointComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.HookLockPointComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HackingComponentPb HackingComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.HackingComponentPb)
			{
				return null;
			}
			return (HackingComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.HackingComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HackTargetComponentPb HackTargetComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.HackTargetComponentPb)
			{
				return null;
			}
			return (HackTargetComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.HackTargetComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipComponentPb GravityFlipComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.GravityFlipComponentPb)
			{
				return null;
			}
			return (GravityFlipComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.GravityFlipComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMoveSplineComponentPb EntityMoveSplineComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EntityMoveSplineComponentPb)
			{
				return null;
			}
			return (EntityMoveSplineComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EntityMoveSplineComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityRewardItemPb EntityRewardItemPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EntityRewardItemPb)
			{
				return null;
			}
			return (EntityRewardItemPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EntityRewardItemPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemplateEntitySpawnerComponentPb TemplateEntitySpawnerComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.TemplateEntitySpawnerComponentPb)
			{
				return null;
			}
			return (TemplateEntitySpawnerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.TemplateEntitySpawnerComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GridObjectComponentPb GridObjectComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.GridObjectComponentPb)
			{
				return null;
			}
			return (GridObjectComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.GridObjectComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleCombatComponentPb SimpleCombatComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SimpleCombatComponentPb)
			{
				return null;
			}
			return (SimpleCombatComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SimpleCombatComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseComponentPb TrapDefenseComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.TrapDefenseComponentPb)
			{
				return null;
			}
			return (TrapDefenseComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.TrapDefenseComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HoldHandComponentPb HoldHandComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.HoldHandComponentPb)
			{
				return null;
			}
			return (HoldHandComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.HoldHandComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemEventListenerComponentPb ListenerComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ListenerComponentPb)
			{
				return null;
			}
			return (SceneItemEventListenerComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ListenerComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityComponentPb ActivityComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ActivityComponentPb)
			{
				return null;
			}
			return (ActivityComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ActivityComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashSkinComponentPb CalabashSkinComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.CalabashSkinComponentPb)
			{
				return null;
			}
			return (CalabashSkinComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.CalabashSkinComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDropItemComponentPb HonamiStoryDropItemComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.HonamiStoryDropItemComponentPb)
			{
				return null;
			}
			return (HonamiStoryDropItemComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.HonamiStoryDropItemComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEnhanceLevelComponentPb HonamiStoryEnhanceLevelComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb)
			{
				return null;
			}
			return (HonamiStoryEnhanceLevelComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveToPointComponentPb MoveToPointComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MoveToPointComponentPb)
			{
				return null;
			}
			return (MoveToPointComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MoveToPointComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockComponentPb RbBlockComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RbBlockComponentPb)
			{
				return null;
			}
			return (RbBlockComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RbBlockComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritGearComponentPb SpiritGearComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SpiritGearComponentPb)
			{
				return null;
			}
			return (SunSpiritGearComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SpiritGearComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehiclePb VehiclePb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.VehiclePb)
			{
				return null;
			}
			return (VehiclePb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.VehiclePb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbFloorComponentPb RbFloorComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RbFloorComponentPb)
			{
				return null;
			}
			return (RbFloorComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RbFloorComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbItemComponentPb RbItemComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RbItemComponentPb)
			{
				return null;
			}
			return (RbItemComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RbItemComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkComponentPb RoadNetworkComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RoadNetworkComponentPb)
			{
				return null;
			}
			return (RoadNetworkComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RoadNetworkComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowEntityComponentPb FollowEntityComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.FollowEntityComponentPb)
			{
				return null;
			}
			return (FollowEntityComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.FollowEntityComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb MotorOutlookComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MotorOutlookComponentPb)
			{
				return null;
			}
			return (MotorOutlookEquippedPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MotorOutlookComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorDaCtxComponentPb MotorDaCtxComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MotorDaCtxComponentPb)
			{
				return null;
			}
			return (MotorDaCtxComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MotorDaCtxComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExhibitionComponentPb ExhibitionComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ExhibitionComponentPb)
			{
				return null;
			}
			return (ExhibitionComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ExhibitionComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureComponentPb FurnitureComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.FurnitureComponentPb)
			{
				return null;
			}
			return (FurnitureComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.FurnitureComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentComponentPb OrnamentComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.OrnamentComponentPb)
			{
				return null;
			}
			return (OrnamentComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.OrnamentComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowerPollutionComponentPb FlowerPollutionComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.FlowerPollutionComponentPb)
			{
				return null;
			}
			return (FlowerPollutionComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.FlowerPollutionComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabMachineComponentPb DollGrabMachineComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.DollGrabMachineComponentPb)
			{
				return null;
			}
			return (DollGrabMachineComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.DollGrabMachineComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabShowcaseComponentPb DollGrabShowcaseComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.DollGrabShowcaseComponentPb)
			{
				return null;
			}
			return (DollGrabShowcaseComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.DollGrabShowcaseComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuEntityComponentPb GpuEntityComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.GpuEntityComponentPb)
			{
				return null;
			}
			return (GpuEntityComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.GpuEntityComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRoguePortalComponentPb RoverRoguePortalComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.RoverRoguePortalComponentPb)
			{
				return null;
			}
			return (RoverRoguePortalComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.RoverRoguePortalComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElementalHolderComponentPb ElementalHolderComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ElementalHolderComponentPb)
			{
				return null;
			}
			return (ElementalHolderComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ElementalHolderComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillAvatarComponentPb SkillAvatarComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SkillAvatarComponentPb)
			{
				return null;
			}
			return (SkillAvatarComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SkillAvatarComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFoundationComponentPb EntityFoundationComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EntityFoundationComponentPb)
			{
				return null;
			}
			return (EntityFoundationComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EntityFoundationComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ContactShareBlackboardPb ContactShareBlackboardPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ContactShareBlackboardPb)
			{
				return null;
			}
			return (ContactShareBlackboardPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ContactShareBlackboardPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SquadPropComponentPb SquadPropComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.SquadPropComponentPb)
			{
				return null;
			}
			return (SquadPropComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.SquadPropComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaComponentPb MechaComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.MechaComponentPb)
			{
				return null;
			}
			return (MechaComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.MechaComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectorComponentPb ConnectorComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ConnectorComponentPb)
			{
				return null;
			}
			return (ConnectorComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ConnectorComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreSkillInteractGroupComponentPb ExploreSkillInteractGroupComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.ExploreSkillInteractGroupComponentPb)
			{
				return null;
			}
			return (ExploreSkillInteractGroupComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.ExploreSkillInteractGroupComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityDecorationComponentPb EntityDecorationComponentPb
	{
		get
		{
			if (componentCase_ != ComponentOneofCase.EntityDecorationComponentPb)
			{
				return null;
			}
			return (EntityDecorationComponentPb)component_;
		}
		set
		{
			component_ = value;
			componentCase_ = ((value != null) ? ComponentOneofCase.EntityDecorationComponentPb : ComponentOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ComponentOneofCase ComponentCase => componentCase_;

	public static EntityComponentPb Create()
	{
		return new EntityComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityComponentPb(EntityComponentPb other)
		: this()
	{
		switch (other.ComponentCase)
		{
		case ComponentOneofCase.AttributeComponent:
			AttributeComponent = other.AttributeComponent.Clone();
			break;
		case ComponentOneofCase.TagComponent:
			TagComponent = other.TagComponent.Clone();
			break;
		case ComponentOneofCase.TriggerComponent:
			TriggerComponent = other.TriggerComponent.Clone();
			break;
		case ComponentOneofCase.SummonerComponent:
			SummonerComponent = other.SummonerComponent.Clone();
			break;
		case ComponentOneofCase.PartComponent:
			PartComponent = other.PartComponent.Clone();
			break;
		case ComponentOneofCase.VisionSkillComponent:
			VisionSkillComponent = other.VisionSkillComponent.Clone();
			break;
		case ComponentOneofCase.AnimationStateComponent:
			AnimationStateComponent = other.AnimationStateComponent.Clone();
			break;
		case ComponentOneofCase.BlackboardParamComponent:
			BlackboardParamComponent = other.BlackboardParamComponent.Clone();
			break;
		case ComponentOneofCase.SysBuffComponent:
			SysBuffComponent = other.SysBuffComponent.Clone();
			break;
		case ComponentOneofCase.ClientDataComponent:
			ClientDataComponent = other.ClientDataComponent.Clone();
			break;
		case ComponentOneofCase.MonsterWeaponComponentPb:
			MonsterWeaponComponentPb = other.MonsterWeaponComponentPb.Clone();
			break;
		case ComponentOneofCase.MonsterAiComponentPb:
			MonsterAiComponentPb = other.MonsterAiComponentPb.Clone();
			break;
		case ComponentOneofCase.FightBuffComponent:
			FightBuffComponent = other.FightBuffComponent.Clone();
			break;
		case ComponentOneofCase.NearbyTrackingComponentPb:
			NearbyTrackingComponentPb = other.NearbyTrackingComponentPb.Clone();
			break;
		case ComponentOneofCase.DropComponentPb:
			DropComponentPb = other.DropComponentPb.Clone();
			break;
		case ComponentOneofCase.MonsterCaptureComponent:
			MonsterCaptureComponent = other.MonsterCaptureComponent.Clone();
			break;
		case ComponentOneofCase.LogicStateComponentPb:
			LogicStateComponentPb = other.LogicStateComponentPb.Clone();
			break;
		case ComponentOneofCase.AdviceComponentPb:
			AdviceComponentPb = other.AdviceComponentPb.Clone();
			break;
		case ComponentOneofCase.LiftComponentPb:
			LiftComponentPb = other.LiftComponentPb.Clone();
			break;
		case ComponentOneofCase.InteractComponent:
			InteractComponent = other.InteractComponent.Clone();
			break;
		case ComponentOneofCase.EquipComponent:
			EquipComponent = other.EquipComponent.Clone();
			break;
		case ComponentOneofCase.BeControlledComponentPb:
			BeControlledComponentPb = other.BeControlledComponentPb.Clone();
			break;
		case ComponentOneofCase.ConcomitantsComponentPb:
			ConcomitantsComponentPb = other.ConcomitantsComponentPb.Clone();
			break;
		case ComponentOneofCase.TimelineTrackComponentPb:
			TimelineTrackComponentPb = other.TimelineTrackComponentPb.Clone();
			break;
		case ComponentOneofCase.SummonsComponentPb:
			SummonsComponentPb = other.SummonsComponentPb.Clone();
			break;
		case ComponentOneofCase.EntityFsmComponentPb:
			EntityFsmComponentPb = other.EntityFsmComponentPb.Clone();
			break;
		case ComponentOneofCase.BoardPb:
			BoardPb = other.BoardPb.Clone();
			break;
		case ComponentOneofCase.PlacementItemPb:
			PlacementItemPb = other.PlacementItemPb.Clone();
			break;
		case ComponentOneofCase.StateTagComponentPb:
			StateTagComponentPb = other.StateTagComponentPb.Clone();
			break;
		case ComponentOneofCase.MonsterGachaDataPb:
			MonsterGachaDataPb = other.MonsterGachaDataPb.Clone();
			break;
		case ComponentOneofCase.FanComponentPb:
			FanComponentPb = other.FanComponentPb.Clone();
			break;
		case ComponentOneofCase.NpcPb:
			NpcPb = other.NpcPb.Clone();
			break;
		case ComponentOneofCase.BubbleComponent:
			BubbleComponent = other.BubbleComponent.Clone();
			break;
		case ComponentOneofCase.PatrolComponent:
			PatrolComponent = other.PatrolComponent.Clone();
			break;
		case ComponentOneofCase.RangeComponent:
			RangeComponent = other.RangeComponent.Clone();
			break;
		case ComponentOneofCase.PassiveSkillComponentPb:
			PassiveSkillComponentPb = other.PassiveSkillComponentPb.Clone();
			break;
		case ComponentOneofCase.SkillComponentPb:
			SkillComponentPb = other.SkillComponentPb.Clone();
			break;
		case ComponentOneofCase.DynamicAttachComponentPb:
			DynamicAttachComponentPb = other.DynamicAttachComponentPb.Clone();
			break;
		case ComponentOneofCase.VarComponentPb:
			VarComponentPb = other.VarComponentPb.Clone();
			break;
		case ComponentOneofCase.PlayerFollowerSelfComponentPb:
			PlayerFollowerSelfComponentPb = other.PlayerFollowerSelfComponentPb.Clone();
			break;
		case ComponentOneofCase.SceneItemLifeCycleComponentPb:
			SceneItemLifeCycleComponentPb = other.SceneItemLifeCycleComponentPb.Clone();
			break;
		case ComponentOneofCase.EntityBulletComponentPb:
			EntityBulletComponentPb = other.EntityBulletComponentPb.Clone();
			break;
		case ComponentOneofCase.BuffProducerComponentPb:
			BuffProducerComponentPb = other.BuffProducerComponentPb.Clone();
			break;
		case ComponentOneofCase.BuffConsumerComponentPb:
			BuffConsumerComponentPb = other.BuffConsumerComponentPb.Clone();
			break;
		case ComponentOneofCase.SceneItemComponentPb:
			SceneItemComponentPb = other.SceneItemComponentPb.Clone();
			break;
		case ComponentOneofCase.ShieldComponentPb:
			ShieldComponentPb = other.ShieldComponentPb.Clone();
			break;
		case ComponentOneofCase.NpcPerformComponentPb:
			NpcPerformComponentPb = other.NpcPerformComponentPb.Clone();
			break;
		case ComponentOneofCase.DependenceComponentPb:
			DependenceComponentPb = other.DependenceComponentPb.Clone();
			break;
		case ComponentOneofCase.RenjuDataPb:
			RenjuDataPb = other.RenjuDataPb.Clone();
			break;
		case ComponentOneofCase.AiRoleComponentPb:
			AiRoleComponentPb = other.AiRoleComponentPb.Clone();
			break;
		case ComponentOneofCase.PlayerFollowersComponentPb:
			PlayerFollowersComponentPb = other.PlayerFollowersComponentPb.Clone();
			break;
		case ComponentOneofCase.SceneItemAttributeComponentPb:
			SceneItemAttributeComponentPb = other.SceneItemAttributeComponentPb.Clone();
			break;
		case ComponentOneofCase.PullingFoundationComponentPb:
			PullingFoundationComponentPb = other.PullingFoundationComponentPb.Clone();
			break;
		case ComponentOneofCase.BatchBulletCastComponentPb:
			BatchBulletCastComponentPb = other.BatchBulletCastComponentPb.Clone();
			break;
		case ComponentOneofCase.RoleWeaponSkinComponent:
			RoleWeaponSkinComponent = other.RoleWeaponSkinComponent.Clone();
			break;
		case ComponentOneofCase.CombineEntityInfoPb:
			CombineEntityInfoPb = other.CombineEntityInfoPb.Clone();
			break;
		case ComponentOneofCase.SceneItemAiComponentPb:
			SceneItemAiComponentPb = other.SceneItemAiComponentPb.Clone();
			break;
		case ComponentOneofCase.AnimalCollectComponentPb:
			AnimalCollectComponentPb = other.AnimalCollectComponentPb.Clone();
			break;
		case ComponentOneofCase.VehiclePassengerComponentPb:
			VehiclePassengerComponentPb = other.VehiclePassengerComponentPb.Clone();
			break;
		case ComponentOneofCase.HookLockPointComponentPb:
			HookLockPointComponentPb = other.HookLockPointComponentPb.Clone();
			break;
		case ComponentOneofCase.HackingComponentPb:
			HackingComponentPb = other.HackingComponentPb.Clone();
			break;
		case ComponentOneofCase.HackTargetComponentPb:
			HackTargetComponentPb = other.HackTargetComponentPb.Clone();
			break;
		case ComponentOneofCase.GravityFlipComponentPb:
			GravityFlipComponentPb = other.GravityFlipComponentPb.Clone();
			break;
		case ComponentOneofCase.EntityMoveSplineComponentPb:
			EntityMoveSplineComponentPb = other.EntityMoveSplineComponentPb.Clone();
			break;
		case ComponentOneofCase.EntityRewardItemPb:
			EntityRewardItemPb = other.EntityRewardItemPb.Clone();
			break;
		case ComponentOneofCase.TemplateEntitySpawnerComponentPb:
			TemplateEntitySpawnerComponentPb = other.TemplateEntitySpawnerComponentPb.Clone();
			break;
		case ComponentOneofCase.GridObjectComponentPb:
			GridObjectComponentPb = other.GridObjectComponentPb.Clone();
			break;
		case ComponentOneofCase.SimpleCombatComponentPb:
			SimpleCombatComponentPb = other.SimpleCombatComponentPb.Clone();
			break;
		case ComponentOneofCase.TrapDefenseComponentPb:
			TrapDefenseComponentPb = other.TrapDefenseComponentPb.Clone();
			break;
		case ComponentOneofCase.HoldHandComponentPb:
			HoldHandComponentPb = other.HoldHandComponentPb.Clone();
			break;
		case ComponentOneofCase.ListenerComponentPb:
			ListenerComponentPb = other.ListenerComponentPb.Clone();
			break;
		case ComponentOneofCase.ActivityComponentPb:
			ActivityComponentPb = other.ActivityComponentPb.Clone();
			break;
		case ComponentOneofCase.CalabashSkinComponentPb:
			CalabashSkinComponentPb = other.CalabashSkinComponentPb.Clone();
			break;
		case ComponentOneofCase.HonamiStoryDropItemComponentPb:
			HonamiStoryDropItemComponentPb = other.HonamiStoryDropItemComponentPb.Clone();
			break;
		case ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb:
			HonamiStoryEnhanceLevelComponentPb = other.HonamiStoryEnhanceLevelComponentPb.Clone();
			break;
		case ComponentOneofCase.MoveToPointComponentPb:
			MoveToPointComponentPb = other.MoveToPointComponentPb.Clone();
			break;
		case ComponentOneofCase.RbBlockComponentPb:
			RbBlockComponentPb = other.RbBlockComponentPb.Clone();
			break;
		case ComponentOneofCase.SpiritGearComponentPb:
			SpiritGearComponentPb = other.SpiritGearComponentPb.Clone();
			break;
		case ComponentOneofCase.VehiclePb:
			VehiclePb = other.VehiclePb.Clone();
			break;
		case ComponentOneofCase.RbFloorComponentPb:
			RbFloorComponentPb = other.RbFloorComponentPb.Clone();
			break;
		case ComponentOneofCase.RbItemComponentPb:
			RbItemComponentPb = other.RbItemComponentPb.Clone();
			break;
		case ComponentOneofCase.RoadNetworkComponentPb:
			RoadNetworkComponentPb = other.RoadNetworkComponentPb.Clone();
			break;
		case ComponentOneofCase.FollowEntityComponentPb:
			FollowEntityComponentPb = other.FollowEntityComponentPb.Clone();
			break;
		case ComponentOneofCase.MotorOutlookComponentPb:
			MotorOutlookComponentPb = other.MotorOutlookComponentPb.Clone();
			break;
		case ComponentOneofCase.MotorDaCtxComponentPb:
			MotorDaCtxComponentPb = other.MotorDaCtxComponentPb.Clone();
			break;
		case ComponentOneofCase.ExhibitionComponentPb:
			ExhibitionComponentPb = other.ExhibitionComponentPb.Clone();
			break;
		case ComponentOneofCase.FurnitureComponentPb:
			FurnitureComponentPb = other.FurnitureComponentPb.Clone();
			break;
		case ComponentOneofCase.OrnamentComponentPb:
			OrnamentComponentPb = other.OrnamentComponentPb.Clone();
			break;
		case ComponentOneofCase.FlowerPollutionComponentPb:
			FlowerPollutionComponentPb = other.FlowerPollutionComponentPb.Clone();
			break;
		case ComponentOneofCase.DollGrabMachineComponentPb:
			DollGrabMachineComponentPb = other.DollGrabMachineComponentPb.Clone();
			break;
		case ComponentOneofCase.DollGrabShowcaseComponentPb:
			DollGrabShowcaseComponentPb = other.DollGrabShowcaseComponentPb.Clone();
			break;
		case ComponentOneofCase.GpuEntityComponentPb:
			GpuEntityComponentPb = other.GpuEntityComponentPb.Clone();
			break;
		case ComponentOneofCase.RoverRoguePortalComponentPb:
			RoverRoguePortalComponentPb = other.RoverRoguePortalComponentPb.Clone();
			break;
		case ComponentOneofCase.ElementalHolderComponentPb:
			ElementalHolderComponentPb = other.ElementalHolderComponentPb.Clone();
			break;
		case ComponentOneofCase.SkillAvatarComponentPb:
			SkillAvatarComponentPb = other.SkillAvatarComponentPb.Clone();
			break;
		case ComponentOneofCase.EntityFoundationComponentPb:
			EntityFoundationComponentPb = other.EntityFoundationComponentPb.Clone();
			break;
		case ComponentOneofCase.ContactShareBlackboardPb:
			ContactShareBlackboardPb = other.ContactShareBlackboardPb.Clone();
			break;
		case ComponentOneofCase.SquadPropComponentPb:
			SquadPropComponentPb = other.SquadPropComponentPb.Clone();
			break;
		case ComponentOneofCase.MechaComponentPb:
			MechaComponentPb = other.MechaComponentPb.Clone();
			break;
		case ComponentOneofCase.ConnectorComponentPb:
			ConnectorComponentPb = other.ConnectorComponentPb.Clone();
			break;
		case ComponentOneofCase.ExploreSkillInteractGroupComponentPb:
			ExploreSkillInteractGroupComponentPb = other.ExploreSkillInteractGroupComponentPb.Clone();
			break;
		case ComponentOneofCase.EntityDecorationComponentPb:
			EntityDecorationComponentPb = other.EntityDecorationComponentPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityComponentPb Clone()
	{
		return new EntityComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearComponent()
	{
		componentCase_ = ComponentOneofCase.None;
		component_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AttributeComponent, other.AttributeComponent))
		{
			return false;
		}
		if (!object.Equals(TagComponent, other.TagComponent))
		{
			return false;
		}
		if (!object.Equals(TriggerComponent, other.TriggerComponent))
		{
			return false;
		}
		if (!object.Equals(SummonerComponent, other.SummonerComponent))
		{
			return false;
		}
		if (!object.Equals(PartComponent, other.PartComponent))
		{
			return false;
		}
		if (!object.Equals(VisionSkillComponent, other.VisionSkillComponent))
		{
			return false;
		}
		if (!object.Equals(AnimationStateComponent, other.AnimationStateComponent))
		{
			return false;
		}
		if (!object.Equals(BlackboardParamComponent, other.BlackboardParamComponent))
		{
			return false;
		}
		if (!object.Equals(SysBuffComponent, other.SysBuffComponent))
		{
			return false;
		}
		if (!object.Equals(ClientDataComponent, other.ClientDataComponent))
		{
			return false;
		}
		if (!object.Equals(MonsterWeaponComponentPb, other.MonsterWeaponComponentPb))
		{
			return false;
		}
		if (!object.Equals(MonsterAiComponentPb, other.MonsterAiComponentPb))
		{
			return false;
		}
		if (!object.Equals(FightBuffComponent, other.FightBuffComponent))
		{
			return false;
		}
		if (!object.Equals(NearbyTrackingComponentPb, other.NearbyTrackingComponentPb))
		{
			return false;
		}
		if (!object.Equals(DropComponentPb, other.DropComponentPb))
		{
			return false;
		}
		if (!object.Equals(MonsterCaptureComponent, other.MonsterCaptureComponent))
		{
			return false;
		}
		if (!object.Equals(LogicStateComponentPb, other.LogicStateComponentPb))
		{
			return false;
		}
		if (!object.Equals(AdviceComponentPb, other.AdviceComponentPb))
		{
			return false;
		}
		if (!object.Equals(LiftComponentPb, other.LiftComponentPb))
		{
			return false;
		}
		if (!object.Equals(InteractComponent, other.InteractComponent))
		{
			return false;
		}
		if (!object.Equals(EquipComponent, other.EquipComponent))
		{
			return false;
		}
		if (!object.Equals(BeControlledComponentPb, other.BeControlledComponentPb))
		{
			return false;
		}
		if (!object.Equals(ConcomitantsComponentPb, other.ConcomitantsComponentPb))
		{
			return false;
		}
		if (!object.Equals(TimelineTrackComponentPb, other.TimelineTrackComponentPb))
		{
			return false;
		}
		if (!object.Equals(SummonsComponentPb, other.SummonsComponentPb))
		{
			return false;
		}
		if (!object.Equals(EntityFsmComponentPb, other.EntityFsmComponentPb))
		{
			return false;
		}
		if (!object.Equals(BoardPb, other.BoardPb))
		{
			return false;
		}
		if (!object.Equals(PlacementItemPb, other.PlacementItemPb))
		{
			return false;
		}
		if (!object.Equals(StateTagComponentPb, other.StateTagComponentPb))
		{
			return false;
		}
		if (!object.Equals(MonsterGachaDataPb, other.MonsterGachaDataPb))
		{
			return false;
		}
		if (!object.Equals(FanComponentPb, other.FanComponentPb))
		{
			return false;
		}
		if (!object.Equals(NpcPb, other.NpcPb))
		{
			return false;
		}
		if (!object.Equals(BubbleComponent, other.BubbleComponent))
		{
			return false;
		}
		if (!object.Equals(PatrolComponent, other.PatrolComponent))
		{
			return false;
		}
		if (!object.Equals(RangeComponent, other.RangeComponent))
		{
			return false;
		}
		if (!object.Equals(PassiveSkillComponentPb, other.PassiveSkillComponentPb))
		{
			return false;
		}
		if (!object.Equals(SkillComponentPb, other.SkillComponentPb))
		{
			return false;
		}
		if (!object.Equals(DynamicAttachComponentPb, other.DynamicAttachComponentPb))
		{
			return false;
		}
		if (!object.Equals(VarComponentPb, other.VarComponentPb))
		{
			return false;
		}
		if (!object.Equals(PlayerFollowerSelfComponentPb, other.PlayerFollowerSelfComponentPb))
		{
			return false;
		}
		if (!object.Equals(SceneItemLifeCycleComponentPb, other.SceneItemLifeCycleComponentPb))
		{
			return false;
		}
		if (!object.Equals(EntityBulletComponentPb, other.EntityBulletComponentPb))
		{
			return false;
		}
		if (!object.Equals(BuffProducerComponentPb, other.BuffProducerComponentPb))
		{
			return false;
		}
		if (!object.Equals(BuffConsumerComponentPb, other.BuffConsumerComponentPb))
		{
			return false;
		}
		if (!object.Equals(SceneItemComponentPb, other.SceneItemComponentPb))
		{
			return false;
		}
		if (!object.Equals(ShieldComponentPb, other.ShieldComponentPb))
		{
			return false;
		}
		if (!object.Equals(NpcPerformComponentPb, other.NpcPerformComponentPb))
		{
			return false;
		}
		if (!object.Equals(DependenceComponentPb, other.DependenceComponentPb))
		{
			return false;
		}
		if (!object.Equals(RenjuDataPb, other.RenjuDataPb))
		{
			return false;
		}
		if (!object.Equals(AiRoleComponentPb, other.AiRoleComponentPb))
		{
			return false;
		}
		if (!object.Equals(PlayerFollowersComponentPb, other.PlayerFollowersComponentPb))
		{
			return false;
		}
		if (!object.Equals(SceneItemAttributeComponentPb, other.SceneItemAttributeComponentPb))
		{
			return false;
		}
		if (!object.Equals(PullingFoundationComponentPb, other.PullingFoundationComponentPb))
		{
			return false;
		}
		if (!object.Equals(BatchBulletCastComponentPb, other.BatchBulletCastComponentPb))
		{
			return false;
		}
		if (!object.Equals(RoleWeaponSkinComponent, other.RoleWeaponSkinComponent))
		{
			return false;
		}
		if (!object.Equals(CombineEntityInfoPb, other.CombineEntityInfoPb))
		{
			return false;
		}
		if (!object.Equals(SceneItemAiComponentPb, other.SceneItemAiComponentPb))
		{
			return false;
		}
		if (!object.Equals(AnimalCollectComponentPb, other.AnimalCollectComponentPb))
		{
			return false;
		}
		if (!object.Equals(VehiclePassengerComponentPb, other.VehiclePassengerComponentPb))
		{
			return false;
		}
		if (!object.Equals(HookLockPointComponentPb, other.HookLockPointComponentPb))
		{
			return false;
		}
		if (!object.Equals(HackingComponentPb, other.HackingComponentPb))
		{
			return false;
		}
		if (!object.Equals(HackTargetComponentPb, other.HackTargetComponentPb))
		{
			return false;
		}
		if (!object.Equals(GravityFlipComponentPb, other.GravityFlipComponentPb))
		{
			return false;
		}
		if (!object.Equals(EntityMoveSplineComponentPb, other.EntityMoveSplineComponentPb))
		{
			return false;
		}
		if (!object.Equals(EntityRewardItemPb, other.EntityRewardItemPb))
		{
			return false;
		}
		if (!object.Equals(TemplateEntitySpawnerComponentPb, other.TemplateEntitySpawnerComponentPb))
		{
			return false;
		}
		if (!object.Equals(GridObjectComponentPb, other.GridObjectComponentPb))
		{
			return false;
		}
		if (!object.Equals(SimpleCombatComponentPb, other.SimpleCombatComponentPb))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseComponentPb, other.TrapDefenseComponentPb))
		{
			return false;
		}
		if (!object.Equals(HoldHandComponentPb, other.HoldHandComponentPb))
		{
			return false;
		}
		if (!object.Equals(ListenerComponentPb, other.ListenerComponentPb))
		{
			return false;
		}
		if (!object.Equals(ActivityComponentPb, other.ActivityComponentPb))
		{
			return false;
		}
		if (!object.Equals(CalabashSkinComponentPb, other.CalabashSkinComponentPb))
		{
			return false;
		}
		if (!object.Equals(HonamiStoryDropItemComponentPb, other.HonamiStoryDropItemComponentPb))
		{
			return false;
		}
		if (!object.Equals(HonamiStoryEnhanceLevelComponentPb, other.HonamiStoryEnhanceLevelComponentPb))
		{
			return false;
		}
		if (!object.Equals(MoveToPointComponentPb, other.MoveToPointComponentPb))
		{
			return false;
		}
		if (!object.Equals(RbBlockComponentPb, other.RbBlockComponentPb))
		{
			return false;
		}
		if (!object.Equals(SpiritGearComponentPb, other.SpiritGearComponentPb))
		{
			return false;
		}
		if (!object.Equals(VehiclePb, other.VehiclePb))
		{
			return false;
		}
		if (!object.Equals(RbFloorComponentPb, other.RbFloorComponentPb))
		{
			return false;
		}
		if (!object.Equals(RbItemComponentPb, other.RbItemComponentPb))
		{
			return false;
		}
		if (!object.Equals(RoadNetworkComponentPb, other.RoadNetworkComponentPb))
		{
			return false;
		}
		if (!object.Equals(FollowEntityComponentPb, other.FollowEntityComponentPb))
		{
			return false;
		}
		if (!object.Equals(MotorOutlookComponentPb, other.MotorOutlookComponentPb))
		{
			return false;
		}
		if (!object.Equals(MotorDaCtxComponentPb, other.MotorDaCtxComponentPb))
		{
			return false;
		}
		if (!object.Equals(ExhibitionComponentPb, other.ExhibitionComponentPb))
		{
			return false;
		}
		if (!object.Equals(FurnitureComponentPb, other.FurnitureComponentPb))
		{
			return false;
		}
		if (!object.Equals(OrnamentComponentPb, other.OrnamentComponentPb))
		{
			return false;
		}
		if (!object.Equals(FlowerPollutionComponentPb, other.FlowerPollutionComponentPb))
		{
			return false;
		}
		if (!object.Equals(DollGrabMachineComponentPb, other.DollGrabMachineComponentPb))
		{
			return false;
		}
		if (!object.Equals(DollGrabShowcaseComponentPb, other.DollGrabShowcaseComponentPb))
		{
			return false;
		}
		if (!object.Equals(GpuEntityComponentPb, other.GpuEntityComponentPb))
		{
			return false;
		}
		if (!object.Equals(RoverRoguePortalComponentPb, other.RoverRoguePortalComponentPb))
		{
			return false;
		}
		if (!object.Equals(ElementalHolderComponentPb, other.ElementalHolderComponentPb))
		{
			return false;
		}
		if (!object.Equals(SkillAvatarComponentPb, other.SkillAvatarComponentPb))
		{
			return false;
		}
		if (!object.Equals(EntityFoundationComponentPb, other.EntityFoundationComponentPb))
		{
			return false;
		}
		if (!object.Equals(ContactShareBlackboardPb, other.ContactShareBlackboardPb))
		{
			return false;
		}
		if (!object.Equals(SquadPropComponentPb, other.SquadPropComponentPb))
		{
			return false;
		}
		if (!object.Equals(MechaComponentPb, other.MechaComponentPb))
		{
			return false;
		}
		if (!object.Equals(ConnectorComponentPb, other.ConnectorComponentPb))
		{
			return false;
		}
		if (!object.Equals(ExploreSkillInteractGroupComponentPb, other.ExploreSkillInteractGroupComponentPb))
		{
			return false;
		}
		if (!object.Equals(EntityDecorationComponentPb, other.EntityDecorationComponentPb))
		{
			return false;
		}
		if (ComponentCase != other.ComponentCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (componentCase_ == ComponentOneofCase.AttributeComponent)
		{
			num ^= AttributeComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.TagComponent)
		{
			num ^= TagComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.TriggerComponent)
		{
			num ^= TriggerComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SummonerComponent)
		{
			num ^= SummonerComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PartComponent)
		{
			num ^= PartComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.VisionSkillComponent)
		{
			num ^= VisionSkillComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.AnimationStateComponent)
		{
			num ^= AnimationStateComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BlackboardParamComponent)
		{
			num ^= BlackboardParamComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SysBuffComponent)
		{
			num ^= SysBuffComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ClientDataComponent)
		{
			num ^= ClientDataComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MonsterWeaponComponentPb)
		{
			num ^= MonsterWeaponComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MonsterAiComponentPb)
		{
			num ^= MonsterAiComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.FightBuffComponent)
		{
			num ^= FightBuffComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.NearbyTrackingComponentPb)
		{
			num ^= NearbyTrackingComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.DropComponentPb)
		{
			num ^= DropComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MonsterCaptureComponent)
		{
			num ^= MonsterCaptureComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.LogicStateComponentPb)
		{
			num ^= LogicStateComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.AdviceComponentPb)
		{
			num ^= AdviceComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.LiftComponentPb)
		{
			num ^= LiftComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.InteractComponent)
		{
			num ^= InteractComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EquipComponent)
		{
			num ^= EquipComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BeControlledComponentPb)
		{
			num ^= BeControlledComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ConcomitantsComponentPb)
		{
			num ^= ConcomitantsComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.TimelineTrackComponentPb)
		{
			num ^= TimelineTrackComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SummonsComponentPb)
		{
			num ^= SummonsComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EntityFsmComponentPb)
		{
			num ^= EntityFsmComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BoardPb)
		{
			num ^= BoardPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PlacementItemPb)
		{
			num ^= PlacementItemPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.StateTagComponentPb)
		{
			num ^= StateTagComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MonsterGachaDataPb)
		{
			num ^= MonsterGachaDataPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.FanComponentPb)
		{
			num ^= FanComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.NpcPb)
		{
			num ^= NpcPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BubbleComponent)
		{
			num ^= BubbleComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PatrolComponent)
		{
			num ^= PatrolComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RangeComponent)
		{
			num ^= RangeComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PassiveSkillComponentPb)
		{
			num ^= PassiveSkillComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SkillComponentPb)
		{
			num ^= SkillComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.DynamicAttachComponentPb)
		{
			num ^= DynamicAttachComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.VarComponentPb)
		{
			num ^= VarComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PlayerFollowerSelfComponentPb)
		{
			num ^= PlayerFollowerSelfComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SceneItemLifeCycleComponentPb)
		{
			num ^= SceneItemLifeCycleComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EntityBulletComponentPb)
		{
			num ^= EntityBulletComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BuffProducerComponentPb)
		{
			num ^= BuffProducerComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BuffConsumerComponentPb)
		{
			num ^= BuffConsumerComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SceneItemComponentPb)
		{
			num ^= SceneItemComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ShieldComponentPb)
		{
			num ^= ShieldComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.NpcPerformComponentPb)
		{
			num ^= NpcPerformComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.DependenceComponentPb)
		{
			num ^= DependenceComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RenjuDataPb)
		{
			num ^= RenjuDataPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.AiRoleComponentPb)
		{
			num ^= AiRoleComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PlayerFollowersComponentPb)
		{
			num ^= PlayerFollowersComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SceneItemAttributeComponentPb)
		{
			num ^= SceneItemAttributeComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.PullingFoundationComponentPb)
		{
			num ^= PullingFoundationComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.BatchBulletCastComponentPb)
		{
			num ^= BatchBulletCastComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RoleWeaponSkinComponent)
		{
			num ^= RoleWeaponSkinComponent.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.CombineEntityInfoPb)
		{
			num ^= CombineEntityInfoPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SceneItemAiComponentPb)
		{
			num ^= SceneItemAiComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.AnimalCollectComponentPb)
		{
			num ^= AnimalCollectComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.VehiclePassengerComponentPb)
		{
			num ^= VehiclePassengerComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.HookLockPointComponentPb)
		{
			num ^= HookLockPointComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.HackingComponentPb)
		{
			num ^= HackingComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.HackTargetComponentPb)
		{
			num ^= HackTargetComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.GravityFlipComponentPb)
		{
			num ^= GravityFlipComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EntityMoveSplineComponentPb)
		{
			num ^= EntityMoveSplineComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EntityRewardItemPb)
		{
			num ^= EntityRewardItemPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.TemplateEntitySpawnerComponentPb)
		{
			num ^= TemplateEntitySpawnerComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.GridObjectComponentPb)
		{
			num ^= GridObjectComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SimpleCombatComponentPb)
		{
			num ^= SimpleCombatComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.TrapDefenseComponentPb)
		{
			num ^= TrapDefenseComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.HoldHandComponentPb)
		{
			num ^= HoldHandComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ListenerComponentPb)
		{
			num ^= ListenerComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ActivityComponentPb)
		{
			num ^= ActivityComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.CalabashSkinComponentPb)
		{
			num ^= CalabashSkinComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.HonamiStoryDropItemComponentPb)
		{
			num ^= HonamiStoryDropItemComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb)
		{
			num ^= HonamiStoryEnhanceLevelComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MoveToPointComponentPb)
		{
			num ^= MoveToPointComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RbBlockComponentPb)
		{
			num ^= RbBlockComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SpiritGearComponentPb)
		{
			num ^= SpiritGearComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.VehiclePb)
		{
			num ^= VehiclePb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RbFloorComponentPb)
		{
			num ^= RbFloorComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RbItemComponentPb)
		{
			num ^= RbItemComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RoadNetworkComponentPb)
		{
			num ^= RoadNetworkComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.FollowEntityComponentPb)
		{
			num ^= FollowEntityComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MotorOutlookComponentPb)
		{
			num ^= MotorOutlookComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MotorDaCtxComponentPb)
		{
			num ^= MotorDaCtxComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ExhibitionComponentPb)
		{
			num ^= ExhibitionComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.FurnitureComponentPb)
		{
			num ^= FurnitureComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.OrnamentComponentPb)
		{
			num ^= OrnamentComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.FlowerPollutionComponentPb)
		{
			num ^= FlowerPollutionComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.DollGrabMachineComponentPb)
		{
			num ^= DollGrabMachineComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.DollGrabShowcaseComponentPb)
		{
			num ^= DollGrabShowcaseComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.GpuEntityComponentPb)
		{
			num ^= GpuEntityComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.RoverRoguePortalComponentPb)
		{
			num ^= RoverRoguePortalComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ElementalHolderComponentPb)
		{
			num ^= ElementalHolderComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SkillAvatarComponentPb)
		{
			num ^= SkillAvatarComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EntityFoundationComponentPb)
		{
			num ^= EntityFoundationComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ContactShareBlackboardPb)
		{
			num ^= ContactShareBlackboardPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.SquadPropComponentPb)
		{
			num ^= SquadPropComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.MechaComponentPb)
		{
			num ^= MechaComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ConnectorComponentPb)
		{
			num ^= ConnectorComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.ExploreSkillInteractGroupComponentPb)
		{
			num ^= ExploreSkillInteractGroupComponentPb.GetHashCode();
		}
		if (componentCase_ == ComponentOneofCase.EntityDecorationComponentPb)
		{
			num ^= EntityDecorationComponentPb.GetHashCode();
		}
		num ^= (int)componentCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (componentCase_ == ComponentOneofCase.AttributeComponent)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)AttributeComponent);
		}
		if (componentCase_ == ComponentOneofCase.TagComponent)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TagComponent);
		}
		if (componentCase_ == ComponentOneofCase.TriggerComponent)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TriggerComponent);
		}
		if (componentCase_ == ComponentOneofCase.SummonerComponent)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)SummonerComponent);
		}
		if (componentCase_ == ComponentOneofCase.PartComponent)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PartComponent);
		}
		if (componentCase_ == ComponentOneofCase.VisionSkillComponent)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)VisionSkillComponent);
		}
		if (componentCase_ == ComponentOneofCase.AnimationStateComponent)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)AnimationStateComponent);
		}
		if (componentCase_ == ComponentOneofCase.BlackboardParamComponent)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)BlackboardParamComponent);
		}
		if (componentCase_ == ComponentOneofCase.SysBuffComponent)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)SysBuffComponent);
		}
		if (componentCase_ == ComponentOneofCase.ClientDataComponent)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ClientDataComponent);
		}
		if (componentCase_ == ComponentOneofCase.MonsterWeaponComponentPb)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)MonsterWeaponComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MonsterAiComponentPb)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)MonsterAiComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FightBuffComponent)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)FightBuffComponent);
		}
		if (componentCase_ == ComponentOneofCase.NearbyTrackingComponentPb)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)NearbyTrackingComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DropComponentPb)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)DropComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MonsterCaptureComponent)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)MonsterCaptureComponent);
		}
		if (componentCase_ == ComponentOneofCase.LogicStateComponentPb)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)LogicStateComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.AdviceComponentPb)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)AdviceComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.LiftComponentPb)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)LiftComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.InteractComponent)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)InteractComponent);
		}
		if (componentCase_ == ComponentOneofCase.EquipComponent)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)EquipComponent);
		}
		if (componentCase_ == ComponentOneofCase.BeControlledComponentPb)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)BeControlledComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ConcomitantsComponentPb)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)ConcomitantsComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.TimelineTrackComponentPb)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)TimelineTrackComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SummonsComponentPb)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)SummonsComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityFsmComponentPb)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)EntityFsmComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BoardPb)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)BoardPb);
		}
		if (componentCase_ == ComponentOneofCase.PlacementItemPb)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)PlacementItemPb);
		}
		if (componentCase_ == ComponentOneofCase.StateTagComponentPb)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)StateTagComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MonsterGachaDataPb)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)MonsterGachaDataPb);
		}
		if (componentCase_ == ComponentOneofCase.FanComponentPb)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)FanComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.NpcPb)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)NpcPb);
		}
		if (componentCase_ == ComponentOneofCase.BubbleComponent)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)BubbleComponent);
		}
		if (componentCase_ == ComponentOneofCase.PatrolComponent)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)PatrolComponent);
		}
		if (componentCase_ == ComponentOneofCase.RangeComponent)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)RangeComponent);
		}
		if (componentCase_ == ComponentOneofCase.PassiveSkillComponentPb)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)PassiveSkillComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SkillComponentPb)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)SkillComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DynamicAttachComponentPb)
		{
			output.WriteRawTag((byte)194, (byte)2);
			output.WriteMessage((IMessage)(object)DynamicAttachComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.VarComponentPb)
		{
			output.WriteRawTag((byte)202, (byte)2);
			output.WriteMessage((IMessage)(object)VarComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.PlayerFollowerSelfComponentPb)
		{
			output.WriteRawTag((byte)210, (byte)2);
			output.WriteMessage((IMessage)(object)PlayerFollowerSelfComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemLifeCycleComponentPb)
		{
			output.WriteRawTag((byte)218, (byte)2);
			output.WriteMessage((IMessage)(object)SceneItemLifeCycleComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityBulletComponentPb)
		{
			output.WriteRawTag((byte)226, (byte)2);
			output.WriteMessage((IMessage)(object)EntityBulletComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BuffProducerComponentPb)
		{
			output.WriteRawTag((byte)234, (byte)2);
			output.WriteMessage((IMessage)(object)BuffProducerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BuffConsumerComponentPb)
		{
			output.WriteRawTag((byte)242, (byte)2);
			output.WriteMessage((IMessage)(object)BuffConsumerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemComponentPb)
		{
			output.WriteRawTag((byte)250, (byte)2);
			output.WriteMessage((IMessage)(object)SceneItemComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ShieldComponentPb)
		{
			output.WriteRawTag((byte)130, (byte)3);
			output.WriteMessage((IMessage)(object)ShieldComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.NpcPerformComponentPb)
		{
			output.WriteRawTag((byte)138, (byte)3);
			output.WriteMessage((IMessage)(object)NpcPerformComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DependenceComponentPb)
		{
			output.WriteRawTag((byte)146, (byte)3);
			output.WriteMessage((IMessage)(object)DependenceComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RenjuDataPb)
		{
			output.WriteRawTag((byte)154, (byte)3);
			output.WriteMessage((IMessage)(object)RenjuDataPb);
		}
		if (componentCase_ == ComponentOneofCase.AiRoleComponentPb)
		{
			output.WriteRawTag((byte)162, (byte)3);
			output.WriteMessage((IMessage)(object)AiRoleComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.PlayerFollowersComponentPb)
		{
			output.WriteRawTag((byte)170, (byte)3);
			output.WriteMessage((IMessage)(object)PlayerFollowersComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemAttributeComponentPb)
		{
			output.WriteRawTag((byte)178, (byte)3);
			output.WriteMessage((IMessage)(object)SceneItemAttributeComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.PullingFoundationComponentPb)
		{
			output.WriteRawTag((byte)186, (byte)3);
			output.WriteMessage((IMessage)(object)PullingFoundationComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BatchBulletCastComponentPb)
		{
			output.WriteRawTag((byte)194, (byte)3);
			output.WriteMessage((IMessage)(object)BatchBulletCastComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RoleWeaponSkinComponent)
		{
			output.WriteRawTag((byte)202, (byte)3);
			output.WriteMessage((IMessage)(object)RoleWeaponSkinComponent);
		}
		if (componentCase_ == ComponentOneofCase.CombineEntityInfoPb)
		{
			output.WriteRawTag((byte)210, (byte)3);
			output.WriteMessage((IMessage)(object)CombineEntityInfoPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemAiComponentPb)
		{
			output.WriteRawTag((byte)218, (byte)3);
			output.WriteMessage((IMessage)(object)SceneItemAiComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.AnimalCollectComponentPb)
		{
			output.WriteRawTag((byte)226, (byte)3);
			output.WriteMessage((IMessage)(object)AnimalCollectComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.VehiclePassengerComponentPb)
		{
			output.WriteRawTag((byte)234, (byte)3);
			output.WriteMessage((IMessage)(object)VehiclePassengerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HookLockPointComponentPb)
		{
			output.WriteRawTag((byte)242, (byte)3);
			output.WriteMessage((IMessage)(object)HookLockPointComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HackingComponentPb)
		{
			output.WriteRawTag((byte)250, (byte)3);
			output.WriteMessage((IMessage)(object)HackingComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HackTargetComponentPb)
		{
			output.WriteRawTag((byte)130, (byte)4);
			output.WriteMessage((IMessage)(object)HackTargetComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.GravityFlipComponentPb)
		{
			output.WriteRawTag((byte)138, (byte)4);
			output.WriteMessage((IMessage)(object)GravityFlipComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityMoveSplineComponentPb)
		{
			output.WriteRawTag((byte)146, (byte)4);
			output.WriteMessage((IMessage)(object)EntityMoveSplineComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityRewardItemPb)
		{
			output.WriteRawTag((byte)154, (byte)4);
			output.WriteMessage((IMessage)(object)EntityRewardItemPb);
		}
		if (componentCase_ == ComponentOneofCase.TemplateEntitySpawnerComponentPb)
		{
			output.WriteRawTag((byte)162, (byte)4);
			output.WriteMessage((IMessage)(object)TemplateEntitySpawnerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.GridObjectComponentPb)
		{
			output.WriteRawTag((byte)170, (byte)4);
			output.WriteMessage((IMessage)(object)GridObjectComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SimpleCombatComponentPb)
		{
			output.WriteRawTag((byte)178, (byte)4);
			output.WriteMessage((IMessage)(object)SimpleCombatComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.TrapDefenseComponentPb)
		{
			output.WriteRawTag((byte)186, (byte)4);
			output.WriteMessage((IMessage)(object)TrapDefenseComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HoldHandComponentPb)
		{
			output.WriteRawTag((byte)194, (byte)4);
			output.WriteMessage((IMessage)(object)HoldHandComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ListenerComponentPb)
		{
			output.WriteRawTag((byte)202, (byte)4);
			output.WriteMessage((IMessage)(object)ListenerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ActivityComponentPb)
		{
			output.WriteRawTag((byte)210, (byte)4);
			output.WriteMessage((IMessage)(object)ActivityComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.CalabashSkinComponentPb)
		{
			output.WriteRawTag((byte)218, (byte)4);
			output.WriteMessage((IMessage)(object)CalabashSkinComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HonamiStoryDropItemComponentPb)
		{
			output.WriteRawTag((byte)226, (byte)4);
			output.WriteMessage((IMessage)(object)HonamiStoryDropItemComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb)
		{
			output.WriteRawTag((byte)234, (byte)4);
			output.WriteMessage((IMessage)(object)HonamiStoryEnhanceLevelComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MoveToPointComponentPb)
		{
			output.WriteRawTag((byte)242, (byte)4);
			output.WriteMessage((IMessage)(object)MoveToPointComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RbBlockComponentPb)
		{
			output.WriteRawTag((byte)250, (byte)4);
			output.WriteMessage((IMessage)(object)RbBlockComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SpiritGearComponentPb)
		{
			output.WriteRawTag((byte)130, (byte)5);
			output.WriteMessage((IMessage)(object)SpiritGearComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.VehiclePb)
		{
			output.WriteRawTag((byte)138, (byte)5);
			output.WriteMessage((IMessage)(object)VehiclePb);
		}
		if (componentCase_ == ComponentOneofCase.RbFloorComponentPb)
		{
			output.WriteRawTag((byte)146, (byte)5);
			output.WriteMessage((IMessage)(object)RbFloorComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RbItemComponentPb)
		{
			output.WriteRawTag((byte)154, (byte)5);
			output.WriteMessage((IMessage)(object)RbItemComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RoadNetworkComponentPb)
		{
			output.WriteRawTag((byte)162, (byte)5);
			output.WriteMessage((IMessage)(object)RoadNetworkComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FollowEntityComponentPb)
		{
			output.WriteRawTag((byte)170, (byte)5);
			output.WriteMessage((IMessage)(object)FollowEntityComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MotorOutlookComponentPb)
		{
			output.WriteRawTag((byte)178, (byte)5);
			output.WriteMessage((IMessage)(object)MotorOutlookComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MotorDaCtxComponentPb)
		{
			output.WriteRawTag((byte)186, (byte)5);
			output.WriteMessage((IMessage)(object)MotorDaCtxComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ExhibitionComponentPb)
		{
			output.WriteRawTag((byte)194, (byte)5);
			output.WriteMessage((IMessage)(object)ExhibitionComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FurnitureComponentPb)
		{
			output.WriteRawTag((byte)202, (byte)5);
			output.WriteMessage((IMessage)(object)FurnitureComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.OrnamentComponentPb)
		{
			output.WriteRawTag((byte)210, (byte)5);
			output.WriteMessage((IMessage)(object)OrnamentComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FlowerPollutionComponentPb)
		{
			output.WriteRawTag((byte)218, (byte)5);
			output.WriteMessage((IMessage)(object)FlowerPollutionComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DollGrabMachineComponentPb)
		{
			output.WriteRawTag((byte)226, (byte)5);
			output.WriteMessage((IMessage)(object)DollGrabMachineComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DollGrabShowcaseComponentPb)
		{
			output.WriteRawTag((byte)234, (byte)5);
			output.WriteMessage((IMessage)(object)DollGrabShowcaseComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.GpuEntityComponentPb)
		{
			output.WriteRawTag((byte)242, (byte)5);
			output.WriteMessage((IMessage)(object)GpuEntityComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RoverRoguePortalComponentPb)
		{
			output.WriteRawTag((byte)250, (byte)5);
			output.WriteMessage((IMessage)(object)RoverRoguePortalComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ElementalHolderComponentPb)
		{
			output.WriteRawTag((byte)138, (byte)6);
			output.WriteMessage((IMessage)(object)ElementalHolderComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SkillAvatarComponentPb)
		{
			output.WriteRawTag((byte)146, (byte)6);
			output.WriteMessage((IMessage)(object)SkillAvatarComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityFoundationComponentPb)
		{
			output.WriteRawTag((byte)154, (byte)6);
			output.WriteMessage((IMessage)(object)EntityFoundationComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ContactShareBlackboardPb)
		{
			output.WriteRawTag((byte)162, (byte)6);
			output.WriteMessage((IMessage)(object)ContactShareBlackboardPb);
		}
		if (componentCase_ == ComponentOneofCase.SquadPropComponentPb)
		{
			output.WriteRawTag((byte)170, (byte)6);
			output.WriteMessage((IMessage)(object)SquadPropComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MechaComponentPb)
		{
			output.WriteRawTag((byte)178, (byte)6);
			output.WriteMessage((IMessage)(object)MechaComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ConnectorComponentPb)
		{
			output.WriteRawTag((byte)186, (byte)6);
			output.WriteMessage((IMessage)(object)ConnectorComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ExploreSkillInteractGroupComponentPb)
		{
			output.WriteRawTag((byte)194, (byte)6);
			output.WriteMessage((IMessage)(object)ExploreSkillInteractGroupComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityDecorationComponentPb)
		{
			output.WriteRawTag((byte)202, (byte)6);
			output.WriteMessage((IMessage)(object)EntityDecorationComponentPb);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (componentCase_ == ComponentOneofCase.AttributeComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttributeComponent);
		}
		if (componentCase_ == ComponentOneofCase.TagComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TagComponent);
		}
		if (componentCase_ == ComponentOneofCase.TriggerComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TriggerComponent);
		}
		if (componentCase_ == ComponentOneofCase.SummonerComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SummonerComponent);
		}
		if (componentCase_ == ComponentOneofCase.PartComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartComponent);
		}
		if (componentCase_ == ComponentOneofCase.VisionSkillComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VisionSkillComponent);
		}
		if (componentCase_ == ComponentOneofCase.AnimationStateComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimationStateComponent);
		}
		if (componentCase_ == ComponentOneofCase.BlackboardParamComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BlackboardParamComponent);
		}
		if (componentCase_ == ComponentOneofCase.SysBuffComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SysBuffComponent);
		}
		if (componentCase_ == ComponentOneofCase.ClientDataComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClientDataComponent);
		}
		if (componentCase_ == ComponentOneofCase.MonsterWeaponComponentPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterWeaponComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MonsterAiComponentPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterAiComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FightBuffComponent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FightBuffComponent);
		}
		if (componentCase_ == ComponentOneofCase.NearbyTrackingComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NearbyTrackingComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DropComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DropComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MonsterCaptureComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterCaptureComponent);
		}
		if (componentCase_ == ComponentOneofCase.LogicStateComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LogicStateComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.AdviceComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AdviceComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.LiftComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LiftComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.InteractComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InteractComponent);
		}
		if (componentCase_ == ComponentOneofCase.EquipComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EquipComponent);
		}
		if (componentCase_ == ComponentOneofCase.BeControlledComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BeControlledComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ConcomitantsComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConcomitantsComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.TimelineTrackComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimelineTrackComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SummonsComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SummonsComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityFsmComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityFsmComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BoardPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoardPb);
		}
		if (componentCase_ == ComponentOneofCase.PlacementItemPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlacementItemPb);
		}
		if (componentCase_ == ComponentOneofCase.StateTagComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StateTagComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MonsterGachaDataPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterGachaDataPb);
		}
		if (componentCase_ == ComponentOneofCase.FanComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FanComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.NpcPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPb);
		}
		if (componentCase_ == ComponentOneofCase.BubbleComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BubbleComponent);
		}
		if (componentCase_ == ComponentOneofCase.PatrolComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PatrolComponent);
		}
		if (componentCase_ == ComponentOneofCase.RangeComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RangeComponent);
		}
		if (componentCase_ == ComponentOneofCase.PassiveSkillComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PassiveSkillComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SkillComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DynamicAttachComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DynamicAttachComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.VarComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VarComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.PlayerFollowerSelfComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerFollowerSelfComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemLifeCycleComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneItemLifeCycleComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityBulletComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityBulletComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BuffProducerComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffProducerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BuffConsumerComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffConsumerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneItemComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ShieldComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShieldComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.NpcPerformComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPerformComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DependenceComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DependenceComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RenjuDataPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RenjuDataPb);
		}
		if (componentCase_ == ComponentOneofCase.AiRoleComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AiRoleComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.PlayerFollowersComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerFollowersComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemAttributeComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneItemAttributeComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.PullingFoundationComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PullingFoundationComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.BatchBulletCastComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BatchBulletCastComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RoleWeaponSkinComponent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleWeaponSkinComponent);
		}
		if (componentCase_ == ComponentOneofCase.CombineEntityInfoPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombineEntityInfoPb);
		}
		if (componentCase_ == ComponentOneofCase.SceneItemAiComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneItemAiComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.AnimalCollectComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnimalCollectComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.VehiclePassengerComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VehiclePassengerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HookLockPointComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HookLockPointComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HackingComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HackingComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HackTargetComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HackTargetComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.GravityFlipComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GravityFlipComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityMoveSplineComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityMoveSplineComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityRewardItemPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityRewardItemPb);
		}
		if (componentCase_ == ComponentOneofCase.TemplateEntitySpawnerComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TemplateEntitySpawnerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.GridObjectComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GridObjectComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SimpleCombatComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SimpleCombatComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.TrapDefenseComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HoldHandComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HoldHandComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ListenerComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ListenerComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ActivityComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.CalabashSkinComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CalabashSkinComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HonamiStoryDropItemComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryDropItemComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryEnhanceLevelComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MoveToPointComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveToPointComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RbBlockComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RbBlockComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SpiritGearComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpiritGearComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.VehiclePb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VehiclePb);
		}
		if (componentCase_ == ComponentOneofCase.RbFloorComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RbFloorComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RbItemComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RbItemComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RoadNetworkComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoadNetworkComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FollowEntityComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FollowEntityComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MotorOutlookComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MotorDaCtxComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorDaCtxComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ExhibitionComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExhibitionComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FurnitureComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FurnitureComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.OrnamentComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrnamentComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.FlowerPollutionComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlowerPollutionComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DollGrabMachineComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DollGrabMachineComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.DollGrabShowcaseComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DollGrabShowcaseComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.GpuEntityComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GpuEntityComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.RoverRoguePortalComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoverRoguePortalComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ElementalHolderComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ElementalHolderComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.SkillAvatarComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillAvatarComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityFoundationComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityFoundationComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ContactShareBlackboardPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ContactShareBlackboardPb);
		}
		if (componentCase_ == ComponentOneofCase.SquadPropComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SquadPropComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.MechaComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MechaComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ConnectorComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConnectorComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.ExploreSkillInteractGroupComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreSkillInteractGroupComponentPb);
		}
		if (componentCase_ == ComponentOneofCase.EntityDecorationComponentPb)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityDecorationComponentPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.ComponentCase)
		{
		case ComponentOneofCase.AttributeComponent:
			if (AttributeComponent == null)
			{
				AttributeComponent = new AttributeComponentPb();
			}
			AttributeComponent.MergeFrom(other.AttributeComponent);
			break;
		case ComponentOneofCase.TagComponent:
			if (TagComponent == null)
			{
				TagComponent = new TagComponentPb();
			}
			TagComponent.MergeFrom(other.TagComponent);
			break;
		case ComponentOneofCase.TriggerComponent:
			if (TriggerComponent == null)
			{
				TriggerComponent = new TriggerComponentPb();
			}
			TriggerComponent.MergeFrom(other.TriggerComponent);
			break;
		case ComponentOneofCase.SummonerComponent:
			if (SummonerComponent == null)
			{
				SummonerComponent = new SummonerComponentPb();
			}
			SummonerComponent.MergeFrom(other.SummonerComponent);
			break;
		case ComponentOneofCase.PartComponent:
			if (PartComponent == null)
			{
				PartComponent = new PartComponentPb();
			}
			PartComponent.MergeFrom(other.PartComponent);
			break;
		case ComponentOneofCase.VisionSkillComponent:
			if (VisionSkillComponent == null)
			{
				VisionSkillComponent = new VisionSkillComponentPb();
			}
			VisionSkillComponent.MergeFrom(other.VisionSkillComponent);
			break;
		case ComponentOneofCase.AnimationStateComponent:
			if (AnimationStateComponent == null)
			{
				AnimationStateComponent = new AnimationStateComponentPb();
			}
			AnimationStateComponent.MergeFrom(other.AnimationStateComponent);
			break;
		case ComponentOneofCase.BlackboardParamComponent:
			if (BlackboardParamComponent == null)
			{
				BlackboardParamComponent = new BlackboardParamComponentPb();
			}
			BlackboardParamComponent.MergeFrom(other.BlackboardParamComponent);
			break;
		case ComponentOneofCase.SysBuffComponent:
			if (SysBuffComponent == null)
			{
				SysBuffComponent = new SysBuffComponentPb();
			}
			SysBuffComponent.MergeFrom(other.SysBuffComponent);
			break;
		case ComponentOneofCase.ClientDataComponent:
			if (ClientDataComponent == null)
			{
				ClientDataComponent = new ClientDataComponentPb();
			}
			ClientDataComponent.MergeFrom(other.ClientDataComponent);
			break;
		case ComponentOneofCase.MonsterWeaponComponentPb:
			if (MonsterWeaponComponentPb == null)
			{
				MonsterWeaponComponentPb = new MonsterWeaponComponentPb();
			}
			MonsterWeaponComponentPb.MergeFrom(other.MonsterWeaponComponentPb);
			break;
		case ComponentOneofCase.MonsterAiComponentPb:
			if (MonsterAiComponentPb == null)
			{
				MonsterAiComponentPb = new MonsterAiComponentPb();
			}
			MonsterAiComponentPb.MergeFrom(other.MonsterAiComponentPb);
			break;
		case ComponentOneofCase.FightBuffComponent:
			if (FightBuffComponent == null)
			{
				FightBuffComponent = new FightBuffComponentPb();
			}
			FightBuffComponent.MergeFrom(other.FightBuffComponent);
			break;
		case ComponentOneofCase.NearbyTrackingComponentPb:
			if (NearbyTrackingComponentPb == null)
			{
				NearbyTrackingComponentPb = new NearbyTrackingComponentPb();
			}
			NearbyTrackingComponentPb.MergeFrom(other.NearbyTrackingComponentPb);
			break;
		case ComponentOneofCase.DropComponentPb:
			if (DropComponentPb == null)
			{
				DropComponentPb = new DropComponentPb();
			}
			DropComponentPb.MergeFrom(other.DropComponentPb);
			break;
		case ComponentOneofCase.MonsterCaptureComponent:
			if (MonsterCaptureComponent == null)
			{
				MonsterCaptureComponent = new MonsterCaptureComponentPb();
			}
			MonsterCaptureComponent.MergeFrom(other.MonsterCaptureComponent);
			break;
		case ComponentOneofCase.LogicStateComponentPb:
			if (LogicStateComponentPb == null)
			{
				LogicStateComponentPb = new LogicStateComponentPb();
			}
			LogicStateComponentPb.MergeFrom(other.LogicStateComponentPb);
			break;
		case ComponentOneofCase.AdviceComponentPb:
			if (AdviceComponentPb == null)
			{
				AdviceComponentPb = new AdviceComponentPb();
			}
			AdviceComponentPb.MergeFrom(other.AdviceComponentPb);
			break;
		case ComponentOneofCase.LiftComponentPb:
			if (LiftComponentPb == null)
			{
				LiftComponentPb = new LiftComponentPb();
			}
			LiftComponentPb.MergeFrom(other.LiftComponentPb);
			break;
		case ComponentOneofCase.InteractComponent:
			if (InteractComponent == null)
			{
				InteractComponent = new InteractComponentPb();
			}
			InteractComponent.MergeFrom(other.InteractComponent);
			break;
		case ComponentOneofCase.EquipComponent:
			if (EquipComponent == null)
			{
				EquipComponent = new EquipComponentPb();
			}
			EquipComponent.MergeFrom(other.EquipComponent);
			break;
		case ComponentOneofCase.BeControlledComponentPb:
			if (BeControlledComponentPb == null)
			{
				BeControlledComponentPb = new BeControlledComponentPb();
			}
			BeControlledComponentPb.MergeFrom(other.BeControlledComponentPb);
			break;
		case ComponentOneofCase.ConcomitantsComponentPb:
			if (ConcomitantsComponentPb == null)
			{
				ConcomitantsComponentPb = new ConcomitantsComponentPb();
			}
			ConcomitantsComponentPb.MergeFrom(other.ConcomitantsComponentPb);
			break;
		case ComponentOneofCase.TimelineTrackComponentPb:
			if (TimelineTrackComponentPb == null)
			{
				TimelineTrackComponentPb = new TimelineTrackComponentPb();
			}
			TimelineTrackComponentPb.MergeFrom(other.TimelineTrackComponentPb);
			break;
		case ComponentOneofCase.SummonsComponentPb:
			if (SummonsComponentPb == null)
			{
				SummonsComponentPb = new SummonsComponentPb();
			}
			SummonsComponentPb.MergeFrom(other.SummonsComponentPb);
			break;
		case ComponentOneofCase.EntityFsmComponentPb:
			if (EntityFsmComponentPb == null)
			{
				EntityFsmComponentPb = new EntityFsmComponentPb();
			}
			EntityFsmComponentPb.MergeFrom(other.EntityFsmComponentPb);
			break;
		case ComponentOneofCase.BoardPb:
			if (BoardPb == null)
			{
				BoardPb = new BoardPb();
			}
			BoardPb.MergeFrom(other.BoardPb);
			break;
		case ComponentOneofCase.PlacementItemPb:
			if (PlacementItemPb == null)
			{
				PlacementItemPb = new PlacementItemPb();
			}
			PlacementItemPb.MergeFrom(other.PlacementItemPb);
			break;
		case ComponentOneofCase.StateTagComponentPb:
			if (StateTagComponentPb == null)
			{
				StateTagComponentPb = new StateTagComponentPb();
			}
			StateTagComponentPb.MergeFrom(other.StateTagComponentPb);
			break;
		case ComponentOneofCase.MonsterGachaDataPb:
			if (MonsterGachaDataPb == null)
			{
				MonsterGachaDataPb = new MonsterGachaDataPb();
			}
			MonsterGachaDataPb.MergeFrom(other.MonsterGachaDataPb);
			break;
		case ComponentOneofCase.FanComponentPb:
			if (FanComponentPb == null)
			{
				FanComponentPb = new FanComponentPb();
			}
			FanComponentPb.MergeFrom(other.FanComponentPb);
			break;
		case ComponentOneofCase.NpcPb:
			if (NpcPb == null)
			{
				NpcPb = new NpcPb();
			}
			NpcPb.MergeFrom(other.NpcPb);
			break;
		case ComponentOneofCase.BubbleComponent:
			if (BubbleComponent == null)
			{
				BubbleComponent = new BubbleComponentPb();
			}
			BubbleComponent.MergeFrom(other.BubbleComponent);
			break;
		case ComponentOneofCase.PatrolComponent:
			if (PatrolComponent == null)
			{
				PatrolComponent = new PatrolComponentPb();
			}
			PatrolComponent.MergeFrom(other.PatrolComponent);
			break;
		case ComponentOneofCase.RangeComponent:
			if (RangeComponent == null)
			{
				RangeComponent = new RangeComponentPb();
			}
			RangeComponent.MergeFrom(other.RangeComponent);
			break;
		case ComponentOneofCase.PassiveSkillComponentPb:
			if (PassiveSkillComponentPb == null)
			{
				PassiveSkillComponentPb = new PassiveSkillComponentPb();
			}
			PassiveSkillComponentPb.MergeFrom(other.PassiveSkillComponentPb);
			break;
		case ComponentOneofCase.SkillComponentPb:
			if (SkillComponentPb == null)
			{
				SkillComponentPb = new SkillComponentPb();
			}
			SkillComponentPb.MergeFrom(other.SkillComponentPb);
			break;
		case ComponentOneofCase.DynamicAttachComponentPb:
			if (DynamicAttachComponentPb == null)
			{
				DynamicAttachComponentPb = new DynamicAttachComponentPb();
			}
			DynamicAttachComponentPb.MergeFrom(other.DynamicAttachComponentPb);
			break;
		case ComponentOneofCase.VarComponentPb:
			if (VarComponentPb == null)
			{
				VarComponentPb = new VarComponentPb();
			}
			VarComponentPb.MergeFrom(other.VarComponentPb);
			break;
		case ComponentOneofCase.PlayerFollowerSelfComponentPb:
			if (PlayerFollowerSelfComponentPb == null)
			{
				PlayerFollowerSelfComponentPb = new PlayerFollowerSelfComponentPb();
			}
			PlayerFollowerSelfComponentPb.MergeFrom(other.PlayerFollowerSelfComponentPb);
			break;
		case ComponentOneofCase.SceneItemLifeCycleComponentPb:
			if (SceneItemLifeCycleComponentPb == null)
			{
				SceneItemLifeCycleComponentPb = new SceneItemLifeCycleComponentPb();
			}
			SceneItemLifeCycleComponentPb.MergeFrom(other.SceneItemLifeCycleComponentPb);
			break;
		case ComponentOneofCase.EntityBulletComponentPb:
			if (EntityBulletComponentPb == null)
			{
				EntityBulletComponentPb = new EntityBulletComponentPb();
			}
			EntityBulletComponentPb.MergeFrom(other.EntityBulletComponentPb);
			break;
		case ComponentOneofCase.BuffProducerComponentPb:
			if (BuffProducerComponentPb == null)
			{
				BuffProducerComponentPb = new BuffProducerComponentPb();
			}
			BuffProducerComponentPb.MergeFrom(other.BuffProducerComponentPb);
			break;
		case ComponentOneofCase.BuffConsumerComponentPb:
			if (BuffConsumerComponentPb == null)
			{
				BuffConsumerComponentPb = new BuffConsumerComponentPb();
			}
			BuffConsumerComponentPb.MergeFrom(other.BuffConsumerComponentPb);
			break;
		case ComponentOneofCase.SceneItemComponentPb:
			if (SceneItemComponentPb == null)
			{
				SceneItemComponentPb = new SceneItemComponentPb();
			}
			SceneItemComponentPb.MergeFrom(other.SceneItemComponentPb);
			break;
		case ComponentOneofCase.ShieldComponentPb:
			if (ShieldComponentPb == null)
			{
				ShieldComponentPb = new ShieldComponentPb();
			}
			ShieldComponentPb.MergeFrom(other.ShieldComponentPb);
			break;
		case ComponentOneofCase.NpcPerformComponentPb:
			if (NpcPerformComponentPb == null)
			{
				NpcPerformComponentPb = new NpcPerformComponentPb();
			}
			NpcPerformComponentPb.MergeFrom(other.NpcPerformComponentPb);
			break;
		case ComponentOneofCase.DependenceComponentPb:
			if (DependenceComponentPb == null)
			{
				DependenceComponentPb = new DependenceComponentPb();
			}
			DependenceComponentPb.MergeFrom(other.DependenceComponentPb);
			break;
		case ComponentOneofCase.RenjuDataPb:
			if (RenjuDataPb == null)
			{
				RenjuDataPb = new RenjuDataPb();
			}
			RenjuDataPb.MergeFrom(other.RenjuDataPb);
			break;
		case ComponentOneofCase.AiRoleComponentPb:
			if (AiRoleComponentPb == null)
			{
				AiRoleComponentPb = new AiRoleComponentPb();
			}
			AiRoleComponentPb.MergeFrom(other.AiRoleComponentPb);
			break;
		case ComponentOneofCase.PlayerFollowersComponentPb:
			if (PlayerFollowersComponentPb == null)
			{
				PlayerFollowersComponentPb = new PlayerFollowersComponentPb();
			}
			PlayerFollowersComponentPb.MergeFrom(other.PlayerFollowersComponentPb);
			break;
		case ComponentOneofCase.SceneItemAttributeComponentPb:
			if (SceneItemAttributeComponentPb == null)
			{
				SceneItemAttributeComponentPb = new SceneItemAttributeComponentPb();
			}
			SceneItemAttributeComponentPb.MergeFrom(other.SceneItemAttributeComponentPb);
			break;
		case ComponentOneofCase.PullingFoundationComponentPb:
			if (PullingFoundationComponentPb == null)
			{
				PullingFoundationComponentPb = new PullingFoundationComponentPb();
			}
			PullingFoundationComponentPb.MergeFrom(other.PullingFoundationComponentPb);
			break;
		case ComponentOneofCase.BatchBulletCastComponentPb:
			if (BatchBulletCastComponentPb == null)
			{
				BatchBulletCastComponentPb = new BatchBulletCastComponentPb();
			}
			BatchBulletCastComponentPb.MergeFrom(other.BatchBulletCastComponentPb);
			break;
		case ComponentOneofCase.RoleWeaponSkinComponent:
			if (RoleWeaponSkinComponent == null)
			{
				RoleWeaponSkinComponent = new RoleWeaponSkinComponentPb();
			}
			RoleWeaponSkinComponent.MergeFrom(other.RoleWeaponSkinComponent);
			break;
		case ComponentOneofCase.CombineEntityInfoPb:
			if (CombineEntityInfoPb == null)
			{
				CombineEntityInfoPb = new CombineEntityInfoPb();
			}
			CombineEntityInfoPb.MergeFrom(other.CombineEntityInfoPb);
			break;
		case ComponentOneofCase.SceneItemAiComponentPb:
			if (SceneItemAiComponentPb == null)
			{
				SceneItemAiComponentPb = new SceneItemAiComponentPb();
			}
			SceneItemAiComponentPb.MergeFrom(other.SceneItemAiComponentPb);
			break;
		case ComponentOneofCase.AnimalCollectComponentPb:
			if (AnimalCollectComponentPb == null)
			{
				AnimalCollectComponentPb = new AnimalCollectComponentPb();
			}
			AnimalCollectComponentPb.MergeFrom(other.AnimalCollectComponentPb);
			break;
		case ComponentOneofCase.VehiclePassengerComponentPb:
			if (VehiclePassengerComponentPb == null)
			{
				VehiclePassengerComponentPb = new VehiclePassengerComponentPb();
			}
			VehiclePassengerComponentPb.MergeFrom(other.VehiclePassengerComponentPb);
			break;
		case ComponentOneofCase.HookLockPointComponentPb:
			if (HookLockPointComponentPb == null)
			{
				HookLockPointComponentPb = new HookLockPointComponentPb();
			}
			HookLockPointComponentPb.MergeFrom(other.HookLockPointComponentPb);
			break;
		case ComponentOneofCase.HackingComponentPb:
			if (HackingComponentPb == null)
			{
				HackingComponentPb = new HackingComponentPb();
			}
			HackingComponentPb.MergeFrom(other.HackingComponentPb);
			break;
		case ComponentOneofCase.HackTargetComponentPb:
			if (HackTargetComponentPb == null)
			{
				HackTargetComponentPb = new HackTargetComponentPb();
			}
			HackTargetComponentPb.MergeFrom(other.HackTargetComponentPb);
			break;
		case ComponentOneofCase.GravityFlipComponentPb:
			if (GravityFlipComponentPb == null)
			{
				GravityFlipComponentPb = new GravityFlipComponentPb();
			}
			GravityFlipComponentPb.MergeFrom(other.GravityFlipComponentPb);
			break;
		case ComponentOneofCase.EntityMoveSplineComponentPb:
			if (EntityMoveSplineComponentPb == null)
			{
				EntityMoveSplineComponentPb = new EntityMoveSplineComponentPb();
			}
			EntityMoveSplineComponentPb.MergeFrom(other.EntityMoveSplineComponentPb);
			break;
		case ComponentOneofCase.EntityRewardItemPb:
			if (EntityRewardItemPb == null)
			{
				EntityRewardItemPb = new EntityRewardItemPb();
			}
			EntityRewardItemPb.MergeFrom(other.EntityRewardItemPb);
			break;
		case ComponentOneofCase.TemplateEntitySpawnerComponentPb:
			if (TemplateEntitySpawnerComponentPb == null)
			{
				TemplateEntitySpawnerComponentPb = new TemplateEntitySpawnerComponentPb();
			}
			TemplateEntitySpawnerComponentPb.MergeFrom(other.TemplateEntitySpawnerComponentPb);
			break;
		case ComponentOneofCase.GridObjectComponentPb:
			if (GridObjectComponentPb == null)
			{
				GridObjectComponentPb = new GridObjectComponentPb();
			}
			GridObjectComponentPb.MergeFrom(other.GridObjectComponentPb);
			break;
		case ComponentOneofCase.SimpleCombatComponentPb:
			if (SimpleCombatComponentPb == null)
			{
				SimpleCombatComponentPb = new SimpleCombatComponentPb();
			}
			SimpleCombatComponentPb.MergeFrom(other.SimpleCombatComponentPb);
			break;
		case ComponentOneofCase.TrapDefenseComponentPb:
			if (TrapDefenseComponentPb == null)
			{
				TrapDefenseComponentPb = new TrapDefenseComponentPb();
			}
			TrapDefenseComponentPb.MergeFrom(other.TrapDefenseComponentPb);
			break;
		case ComponentOneofCase.HoldHandComponentPb:
			if (HoldHandComponentPb == null)
			{
				HoldHandComponentPb = new HoldHandComponentPb();
			}
			HoldHandComponentPb.MergeFrom(other.HoldHandComponentPb);
			break;
		case ComponentOneofCase.ListenerComponentPb:
			if (ListenerComponentPb == null)
			{
				ListenerComponentPb = new SceneItemEventListenerComponentPb();
			}
			ListenerComponentPb.MergeFrom(other.ListenerComponentPb);
			break;
		case ComponentOneofCase.ActivityComponentPb:
			if (ActivityComponentPb == null)
			{
				ActivityComponentPb = new ActivityComponentPb();
			}
			ActivityComponentPb.MergeFrom(other.ActivityComponentPb);
			break;
		case ComponentOneofCase.CalabashSkinComponentPb:
			if (CalabashSkinComponentPb == null)
			{
				CalabashSkinComponentPb = new CalabashSkinComponentPb();
			}
			CalabashSkinComponentPb.MergeFrom(other.CalabashSkinComponentPb);
			break;
		case ComponentOneofCase.HonamiStoryDropItemComponentPb:
			if (HonamiStoryDropItemComponentPb == null)
			{
				HonamiStoryDropItemComponentPb = new HonamiStoryDropItemComponentPb();
			}
			HonamiStoryDropItemComponentPb.MergeFrom(other.HonamiStoryDropItemComponentPb);
			break;
		case ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb:
			if (HonamiStoryEnhanceLevelComponentPb == null)
			{
				HonamiStoryEnhanceLevelComponentPb = new HonamiStoryEnhanceLevelComponentPb();
			}
			HonamiStoryEnhanceLevelComponentPb.MergeFrom(other.HonamiStoryEnhanceLevelComponentPb);
			break;
		case ComponentOneofCase.MoveToPointComponentPb:
			if (MoveToPointComponentPb == null)
			{
				MoveToPointComponentPb = new MoveToPointComponentPb();
			}
			MoveToPointComponentPb.MergeFrom(other.MoveToPointComponentPb);
			break;
		case ComponentOneofCase.RbBlockComponentPb:
			if (RbBlockComponentPb == null)
			{
				RbBlockComponentPb = new RbBlockComponentPb();
			}
			RbBlockComponentPb.MergeFrom(other.RbBlockComponentPb);
			break;
		case ComponentOneofCase.SpiritGearComponentPb:
			if (SpiritGearComponentPb == null)
			{
				SpiritGearComponentPb = new SunSpiritGearComponentPb();
			}
			SpiritGearComponentPb.MergeFrom(other.SpiritGearComponentPb);
			break;
		case ComponentOneofCase.VehiclePb:
			if (VehiclePb == null)
			{
				VehiclePb = new VehiclePb();
			}
			VehiclePb.MergeFrom(other.VehiclePb);
			break;
		case ComponentOneofCase.RbFloorComponentPb:
			if (RbFloorComponentPb == null)
			{
				RbFloorComponentPb = new RbFloorComponentPb();
			}
			RbFloorComponentPb.MergeFrom(other.RbFloorComponentPb);
			break;
		case ComponentOneofCase.RbItemComponentPb:
			if (RbItemComponentPb == null)
			{
				RbItemComponentPb = new RbItemComponentPb();
			}
			RbItemComponentPb.MergeFrom(other.RbItemComponentPb);
			break;
		case ComponentOneofCase.RoadNetworkComponentPb:
			if (RoadNetworkComponentPb == null)
			{
				RoadNetworkComponentPb = new RoadNetworkComponentPb();
			}
			RoadNetworkComponentPb.MergeFrom(other.RoadNetworkComponentPb);
			break;
		case ComponentOneofCase.FollowEntityComponentPb:
			if (FollowEntityComponentPb == null)
			{
				FollowEntityComponentPb = new FollowEntityComponentPb();
			}
			FollowEntityComponentPb.MergeFrom(other.FollowEntityComponentPb);
			break;
		case ComponentOneofCase.MotorOutlookComponentPb:
			if (MotorOutlookComponentPb == null)
			{
				MotorOutlookComponentPb = new MotorOutlookEquippedPb();
			}
			MotorOutlookComponentPb.MergeFrom(other.MotorOutlookComponentPb);
			break;
		case ComponentOneofCase.MotorDaCtxComponentPb:
			if (MotorDaCtxComponentPb == null)
			{
				MotorDaCtxComponentPb = new MotorDaCtxComponentPb();
			}
			MotorDaCtxComponentPb.MergeFrom(other.MotorDaCtxComponentPb);
			break;
		case ComponentOneofCase.ExhibitionComponentPb:
			if (ExhibitionComponentPb == null)
			{
				ExhibitionComponentPb = new ExhibitionComponentPb();
			}
			ExhibitionComponentPb.MergeFrom(other.ExhibitionComponentPb);
			break;
		case ComponentOneofCase.FurnitureComponentPb:
			if (FurnitureComponentPb == null)
			{
				FurnitureComponentPb = new FurnitureComponentPb();
			}
			FurnitureComponentPb.MergeFrom(other.FurnitureComponentPb);
			break;
		case ComponentOneofCase.OrnamentComponentPb:
			if (OrnamentComponentPb == null)
			{
				OrnamentComponentPb = new OrnamentComponentPb();
			}
			OrnamentComponentPb.MergeFrom(other.OrnamentComponentPb);
			break;
		case ComponentOneofCase.FlowerPollutionComponentPb:
			if (FlowerPollutionComponentPb == null)
			{
				FlowerPollutionComponentPb = new FlowerPollutionComponentPb();
			}
			FlowerPollutionComponentPb.MergeFrom(other.FlowerPollutionComponentPb);
			break;
		case ComponentOneofCase.DollGrabMachineComponentPb:
			if (DollGrabMachineComponentPb == null)
			{
				DollGrabMachineComponentPb = new DollGrabMachineComponentPb();
			}
			DollGrabMachineComponentPb.MergeFrom(other.DollGrabMachineComponentPb);
			break;
		case ComponentOneofCase.DollGrabShowcaseComponentPb:
			if (DollGrabShowcaseComponentPb == null)
			{
				DollGrabShowcaseComponentPb = new DollGrabShowcaseComponentPb();
			}
			DollGrabShowcaseComponentPb.MergeFrom(other.DollGrabShowcaseComponentPb);
			break;
		case ComponentOneofCase.GpuEntityComponentPb:
			if (GpuEntityComponentPb == null)
			{
				GpuEntityComponentPb = new GpuEntityComponentPb();
			}
			GpuEntityComponentPb.MergeFrom(other.GpuEntityComponentPb);
			break;
		case ComponentOneofCase.RoverRoguePortalComponentPb:
			if (RoverRoguePortalComponentPb == null)
			{
				RoverRoguePortalComponentPb = new RoverRoguePortalComponentPb();
			}
			RoverRoguePortalComponentPb.MergeFrom(other.RoverRoguePortalComponentPb);
			break;
		case ComponentOneofCase.ElementalHolderComponentPb:
			if (ElementalHolderComponentPb == null)
			{
				ElementalHolderComponentPb = new ElementalHolderComponentPb();
			}
			ElementalHolderComponentPb.MergeFrom(other.ElementalHolderComponentPb);
			break;
		case ComponentOneofCase.SkillAvatarComponentPb:
			if (SkillAvatarComponentPb == null)
			{
				SkillAvatarComponentPb = new SkillAvatarComponentPb();
			}
			SkillAvatarComponentPb.MergeFrom(other.SkillAvatarComponentPb);
			break;
		case ComponentOneofCase.EntityFoundationComponentPb:
			if (EntityFoundationComponentPb == null)
			{
				EntityFoundationComponentPb = new EntityFoundationComponentPb();
			}
			EntityFoundationComponentPb.MergeFrom(other.EntityFoundationComponentPb);
			break;
		case ComponentOneofCase.ContactShareBlackboardPb:
			if (ContactShareBlackboardPb == null)
			{
				ContactShareBlackboardPb = new ContactShareBlackboardPb();
			}
			ContactShareBlackboardPb.MergeFrom(other.ContactShareBlackboardPb);
			break;
		case ComponentOneofCase.SquadPropComponentPb:
			if (SquadPropComponentPb == null)
			{
				SquadPropComponentPb = new SquadPropComponentPb();
			}
			SquadPropComponentPb.MergeFrom(other.SquadPropComponentPb);
			break;
		case ComponentOneofCase.MechaComponentPb:
			if (MechaComponentPb == null)
			{
				MechaComponentPb = new MechaComponentPb();
			}
			MechaComponentPb.MergeFrom(other.MechaComponentPb);
			break;
		case ComponentOneofCase.ConnectorComponentPb:
			if (ConnectorComponentPb == null)
			{
				ConnectorComponentPb = new ConnectorComponentPb();
			}
			ConnectorComponentPb.MergeFrom(other.ConnectorComponentPb);
			break;
		case ComponentOneofCase.ExploreSkillInteractGroupComponentPb:
			if (ExploreSkillInteractGroupComponentPb == null)
			{
				ExploreSkillInteractGroupComponentPb = new ExploreSkillInteractGroupComponentPb();
			}
			ExploreSkillInteractGroupComponentPb.MergeFrom(other.ExploreSkillInteractGroupComponentPb);
			break;
		case ComponentOneofCase.EntityDecorationComponentPb:
			if (EntityDecorationComponentPb == null)
			{
				EntityDecorationComponentPb = new EntityDecorationComponentPb();
			}
			EntityDecorationComponentPb.MergeFrom(other.EntityDecorationComponentPb);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				AttributeComponentPb attributeComponentPb = new AttributeComponentPb();
				if (componentCase_ == ComponentOneofCase.AttributeComponent)
				{
					attributeComponentPb.MergeFrom(AttributeComponent);
				}
				input.ReadMessage((IMessage)(object)attributeComponentPb);
				AttributeComponent = attributeComponentPb;
				break;
			}
			case 18u:
			{
				TagComponentPb tagComponentPb = new TagComponentPb();
				if (componentCase_ == ComponentOneofCase.TagComponent)
				{
					tagComponentPb.MergeFrom(TagComponent);
				}
				input.ReadMessage((IMessage)(object)tagComponentPb);
				TagComponent = tagComponentPb;
				break;
			}
			case 26u:
			{
				TriggerComponentPb triggerComponentPb = new TriggerComponentPb();
				if (componentCase_ == ComponentOneofCase.TriggerComponent)
				{
					triggerComponentPb.MergeFrom(TriggerComponent);
				}
				input.ReadMessage((IMessage)(object)triggerComponentPb);
				TriggerComponent = triggerComponentPb;
				break;
			}
			case 34u:
			{
				SummonerComponentPb summonerComponentPb = new SummonerComponentPb();
				if (componentCase_ == ComponentOneofCase.SummonerComponent)
				{
					summonerComponentPb.MergeFrom(SummonerComponent);
				}
				input.ReadMessage((IMessage)(object)summonerComponentPb);
				SummonerComponent = summonerComponentPb;
				break;
			}
			case 42u:
			{
				PartComponentPb partComponentPb = new PartComponentPb();
				if (componentCase_ == ComponentOneofCase.PartComponent)
				{
					partComponentPb.MergeFrom(PartComponent);
				}
				input.ReadMessage((IMessage)(object)partComponentPb);
				PartComponent = partComponentPb;
				break;
			}
			case 50u:
			{
				VisionSkillComponentPb visionSkillComponentPb = new VisionSkillComponentPb();
				if (componentCase_ == ComponentOneofCase.VisionSkillComponent)
				{
					visionSkillComponentPb.MergeFrom(VisionSkillComponent);
				}
				input.ReadMessage((IMessage)(object)visionSkillComponentPb);
				VisionSkillComponent = visionSkillComponentPb;
				break;
			}
			case 58u:
			{
				AnimationStateComponentPb animationStateComponentPb = new AnimationStateComponentPb();
				if (componentCase_ == ComponentOneofCase.AnimationStateComponent)
				{
					animationStateComponentPb.MergeFrom(AnimationStateComponent);
				}
				input.ReadMessage((IMessage)(object)animationStateComponentPb);
				AnimationStateComponent = animationStateComponentPb;
				break;
			}
			case 66u:
			{
				BlackboardParamComponentPb blackboardParamComponentPb = new BlackboardParamComponentPb();
				if (componentCase_ == ComponentOneofCase.BlackboardParamComponent)
				{
					blackboardParamComponentPb.MergeFrom(BlackboardParamComponent);
				}
				input.ReadMessage((IMessage)(object)blackboardParamComponentPb);
				BlackboardParamComponent = blackboardParamComponentPb;
				break;
			}
			case 82u:
			{
				SysBuffComponentPb sysBuffComponentPb = new SysBuffComponentPb();
				if (componentCase_ == ComponentOneofCase.SysBuffComponent)
				{
					sysBuffComponentPb.MergeFrom(SysBuffComponent);
				}
				input.ReadMessage((IMessage)(object)sysBuffComponentPb);
				SysBuffComponent = sysBuffComponentPb;
				break;
			}
			case 90u:
			{
				ClientDataComponentPb clientDataComponentPb = new ClientDataComponentPb();
				if (componentCase_ == ComponentOneofCase.ClientDataComponent)
				{
					clientDataComponentPb.MergeFrom(ClientDataComponent);
				}
				input.ReadMessage((IMessage)(object)clientDataComponentPb);
				ClientDataComponent = clientDataComponentPb;
				break;
			}
			case 98u:
			{
				MonsterWeaponComponentPb monsterWeaponComponentPb = new MonsterWeaponComponentPb();
				if (componentCase_ == ComponentOneofCase.MonsterWeaponComponentPb)
				{
					monsterWeaponComponentPb.MergeFrom(MonsterWeaponComponentPb);
				}
				input.ReadMessage((IMessage)(object)monsterWeaponComponentPb);
				MonsterWeaponComponentPb = monsterWeaponComponentPb;
				break;
			}
			case 106u:
			{
				MonsterAiComponentPb monsterAiComponentPb = new MonsterAiComponentPb();
				if (componentCase_ == ComponentOneofCase.MonsterAiComponentPb)
				{
					monsterAiComponentPb.MergeFrom(MonsterAiComponentPb);
				}
				input.ReadMessage((IMessage)(object)monsterAiComponentPb);
				MonsterAiComponentPb = monsterAiComponentPb;
				break;
			}
			case 122u:
			{
				FightBuffComponentPb fightBuffComponentPb = new FightBuffComponentPb();
				if (componentCase_ == ComponentOneofCase.FightBuffComponent)
				{
					fightBuffComponentPb.MergeFrom(FightBuffComponent);
				}
				input.ReadMessage((IMessage)(object)fightBuffComponentPb);
				FightBuffComponent = fightBuffComponentPb;
				break;
			}
			case 130u:
			{
				NearbyTrackingComponentPb nearbyTrackingComponentPb = new NearbyTrackingComponentPb();
				if (componentCase_ == ComponentOneofCase.NearbyTrackingComponentPb)
				{
					nearbyTrackingComponentPb.MergeFrom(NearbyTrackingComponentPb);
				}
				input.ReadMessage((IMessage)(object)nearbyTrackingComponentPb);
				NearbyTrackingComponentPb = nearbyTrackingComponentPb;
				break;
			}
			case 138u:
			{
				DropComponentPb dropComponentPb = new DropComponentPb();
				if (componentCase_ == ComponentOneofCase.DropComponentPb)
				{
					dropComponentPb.MergeFrom(DropComponentPb);
				}
				input.ReadMessage((IMessage)(object)dropComponentPb);
				DropComponentPb = dropComponentPb;
				break;
			}
			case 146u:
			{
				MonsterCaptureComponentPb monsterCaptureComponentPb = new MonsterCaptureComponentPb();
				if (componentCase_ == ComponentOneofCase.MonsterCaptureComponent)
				{
					monsterCaptureComponentPb.MergeFrom(MonsterCaptureComponent);
				}
				input.ReadMessage((IMessage)(object)monsterCaptureComponentPb);
				MonsterCaptureComponent = monsterCaptureComponentPb;
				break;
			}
			case 154u:
			{
				LogicStateComponentPb logicStateComponentPb = new LogicStateComponentPb();
				if (componentCase_ == ComponentOneofCase.LogicStateComponentPb)
				{
					logicStateComponentPb.MergeFrom(LogicStateComponentPb);
				}
				input.ReadMessage((IMessage)(object)logicStateComponentPb);
				LogicStateComponentPb = logicStateComponentPb;
				break;
			}
			case 162u:
			{
				AdviceComponentPb adviceComponentPb = new AdviceComponentPb();
				if (componentCase_ == ComponentOneofCase.AdviceComponentPb)
				{
					adviceComponentPb.MergeFrom(AdviceComponentPb);
				}
				input.ReadMessage((IMessage)(object)adviceComponentPb);
				AdviceComponentPb = adviceComponentPb;
				break;
			}
			case 170u:
			{
				LiftComponentPb liftComponentPb = new LiftComponentPb();
				if (componentCase_ == ComponentOneofCase.LiftComponentPb)
				{
					liftComponentPb.MergeFrom(LiftComponentPb);
				}
				input.ReadMessage((IMessage)(object)liftComponentPb);
				LiftComponentPb = liftComponentPb;
				break;
			}
			case 178u:
			{
				InteractComponentPb interactComponentPb = new InteractComponentPb();
				if (componentCase_ == ComponentOneofCase.InteractComponent)
				{
					interactComponentPb.MergeFrom(InteractComponent);
				}
				input.ReadMessage((IMessage)(object)interactComponentPb);
				InteractComponent = interactComponentPb;
				break;
			}
			case 186u:
			{
				EquipComponentPb equipComponentPb = new EquipComponentPb();
				if (componentCase_ == ComponentOneofCase.EquipComponent)
				{
					equipComponentPb.MergeFrom(EquipComponent);
				}
				input.ReadMessage((IMessage)(object)equipComponentPb);
				EquipComponent = equipComponentPb;
				break;
			}
			case 194u:
			{
				BeControlledComponentPb beControlledComponentPb = new BeControlledComponentPb();
				if (componentCase_ == ComponentOneofCase.BeControlledComponentPb)
				{
					beControlledComponentPb.MergeFrom(BeControlledComponentPb);
				}
				input.ReadMessage((IMessage)(object)beControlledComponentPb);
				BeControlledComponentPb = beControlledComponentPb;
				break;
			}
			case 202u:
			{
				ConcomitantsComponentPb concomitantsComponentPb = new ConcomitantsComponentPb();
				if (componentCase_ == ComponentOneofCase.ConcomitantsComponentPb)
				{
					concomitantsComponentPb.MergeFrom(ConcomitantsComponentPb);
				}
				input.ReadMessage((IMessage)(object)concomitantsComponentPb);
				ConcomitantsComponentPb = concomitantsComponentPb;
				break;
			}
			case 210u:
			{
				TimelineTrackComponentPb timelineTrackComponentPb = new TimelineTrackComponentPb();
				if (componentCase_ == ComponentOneofCase.TimelineTrackComponentPb)
				{
					timelineTrackComponentPb.MergeFrom(TimelineTrackComponentPb);
				}
				input.ReadMessage((IMessage)(object)timelineTrackComponentPb);
				TimelineTrackComponentPb = timelineTrackComponentPb;
				break;
			}
			case 218u:
			{
				SummonsComponentPb summonsComponentPb = new SummonsComponentPb();
				if (componentCase_ == ComponentOneofCase.SummonsComponentPb)
				{
					summonsComponentPb.MergeFrom(SummonsComponentPb);
				}
				input.ReadMessage((IMessage)(object)summonsComponentPb);
				SummonsComponentPb = summonsComponentPb;
				break;
			}
			case 226u:
			{
				EntityFsmComponentPb entityFsmComponentPb = new EntityFsmComponentPb();
				if (componentCase_ == ComponentOneofCase.EntityFsmComponentPb)
				{
					entityFsmComponentPb.MergeFrom(EntityFsmComponentPb);
				}
				input.ReadMessage((IMessage)(object)entityFsmComponentPb);
				EntityFsmComponentPb = entityFsmComponentPb;
				break;
			}
			case 234u:
			{
				BoardPb boardPb = new BoardPb();
				if (componentCase_ == ComponentOneofCase.BoardPb)
				{
					boardPb.MergeFrom(BoardPb);
				}
				input.ReadMessage((IMessage)(object)boardPb);
				BoardPb = boardPb;
				break;
			}
			case 242u:
			{
				PlacementItemPb placementItemPb = new PlacementItemPb();
				if (componentCase_ == ComponentOneofCase.PlacementItemPb)
				{
					placementItemPb.MergeFrom(PlacementItemPb);
				}
				input.ReadMessage((IMessage)(object)placementItemPb);
				PlacementItemPb = placementItemPb;
				break;
			}
			case 250u:
			{
				StateTagComponentPb stateTagComponentPb = new StateTagComponentPb();
				if (componentCase_ == ComponentOneofCase.StateTagComponentPb)
				{
					stateTagComponentPb.MergeFrom(StateTagComponentPb);
				}
				input.ReadMessage((IMessage)(object)stateTagComponentPb);
				StateTagComponentPb = stateTagComponentPb;
				break;
			}
			case 258u:
			{
				MonsterGachaDataPb monsterGachaDataPb = new MonsterGachaDataPb();
				if (componentCase_ == ComponentOneofCase.MonsterGachaDataPb)
				{
					monsterGachaDataPb.MergeFrom(MonsterGachaDataPb);
				}
				input.ReadMessage((IMessage)(object)monsterGachaDataPb);
				MonsterGachaDataPb = monsterGachaDataPb;
				break;
			}
			case 266u:
			{
				FanComponentPb fanComponentPb = new FanComponentPb();
				if (componentCase_ == ComponentOneofCase.FanComponentPb)
				{
					fanComponentPb.MergeFrom(FanComponentPb);
				}
				input.ReadMessage((IMessage)(object)fanComponentPb);
				FanComponentPb = fanComponentPb;
				break;
			}
			case 274u:
			{
				NpcPb npcPb = new NpcPb();
				if (componentCase_ == ComponentOneofCase.NpcPb)
				{
					npcPb.MergeFrom(NpcPb);
				}
				input.ReadMessage((IMessage)(object)npcPb);
				NpcPb = npcPb;
				break;
			}
			case 282u:
			{
				BubbleComponentPb bubbleComponentPb = new BubbleComponentPb();
				if (componentCase_ == ComponentOneofCase.BubbleComponent)
				{
					bubbleComponentPb.MergeFrom(BubbleComponent);
				}
				input.ReadMessage((IMessage)(object)bubbleComponentPb);
				BubbleComponent = bubbleComponentPb;
				break;
			}
			case 290u:
			{
				PatrolComponentPb patrolComponentPb = new PatrolComponentPb();
				if (componentCase_ == ComponentOneofCase.PatrolComponent)
				{
					patrolComponentPb.MergeFrom(PatrolComponent);
				}
				input.ReadMessage((IMessage)(object)patrolComponentPb);
				PatrolComponent = patrolComponentPb;
				break;
			}
			case 298u:
			{
				RangeComponentPb rangeComponentPb = new RangeComponentPb();
				if (componentCase_ == ComponentOneofCase.RangeComponent)
				{
					rangeComponentPb.MergeFrom(RangeComponent);
				}
				input.ReadMessage((IMessage)(object)rangeComponentPb);
				RangeComponent = rangeComponentPb;
				break;
			}
			case 306u:
			{
				PassiveSkillComponentPb passiveSkillComponentPb = new PassiveSkillComponentPb();
				if (componentCase_ == ComponentOneofCase.PassiveSkillComponentPb)
				{
					passiveSkillComponentPb.MergeFrom(PassiveSkillComponentPb);
				}
				input.ReadMessage((IMessage)(object)passiveSkillComponentPb);
				PassiveSkillComponentPb = passiveSkillComponentPb;
				break;
			}
			case 314u:
			{
				SkillComponentPb skillComponentPb = new SkillComponentPb();
				if (componentCase_ == ComponentOneofCase.SkillComponentPb)
				{
					skillComponentPb.MergeFrom(SkillComponentPb);
				}
				input.ReadMessage((IMessage)(object)skillComponentPb);
				SkillComponentPb = skillComponentPb;
				break;
			}
			case 322u:
			{
				DynamicAttachComponentPb dynamicAttachComponentPb = new DynamicAttachComponentPb();
				if (componentCase_ == ComponentOneofCase.DynamicAttachComponentPb)
				{
					dynamicAttachComponentPb.MergeFrom(DynamicAttachComponentPb);
				}
				input.ReadMessage((IMessage)(object)dynamicAttachComponentPb);
				DynamicAttachComponentPb = dynamicAttachComponentPb;
				break;
			}
			case 330u:
			{
				VarComponentPb varComponentPb = new VarComponentPb();
				if (componentCase_ == ComponentOneofCase.VarComponentPb)
				{
					varComponentPb.MergeFrom(VarComponentPb);
				}
				input.ReadMessage((IMessage)(object)varComponentPb);
				VarComponentPb = varComponentPb;
				break;
			}
			case 338u:
			{
				PlayerFollowerSelfComponentPb playerFollowerSelfComponentPb = new PlayerFollowerSelfComponentPb();
				if (componentCase_ == ComponentOneofCase.PlayerFollowerSelfComponentPb)
				{
					playerFollowerSelfComponentPb.MergeFrom(PlayerFollowerSelfComponentPb);
				}
				input.ReadMessage((IMessage)(object)playerFollowerSelfComponentPb);
				PlayerFollowerSelfComponentPb = playerFollowerSelfComponentPb;
				break;
			}
			case 346u:
			{
				SceneItemLifeCycleComponentPb sceneItemLifeCycleComponentPb = new SceneItemLifeCycleComponentPb();
				if (componentCase_ == ComponentOneofCase.SceneItemLifeCycleComponentPb)
				{
					sceneItemLifeCycleComponentPb.MergeFrom(SceneItemLifeCycleComponentPb);
				}
				input.ReadMessage((IMessage)(object)sceneItemLifeCycleComponentPb);
				SceneItemLifeCycleComponentPb = sceneItemLifeCycleComponentPb;
				break;
			}
			case 354u:
			{
				EntityBulletComponentPb entityBulletComponentPb = new EntityBulletComponentPb();
				if (componentCase_ == ComponentOneofCase.EntityBulletComponentPb)
				{
					entityBulletComponentPb.MergeFrom(EntityBulletComponentPb);
				}
				input.ReadMessage((IMessage)(object)entityBulletComponentPb);
				EntityBulletComponentPb = entityBulletComponentPb;
				break;
			}
			case 362u:
			{
				BuffProducerComponentPb buffProducerComponentPb = new BuffProducerComponentPb();
				if (componentCase_ == ComponentOneofCase.BuffProducerComponentPb)
				{
					buffProducerComponentPb.MergeFrom(BuffProducerComponentPb);
				}
				input.ReadMessage((IMessage)(object)buffProducerComponentPb);
				BuffProducerComponentPb = buffProducerComponentPb;
				break;
			}
			case 370u:
			{
				BuffConsumerComponentPb buffConsumerComponentPb = new BuffConsumerComponentPb();
				if (componentCase_ == ComponentOneofCase.BuffConsumerComponentPb)
				{
					buffConsumerComponentPb.MergeFrom(BuffConsumerComponentPb);
				}
				input.ReadMessage((IMessage)(object)buffConsumerComponentPb);
				BuffConsumerComponentPb = buffConsumerComponentPb;
				break;
			}
			case 378u:
			{
				SceneItemComponentPb sceneItemComponentPb = new SceneItemComponentPb();
				if (componentCase_ == ComponentOneofCase.SceneItemComponentPb)
				{
					sceneItemComponentPb.MergeFrom(SceneItemComponentPb);
				}
				input.ReadMessage((IMessage)(object)sceneItemComponentPb);
				SceneItemComponentPb = sceneItemComponentPb;
				break;
			}
			case 386u:
			{
				ShieldComponentPb shieldComponentPb = new ShieldComponentPb();
				if (componentCase_ == ComponentOneofCase.ShieldComponentPb)
				{
					shieldComponentPb.MergeFrom(ShieldComponentPb);
				}
				input.ReadMessage((IMessage)(object)shieldComponentPb);
				ShieldComponentPb = shieldComponentPb;
				break;
			}
			case 394u:
			{
				NpcPerformComponentPb npcPerformComponentPb = new NpcPerformComponentPb();
				if (componentCase_ == ComponentOneofCase.NpcPerformComponentPb)
				{
					npcPerformComponentPb.MergeFrom(NpcPerformComponentPb);
				}
				input.ReadMessage((IMessage)(object)npcPerformComponentPb);
				NpcPerformComponentPb = npcPerformComponentPb;
				break;
			}
			case 402u:
			{
				DependenceComponentPb dependenceComponentPb = new DependenceComponentPb();
				if (componentCase_ == ComponentOneofCase.DependenceComponentPb)
				{
					dependenceComponentPb.MergeFrom(DependenceComponentPb);
				}
				input.ReadMessage((IMessage)(object)dependenceComponentPb);
				DependenceComponentPb = dependenceComponentPb;
				break;
			}
			case 410u:
			{
				RenjuDataPb renjuDataPb = new RenjuDataPb();
				if (componentCase_ == ComponentOneofCase.RenjuDataPb)
				{
					renjuDataPb.MergeFrom(RenjuDataPb);
				}
				input.ReadMessage((IMessage)(object)renjuDataPb);
				RenjuDataPb = renjuDataPb;
				break;
			}
			case 418u:
			{
				AiRoleComponentPb aiRoleComponentPb = new AiRoleComponentPb();
				if (componentCase_ == ComponentOneofCase.AiRoleComponentPb)
				{
					aiRoleComponentPb.MergeFrom(AiRoleComponentPb);
				}
				input.ReadMessage((IMessage)(object)aiRoleComponentPb);
				AiRoleComponentPb = aiRoleComponentPb;
				break;
			}
			case 426u:
			{
				PlayerFollowersComponentPb playerFollowersComponentPb = new PlayerFollowersComponentPb();
				if (componentCase_ == ComponentOneofCase.PlayerFollowersComponentPb)
				{
					playerFollowersComponentPb.MergeFrom(PlayerFollowersComponentPb);
				}
				input.ReadMessage((IMessage)(object)playerFollowersComponentPb);
				PlayerFollowersComponentPb = playerFollowersComponentPb;
				break;
			}
			case 434u:
			{
				SceneItemAttributeComponentPb sceneItemAttributeComponentPb = new SceneItemAttributeComponentPb();
				if (componentCase_ == ComponentOneofCase.SceneItemAttributeComponentPb)
				{
					sceneItemAttributeComponentPb.MergeFrom(SceneItemAttributeComponentPb);
				}
				input.ReadMessage((IMessage)(object)sceneItemAttributeComponentPb);
				SceneItemAttributeComponentPb = sceneItemAttributeComponentPb;
				break;
			}
			case 442u:
			{
				PullingFoundationComponentPb pullingFoundationComponentPb = new PullingFoundationComponentPb();
				if (componentCase_ == ComponentOneofCase.PullingFoundationComponentPb)
				{
					pullingFoundationComponentPb.MergeFrom(PullingFoundationComponentPb);
				}
				input.ReadMessage((IMessage)(object)pullingFoundationComponentPb);
				PullingFoundationComponentPb = pullingFoundationComponentPb;
				break;
			}
			case 450u:
			{
				BatchBulletCastComponentPb batchBulletCastComponentPb = new BatchBulletCastComponentPb();
				if (componentCase_ == ComponentOneofCase.BatchBulletCastComponentPb)
				{
					batchBulletCastComponentPb.MergeFrom(BatchBulletCastComponentPb);
				}
				input.ReadMessage((IMessage)(object)batchBulletCastComponentPb);
				BatchBulletCastComponentPb = batchBulletCastComponentPb;
				break;
			}
			case 458u:
			{
				RoleWeaponSkinComponentPb roleWeaponSkinComponentPb = new RoleWeaponSkinComponentPb();
				if (componentCase_ == ComponentOneofCase.RoleWeaponSkinComponent)
				{
					roleWeaponSkinComponentPb.MergeFrom(RoleWeaponSkinComponent);
				}
				input.ReadMessage((IMessage)(object)roleWeaponSkinComponentPb);
				RoleWeaponSkinComponent = roleWeaponSkinComponentPb;
				break;
			}
			case 466u:
			{
				CombineEntityInfoPb combineEntityInfoPb = new CombineEntityInfoPb();
				if (componentCase_ == ComponentOneofCase.CombineEntityInfoPb)
				{
					combineEntityInfoPb.MergeFrom(CombineEntityInfoPb);
				}
				input.ReadMessage((IMessage)(object)combineEntityInfoPb);
				CombineEntityInfoPb = combineEntityInfoPb;
				break;
			}
			case 474u:
			{
				SceneItemAiComponentPb sceneItemAiComponentPb = new SceneItemAiComponentPb();
				if (componentCase_ == ComponentOneofCase.SceneItemAiComponentPb)
				{
					sceneItemAiComponentPb.MergeFrom(SceneItemAiComponentPb);
				}
				input.ReadMessage((IMessage)(object)sceneItemAiComponentPb);
				SceneItemAiComponentPb = sceneItemAiComponentPb;
				break;
			}
			case 482u:
			{
				AnimalCollectComponentPb animalCollectComponentPb = new AnimalCollectComponentPb();
				if (componentCase_ == ComponentOneofCase.AnimalCollectComponentPb)
				{
					animalCollectComponentPb.MergeFrom(AnimalCollectComponentPb);
				}
				input.ReadMessage((IMessage)(object)animalCollectComponentPb);
				AnimalCollectComponentPb = animalCollectComponentPb;
				break;
			}
			case 490u:
			{
				VehiclePassengerComponentPb vehiclePassengerComponentPb = new VehiclePassengerComponentPb();
				if (componentCase_ == ComponentOneofCase.VehiclePassengerComponentPb)
				{
					vehiclePassengerComponentPb.MergeFrom(VehiclePassengerComponentPb);
				}
				input.ReadMessage((IMessage)(object)vehiclePassengerComponentPb);
				VehiclePassengerComponentPb = vehiclePassengerComponentPb;
				break;
			}
			case 498u:
			{
				HookLockPointComponentPb hookLockPointComponentPb = new HookLockPointComponentPb();
				if (componentCase_ == ComponentOneofCase.HookLockPointComponentPb)
				{
					hookLockPointComponentPb.MergeFrom(HookLockPointComponentPb);
				}
				input.ReadMessage((IMessage)(object)hookLockPointComponentPb);
				HookLockPointComponentPb = hookLockPointComponentPb;
				break;
			}
			case 506u:
			{
				HackingComponentPb hackingComponentPb = new HackingComponentPb();
				if (componentCase_ == ComponentOneofCase.HackingComponentPb)
				{
					hackingComponentPb.MergeFrom(HackingComponentPb);
				}
				input.ReadMessage((IMessage)(object)hackingComponentPb);
				HackingComponentPb = hackingComponentPb;
				break;
			}
			case 514u:
			{
				HackTargetComponentPb hackTargetComponentPb = new HackTargetComponentPb();
				if (componentCase_ == ComponentOneofCase.HackTargetComponentPb)
				{
					hackTargetComponentPb.MergeFrom(HackTargetComponentPb);
				}
				input.ReadMessage((IMessage)(object)hackTargetComponentPb);
				HackTargetComponentPb = hackTargetComponentPb;
				break;
			}
			case 522u:
			{
				GravityFlipComponentPb gravityFlipComponentPb = new GravityFlipComponentPb();
				if (componentCase_ == ComponentOneofCase.GravityFlipComponentPb)
				{
					gravityFlipComponentPb.MergeFrom(GravityFlipComponentPb);
				}
				input.ReadMessage((IMessage)(object)gravityFlipComponentPb);
				GravityFlipComponentPb = gravityFlipComponentPb;
				break;
			}
			case 530u:
			{
				EntityMoveSplineComponentPb entityMoveSplineComponentPb = new EntityMoveSplineComponentPb();
				if (componentCase_ == ComponentOneofCase.EntityMoveSplineComponentPb)
				{
					entityMoveSplineComponentPb.MergeFrom(EntityMoveSplineComponentPb);
				}
				input.ReadMessage((IMessage)(object)entityMoveSplineComponentPb);
				EntityMoveSplineComponentPb = entityMoveSplineComponentPb;
				break;
			}
			case 538u:
			{
				EntityRewardItemPb entityRewardItemPb = new EntityRewardItemPb();
				if (componentCase_ == ComponentOneofCase.EntityRewardItemPb)
				{
					entityRewardItemPb.MergeFrom(EntityRewardItemPb);
				}
				input.ReadMessage((IMessage)(object)entityRewardItemPb);
				EntityRewardItemPb = entityRewardItemPb;
				break;
			}
			case 546u:
			{
				TemplateEntitySpawnerComponentPb templateEntitySpawnerComponentPb = new TemplateEntitySpawnerComponentPb();
				if (componentCase_ == ComponentOneofCase.TemplateEntitySpawnerComponentPb)
				{
					templateEntitySpawnerComponentPb.MergeFrom(TemplateEntitySpawnerComponentPb);
				}
				input.ReadMessage((IMessage)(object)templateEntitySpawnerComponentPb);
				TemplateEntitySpawnerComponentPb = templateEntitySpawnerComponentPb;
				break;
			}
			case 554u:
			{
				GridObjectComponentPb gridObjectComponentPb = new GridObjectComponentPb();
				if (componentCase_ == ComponentOneofCase.GridObjectComponentPb)
				{
					gridObjectComponentPb.MergeFrom(GridObjectComponentPb);
				}
				input.ReadMessage((IMessage)(object)gridObjectComponentPb);
				GridObjectComponentPb = gridObjectComponentPb;
				break;
			}
			case 562u:
			{
				SimpleCombatComponentPb simpleCombatComponentPb = new SimpleCombatComponentPb();
				if (componentCase_ == ComponentOneofCase.SimpleCombatComponentPb)
				{
					simpleCombatComponentPb.MergeFrom(SimpleCombatComponentPb);
				}
				input.ReadMessage((IMessage)(object)simpleCombatComponentPb);
				SimpleCombatComponentPb = simpleCombatComponentPb;
				break;
			}
			case 570u:
			{
				TrapDefenseComponentPb trapDefenseComponentPb = new TrapDefenseComponentPb();
				if (componentCase_ == ComponentOneofCase.TrapDefenseComponentPb)
				{
					trapDefenseComponentPb.MergeFrom(TrapDefenseComponentPb);
				}
				input.ReadMessage((IMessage)(object)trapDefenseComponentPb);
				TrapDefenseComponentPb = trapDefenseComponentPb;
				break;
			}
			case 578u:
			{
				HoldHandComponentPb holdHandComponentPb = new HoldHandComponentPb();
				if (componentCase_ == ComponentOneofCase.HoldHandComponentPb)
				{
					holdHandComponentPb.MergeFrom(HoldHandComponentPb);
				}
				input.ReadMessage((IMessage)(object)holdHandComponentPb);
				HoldHandComponentPb = holdHandComponentPb;
				break;
			}
			case 586u:
			{
				SceneItemEventListenerComponentPb sceneItemEventListenerComponentPb = new SceneItemEventListenerComponentPb();
				if (componentCase_ == ComponentOneofCase.ListenerComponentPb)
				{
					sceneItemEventListenerComponentPb.MergeFrom(ListenerComponentPb);
				}
				input.ReadMessage((IMessage)(object)sceneItemEventListenerComponentPb);
				ListenerComponentPb = sceneItemEventListenerComponentPb;
				break;
			}
			case 594u:
			{
				ActivityComponentPb activityComponentPb = new ActivityComponentPb();
				if (componentCase_ == ComponentOneofCase.ActivityComponentPb)
				{
					activityComponentPb.MergeFrom(ActivityComponentPb);
				}
				input.ReadMessage((IMessage)(object)activityComponentPb);
				ActivityComponentPb = activityComponentPb;
				break;
			}
			case 602u:
			{
				CalabashSkinComponentPb calabashSkinComponentPb = new CalabashSkinComponentPb();
				if (componentCase_ == ComponentOneofCase.CalabashSkinComponentPb)
				{
					calabashSkinComponentPb.MergeFrom(CalabashSkinComponentPb);
				}
				input.ReadMessage((IMessage)(object)calabashSkinComponentPb);
				CalabashSkinComponentPb = calabashSkinComponentPb;
				break;
			}
			case 610u:
			{
				HonamiStoryDropItemComponentPb honamiStoryDropItemComponentPb = new HonamiStoryDropItemComponentPb();
				if (componentCase_ == ComponentOneofCase.HonamiStoryDropItemComponentPb)
				{
					honamiStoryDropItemComponentPb.MergeFrom(HonamiStoryDropItemComponentPb);
				}
				input.ReadMessage((IMessage)(object)honamiStoryDropItemComponentPb);
				HonamiStoryDropItemComponentPb = honamiStoryDropItemComponentPb;
				break;
			}
			case 618u:
			{
				HonamiStoryEnhanceLevelComponentPb honamiStoryEnhanceLevelComponentPb = new HonamiStoryEnhanceLevelComponentPb();
				if (componentCase_ == ComponentOneofCase.HonamiStoryEnhanceLevelComponentPb)
				{
					honamiStoryEnhanceLevelComponentPb.MergeFrom(HonamiStoryEnhanceLevelComponentPb);
				}
				input.ReadMessage((IMessage)(object)honamiStoryEnhanceLevelComponentPb);
				HonamiStoryEnhanceLevelComponentPb = honamiStoryEnhanceLevelComponentPb;
				break;
			}
			case 626u:
			{
				MoveToPointComponentPb moveToPointComponentPb = new MoveToPointComponentPb();
				if (componentCase_ == ComponentOneofCase.MoveToPointComponentPb)
				{
					moveToPointComponentPb.MergeFrom(MoveToPointComponentPb);
				}
				input.ReadMessage((IMessage)(object)moveToPointComponentPb);
				MoveToPointComponentPb = moveToPointComponentPb;
				break;
			}
			case 634u:
			{
				RbBlockComponentPb rbBlockComponentPb = new RbBlockComponentPb();
				if (componentCase_ == ComponentOneofCase.RbBlockComponentPb)
				{
					rbBlockComponentPb.MergeFrom(RbBlockComponentPb);
				}
				input.ReadMessage((IMessage)(object)rbBlockComponentPb);
				RbBlockComponentPb = rbBlockComponentPb;
				break;
			}
			case 642u:
			{
				SunSpiritGearComponentPb sunSpiritGearComponentPb = new SunSpiritGearComponentPb();
				if (componentCase_ == ComponentOneofCase.SpiritGearComponentPb)
				{
					sunSpiritGearComponentPb.MergeFrom(SpiritGearComponentPb);
				}
				input.ReadMessage((IMessage)(object)sunSpiritGearComponentPb);
				SpiritGearComponentPb = sunSpiritGearComponentPb;
				break;
			}
			case 650u:
			{
				VehiclePb vehiclePb = new VehiclePb();
				if (componentCase_ == ComponentOneofCase.VehiclePb)
				{
					vehiclePb.MergeFrom(VehiclePb);
				}
				input.ReadMessage((IMessage)(object)vehiclePb);
				VehiclePb = vehiclePb;
				break;
			}
			case 658u:
			{
				RbFloorComponentPb rbFloorComponentPb = new RbFloorComponentPb();
				if (componentCase_ == ComponentOneofCase.RbFloorComponentPb)
				{
					rbFloorComponentPb.MergeFrom(RbFloorComponentPb);
				}
				input.ReadMessage((IMessage)(object)rbFloorComponentPb);
				RbFloorComponentPb = rbFloorComponentPb;
				break;
			}
			case 666u:
			{
				RbItemComponentPb rbItemComponentPb = new RbItemComponentPb();
				if (componentCase_ == ComponentOneofCase.RbItemComponentPb)
				{
					rbItemComponentPb.MergeFrom(RbItemComponentPb);
				}
				input.ReadMessage((IMessage)(object)rbItemComponentPb);
				RbItemComponentPb = rbItemComponentPb;
				break;
			}
			case 674u:
			{
				RoadNetworkComponentPb roadNetworkComponentPb = new RoadNetworkComponentPb();
				if (componentCase_ == ComponentOneofCase.RoadNetworkComponentPb)
				{
					roadNetworkComponentPb.MergeFrom(RoadNetworkComponentPb);
				}
				input.ReadMessage((IMessage)(object)roadNetworkComponentPb);
				RoadNetworkComponentPb = roadNetworkComponentPb;
				break;
			}
			case 682u:
			{
				FollowEntityComponentPb followEntityComponentPb = new FollowEntityComponentPb();
				if (componentCase_ == ComponentOneofCase.FollowEntityComponentPb)
				{
					followEntityComponentPb.MergeFrom(FollowEntityComponentPb);
				}
				input.ReadMessage((IMessage)(object)followEntityComponentPb);
				FollowEntityComponentPb = followEntityComponentPb;
				break;
			}
			case 690u:
			{
				MotorOutlookEquippedPb motorOutlookEquippedPb = new MotorOutlookEquippedPb();
				if (componentCase_ == ComponentOneofCase.MotorOutlookComponentPb)
				{
					motorOutlookEquippedPb.MergeFrom(MotorOutlookComponentPb);
				}
				input.ReadMessage((IMessage)(object)motorOutlookEquippedPb);
				MotorOutlookComponentPb = motorOutlookEquippedPb;
				break;
			}
			case 698u:
			{
				MotorDaCtxComponentPb motorDaCtxComponentPb = new MotorDaCtxComponentPb();
				if (componentCase_ == ComponentOneofCase.MotorDaCtxComponentPb)
				{
					motorDaCtxComponentPb.MergeFrom(MotorDaCtxComponentPb);
				}
				input.ReadMessage((IMessage)(object)motorDaCtxComponentPb);
				MotorDaCtxComponentPb = motorDaCtxComponentPb;
				break;
			}
			case 706u:
			{
				ExhibitionComponentPb exhibitionComponentPb = new ExhibitionComponentPb();
				if (componentCase_ == ComponentOneofCase.ExhibitionComponentPb)
				{
					exhibitionComponentPb.MergeFrom(ExhibitionComponentPb);
				}
				input.ReadMessage((IMessage)(object)exhibitionComponentPb);
				ExhibitionComponentPb = exhibitionComponentPb;
				break;
			}
			case 714u:
			{
				FurnitureComponentPb furnitureComponentPb = new FurnitureComponentPb();
				if (componentCase_ == ComponentOneofCase.FurnitureComponentPb)
				{
					furnitureComponentPb.MergeFrom(FurnitureComponentPb);
				}
				input.ReadMessage((IMessage)(object)furnitureComponentPb);
				FurnitureComponentPb = furnitureComponentPb;
				break;
			}
			case 722u:
			{
				OrnamentComponentPb ornamentComponentPb = new OrnamentComponentPb();
				if (componentCase_ == ComponentOneofCase.OrnamentComponentPb)
				{
					ornamentComponentPb.MergeFrom(OrnamentComponentPb);
				}
				input.ReadMessage((IMessage)(object)ornamentComponentPb);
				OrnamentComponentPb = ornamentComponentPb;
				break;
			}
			case 730u:
			{
				FlowerPollutionComponentPb flowerPollutionComponentPb = new FlowerPollutionComponentPb();
				if (componentCase_ == ComponentOneofCase.FlowerPollutionComponentPb)
				{
					flowerPollutionComponentPb.MergeFrom(FlowerPollutionComponentPb);
				}
				input.ReadMessage((IMessage)(object)flowerPollutionComponentPb);
				FlowerPollutionComponentPb = flowerPollutionComponentPb;
				break;
			}
			case 738u:
			{
				DollGrabMachineComponentPb dollGrabMachineComponentPb = new DollGrabMachineComponentPb();
				if (componentCase_ == ComponentOneofCase.DollGrabMachineComponentPb)
				{
					dollGrabMachineComponentPb.MergeFrom(DollGrabMachineComponentPb);
				}
				input.ReadMessage((IMessage)(object)dollGrabMachineComponentPb);
				DollGrabMachineComponentPb = dollGrabMachineComponentPb;
				break;
			}
			case 746u:
			{
				DollGrabShowcaseComponentPb dollGrabShowcaseComponentPb = new DollGrabShowcaseComponentPb();
				if (componentCase_ == ComponentOneofCase.DollGrabShowcaseComponentPb)
				{
					dollGrabShowcaseComponentPb.MergeFrom(DollGrabShowcaseComponentPb);
				}
				input.ReadMessage((IMessage)(object)dollGrabShowcaseComponentPb);
				DollGrabShowcaseComponentPb = dollGrabShowcaseComponentPb;
				break;
			}
			case 754u:
			{
				GpuEntityComponentPb gpuEntityComponentPb = new GpuEntityComponentPb();
				if (componentCase_ == ComponentOneofCase.GpuEntityComponentPb)
				{
					gpuEntityComponentPb.MergeFrom(GpuEntityComponentPb);
				}
				input.ReadMessage((IMessage)(object)gpuEntityComponentPb);
				GpuEntityComponentPb = gpuEntityComponentPb;
				break;
			}
			case 762u:
			{
				RoverRoguePortalComponentPb roverRoguePortalComponentPb = new RoverRoguePortalComponentPb();
				if (componentCase_ == ComponentOneofCase.RoverRoguePortalComponentPb)
				{
					roverRoguePortalComponentPb.MergeFrom(RoverRoguePortalComponentPb);
				}
				input.ReadMessage((IMessage)(object)roverRoguePortalComponentPb);
				RoverRoguePortalComponentPb = roverRoguePortalComponentPb;
				break;
			}
			case 778u:
			{
				ElementalHolderComponentPb elementalHolderComponentPb = new ElementalHolderComponentPb();
				if (componentCase_ == ComponentOneofCase.ElementalHolderComponentPb)
				{
					elementalHolderComponentPb.MergeFrom(ElementalHolderComponentPb);
				}
				input.ReadMessage((IMessage)(object)elementalHolderComponentPb);
				ElementalHolderComponentPb = elementalHolderComponentPb;
				break;
			}
			case 786u:
			{
				SkillAvatarComponentPb skillAvatarComponentPb = new SkillAvatarComponentPb();
				if (componentCase_ == ComponentOneofCase.SkillAvatarComponentPb)
				{
					skillAvatarComponentPb.MergeFrom(SkillAvatarComponentPb);
				}
				input.ReadMessage((IMessage)(object)skillAvatarComponentPb);
				SkillAvatarComponentPb = skillAvatarComponentPb;
				break;
			}
			case 794u:
			{
				EntityFoundationComponentPb entityFoundationComponentPb = new EntityFoundationComponentPb();
				if (componentCase_ == ComponentOneofCase.EntityFoundationComponentPb)
				{
					entityFoundationComponentPb.MergeFrom(EntityFoundationComponentPb);
				}
				input.ReadMessage((IMessage)(object)entityFoundationComponentPb);
				EntityFoundationComponentPb = entityFoundationComponentPb;
				break;
			}
			case 802u:
			{
				ContactShareBlackboardPb contactShareBlackboardPb = new ContactShareBlackboardPb();
				if (componentCase_ == ComponentOneofCase.ContactShareBlackboardPb)
				{
					contactShareBlackboardPb.MergeFrom(ContactShareBlackboardPb);
				}
				input.ReadMessage((IMessage)(object)contactShareBlackboardPb);
				ContactShareBlackboardPb = contactShareBlackboardPb;
				break;
			}
			case 810u:
			{
				SquadPropComponentPb squadPropComponentPb = new SquadPropComponentPb();
				if (componentCase_ == ComponentOneofCase.SquadPropComponentPb)
				{
					squadPropComponentPb.MergeFrom(SquadPropComponentPb);
				}
				input.ReadMessage((IMessage)(object)squadPropComponentPb);
				SquadPropComponentPb = squadPropComponentPb;
				break;
			}
			case 818u:
			{
				MechaComponentPb mechaComponentPb = new MechaComponentPb();
				if (componentCase_ == ComponentOneofCase.MechaComponentPb)
				{
					mechaComponentPb.MergeFrom(MechaComponentPb);
				}
				input.ReadMessage((IMessage)(object)mechaComponentPb);
				MechaComponentPb = mechaComponentPb;
				break;
			}
			case 826u:
			{
				ConnectorComponentPb connectorComponentPb = new ConnectorComponentPb();
				if (componentCase_ == ComponentOneofCase.ConnectorComponentPb)
				{
					connectorComponentPb.MergeFrom(ConnectorComponentPb);
				}
				input.ReadMessage((IMessage)(object)connectorComponentPb);
				ConnectorComponentPb = connectorComponentPb;
				break;
			}
			case 834u:
			{
				ExploreSkillInteractGroupComponentPb exploreSkillInteractGroupComponentPb = new ExploreSkillInteractGroupComponentPb();
				if (componentCase_ == ComponentOneofCase.ExploreSkillInteractGroupComponentPb)
				{
					exploreSkillInteractGroupComponentPb.MergeFrom(ExploreSkillInteractGroupComponentPb);
				}
				input.ReadMessage((IMessage)(object)exploreSkillInteractGroupComponentPb);
				ExploreSkillInteractGroupComponentPb = exploreSkillInteractGroupComponentPb;
				break;
			}
			case 842u:
			{
				EntityDecorationComponentPb entityDecorationComponentPb = new EntityDecorationComponentPb();
				if (componentCase_ == ComponentOneofCase.EntityDecorationComponentPb)
				{
					entityDecorationComponentPb.MergeFrom(EntityDecorationComponentPb);
				}
				input.ReadMessage((IMessage)(object)entityDecorationComponentPb);
				EntityDecorationComponentPb = entityDecorationComponentPb;
				break;
			}
			}
		}
	}
}
