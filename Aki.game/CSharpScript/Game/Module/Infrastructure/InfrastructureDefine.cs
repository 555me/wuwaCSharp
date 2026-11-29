using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureDefine
{
	public enum EMainMissionIndex
	{
		Quest,
		BuildTarget
	}

	public interface IInfrRoadData
	{
		int RoadId { get; set; }

		InfrStatusPb Status { get; set; }

		int CompleteTime { get; set; }

		int TotalGiftCount { get; set; }

		int LastGiftTime { get; set; }
	}

	public class InfrRoadData : IInfrRoadData
	{
		public int RoadId { get; set; }

		public InfrStatusPb Status
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int CompleteTime { get; set; }

		public int TotalGiftCount { get; set; }

		public int LastGiftTime { get; set; }
	}

	public interface IInfrLibraryTaskData
	{
		int TaskId { get; set; }

		int Target { get; set; }

		InfrTaskStatusPb Status { get; set; }
	}

	public class InfrLibraryTaskData : IInfrLibraryTaskData
	{
		public int TaskId { get; set; }

		public int Target { get; set; }

		public InfrTaskStatusPb Status
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}
	}

	public interface IInfrMaterialsDeliveryOpenParam
	{
		EMaterialDeliveryOpenSource OpenSource { get; set; }

		ActionInfrastructureItemDeliveryType DeliveryType { get; set; }

		int RoadId { get; set; }

		int? ActionId { get; set; }
	}

	public class InfrMaterialsDeliveryOpenParam : IInfrMaterialsDeliveryOpenParam
	{
		public EMaterialDeliveryOpenSource OpenSource { get; set; }

		public ActionInfrastructureItemDeliveryType DeliveryType
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int RoadId { get; set; }

		public int? ActionId { get; set; }
	}

	public interface IInfrRoadNetworkInfoOpenParam
	{
		IInfrMaterialsDeliveryOpenParam InfoParam { get; set; }

		Action BuildCb { get; set; }

		Action CloseCb { get; set; }
	}

	public class InfrRoadNetworkInfoOpenParam : IInfrRoadNetworkInfoOpenParam
	{
		public IInfrMaterialsDeliveryOpenParam InfoParam { get; set; }

		public Action BuildCb { get; set; }

		public Action CloseCb { get; set; }
	}

	public interface IInfrRoadNetworkOpenParam
	{
		ActionInfrastructureItemDeliveryType DeliveryType { get; set; }

		int RoadId { get; set; }

		bool? NeedPlayFinishSeq { get; set; }
	}

	public class InfrRoadNetworkOpenParam : IInfrRoadNetworkOpenParam
	{
		public ActionInfrastructureItemDeliveryType DeliveryType
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int RoadId { get; set; }

		public bool? NeedPlayFinishSeq { get; set; }
	}

	public interface IInfrSettleViewOpenParam
	{
		ActionInfrastructureItemDeliveryType DeliveryType { get; set; }

		int RoadId { get; set; }
	}

	public class InfrSettleViewOpenParam : IInfrSettleViewOpenParam
	{
		public ActionInfrastructureItemDeliveryType DeliveryType
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public int RoadId { get; set; }
	}

	public interface IInfrMainViewOpenParam
	{
		bool NeedFocusBuildQuest { get; set; }

		bool? NeedPlayBuildSuccessSeq { get; set; }

		IInfrSettleViewOpenParam? SettleInfo { get; set; }
	}

	public class InfrMainViewOpenParam : IInfrMainViewOpenParam
	{
		public bool NeedFocusBuildQuest { get; set; }

		public bool? NeedPlayBuildSuccessSeq { get; set; }

		public IInfrSettleViewOpenParam? SettleInfo { get; set; }
	}

	public interface IInfrShopOpenParam
	{
		EInfrViewOpenSource OpenSource { get; set; }
	}

	public class InfrShopOpenParam : IInfrShopOpenParam
	{
		public EInfrViewOpenSource OpenSource { get; set; }
	}

	public interface IInfrArchiveOpenParam
	{
		EInfrViewOpenSource OpenSource { get; set; }
	}

	public class InfrArchiveOpenParam : IInfrArchiveOpenParam
	{
		public EInfrViewOpenSource OpenSource { get; set; }
	}

	public interface IInfrLimitTaskOpenParam
	{
		EInfrViewOpenSource OpenSource { get; set; }
	}

	public class InfrLimitTaskOpenParam : IInfrLimitTaskOpenParam
	{
		public EInfrViewOpenSource OpenSource { get; set; }
	}

	public interface IInfrMaterialsDeliveryLockData
	{
		string LockDescriptionTextId { get; set; }

		string[]? LockDescriptionTextArgs { get; set; }
	}

	public class InfrMaterialsDeliveryLockData : IInfrMaterialsDeliveryLockData
	{
		public string LockDescriptionTextId { get; set; }

		public string[]? LockDescriptionTextArgs { get; set; }
	}

	public class InfrNoticeData
	{
		public int RoadId;

		public int PasserId;

		public int GiftCount;

		public long CreateTime;
	}

	public enum EInfrArchiveTabType
	{
		CollectCard,
		RoleCard
	}

	public enum EMaterialDeliveryOpenSource
	{
		RoadNetworkMap,
		BigWorld
	}

	public enum EInfrViewOpenSource
	{
		Activity,
		Main,
		Delivery
	}

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> difficultySpriteResourceId = new Dictionary<int, string>
	{
		{ 1, "SP_InfrastructureMapStar1" },
		{ 2, "SP_InfrastructureMapStar2" },
		{ 3, "SP_InfrastructureMapStar3" }
	};

	public const int MAX_INFR_MARK_INFO_LINE_NUM = 3;

	public const int INFR_BATTLE_MATERIAL_ID = 80700001;

	public const int INFR_COLLECTION_MATERIAL_ID = 80700002;

	public const int INFR_QUEST_MATERIAL_ID = 80700003;

	public const int INFR_SHOP_CURRENCY_ID = 80700004;

	public const int INFR_OBSERVATORY_MARK_ID = 342011;

	public const string INFR_ACTIVITY_MALE_TEXTURE = "/Game/Aki/UI/UIResources/Common/Image/BgCgBig/Activity/Activity30/ActivityInfrastructure/ActivityMain/T_AcivityMainMale.T_AcivityMainMale";

	public const string INFR_ACTIVITY_FEMALE_TEXTURE = "/Game/Aki/UI/UIResources/Common/Image/BgCgBig/Activity/Activity30/ActivityInfrastructure/ActivityMain/T_AcivityMainFemale.T_AcivityMainFemale";

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<InfrTaskStatusPb, EActivityRewardState> infrTaskStateToRewardStateResolver = new Dictionary<InfrTaskStatusPb, EActivityRewardState>
	{
		{
			(InfrTaskStatusPb)0,
			EActivityRewardState.Disabled
		},
		{
			(InfrTaskStatusPb)1,
			EActivityRewardState.Enable
		},
		{
			(InfrTaskStatusPb)2,
			EActivityRewardState.Claimed
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<InfrTaskStatusPb, string> infrTaskStateToRewardText = new Dictionary<InfrTaskStatusPb, string>
	{
		{
			(InfrTaskStatusPb)0,
			"CollectActivity_state_open"
		},
		{
			(InfrTaskStatusPb)1,
			"CollectActivity_state_CanRecive"
		},
		{
			(InfrTaskStatusPb)2,
			"CollectActivity_state_recived"
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> infrShopTabMenuName = new Dictionary<int, string>
	{
		{ 2, "BuildShop_Title_1" },
		{ 3, "BuildShop_Title_2" },
		{ 4, "BuildShop_Title_3" }
	};
}
