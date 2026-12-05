using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchDefine : Singleton
{
	public readonly Dictionary<string, IDropCatchCommand> CommandClass = new Dictionary<string, IDropCatchCommand>
	{
		{
			EDropCatchCommandName.SpawnDropItem.ToEnumString(),
			new SpawnDropItemCommand()
		},
		{
			EDropCatchCommandName.AddEnergy.ToEnumString(),
			new AddEnergyCommand()
		},
		{
			EDropCatchCommandName.FullEnergy.ToEnumString(),
			new FullEnergyCommand()
		},
		{
			EDropCatchCommandName.AddScore.ToEnumString(),
			new AddScoreCommand()
		},
		{
			EDropCatchCommandName.AddTime.ToEnumString(),
			new AddTimeCommand()
		},
		{
			EDropCatchCommandName.AddShield.ToEnumString(),
			new AddShieldCommand()
		},
		{
			EDropCatchCommandName.MoveRole.ToEnumString(),
			new MoveRoleCommand()
		},
		{
			EDropCatchCommandName.CrazyMode.ToEnumString(),
			new CrazyModeCommand()
		},
		{
			EDropCatchCommandName.ConvertDropItem.ToEnumString(),
			new ConvertDropItemCommand()
		},
		{
			EDropCatchCommandName.ModifyRoleSpeed.ToEnumString(),
			new ModifyRoleSpeedCommand()
		},
		{
			EDropCatchCommandName.ModifyDropPoolTimeInterval.ToEnumString(),
			new ModifyDropPoolTimeIntervalCommand()
		},
		{
			EDropCatchCommandName.ModifyAddScoreRate.ToEnumString(),
			new ModifyAddScoreRateCommand()
		},
		{
			EDropCatchCommandName.ModifyEnergyGetRate.ToEnumString(),
			new ModifyEnergyGetRateCommand()
		},
		{
			EDropCatchCommandName.ShowLeftMsg.ToEnumString(),
			new ShowLeftMsgCommand()
		},
		{
			EDropCatchCommandName.ShowFloatEff.ToEnumString(),
			new ShowFloatEffCommand()
		},
		{
			EDropCatchCommandName.ChangeRoleColor.ToEnumString(),
			new ChangeRoleColorCommand()
		},
		{
			EDropCatchCommandName.PostAudioEvent.ToEnumString(),
			new PostAudioEventCommand()
		},
		{
			EDropCatchCommandName.PlayFlow.ToEnumString(),
			new PlayFlowCommand()
		},
		{
			EDropCatchCommandName.SetInputEnabled.ToEnumString(),
			new SetInputEnabledCommand()
		}
	};

	public readonly Dictionary<EDropCatchCommandName, Type> CommandParamsTypeMap = new Dictionary<EDropCatchCommandName, Type>
	{
		{
			EDropCatchCommandName.SpawnDropItem,
			typeof(ISpawnDropItemCommandParams)
		},
		{
			EDropCatchCommandName.AddEnergy,
			typeof(IAddEnergyCommandParams)
		},
		{
			EDropCatchCommandName.AddScore,
			typeof(IAddScoreCommandParams)
		},
		{
			EDropCatchCommandName.AddTime,
			typeof(IAddTimeCommandParams)
		},
		{
			EDropCatchCommandName.AddShield,
			typeof(IAddShieldCommandParams)
		},
		{
			EDropCatchCommandName.ConvertDropItem,
			typeof(IConvertDropItemCommandParams)
		},
		{
			EDropCatchCommandName.MoveRole,
			typeof(IMoveRoleCommandParams)
		},
		{
			EDropCatchCommandName.ModifyRoleSpeed,
			typeof(IModifyRoleSpeedCommandParams)
		},
		{
			EDropCatchCommandName.ModifyDropPoolTimeInterval,
			typeof(IModifyDropPoolTimeIntervalCommandParams)
		},
		{
			EDropCatchCommandName.ModifyAddScoreRate,
			typeof(IModifyAddScoreRateCommandParams)
		},
		{
			EDropCatchCommandName.ModifyEnergyGetRate,
			typeof(IModifyEnergyGetRateCommandParams)
		},
		{
			EDropCatchCommandName.ShowLeftMsg,
			typeof(IShowLeftMsgCommandParams)
		},
		{
			EDropCatchCommandName.ShowFloatEff,
			typeof(IShowFloatEffCommandParams)
		},
		{
			EDropCatchCommandName.ChangeRoleColor,
			typeof(IChangeRoleColorCommandParams)
		},
		{
			EDropCatchCommandName.PostAudioEvent,
			typeof(IPostAudioEventCommandParams)
		},
		{
			EDropCatchCommandName.PlayFlow,
			typeof(IPlayFlowCommandParams)
		},
		{
			EDropCatchCommandName.SetInputEnabled,
			typeof(ISetInputEnabledCommandParams)
		}
	};

	public readonly EDropCatchGameplayInputSource[] InputPriority = new EDropCatchGameplayInputSource[2]
	{
		EDropCatchGameplayInputSource.Command,
		EDropCatchGameplayInputSource.Joystick
	};

	private static DropCatchDefine? _instance;

	public static DropCatchDefine Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DropCatchDefine();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		DropCatchDefine? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static DropCatchDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
