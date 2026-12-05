using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Movement;

[Controller(0)]
public class MoveTriggerController : ControllerBase
{
	private AKuroMoveTriggerController? UeController;

	private static MoveTriggerController? _Instance;

	public static MoveTriggerController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearController();
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnInit()
	{
		AKuroMoveTriggerController.UnRegisterController();
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	private void OnWorldDone()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		ClearController();
		AActor val = ActorSystem.Instance.Get(AKuroMoveTriggerController.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		UeController = (AKuroMoveTriggerController?)(object)((val is AKuroMoveTriggerController) ? val : null);
		if (UeController != null)
		{
			AKuroMoveTriggerController.RegisterController(UeController);
			UeController.Callback.Add((FOnKuroMovementTrigger_ScriptDelegate)OverlapTaskCallback);
			UeController.InitAllTriggers();
		}
		static void OverlapTaskCallback(in TArray<FOverlapActorRecord>? records)
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Expected Obj, but got Unknown
			for (int i = 0; i < records.Num(); i++)
			{
				FOverlapActorRecord val2 = records.Get(i);
				if (val2.Actor is TsBaseCharacter tsBaseCharacter && ((UnrealObject)tsBaseCharacter).IsValid())
				{
					CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
					Entity val3 = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
					if (val3 != null && ((ObjectBase)val3).Valid)
					{
						ETriggerAreaType area = val2.Area;
						if ((int)area != 0)
						{
							if ((int)area == 1)
							{
							}
						}
						else
						{
							CharacterSwimComponent swimComp = val3.GetComponent<CharacterSwimComponent>();
							if (val2.EnterOverlap)
							{
								CharacterSwimComponent characterSwimComponent = swimComp;
								if (characterSwimComponent != null && ((EntityComponent)characterSwimComponent).Valid)
								{
									swimComp.InSwimTriggerCount++;
									swimComp.LogSwimTriggerCount();
								}
							}
							else
							{
								CharacterSwimComponent characterSwimComponent2 = swimComp;
								if (characterSwimComponent2 != null && ((EntityComponent)characterSwimComponent2).Valid && swimComp.InSwimTriggerCount > 0)
								{
									if (swimComp.IsRole)
									{
										TimerSystem.Instance.Delay((TTimerAction)((float _) =>
										{
											CharacterSwimComponent characterSwimComponent3 = swimComp;
											if (characterSwimComponent3 != null && ((EntityComponent)characterSwimComponent3).Valid && swimComp.InSwimTriggerCount > 0)
											{
												swimComp.InSwimTriggerCount--;
												swimComp.LogSwimTriggerCount();
											}
										}), 1000f, (Stat)null, (string)null, true, 1f);
									}
									else
									{
										swimComp.InSwimTriggerCount--;
										swimComp.LogSwimTriggerCount();
									}
								}
							}
						}
					}
				}
			}
		}
	}

	protected override bool OnLeaveLevel()
	{
		ClearController();
		return true;
	}

	public void ClearController()
	{
		if (UeController != null)
		{
			ActorSystem.Instance.Put("MoveTriggerController.ClearController", (AActor)(object)UeController, (TClearFunction)null);
		}
		AKuroMoveTriggerController.UnRegisterController();
		UeController = null;
	}

	public static MoveTriggerController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MoveTriggerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoveTriggerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
