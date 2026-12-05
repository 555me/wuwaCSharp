using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IEnableSystemConfig_UnionUnion
{
	public IEnableSystemConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IEnableSystemConfig_UnionUnion()
	{
		Type = IEnableSystemConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnableSystemConfigT AsIEnableSystemConfig()
	{
		return As<IEnableSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIEnableSystemConfig(IEnableSystemConfigT _ienablesystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IEnableSystemConfig,
			Value = _ienablesystemconfig
		};
	}

	public IGradingSystemConfigT AsIGradingSystemConfig()
	{
		return As<IGradingSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIGradingSystemConfig(IGradingSystemConfigT _igradingsystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IGradingSystemConfig,
			Value = _igradingsystemconfig
		};
	}

	public ITrapDefenseSystemConfigT AsITrapDefenseSystemConfig()
	{
		return As<ITrapDefenseSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromITrapDefenseSystemConfig(ITrapDefenseSystemConfigT _itrapdefensesystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.ITrapDefenseSystemConfig,
			Value = _itrapdefensesystemconfig
		};
	}

	public IGameDifficultySystemConfigT AsIGameDifficultySystemConfig()
	{
		return As<IGameDifficultySystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIGameDifficultySystemConfig(IGameDifficultySystemConfigT _igamedifficultysystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IGameDifficultySystemConfig,
			Value = _igamedifficultysystemconfig
		};
	}

	public ISurvivorsRougeSystemConfigT AsISurvivorsRougeSystemConfig()
	{
		return As<ISurvivorsRougeSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromISurvivorsRougeSystemConfig(ISurvivorsRougeSystemConfigT _isurvivorsrougesystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.ISurvivorsRougeSystemConfig,
			Value = _isurvivorsrougesystemconfig
		};
	}

	public IKurotatoSystemConfigT AsIKurotatoSystemConfig()
	{
		return As<IKurotatoSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIKurotatoSystemConfig(IKurotatoSystemConfigT _ikurotatosystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IKurotatoSystemConfig,
			Value = _ikurotatosystemconfig
		};
	}

	public IRoleTowerSystemConfigT AsIRoleTowerSystemConfig()
	{
		return As<IRoleTowerSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIRoleTowerSystemConfig(IRoleTowerSystemConfigT _iroletowersystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IRoleTowerSystemConfig,
			Value = _iroletowersystemconfig
		};
	}

	public ILinkSystemConfigT AsILinkSystemConfig()
	{
		return As<ILinkSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromILinkSystemConfig(ILinkSystemConfigT _ilinksystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.ILinkSystemConfig,
			Value = _ilinksystemconfig
		};
	}

	public IMotorRacingSystemConfigT AsIMotorRacingSystemConfig()
	{
		return As<IMotorRacingSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIMotorRacingSystemConfig(IMotorRacingSystemConfigT _imotorracingsystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IMotorRacingSystemConfig,
			Value = _imotorracingsystemconfig
		};
	}

	public INightmareSettlementSystemConfigT AsINightmareSettlementSystemConfig()
	{
		return As<INightmareSettlementSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromINightmareSettlementSystemConfig(INightmareSettlementSystemConfigT _inightmaresettlementsystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.INightmareSettlementSystemConfig,
			Value = _inightmaresettlementsystemconfig
		};
	}

	public IMotorFightSystemConfigT AsIMotorFightSystemConfig()
	{
		return As<IMotorFightSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIMotorFightSystemConfig(IMotorFightSystemConfigT _imotorfightsystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IMotorFightSystemConfig,
			Value = _imotorfightsystemconfig
		};
	}

	public IFlagChallengeSystemConfigT AsIFlagChallengeSystemConfig()
	{
		return As<IFlagChallengeSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIFlagChallengeSystemConfig(IFlagChallengeSystemConfigT _iflagchallengesystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IFlagChallengeSystemConfig,
			Value = _iflagchallengesystemconfig
		};
	}

	public IFlipperSystemConfigT AsIFlipperSystemConfig()
	{
		return As<IFlipperSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIFlipperSystemConfig(IFlipperSystemConfigT _iflippersystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IFlipperSystemConfig,
			Value = _iflippersystemconfig
		};
	}

	public IRogueTowerTrialSystemConfigT AsIRogueTowerTrialSystemConfig()
	{
		return As<IRogueTowerTrialSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIRogueTowerTrialSystemConfig(IRogueTowerTrialSystemConfigT _iroguetowertrialsystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IRogueTowerTrialSystemConfig,
			Value = _iroguetowertrialsystemconfig
		};
	}

	public IKuroSimpleCombatKillMonsterSystemConfigT AsIKuroSimpleCombatKillMonsterSystemConfig()
	{
		return As<IKuroSimpleCombatKillMonsterSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIKuroSimpleCombatKillMonsterSystemConfig(IKuroSimpleCombatKillMonsterSystemConfigT _ikurosimplecombatkillmonstersystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IKuroSimpleCombatKillMonsterSystemConfig,
			Value = _ikurosimplecombatkillmonstersystemconfig
		};
	}

	public IDarkTideSystemConfigT AsIDarkTideSystemConfig()
	{
		return As<IDarkTideSystemConfigT>();
	}

	public static IEnableSystemConfig_UnionUnion FromIDarkTideSystemConfig(IDarkTideSystemConfigT _idarktidesystemconfig)
	{
		return new IEnableSystemConfig_UnionUnion
		{
			Type = IEnableSystemConfig_Union.IDarkTideSystemConfig,
			Value = _idarktidesystemconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnableSystemConfig_UnionUnion _o)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnableSystemConfig_Union.IEnableSystemConfig => IEnableSystemConfig.Pack(builder, _o.AsIEnableSystemConfig()).Value, 
			IEnableSystemConfig_Union.IGradingSystemConfig => IGradingSystemConfig.Pack(builder, _o.AsIGradingSystemConfig()).Value, 
			IEnableSystemConfig_Union.ITrapDefenseSystemConfig => ITrapDefenseSystemConfig.Pack(builder, _o.AsITrapDefenseSystemConfig()).Value, 
			IEnableSystemConfig_Union.IGameDifficultySystemConfig => IGameDifficultySystemConfig.Pack(builder, _o.AsIGameDifficultySystemConfig()).Value, 
			IEnableSystemConfig_Union.ISurvivorsRougeSystemConfig => ISurvivorsRougeSystemConfig.Pack(builder, _o.AsISurvivorsRougeSystemConfig()).Value, 
			IEnableSystemConfig_Union.IKurotatoSystemConfig => IKurotatoSystemConfig.Pack(builder, _o.AsIKurotatoSystemConfig()).Value, 
			IEnableSystemConfig_Union.IRoleTowerSystemConfig => IRoleTowerSystemConfig.Pack(builder, _o.AsIRoleTowerSystemConfig()).Value, 
			IEnableSystemConfig_Union.ILinkSystemConfig => ILinkSystemConfig.Pack(builder, _o.AsILinkSystemConfig()).Value, 
			IEnableSystemConfig_Union.IMotorRacingSystemConfig => IMotorRacingSystemConfig.Pack(builder, _o.AsIMotorRacingSystemConfig()).Value, 
			IEnableSystemConfig_Union.INightmareSettlementSystemConfig => INightmareSettlementSystemConfig.Pack(builder, _o.AsINightmareSettlementSystemConfig()).Value, 
			IEnableSystemConfig_Union.IMotorFightSystemConfig => IMotorFightSystemConfig.Pack(builder, _o.AsIMotorFightSystemConfig()).Value, 
			IEnableSystemConfig_Union.IFlagChallengeSystemConfig => IFlagChallengeSystemConfig.Pack(builder, _o.AsIFlagChallengeSystemConfig()).Value, 
			IEnableSystemConfig_Union.IFlipperSystemConfig => IFlipperSystemConfig.Pack(builder, _o.AsIFlipperSystemConfig()).Value, 
			IEnableSystemConfig_Union.IRogueTowerTrialSystemConfig => IRogueTowerTrialSystemConfig.Pack(builder, _o.AsIRogueTowerTrialSystemConfig()).Value, 
			IEnableSystemConfig_Union.IKuroSimpleCombatKillMonsterSystemConfig => IKuroSimpleCombatKillMonsterSystemConfig.Pack(builder, _o.AsIKuroSimpleCombatKillMonsterSystemConfig()).Value, 
			IEnableSystemConfig_Union.IDarkTideSystemConfig => IDarkTideSystemConfig.Pack(builder, _o.AsIDarkTideSystemConfig()).Value, 
			_ => 0, 
		};
	}
}
