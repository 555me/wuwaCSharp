using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TEnableSystemConfigUnion
{
	public TEnableSystemConfig Type { get; set; }

	public object Value { get; set; }

	public TEnableSystemConfigUnion()
	{
		Type = TEnableSystemConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDarkTideSystemConfigT AsIDarkTideSystemConfig()
	{
		return As<IDarkTideSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIDarkTideSystemConfig(IDarkTideSystemConfigT _idarktidesystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IDarkTideSystemConfig,
			Value = _idarktidesystemconfig
		};
	}

	public IFlagChallengeSystemConfigT AsIFlagChallengeSystemConfig()
	{
		return As<IFlagChallengeSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIFlagChallengeSystemConfig(IFlagChallengeSystemConfigT _iflagchallengesystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IFlagChallengeSystemConfig,
			Value = _iflagchallengesystemconfig
		};
	}

	public IFlipperSystemConfigT AsIFlipperSystemConfig()
	{
		return As<IFlipperSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIFlipperSystemConfig(IFlipperSystemConfigT _iflippersystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IFlipperSystemConfig,
			Value = _iflippersystemconfig
		};
	}

	public IGameDifficultySystemConfigT AsIGameDifficultySystemConfig()
	{
		return As<IGameDifficultySystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIGameDifficultySystemConfig(IGameDifficultySystemConfigT _igamedifficultysystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IGameDifficultySystemConfig,
			Value = _igamedifficultysystemconfig
		};
	}

	public IGradingSystemConfigT AsIGradingSystemConfig()
	{
		return As<IGradingSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIGradingSystemConfig(IGradingSystemConfigT _igradingsystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IGradingSystemConfig,
			Value = _igradingsystemconfig
		};
	}

	public IKuroSimpleCombatKillMonsterSystemConfigT AsIKuroSimpleCombatKillMonsterSystemConfig()
	{
		return As<IKuroSimpleCombatKillMonsterSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIKuroSimpleCombatKillMonsterSystemConfig(IKuroSimpleCombatKillMonsterSystemConfigT _ikurosimplecombatkillmonstersystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IKuroSimpleCombatKillMonsterSystemConfig,
			Value = _ikurosimplecombatkillmonstersystemconfig
		};
	}

	public IKurotatoSystemConfigT AsIKurotatoSystemConfig()
	{
		return As<IKurotatoSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIKurotatoSystemConfig(IKurotatoSystemConfigT _ikurotatosystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IKurotatoSystemConfig,
			Value = _ikurotatosystemconfig
		};
	}

	public ILinkSystemConfigT AsILinkSystemConfig()
	{
		return As<ILinkSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromILinkSystemConfig(ILinkSystemConfigT _ilinksystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.ILinkSystemConfig,
			Value = _ilinksystemconfig
		};
	}

	public IMotorFightSystemConfigT AsIMotorFightSystemConfig()
	{
		return As<IMotorFightSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIMotorFightSystemConfig(IMotorFightSystemConfigT _imotorfightsystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IMotorFightSystemConfig,
			Value = _imotorfightsystemconfig
		};
	}

	public IMotorRacingSystemConfigT AsIMotorRacingSystemConfig()
	{
		return As<IMotorRacingSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIMotorRacingSystemConfig(IMotorRacingSystemConfigT _imotorracingsystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IMotorRacingSystemConfig,
			Value = _imotorracingsystemconfig
		};
	}

	public INightmareSettlementSystemConfigT AsINightmareSettlementSystemConfig()
	{
		return As<INightmareSettlementSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromINightmareSettlementSystemConfig(INightmareSettlementSystemConfigT _inightmaresettlementsystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.INightmareSettlementSystemConfig,
			Value = _inightmaresettlementsystemconfig
		};
	}

	public IRogueTowerTrialSystemConfigT AsIRogueTowerTrialSystemConfig()
	{
		return As<IRogueTowerTrialSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIRogueTowerTrialSystemConfig(IRogueTowerTrialSystemConfigT _iroguetowertrialsystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IRogueTowerTrialSystemConfig,
			Value = _iroguetowertrialsystemconfig
		};
	}

	public IRoleTowerSystemConfigT AsIRoleTowerSystemConfig()
	{
		return As<IRoleTowerSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromIRoleTowerSystemConfig(IRoleTowerSystemConfigT _iroletowersystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.IRoleTowerSystemConfig,
			Value = _iroletowersystemconfig
		};
	}

	public ISurvivorsRougeSystemConfigT AsISurvivorsRougeSystemConfig()
	{
		return As<ISurvivorsRougeSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromISurvivorsRougeSystemConfig(ISurvivorsRougeSystemConfigT _isurvivorsrougesystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.ISurvivorsRougeSystemConfig,
			Value = _isurvivorsrougesystemconfig
		};
	}

	public ITrapDefenseSystemConfigT AsITrapDefenseSystemConfig()
	{
		return As<ITrapDefenseSystemConfigT>();
	}

	public static TEnableSystemConfigUnion FromITrapDefenseSystemConfig(ITrapDefenseSystemConfigT _itrapdefensesystemconfig)
	{
		return new TEnableSystemConfigUnion
		{
			Type = TEnableSystemConfig.ITrapDefenseSystemConfig,
			Value = _itrapdefensesystemconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEnableSystemConfigUnion _o)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEnableSystemConfig.IDarkTideSystemConfig => IDarkTideSystemConfig.Pack(builder, _o.AsIDarkTideSystemConfig()).Value, 
			TEnableSystemConfig.IFlagChallengeSystemConfig => IFlagChallengeSystemConfig.Pack(builder, _o.AsIFlagChallengeSystemConfig()).Value, 
			TEnableSystemConfig.IFlipperSystemConfig => IFlipperSystemConfig.Pack(builder, _o.AsIFlipperSystemConfig()).Value, 
			TEnableSystemConfig.IGameDifficultySystemConfig => IGameDifficultySystemConfig.Pack(builder, _o.AsIGameDifficultySystemConfig()).Value, 
			TEnableSystemConfig.IGradingSystemConfig => IGradingSystemConfig.Pack(builder, _o.AsIGradingSystemConfig()).Value, 
			TEnableSystemConfig.IKuroSimpleCombatKillMonsterSystemConfig => IKuroSimpleCombatKillMonsterSystemConfig.Pack(builder, _o.AsIKuroSimpleCombatKillMonsterSystemConfig()).Value, 
			TEnableSystemConfig.IKurotatoSystemConfig => IKurotatoSystemConfig.Pack(builder, _o.AsIKurotatoSystemConfig()).Value, 
			TEnableSystemConfig.ILinkSystemConfig => ILinkSystemConfig.Pack(builder, _o.AsILinkSystemConfig()).Value, 
			TEnableSystemConfig.IMotorFightSystemConfig => IMotorFightSystemConfig.Pack(builder, _o.AsIMotorFightSystemConfig()).Value, 
			TEnableSystemConfig.IMotorRacingSystemConfig => IMotorRacingSystemConfig.Pack(builder, _o.AsIMotorRacingSystemConfig()).Value, 
			TEnableSystemConfig.INightmareSettlementSystemConfig => INightmareSettlementSystemConfig.Pack(builder, _o.AsINightmareSettlementSystemConfig()).Value, 
			TEnableSystemConfig.IRogueTowerTrialSystemConfig => IRogueTowerTrialSystemConfig.Pack(builder, _o.AsIRogueTowerTrialSystemConfig()).Value, 
			TEnableSystemConfig.IRoleTowerSystemConfig => IRoleTowerSystemConfig.Pack(builder, _o.AsIRoleTowerSystemConfig()).Value, 
			TEnableSystemConfig.ISurvivorsRougeSystemConfig => ISurvivorsRougeSystemConfig.Pack(builder, _o.AsISurvivorsRougeSystemConfig()).Value, 
			TEnableSystemConfig.ITrapDefenseSystemConfig => ITrapDefenseSystemConfig.Pack(builder, _o.AsITrapDefenseSystemConfig()).Value, 
			_ => 0, 
		};
	}
}
