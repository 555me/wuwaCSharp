using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EnterInstContext : IMessage<EnterInstContext>, IMessage, IEquatable<EnterInstContext>, IDeepCloneable<EnterInstContext>, IBufferMessage
{
	public enum EnterCtxOneofCase
	{
		None,
		RoleTrialCtx,
		RoleTeachCtx,
		AdventureGuideCtx,
		RogueWhiteCatCtx,
		BossRushCtx,
		MowTowerCtx,
		RoleSkinTrialEnterCtx,
		SlashAndTowerCtx,
		BabelTowerCtx,
		PreOpenDetectionCtx,
		AbyssInstCtx,
		DangoMonopolyCtx,
		PhantomBattleEnterCtx,
		TrapDefenseCtx,
		FunPlayCtx,
		HonamiStoryEnterCtx,
		SurvivorsCtx,
		PhotoFightCtx,
		NewTowerClimbingCtx,
		MotorParkourCtx,
		GachaRoleDevelopInsCtx,
		MotorFightCtx,
		FlagChallengeCtx,
		RhythmCtx,
		PinballCtx,
		BossPilingCtx,
		KurotatoCtx,
		EdgeRunnerLordGymCtx,
		QuestRecallInstCtx,
		AdventureSilentCtx,
		RoverRogueInsCtx,
		DangoBrawlEnterCtx,
		DarkTideCtx,
		RecallInstMarkCtx,
		FarmGoldCtx,
		DiceGameInsCtx,
		RoleTowerCtx,
		MechaSyncCtx,
		LordGymEnterCtx
	}

	private UnknownFieldSet _unknownFields;

	public const int RoleTrialCtxFieldNumber = 1;

	public const int RoleTeachCtxFieldNumber = 2;

	public const int AdventureGuideCtxFieldNumber = 3;

	public const int RogueWhiteCatCtxFieldNumber = 4;

	public const int BossRushCtxFieldNumber = 5;

	public const int MowTowerCtxFieldNumber = 6;

	public const int RoleSkinTrialEnterCtxFieldNumber = 7;

	public const int SlashAndTowerCtxFieldNumber = 8;

	public const int BabelTowerCtxFieldNumber = 9;

	public const int PreOpenDetectionCtxFieldNumber = 10;

	public const int AbyssInstCtxFieldNumber = 11;

	public const int DangoMonopolyCtxFieldNumber = 12;

	public const int PhantomBattleEnterCtxFieldNumber = 13;

	public const int TrapDefenseCtxFieldNumber = 14;

	public const int FunPlayCtxFieldNumber = 15;

	public const int HonamiStoryEnterCtxFieldNumber = 16;

	public const int SurvivorsCtxFieldNumber = 17;

	public const int PhotoFightCtxFieldNumber = 18;

	public const int NewTowerClimbingCtxFieldNumber = 19;

	public const int MotorParkourCtxFieldNumber = 20;

	public const int GachaRoleDevelopInsCtxFieldNumber = 21;

	public const int MotorFightCtxFieldNumber = 22;

	public const int FlagChallengeCtxFieldNumber = 23;

	public const int RhythmCtxFieldNumber = 24;

	public const int PinballCtxFieldNumber = 25;

	public const int BossPilingCtxFieldNumber = 26;

	public const int KurotatoCtxFieldNumber = 27;

	public const int EdgeRunnerLordGymCtxFieldNumber = 28;

	public const int QuestRecallInstCtxFieldNumber = 29;

	public const int AdventureSilentCtxFieldNumber = 30;

	public const int RoverRogueInsCtxFieldNumber = 31;

	public const int DangoBrawlEnterCtxFieldNumber = 32;

	public const int DarkTideCtxFieldNumber = 33;

	public const int RecallInstMarkCtxFieldNumber = 34;

	public const int FarmGoldCtxFieldNumber = 35;

	public const int DiceGameInsCtxFieldNumber = 36;

	public const int RoleTowerCtxFieldNumber = 37;

	public const int MechaSyncCtxFieldNumber = 38;

	public const int LordGymEnterCtxFieldNumber = 39;

	private object enterCtx_;

	private EnterCtxOneofCase enterCtxCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTrialEnterCtx RoleTrialCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RoleTrialCtx)
			{
				return null;
			}
			return (RoleTrialEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RoleTrialCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTeachEnterCtx RoleTeachCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RoleTeachCtx)
			{
				return null;
			}
			return (RoleTeachEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RoleTeachCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureGuideCtx AdventureGuideCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.AdventureGuideCtx)
			{
				return null;
			}
			return (AdventureGuideCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.AdventureGuideCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWhiteCatCtx RogueWhiteCatCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RogueWhiteCatCtx)
			{
				return null;
			}
			return (RogueWhiteCatCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RogueWhiteCatCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushCtx BossRushCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.BossRushCtx)
			{
				return null;
			}
			return (BossRushCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.BossRushCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerCtx MowTowerCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.MowTowerCtx)
			{
				return null;
			}
			return (MowTowerCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.MowTowerCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinTrialEnterCtx RoleSkinTrialEnterCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RoleSkinTrialEnterCtx)
			{
				return null;
			}
			return (RoleSkinTrialEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RoleSkinTrialEnterCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SlashAndTowerCtx SlashAndTowerCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.SlashAndTowerCtx)
			{
				return null;
			}
			return (SlashAndTowerCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.SlashAndTowerCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelTowerCtx BabelTowerCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.BabelTowerCtx)
			{
				return null;
			}
			return (BabelTowerCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.BabelTowerCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreOpenDetectionCtx PreOpenDetectionCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.PreOpenDetectionCtx)
			{
				return null;
			}
			return (PreOpenDetectionCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.PreOpenDetectionCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssInstCtx AbyssInstCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.AbyssInstCtx)
			{
				return null;
			}
			return (AbyssInstCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.AbyssInstCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyCtx DangoMonopolyCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.DangoMonopolyCtx)
			{
				return null;
			}
			return (DangoMonopolyCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.DangoMonopolyCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEnterCtx PhantomBattleEnterCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.PhantomBattleEnterCtx)
			{
				return null;
			}
			return (PhantomBattleEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.PhantomBattleEnterCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseCtx TrapDefenseCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.TrapDefenseCtx)
			{
				return null;
			}
			return (TrapDefenseCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.TrapDefenseCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayCtx FunPlayCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.FunPlayCtx)
			{
				return null;
			}
			return (FunPlayCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.FunPlayCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEnterCtx HonamiStoryEnterCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.HonamiStoryEnterCtx)
			{
				return null;
			}
			return (HonamiStoryEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.HonamiStoryEnterCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsCtx SurvivorsCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.SurvivorsCtx)
			{
				return null;
			}
			return (SurvivorsCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.SurvivorsCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoFightCtx PhotoFightCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.PhotoFightCtx)
			{
				return null;
			}
			return (PhotoFightCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.PhotoFightCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingCtx NewTowerClimbingCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.NewTowerClimbingCtx)
			{
				return null;
			}
			return (NewTowerClimbingCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.NewTowerClimbingCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourCtx MotorParkourCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.MotorParkourCtx)
			{
				return null;
			}
			return (MotorParkourCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.MotorParkourCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRoleDevelopInsCtx GachaRoleDevelopInsCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.GachaRoleDevelopInsCtx)
			{
				return null;
			}
			return (GachaRoleDevelopInsCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.GachaRoleDevelopInsCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightCtx MotorFightCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.MotorFightCtx)
			{
				return null;
			}
			return (MotorFightCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.MotorFightCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeCtx FlagChallengeCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.FlagChallengeCtx)
			{
				return null;
			}
			return (FlagChallengeCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.FlagChallengeCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmCtx RhythmCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RhythmCtx)
			{
				return null;
			}
			return (RhythmCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RhythmCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballCtx PinballCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.PinballCtx)
			{
				return null;
			}
			return (PinballCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.PinballCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingCtx BossPilingCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.BossPilingCtx)
			{
				return null;
			}
			return (BossPilingCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.BossPilingCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoCtx KurotatoCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.KurotatoCtx)
			{
				return null;
			}
			return (KurotatoCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.KurotatoCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EdgeRunnerLordGymCtx EdgeRunnerLordGymCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.EdgeRunnerLordGymCtx)
			{
				return null;
			}
			return (EdgeRunnerLordGymCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.EdgeRunnerLordGymCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstCtx QuestRecallInstCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.QuestRecallInstCtx)
			{
				return null;
			}
			return (QuestRecallInstCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.QuestRecallInstCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureSilentCtx AdventureSilentCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.AdventureSilentCtx)
			{
				return null;
			}
			return (AdventureSilentCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.AdventureSilentCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInsCtx RoverRogueInsCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RoverRogueInsCtx)
			{
				return null;
			}
			return (RoverRogueInsCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RoverRogueInsCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEnterCtx DangoBrawlEnterCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.DangoBrawlEnterCtx)
			{
				return null;
			}
			return (DangoBrawlEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.DangoBrawlEnterCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DarkTideEnterCtx DarkTideCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.DarkTideCtx)
			{
				return null;
			}
			return (DarkTideEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.DarkTideCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestRecallInstMarkCtx RecallInstMarkCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RecallInstMarkCtx)
			{
				return null;
			}
			return (QuestRecallInstMarkCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RecallInstMarkCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldCtx FarmGoldCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.FarmGoldCtx)
			{
				return null;
			}
			return (FarmGoldCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.FarmGoldCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameInstanceContext DiceGameInsCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.DiceGameInsCtx)
			{
				return null;
			}
			return (DiceGameInstanceContext)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.DiceGameInsCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerCtx RoleTowerCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.RoleTowerCtx)
			{
				return null;
			}
			return (RoleTowerCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.RoleTowerCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncCtx MechaSyncCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.MechaSyncCtx)
			{
				return null;
			}
			return (MechaSyncCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.MechaSyncCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LordGymEnterCtx LordGymEnterCtx
	{
		get
		{
			if (enterCtxCase_ != EnterCtxOneofCase.LordGymEnterCtx)
			{
				return null;
			}
			return (LordGymEnterCtx)enterCtx_;
		}
		set
		{
			enterCtx_ = value;
			enterCtxCase_ = ((value != null) ? EnterCtxOneofCase.LordGymEnterCtx : EnterCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterCtxOneofCase EnterCtxCase => enterCtxCase_;

	public static EnterInstContext Create()
	{
		return new EnterInstContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstContext(EnterInstContext other)
		: this()
	{
		switch (other.EnterCtxCase)
		{
		case EnterCtxOneofCase.RoleTrialCtx:
			RoleTrialCtx = other.RoleTrialCtx.Clone();
			break;
		case EnterCtxOneofCase.RoleTeachCtx:
			RoleTeachCtx = other.RoleTeachCtx.Clone();
			break;
		case EnterCtxOneofCase.AdventureGuideCtx:
			AdventureGuideCtx = other.AdventureGuideCtx.Clone();
			break;
		case EnterCtxOneofCase.RogueWhiteCatCtx:
			RogueWhiteCatCtx = other.RogueWhiteCatCtx.Clone();
			break;
		case EnterCtxOneofCase.BossRushCtx:
			BossRushCtx = other.BossRushCtx.Clone();
			break;
		case EnterCtxOneofCase.MowTowerCtx:
			MowTowerCtx = other.MowTowerCtx.Clone();
			break;
		case EnterCtxOneofCase.RoleSkinTrialEnterCtx:
			RoleSkinTrialEnterCtx = other.RoleSkinTrialEnterCtx.Clone();
			break;
		case EnterCtxOneofCase.SlashAndTowerCtx:
			SlashAndTowerCtx = other.SlashAndTowerCtx.Clone();
			break;
		case EnterCtxOneofCase.BabelTowerCtx:
			BabelTowerCtx = other.BabelTowerCtx.Clone();
			break;
		case EnterCtxOneofCase.PreOpenDetectionCtx:
			PreOpenDetectionCtx = other.PreOpenDetectionCtx.Clone();
			break;
		case EnterCtxOneofCase.AbyssInstCtx:
			AbyssInstCtx = other.AbyssInstCtx.Clone();
			break;
		case EnterCtxOneofCase.DangoMonopolyCtx:
			DangoMonopolyCtx = other.DangoMonopolyCtx.Clone();
			break;
		case EnterCtxOneofCase.PhantomBattleEnterCtx:
			PhantomBattleEnterCtx = other.PhantomBattleEnterCtx.Clone();
			break;
		case EnterCtxOneofCase.TrapDefenseCtx:
			TrapDefenseCtx = other.TrapDefenseCtx.Clone();
			break;
		case EnterCtxOneofCase.FunPlayCtx:
			FunPlayCtx = other.FunPlayCtx.Clone();
			break;
		case EnterCtxOneofCase.HonamiStoryEnterCtx:
			HonamiStoryEnterCtx = other.HonamiStoryEnterCtx.Clone();
			break;
		case EnterCtxOneofCase.SurvivorsCtx:
			SurvivorsCtx = other.SurvivorsCtx.Clone();
			break;
		case EnterCtxOneofCase.PhotoFightCtx:
			PhotoFightCtx = other.PhotoFightCtx.Clone();
			break;
		case EnterCtxOneofCase.NewTowerClimbingCtx:
			NewTowerClimbingCtx = other.NewTowerClimbingCtx.Clone();
			break;
		case EnterCtxOneofCase.MotorParkourCtx:
			MotorParkourCtx = other.MotorParkourCtx.Clone();
			break;
		case EnterCtxOneofCase.GachaRoleDevelopInsCtx:
			GachaRoleDevelopInsCtx = other.GachaRoleDevelopInsCtx.Clone();
			break;
		case EnterCtxOneofCase.MotorFightCtx:
			MotorFightCtx = other.MotorFightCtx.Clone();
			break;
		case EnterCtxOneofCase.FlagChallengeCtx:
			FlagChallengeCtx = other.FlagChallengeCtx.Clone();
			break;
		case EnterCtxOneofCase.RhythmCtx:
			RhythmCtx = other.RhythmCtx.Clone();
			break;
		case EnterCtxOneofCase.PinballCtx:
			PinballCtx = other.PinballCtx.Clone();
			break;
		case EnterCtxOneofCase.BossPilingCtx:
			BossPilingCtx = other.BossPilingCtx.Clone();
			break;
		case EnterCtxOneofCase.KurotatoCtx:
			KurotatoCtx = other.KurotatoCtx.Clone();
			break;
		case EnterCtxOneofCase.EdgeRunnerLordGymCtx:
			EdgeRunnerLordGymCtx = other.EdgeRunnerLordGymCtx.Clone();
			break;
		case EnterCtxOneofCase.QuestRecallInstCtx:
			QuestRecallInstCtx = other.QuestRecallInstCtx.Clone();
			break;
		case EnterCtxOneofCase.AdventureSilentCtx:
			AdventureSilentCtx = other.AdventureSilentCtx.Clone();
			break;
		case EnterCtxOneofCase.RoverRogueInsCtx:
			RoverRogueInsCtx = other.RoverRogueInsCtx.Clone();
			break;
		case EnterCtxOneofCase.DangoBrawlEnterCtx:
			DangoBrawlEnterCtx = other.DangoBrawlEnterCtx.Clone();
			break;
		case EnterCtxOneofCase.DarkTideCtx:
			DarkTideCtx = other.DarkTideCtx.Clone();
			break;
		case EnterCtxOneofCase.RecallInstMarkCtx:
			RecallInstMarkCtx = other.RecallInstMarkCtx.Clone();
			break;
		case EnterCtxOneofCase.FarmGoldCtx:
			FarmGoldCtx = other.FarmGoldCtx.Clone();
			break;
		case EnterCtxOneofCase.DiceGameInsCtx:
			DiceGameInsCtx = other.DiceGameInsCtx.Clone();
			break;
		case EnterCtxOneofCase.RoleTowerCtx:
			RoleTowerCtx = other.RoleTowerCtx.Clone();
			break;
		case EnterCtxOneofCase.MechaSyncCtx:
			MechaSyncCtx = other.MechaSyncCtx.Clone();
			break;
		case EnterCtxOneofCase.LordGymEnterCtx:
			LordGymEnterCtx = other.LordGymEnterCtx.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterInstContext Clone()
	{
		return new EnterInstContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEnterCtx()
	{
		enterCtxCase_ = EnterCtxOneofCase.None;
		enterCtx_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnterInstContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnterInstContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleTrialCtx, other.RoleTrialCtx))
		{
			return false;
		}
		if (!object.Equals(RoleTeachCtx, other.RoleTeachCtx))
		{
			return false;
		}
		if (!object.Equals(AdventureGuideCtx, other.AdventureGuideCtx))
		{
			return false;
		}
		if (!object.Equals(RogueWhiteCatCtx, other.RogueWhiteCatCtx))
		{
			return false;
		}
		if (!object.Equals(BossRushCtx, other.BossRushCtx))
		{
			return false;
		}
		if (!object.Equals(MowTowerCtx, other.MowTowerCtx))
		{
			return false;
		}
		if (!object.Equals(RoleSkinTrialEnterCtx, other.RoleSkinTrialEnterCtx))
		{
			return false;
		}
		if (!object.Equals(SlashAndTowerCtx, other.SlashAndTowerCtx))
		{
			return false;
		}
		if (!object.Equals(BabelTowerCtx, other.BabelTowerCtx))
		{
			return false;
		}
		if (!object.Equals(PreOpenDetectionCtx, other.PreOpenDetectionCtx))
		{
			return false;
		}
		if (!object.Equals(AbyssInstCtx, other.AbyssInstCtx))
		{
			return false;
		}
		if (!object.Equals(DangoMonopolyCtx, other.DangoMonopolyCtx))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleEnterCtx, other.PhantomBattleEnterCtx))
		{
			return false;
		}
		if (!object.Equals(TrapDefenseCtx, other.TrapDefenseCtx))
		{
			return false;
		}
		if (!object.Equals(FunPlayCtx, other.FunPlayCtx))
		{
			return false;
		}
		if (!object.Equals(HonamiStoryEnterCtx, other.HonamiStoryEnterCtx))
		{
			return false;
		}
		if (!object.Equals(SurvivorsCtx, other.SurvivorsCtx))
		{
			return false;
		}
		if (!object.Equals(PhotoFightCtx, other.PhotoFightCtx))
		{
			return false;
		}
		if (!object.Equals(NewTowerClimbingCtx, other.NewTowerClimbingCtx))
		{
			return false;
		}
		if (!object.Equals(MotorParkourCtx, other.MotorParkourCtx))
		{
			return false;
		}
		if (!object.Equals(GachaRoleDevelopInsCtx, other.GachaRoleDevelopInsCtx))
		{
			return false;
		}
		if (!object.Equals(MotorFightCtx, other.MotorFightCtx))
		{
			return false;
		}
		if (!object.Equals(FlagChallengeCtx, other.FlagChallengeCtx))
		{
			return false;
		}
		if (!object.Equals(RhythmCtx, other.RhythmCtx))
		{
			return false;
		}
		if (!object.Equals(PinballCtx, other.PinballCtx))
		{
			return false;
		}
		if (!object.Equals(BossPilingCtx, other.BossPilingCtx))
		{
			return false;
		}
		if (!object.Equals(KurotatoCtx, other.KurotatoCtx))
		{
			return false;
		}
		if (!object.Equals(EdgeRunnerLordGymCtx, other.EdgeRunnerLordGymCtx))
		{
			return false;
		}
		if (!object.Equals(QuestRecallInstCtx, other.QuestRecallInstCtx))
		{
			return false;
		}
		if (!object.Equals(AdventureSilentCtx, other.AdventureSilentCtx))
		{
			return false;
		}
		if (!object.Equals(RoverRogueInsCtx, other.RoverRogueInsCtx))
		{
			return false;
		}
		if (!object.Equals(DangoBrawlEnterCtx, other.DangoBrawlEnterCtx))
		{
			return false;
		}
		if (!object.Equals(DarkTideCtx, other.DarkTideCtx))
		{
			return false;
		}
		if (!object.Equals(RecallInstMarkCtx, other.RecallInstMarkCtx))
		{
			return false;
		}
		if (!object.Equals(FarmGoldCtx, other.FarmGoldCtx))
		{
			return false;
		}
		if (!object.Equals(DiceGameInsCtx, other.DiceGameInsCtx))
		{
			return false;
		}
		if (!object.Equals(RoleTowerCtx, other.RoleTowerCtx))
		{
			return false;
		}
		if (!object.Equals(MechaSyncCtx, other.MechaSyncCtx))
		{
			return false;
		}
		if (!object.Equals(LordGymEnterCtx, other.LordGymEnterCtx))
		{
			return false;
		}
		if (EnterCtxCase != other.EnterCtxCase)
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
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTrialCtx)
		{
			num ^= RoleTrialCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTeachCtx)
		{
			num ^= RoleTeachCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AdventureGuideCtx)
		{
			num ^= AdventureGuideCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RogueWhiteCatCtx)
		{
			num ^= RogueWhiteCatCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BossRushCtx)
		{
			num ^= BossRushCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MowTowerCtx)
		{
			num ^= MowTowerCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleSkinTrialEnterCtx)
		{
			num ^= RoleSkinTrialEnterCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.SlashAndTowerCtx)
		{
			num ^= SlashAndTowerCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BabelTowerCtx)
		{
			num ^= BabelTowerCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PreOpenDetectionCtx)
		{
			num ^= PreOpenDetectionCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AbyssInstCtx)
		{
			num ^= AbyssInstCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DangoMonopolyCtx)
		{
			num ^= DangoMonopolyCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PhantomBattleEnterCtx)
		{
			num ^= PhantomBattleEnterCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.TrapDefenseCtx)
		{
			num ^= TrapDefenseCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FunPlayCtx)
		{
			num ^= FunPlayCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.HonamiStoryEnterCtx)
		{
			num ^= HonamiStoryEnterCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.SurvivorsCtx)
		{
			num ^= SurvivorsCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PhotoFightCtx)
		{
			num ^= PhotoFightCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.NewTowerClimbingCtx)
		{
			num ^= NewTowerClimbingCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MotorParkourCtx)
		{
			num ^= MotorParkourCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.GachaRoleDevelopInsCtx)
		{
			num ^= GachaRoleDevelopInsCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MotorFightCtx)
		{
			num ^= MotorFightCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FlagChallengeCtx)
		{
			num ^= FlagChallengeCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RhythmCtx)
		{
			num ^= RhythmCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PinballCtx)
		{
			num ^= PinballCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BossPilingCtx)
		{
			num ^= BossPilingCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.KurotatoCtx)
		{
			num ^= KurotatoCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.EdgeRunnerLordGymCtx)
		{
			num ^= EdgeRunnerLordGymCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.QuestRecallInstCtx)
		{
			num ^= QuestRecallInstCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AdventureSilentCtx)
		{
			num ^= AdventureSilentCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoverRogueInsCtx)
		{
			num ^= RoverRogueInsCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DangoBrawlEnterCtx)
		{
			num ^= DangoBrawlEnterCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DarkTideCtx)
		{
			num ^= DarkTideCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RecallInstMarkCtx)
		{
			num ^= RecallInstMarkCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FarmGoldCtx)
		{
			num ^= FarmGoldCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DiceGameInsCtx)
		{
			num ^= DiceGameInsCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTowerCtx)
		{
			num ^= RoleTowerCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MechaSyncCtx)
		{
			num ^= MechaSyncCtx.GetHashCode();
		}
		if (enterCtxCase_ == EnterCtxOneofCase.LordGymEnterCtx)
		{
			num ^= LordGymEnterCtx.GetHashCode();
		}
		num ^= (int)enterCtxCase_;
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
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTrialCtx)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RoleTrialCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTeachCtx)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RoleTeachCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AdventureGuideCtx)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)AdventureGuideCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RogueWhiteCatCtx)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RogueWhiteCatCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BossRushCtx)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)BossRushCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MowTowerCtx)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)MowTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleSkinTrialEnterCtx)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)RoleSkinTrialEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.SlashAndTowerCtx)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)SlashAndTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BabelTowerCtx)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)BabelTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PreOpenDetectionCtx)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PreOpenDetectionCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AbyssInstCtx)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)AbyssInstCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DangoMonopolyCtx)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)DangoMonopolyCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PhantomBattleEnterCtx)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PhantomBattleEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.TrapDefenseCtx)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)TrapDefenseCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FunPlayCtx)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)FunPlayCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.HonamiStoryEnterCtx)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)HonamiStoryEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.SurvivorsCtx)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)SurvivorsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PhotoFightCtx)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)PhotoFightCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.NewTowerClimbingCtx)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)NewTowerClimbingCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MotorParkourCtx)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)MotorParkourCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.GachaRoleDevelopInsCtx)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)GachaRoleDevelopInsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MotorFightCtx)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)MotorFightCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FlagChallengeCtx)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)FlagChallengeCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RhythmCtx)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)RhythmCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PinballCtx)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)PinballCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BossPilingCtx)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)BossPilingCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.KurotatoCtx)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)KurotatoCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.EdgeRunnerLordGymCtx)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)EdgeRunnerLordGymCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.QuestRecallInstCtx)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)QuestRecallInstCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AdventureSilentCtx)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)AdventureSilentCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoverRogueInsCtx)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)RoverRogueInsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DangoBrawlEnterCtx)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)DangoBrawlEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DarkTideCtx)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)DarkTideCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RecallInstMarkCtx)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)RecallInstMarkCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FarmGoldCtx)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)FarmGoldCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DiceGameInsCtx)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)DiceGameInsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTowerCtx)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)RoleTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MechaSyncCtx)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)MechaSyncCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.LordGymEnterCtx)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)LordGymEnterCtx);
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
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTrialCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTrialCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTeachCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTeachCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AdventureGuideCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AdventureGuideCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RogueWhiteCatCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWhiteCatCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BossRushCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BossRushCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MowTowerCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MowTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleSkinTrialEnterCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleSkinTrialEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.SlashAndTowerCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SlashAndTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BabelTowerCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BabelTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PreOpenDetectionCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreOpenDetectionCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AbyssInstCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AbyssInstCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DangoMonopolyCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DangoMonopolyCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PhantomBattleEnterCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.TrapDefenseCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrapDefenseCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FunPlayCtx)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FunPlayCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.HonamiStoryEnterCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.SurvivorsCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PhotoFightCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhotoFightCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.NewTowerClimbingCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewTowerClimbingCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MotorParkourCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorParkourCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.GachaRoleDevelopInsCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GachaRoleDevelopInsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MotorFightCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorFightCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FlagChallengeCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlagChallengeCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RhythmCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RhythmCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.PinballCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PinballCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.BossPilingCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BossPilingCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.KurotatoCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)KurotatoCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.EdgeRunnerLordGymCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EdgeRunnerLordGymCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.QuestRecallInstCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)QuestRecallInstCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.AdventureSilentCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AdventureSilentCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoverRogueInsCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoverRogueInsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DangoBrawlEnterCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DangoBrawlEnterCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DarkTideCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DarkTideCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RecallInstMarkCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RecallInstMarkCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.FarmGoldCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FarmGoldCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.DiceGameInsCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiceGameInsCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.RoleTowerCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleTowerCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.MechaSyncCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MechaSyncCtx);
		}
		if (enterCtxCase_ == EnterCtxOneofCase.LordGymEnterCtx)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LordGymEnterCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnterInstContext other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.EnterCtxCase)
		{
		case EnterCtxOneofCase.RoleTrialCtx:
			if (RoleTrialCtx == null)
			{
				RoleTrialCtx = new RoleTrialEnterCtx();
			}
			RoleTrialCtx.MergeFrom(other.RoleTrialCtx);
			break;
		case EnterCtxOneofCase.RoleTeachCtx:
			if (RoleTeachCtx == null)
			{
				RoleTeachCtx = new RoleTeachEnterCtx();
			}
			RoleTeachCtx.MergeFrom(other.RoleTeachCtx);
			break;
		case EnterCtxOneofCase.AdventureGuideCtx:
			if (AdventureGuideCtx == null)
			{
				AdventureGuideCtx = new AdventureGuideCtx();
			}
			AdventureGuideCtx.MergeFrom(other.AdventureGuideCtx);
			break;
		case EnterCtxOneofCase.RogueWhiteCatCtx:
			if (RogueWhiteCatCtx == null)
			{
				RogueWhiteCatCtx = new RogueWhiteCatCtx();
			}
			RogueWhiteCatCtx.MergeFrom(other.RogueWhiteCatCtx);
			break;
		case EnterCtxOneofCase.BossRushCtx:
			if (BossRushCtx == null)
			{
				BossRushCtx = new BossRushCtx();
			}
			BossRushCtx.MergeFrom(other.BossRushCtx);
			break;
		case EnterCtxOneofCase.MowTowerCtx:
			if (MowTowerCtx == null)
			{
				MowTowerCtx = new MowTowerCtx();
			}
			MowTowerCtx.MergeFrom(other.MowTowerCtx);
			break;
		case EnterCtxOneofCase.RoleSkinTrialEnterCtx:
			if (RoleSkinTrialEnterCtx == null)
			{
				RoleSkinTrialEnterCtx = new RoleSkinTrialEnterCtx();
			}
			RoleSkinTrialEnterCtx.MergeFrom(other.RoleSkinTrialEnterCtx);
			break;
		case EnterCtxOneofCase.SlashAndTowerCtx:
			if (SlashAndTowerCtx == null)
			{
				SlashAndTowerCtx = new SlashAndTowerCtx();
			}
			SlashAndTowerCtx.MergeFrom(other.SlashAndTowerCtx);
			break;
		case EnterCtxOneofCase.BabelTowerCtx:
			if (BabelTowerCtx == null)
			{
				BabelTowerCtx = new BabelTowerCtx();
			}
			BabelTowerCtx.MergeFrom(other.BabelTowerCtx);
			break;
		case EnterCtxOneofCase.PreOpenDetectionCtx:
			if (PreOpenDetectionCtx == null)
			{
				PreOpenDetectionCtx = new PreOpenDetectionCtx();
			}
			PreOpenDetectionCtx.MergeFrom(other.PreOpenDetectionCtx);
			break;
		case EnterCtxOneofCase.AbyssInstCtx:
			if (AbyssInstCtx == null)
			{
				AbyssInstCtx = new AbyssInstCtx();
			}
			AbyssInstCtx.MergeFrom(other.AbyssInstCtx);
			break;
		case EnterCtxOneofCase.DangoMonopolyCtx:
			if (DangoMonopolyCtx == null)
			{
				DangoMonopolyCtx = new DangoMonopolyCtx();
			}
			DangoMonopolyCtx.MergeFrom(other.DangoMonopolyCtx);
			break;
		case EnterCtxOneofCase.PhantomBattleEnterCtx:
			if (PhantomBattleEnterCtx == null)
			{
				PhantomBattleEnterCtx = new PhantomBattleEnterCtx();
			}
			PhantomBattleEnterCtx.MergeFrom(other.PhantomBattleEnterCtx);
			break;
		case EnterCtxOneofCase.TrapDefenseCtx:
			if (TrapDefenseCtx == null)
			{
				TrapDefenseCtx = new TrapDefenseCtx();
			}
			TrapDefenseCtx.MergeFrom(other.TrapDefenseCtx);
			break;
		case EnterCtxOneofCase.FunPlayCtx:
			if (FunPlayCtx == null)
			{
				FunPlayCtx = new FunPlayCtx();
			}
			FunPlayCtx.MergeFrom(other.FunPlayCtx);
			break;
		case EnterCtxOneofCase.HonamiStoryEnterCtx:
			if (HonamiStoryEnterCtx == null)
			{
				HonamiStoryEnterCtx = new HonamiStoryEnterCtx();
			}
			HonamiStoryEnterCtx.MergeFrom(other.HonamiStoryEnterCtx);
			break;
		case EnterCtxOneofCase.SurvivorsCtx:
			if (SurvivorsCtx == null)
			{
				SurvivorsCtx = new SurvivorsCtx();
			}
			SurvivorsCtx.MergeFrom(other.SurvivorsCtx);
			break;
		case EnterCtxOneofCase.PhotoFightCtx:
			if (PhotoFightCtx == null)
			{
				PhotoFightCtx = new PhotoFightCtx();
			}
			PhotoFightCtx.MergeFrom(other.PhotoFightCtx);
			break;
		case EnterCtxOneofCase.NewTowerClimbingCtx:
			if (NewTowerClimbingCtx == null)
			{
				NewTowerClimbingCtx = new NewTowerClimbingCtx();
			}
			NewTowerClimbingCtx.MergeFrom(other.NewTowerClimbingCtx);
			break;
		case EnterCtxOneofCase.MotorParkourCtx:
			if (MotorParkourCtx == null)
			{
				MotorParkourCtx = new MotorParkourCtx();
			}
			MotorParkourCtx.MergeFrom(other.MotorParkourCtx);
			break;
		case EnterCtxOneofCase.GachaRoleDevelopInsCtx:
			if (GachaRoleDevelopInsCtx == null)
			{
				GachaRoleDevelopInsCtx = new GachaRoleDevelopInsCtx();
			}
			GachaRoleDevelopInsCtx.MergeFrom(other.GachaRoleDevelopInsCtx);
			break;
		case EnterCtxOneofCase.MotorFightCtx:
			if (MotorFightCtx == null)
			{
				MotorFightCtx = new MotorFightCtx();
			}
			MotorFightCtx.MergeFrom(other.MotorFightCtx);
			break;
		case EnterCtxOneofCase.FlagChallengeCtx:
			if (FlagChallengeCtx == null)
			{
				FlagChallengeCtx = new FlagChallengeCtx();
			}
			FlagChallengeCtx.MergeFrom(other.FlagChallengeCtx);
			break;
		case EnterCtxOneofCase.RhythmCtx:
			if (RhythmCtx == null)
			{
				RhythmCtx = new RhythmCtx();
			}
			RhythmCtx.MergeFrom(other.RhythmCtx);
			break;
		case EnterCtxOneofCase.PinballCtx:
			if (PinballCtx == null)
			{
				PinballCtx = new PinballCtx();
			}
			PinballCtx.MergeFrom(other.PinballCtx);
			break;
		case EnterCtxOneofCase.BossPilingCtx:
			if (BossPilingCtx == null)
			{
				BossPilingCtx = new BossPilingCtx();
			}
			BossPilingCtx.MergeFrom(other.BossPilingCtx);
			break;
		case EnterCtxOneofCase.KurotatoCtx:
			if (KurotatoCtx == null)
			{
				KurotatoCtx = new KurotatoCtx();
			}
			KurotatoCtx.MergeFrom(other.KurotatoCtx);
			break;
		case EnterCtxOneofCase.EdgeRunnerLordGymCtx:
			if (EdgeRunnerLordGymCtx == null)
			{
				EdgeRunnerLordGymCtx = new EdgeRunnerLordGymCtx();
			}
			EdgeRunnerLordGymCtx.MergeFrom(other.EdgeRunnerLordGymCtx);
			break;
		case EnterCtxOneofCase.QuestRecallInstCtx:
			if (QuestRecallInstCtx == null)
			{
				QuestRecallInstCtx = new QuestRecallInstCtx();
			}
			QuestRecallInstCtx.MergeFrom(other.QuestRecallInstCtx);
			break;
		case EnterCtxOneofCase.AdventureSilentCtx:
			if (AdventureSilentCtx == null)
			{
				AdventureSilentCtx = new AdventureSilentCtx();
			}
			AdventureSilentCtx.MergeFrom(other.AdventureSilentCtx);
			break;
		case EnterCtxOneofCase.RoverRogueInsCtx:
			if (RoverRogueInsCtx == null)
			{
				RoverRogueInsCtx = new RoverRogueInsCtx();
			}
			RoverRogueInsCtx.MergeFrom(other.RoverRogueInsCtx);
			break;
		case EnterCtxOneofCase.DangoBrawlEnterCtx:
			if (DangoBrawlEnterCtx == null)
			{
				DangoBrawlEnterCtx = new DangoBrawlEnterCtx();
			}
			DangoBrawlEnterCtx.MergeFrom(other.DangoBrawlEnterCtx);
			break;
		case EnterCtxOneofCase.DarkTideCtx:
			if (DarkTideCtx == null)
			{
				DarkTideCtx = new DarkTideEnterCtx();
			}
			DarkTideCtx.MergeFrom(other.DarkTideCtx);
			break;
		case EnterCtxOneofCase.RecallInstMarkCtx:
			if (RecallInstMarkCtx == null)
			{
				RecallInstMarkCtx = new QuestRecallInstMarkCtx();
			}
			RecallInstMarkCtx.MergeFrom(other.RecallInstMarkCtx);
			break;
		case EnterCtxOneofCase.FarmGoldCtx:
			if (FarmGoldCtx == null)
			{
				FarmGoldCtx = new FarmGoldCtx();
			}
			FarmGoldCtx.MergeFrom(other.FarmGoldCtx);
			break;
		case EnterCtxOneofCase.DiceGameInsCtx:
			if (DiceGameInsCtx == null)
			{
				DiceGameInsCtx = new DiceGameInstanceContext();
			}
			DiceGameInsCtx.MergeFrom(other.DiceGameInsCtx);
			break;
		case EnterCtxOneofCase.RoleTowerCtx:
			if (RoleTowerCtx == null)
			{
				RoleTowerCtx = new RoleTowerCtx();
			}
			RoleTowerCtx.MergeFrom(other.RoleTowerCtx);
			break;
		case EnterCtxOneofCase.MechaSyncCtx:
			if (MechaSyncCtx == null)
			{
				MechaSyncCtx = new MechaSyncCtx();
			}
			MechaSyncCtx.MergeFrom(other.MechaSyncCtx);
			break;
		case EnterCtxOneofCase.LordGymEnterCtx:
			if (LordGymEnterCtx == null)
			{
				LordGymEnterCtx = new LordGymEnterCtx();
			}
			LordGymEnterCtx.MergeFrom(other.LordGymEnterCtx);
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
				RoleTrialEnterCtx roleTrialEnterCtx = new RoleTrialEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RoleTrialCtx)
				{
					roleTrialEnterCtx.MergeFrom(RoleTrialCtx);
				}
				input.ReadMessage((IMessage)(object)roleTrialEnterCtx);
				RoleTrialCtx = roleTrialEnterCtx;
				break;
			}
			case 18u:
			{
				RoleTeachEnterCtx roleTeachEnterCtx = new RoleTeachEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RoleTeachCtx)
				{
					roleTeachEnterCtx.MergeFrom(RoleTeachCtx);
				}
				input.ReadMessage((IMessage)(object)roleTeachEnterCtx);
				RoleTeachCtx = roleTeachEnterCtx;
				break;
			}
			case 26u:
			{
				AdventureGuideCtx adventureGuideCtx = new AdventureGuideCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.AdventureGuideCtx)
				{
					adventureGuideCtx.MergeFrom(AdventureGuideCtx);
				}
				input.ReadMessage((IMessage)(object)adventureGuideCtx);
				AdventureGuideCtx = adventureGuideCtx;
				break;
			}
			case 34u:
			{
				RogueWhiteCatCtx rogueWhiteCatCtx = new RogueWhiteCatCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RogueWhiteCatCtx)
				{
					rogueWhiteCatCtx.MergeFrom(RogueWhiteCatCtx);
				}
				input.ReadMessage((IMessage)(object)rogueWhiteCatCtx);
				RogueWhiteCatCtx = rogueWhiteCatCtx;
				break;
			}
			case 42u:
			{
				BossRushCtx bossRushCtx = new BossRushCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.BossRushCtx)
				{
					bossRushCtx.MergeFrom(BossRushCtx);
				}
				input.ReadMessage((IMessage)(object)bossRushCtx);
				BossRushCtx = bossRushCtx;
				break;
			}
			case 50u:
			{
				MowTowerCtx mowTowerCtx = new MowTowerCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.MowTowerCtx)
				{
					mowTowerCtx.MergeFrom(MowTowerCtx);
				}
				input.ReadMessage((IMessage)(object)mowTowerCtx);
				MowTowerCtx = mowTowerCtx;
				break;
			}
			case 58u:
			{
				RoleSkinTrialEnterCtx roleSkinTrialEnterCtx = new RoleSkinTrialEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RoleSkinTrialEnterCtx)
				{
					roleSkinTrialEnterCtx.MergeFrom(RoleSkinTrialEnterCtx);
				}
				input.ReadMessage((IMessage)(object)roleSkinTrialEnterCtx);
				RoleSkinTrialEnterCtx = roleSkinTrialEnterCtx;
				break;
			}
			case 66u:
			{
				SlashAndTowerCtx slashAndTowerCtx = new SlashAndTowerCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.SlashAndTowerCtx)
				{
					slashAndTowerCtx.MergeFrom(SlashAndTowerCtx);
				}
				input.ReadMessage((IMessage)(object)slashAndTowerCtx);
				SlashAndTowerCtx = slashAndTowerCtx;
				break;
			}
			case 74u:
			{
				BabelTowerCtx babelTowerCtx = new BabelTowerCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.BabelTowerCtx)
				{
					babelTowerCtx.MergeFrom(BabelTowerCtx);
				}
				input.ReadMessage((IMessage)(object)babelTowerCtx);
				BabelTowerCtx = babelTowerCtx;
				break;
			}
			case 82u:
			{
				PreOpenDetectionCtx preOpenDetectionCtx = new PreOpenDetectionCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.PreOpenDetectionCtx)
				{
					preOpenDetectionCtx.MergeFrom(PreOpenDetectionCtx);
				}
				input.ReadMessage((IMessage)(object)preOpenDetectionCtx);
				PreOpenDetectionCtx = preOpenDetectionCtx;
				break;
			}
			case 90u:
			{
				AbyssInstCtx abyssInstCtx = new AbyssInstCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.AbyssInstCtx)
				{
					abyssInstCtx.MergeFrom(AbyssInstCtx);
				}
				input.ReadMessage((IMessage)(object)abyssInstCtx);
				AbyssInstCtx = abyssInstCtx;
				break;
			}
			case 98u:
			{
				DangoMonopolyCtx dangoMonopolyCtx = new DangoMonopolyCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.DangoMonopolyCtx)
				{
					dangoMonopolyCtx.MergeFrom(DangoMonopolyCtx);
				}
				input.ReadMessage((IMessage)(object)dangoMonopolyCtx);
				DangoMonopolyCtx = dangoMonopolyCtx;
				break;
			}
			case 106u:
			{
				PhantomBattleEnterCtx phantomBattleEnterCtx = new PhantomBattleEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.PhantomBattleEnterCtx)
				{
					phantomBattleEnterCtx.MergeFrom(PhantomBattleEnterCtx);
				}
				input.ReadMessage((IMessage)(object)phantomBattleEnterCtx);
				PhantomBattleEnterCtx = phantomBattleEnterCtx;
				break;
			}
			case 114u:
			{
				TrapDefenseCtx trapDefenseCtx = new TrapDefenseCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.TrapDefenseCtx)
				{
					trapDefenseCtx.MergeFrom(TrapDefenseCtx);
				}
				input.ReadMessage((IMessage)(object)trapDefenseCtx);
				TrapDefenseCtx = trapDefenseCtx;
				break;
			}
			case 122u:
			{
				FunPlayCtx funPlayCtx = new FunPlayCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.FunPlayCtx)
				{
					funPlayCtx.MergeFrom(FunPlayCtx);
				}
				input.ReadMessage((IMessage)(object)funPlayCtx);
				FunPlayCtx = funPlayCtx;
				break;
			}
			case 130u:
			{
				HonamiStoryEnterCtx honamiStoryEnterCtx = new HonamiStoryEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.HonamiStoryEnterCtx)
				{
					honamiStoryEnterCtx.MergeFrom(HonamiStoryEnterCtx);
				}
				input.ReadMessage((IMessage)(object)honamiStoryEnterCtx);
				HonamiStoryEnterCtx = honamiStoryEnterCtx;
				break;
			}
			case 138u:
			{
				SurvivorsCtx survivorsCtx = new SurvivorsCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.SurvivorsCtx)
				{
					survivorsCtx.MergeFrom(SurvivorsCtx);
				}
				input.ReadMessage((IMessage)(object)survivorsCtx);
				SurvivorsCtx = survivorsCtx;
				break;
			}
			case 146u:
			{
				PhotoFightCtx photoFightCtx = new PhotoFightCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.PhotoFightCtx)
				{
					photoFightCtx.MergeFrom(PhotoFightCtx);
				}
				input.ReadMessage((IMessage)(object)photoFightCtx);
				PhotoFightCtx = photoFightCtx;
				break;
			}
			case 154u:
			{
				NewTowerClimbingCtx newTowerClimbingCtx = new NewTowerClimbingCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.NewTowerClimbingCtx)
				{
					newTowerClimbingCtx.MergeFrom(NewTowerClimbingCtx);
				}
				input.ReadMessage((IMessage)(object)newTowerClimbingCtx);
				NewTowerClimbingCtx = newTowerClimbingCtx;
				break;
			}
			case 162u:
			{
				MotorParkourCtx motorParkourCtx = new MotorParkourCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.MotorParkourCtx)
				{
					motorParkourCtx.MergeFrom(MotorParkourCtx);
				}
				input.ReadMessage((IMessage)(object)motorParkourCtx);
				MotorParkourCtx = motorParkourCtx;
				break;
			}
			case 170u:
			{
				GachaRoleDevelopInsCtx gachaRoleDevelopInsCtx = new GachaRoleDevelopInsCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.GachaRoleDevelopInsCtx)
				{
					gachaRoleDevelopInsCtx.MergeFrom(GachaRoleDevelopInsCtx);
				}
				input.ReadMessage((IMessage)(object)gachaRoleDevelopInsCtx);
				GachaRoleDevelopInsCtx = gachaRoleDevelopInsCtx;
				break;
			}
			case 178u:
			{
				MotorFightCtx motorFightCtx = new MotorFightCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.MotorFightCtx)
				{
					motorFightCtx.MergeFrom(MotorFightCtx);
				}
				input.ReadMessage((IMessage)(object)motorFightCtx);
				MotorFightCtx = motorFightCtx;
				break;
			}
			case 186u:
			{
				FlagChallengeCtx flagChallengeCtx = new FlagChallengeCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.FlagChallengeCtx)
				{
					flagChallengeCtx.MergeFrom(FlagChallengeCtx);
				}
				input.ReadMessage((IMessage)(object)flagChallengeCtx);
				FlagChallengeCtx = flagChallengeCtx;
				break;
			}
			case 194u:
			{
				RhythmCtx rhythmCtx = new RhythmCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RhythmCtx)
				{
					rhythmCtx.MergeFrom(RhythmCtx);
				}
				input.ReadMessage((IMessage)(object)rhythmCtx);
				RhythmCtx = rhythmCtx;
				break;
			}
			case 202u:
			{
				PinballCtx pinballCtx = new PinballCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.PinballCtx)
				{
					pinballCtx.MergeFrom(PinballCtx);
				}
				input.ReadMessage((IMessage)(object)pinballCtx);
				PinballCtx = pinballCtx;
				break;
			}
			case 210u:
			{
				BossPilingCtx bossPilingCtx = new BossPilingCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.BossPilingCtx)
				{
					bossPilingCtx.MergeFrom(BossPilingCtx);
				}
				input.ReadMessage((IMessage)(object)bossPilingCtx);
				BossPilingCtx = bossPilingCtx;
				break;
			}
			case 218u:
			{
				KurotatoCtx kurotatoCtx = new KurotatoCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.KurotatoCtx)
				{
					kurotatoCtx.MergeFrom(KurotatoCtx);
				}
				input.ReadMessage((IMessage)(object)kurotatoCtx);
				KurotatoCtx = kurotatoCtx;
				break;
			}
			case 226u:
			{
				EdgeRunnerLordGymCtx edgeRunnerLordGymCtx = new EdgeRunnerLordGymCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.EdgeRunnerLordGymCtx)
				{
					edgeRunnerLordGymCtx.MergeFrom(EdgeRunnerLordGymCtx);
				}
				input.ReadMessage((IMessage)(object)edgeRunnerLordGymCtx);
				EdgeRunnerLordGymCtx = edgeRunnerLordGymCtx;
				break;
			}
			case 234u:
			{
				QuestRecallInstCtx questRecallInstCtx = new QuestRecallInstCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.QuestRecallInstCtx)
				{
					questRecallInstCtx.MergeFrom(QuestRecallInstCtx);
				}
				input.ReadMessage((IMessage)(object)questRecallInstCtx);
				QuestRecallInstCtx = questRecallInstCtx;
				break;
			}
			case 242u:
			{
				AdventureSilentCtx adventureSilentCtx = new AdventureSilentCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.AdventureSilentCtx)
				{
					adventureSilentCtx.MergeFrom(AdventureSilentCtx);
				}
				input.ReadMessage((IMessage)(object)adventureSilentCtx);
				AdventureSilentCtx = adventureSilentCtx;
				break;
			}
			case 250u:
			{
				RoverRogueInsCtx roverRogueInsCtx = new RoverRogueInsCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RoverRogueInsCtx)
				{
					roverRogueInsCtx.MergeFrom(RoverRogueInsCtx);
				}
				input.ReadMessage((IMessage)(object)roverRogueInsCtx);
				RoverRogueInsCtx = roverRogueInsCtx;
				break;
			}
			case 258u:
			{
				DangoBrawlEnterCtx dangoBrawlEnterCtx = new DangoBrawlEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.DangoBrawlEnterCtx)
				{
					dangoBrawlEnterCtx.MergeFrom(DangoBrawlEnterCtx);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlEnterCtx);
				DangoBrawlEnterCtx = dangoBrawlEnterCtx;
				break;
			}
			case 266u:
			{
				DarkTideEnterCtx darkTideEnterCtx = new DarkTideEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.DarkTideCtx)
				{
					darkTideEnterCtx.MergeFrom(DarkTideCtx);
				}
				input.ReadMessage((IMessage)(object)darkTideEnterCtx);
				DarkTideCtx = darkTideEnterCtx;
				break;
			}
			case 274u:
			{
				QuestRecallInstMarkCtx questRecallInstMarkCtx = new QuestRecallInstMarkCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RecallInstMarkCtx)
				{
					questRecallInstMarkCtx.MergeFrom(RecallInstMarkCtx);
				}
				input.ReadMessage((IMessage)(object)questRecallInstMarkCtx);
				RecallInstMarkCtx = questRecallInstMarkCtx;
				break;
			}
			case 282u:
			{
				FarmGoldCtx farmGoldCtx = new FarmGoldCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.FarmGoldCtx)
				{
					farmGoldCtx.MergeFrom(FarmGoldCtx);
				}
				input.ReadMessage((IMessage)(object)farmGoldCtx);
				FarmGoldCtx = farmGoldCtx;
				break;
			}
			case 290u:
			{
				DiceGameInstanceContext diceGameInstanceContext = new DiceGameInstanceContext();
				if (enterCtxCase_ == EnterCtxOneofCase.DiceGameInsCtx)
				{
					diceGameInstanceContext.MergeFrom(DiceGameInsCtx);
				}
				input.ReadMessage((IMessage)(object)diceGameInstanceContext);
				DiceGameInsCtx = diceGameInstanceContext;
				break;
			}
			case 298u:
			{
				RoleTowerCtx roleTowerCtx = new RoleTowerCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.RoleTowerCtx)
				{
					roleTowerCtx.MergeFrom(RoleTowerCtx);
				}
				input.ReadMessage((IMessage)(object)roleTowerCtx);
				RoleTowerCtx = roleTowerCtx;
				break;
			}
			case 306u:
			{
				MechaSyncCtx mechaSyncCtx = new MechaSyncCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.MechaSyncCtx)
				{
					mechaSyncCtx.MergeFrom(MechaSyncCtx);
				}
				input.ReadMessage((IMessage)(object)mechaSyncCtx);
				MechaSyncCtx = mechaSyncCtx;
				break;
			}
			case 314u:
			{
				LordGymEnterCtx lordGymEnterCtx = new LordGymEnterCtx();
				if (enterCtxCase_ == EnterCtxOneofCase.LordGymEnterCtx)
				{
					lordGymEnterCtx.MergeFrom(LordGymEnterCtx);
				}
				input.ReadMessage((IMessage)(object)lordGymEnterCtx);
				LordGymEnterCtx = lordGymEnterCtx;
				break;
			}
			}
		}
	}
}
