using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SundialControl;

public class SundialControlModel : ModelBase
{
	[StaticVariableRuleIgnore]
	public static readonly int[] finalSocket;

	public const string SUNDIAL_MODEL_CONFIG_ID = "518056";

	public const string RING_ONE = "Ring_1";

	public const string RING_TWO = "Ring_2";

	public const string AK_ROTATING_1 = "play_amb_interact_sundial_outer_circle_loop";

	public const string AK_STOP_ROTATING_1 = "play_amb_interact_sundial_outer_circle_stuck";

	public const string AK_ROTATING_2 = "play_amb_interact_sundial_inner_circle_loop";

	public const string AK_STOP_ROTATING_2 = "play_amb_interact_sundial_inner_circle_stuck";

	public const string AK_SHOW_SHINE = "play_amb_interact_sundial_activate";

	public const string AK_HIDE_SHINE = "play_amb_interact_sundial_deactivate";

	public const string AK_FINISH = "play_amb_interact_sundial_finish";

	private SModelConfig? ModelConfigInternal;

	private bool TargetActorInternal;

	private Nullable TargetLocationInternal;

	private Nullable TargetRotationInternal;

	private List<RotatingRing> Rings = new List<RotatingRing>();

	private int CurrentRingIndex;

	private double RotatedAngle;

	private static SundialControlModel? _Instance;

	public SModelConfig ModelConfig
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)ModelConfigInternal == (UnrealScriptStructProxy)null)
			{
				ModelConfigInternal = DataTableUtil.GetDataTableRowFromName<SModelConfig>(EDataTable.ModelConfig, "518056");
			}
			return ModelConfigInternal;
		}
	}

	public FVectorDouble TargetLocation
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!TargetActorInternal)
			{
				InitTargetActor();
			}
			return TargetLocationInternal.Value;
		}
	}

	public FRotator TargetRotation
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!TargetActorInternal)
			{
				InitTargetActor();
			}
			return TargetRotationInternal.Value;
		}
	}

	public static SundialControlModel Instance => _Instance;

	private void InitTargetActor()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (!TargetActorInternal)
		{
			TargetActorInternal = true;
			BP_CineCamera_C cineCamera = CameraController.Instance.MainModel.WidgetCamera.DisplayComponent.CineCamera;
			TargetLocationInternal = ((AActor)cineCamera).D_K2_GetActorLocation();
			TargetRotationInternal = ((AActor)cineCamera).K2_GetActorRotation();
			FRotator value = TargetRotationInternal.Value;
			FVectorDouble val = value.VectorDouble();
			val.Normalize(9.99999993922529E-09);
			Nullable targetLocationInternal = TargetLocationInternal;
			FVectorDouble val2 = (ref val) * 200.0;
			Nullable targetLocationInternal2;
			if (!targetLocationInternal.HasValue)
			{
				targetLocationInternal2 = null;
			}
			else
			{
				FVectorDouble valueOrDefault = targetLocationInternal.GetValueOrDefault();
				targetLocationInternal2 = (ref valueOrDefault) + (ref val2);
			}
			TargetLocationInternal = targetLocationInternal2;
		}
	}

	public void InitRingActors(SceneInteractionLevel sceneInteractionInfo)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Rings = new List<RotatingRing>();
		float rotateSpeed = 0f;
		float rotateSpeed2 = 0f;
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("SundialGamePlay.AngularSpeed1", true);
		GlobalConfigFromCsv value;
		if (config.HasValue)
		{
			value = config.Value;
			rotateSpeed = float.Parse(value.Value);
		}
		config = ConfigGlobalConfigFromCsvByName.GetConfig("SundialGamePlay.AngularSpeed2", true);
		if (config.HasValue)
		{
			value = config.Value;
			rotateSpeed2 = float.Parse(value.Value);
		}
		RotatingRing rotatingRing = new RotatingRing(sceneInteractionInfo.GetActorByKey("Ring_1"), 30f, rotateSpeed);
		if (rotatingRing != null)
		{
			Rings.Add(rotatingRing);
		}
		RotatingRing rotatingRing2 = new RotatingRing(sceneInteractionInfo.GetActorByKey("Ring_2"), 90f, rotateSpeed2);
		if (rotatingRing2 != null)
		{
			Rings.Add(rotatingRing2);
		}
		CurrentRingIndex = 0;
	}

	public void ChangeCurrentRingIndex(int offset = 1)
	{
		CurrentRingIndex = (CurrentRingIndex + offset) % Rings.Count;
		UpdateTips();
		EventSystem.Instance.Emit(EEventName.OnSundialRingSwitch, CurrentRingIndex);
	}

	public void SimpleAddCurRingSocket(int offset = 1)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		RotatingRing rotatingRing = Rings[CurrentRingIndex];
		rotatingRing.CurSocket = (rotatingRing.CurSocket + offset) % rotatingRing.TotalSocket;
		Nullable audioPath = AudioConfig.Instance.GetAudioPath((CurrentRingIndex == 0) ? "play_amb_interact_sundial_outer_circle_loop" : "play_amb_interact_sundial_inner_circle_loop");
		object obj;
		if (!audioPath.HasValue)
		{
			obj = null;
		}
		else
		{
			Audio valueOrDefault = audioPath.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			AudioController.Instance.PostEvent(text, SundialControlController.Instance.GetMainActor(), (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
		}
	}

	public bool RotateCurrentRing(double delta)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		RotatingRing rotatingRing = Rings[CurrentRingIndex];
		USceneComponent rootComponent = rotatingRing.RingActor.RootComponent;
		if (rootComponent != null)
		{
			float rotateSpeed = rotatingRing.RotateSpeed;
			double num = delta * TimeUtil.Instance.Millisecond * (double)rotateSpeed;
			RotatedAngle += num;
			bool flag = false;
			if (RotatedAngle > rotatingRing.SimpleRotateAngle)
			{
				num -= RotatedAngle - rotatingRing.SimpleRotateAngle;
				flag = true;
			}
			rootComponent.K2_AddRelativeRotation(new FRotator(0f, (float)num, 0f), false, ref WorldGlobal.SweepHitResult, false);
			if (flag)
			{
				Nullable audioPath = AudioConfig.Instance.GetAudioPath((CurrentRingIndex == 0) ? "play_amb_interact_sundial_outer_circle_stuck" : "play_amb_interact_sundial_inner_circle_stuck");
				object obj;
				if (!audioPath.HasValue)
				{
					obj = null;
				}
				else
				{
					Audio valueOrDefault = audioPath.GetValueOrDefault();
					obj = valueOrDefault.Path;
				}
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					AudioController.Instance.PostEvent(text, SundialControlController.Instance.GetMainActor(), (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
				}
				RotatedAngle = 0.0;
				CheckRingShine();
				CheckFinish();
				return true;
			}
		}
		return false;
	}

	public void ClearCacheActor()
	{
		if (TargetActorInternal)
		{
			TargetActorInternal = false;
			TargetLocationInternal = null;
			TargetRotationInternal = null;
		}
		if (Rings != null && Rings.Count > 0)
		{
			Rings = new List<RotatingRing>();
		}
	}

	public void ResetAll()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		CurrentRingIndex = 0;
		for (int i = 0; i < Rings.Count; i++)
		{
			RotatingRing rotatingRing = Rings[i];
			USceneComponent rootComponent = rotatingRing.RingActor.RootComponent;
			FRotator relativeRotation = rootComponent.RelativeRotation;
			relativeRotation.Yaw = rotatingRing.InitYaw;
			rootComponent.K2_SetRelativeRotation(relativeRotation, false, ref WorldGlobal.SweepHitResult, false);
			rotatingRing.IsShine = false;
			EventSystem.Instance.Emit(EEventName.OnSundialRingChangeShine, i, p2: false);
			rotatingRing.CurSocket = 0;
		}
		EventSystem.Instance.Emit(EEventName.OnSundialRingSwitch, 0);
	}

	private void CheckRingShine()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Rings.Count; i++)
		{
			Audio valueOrDefault;
			if (Rings[i].IsShine)
			{
				if (Rings[i].CurSocket != finalSocket[i])
				{
					Rings[i].IsShine = false;
					EventSystem.Instance.Emit(EEventName.OnSundialRingChangeShine, i, p2: false);
					Nullable audioPath = AudioConfig.Instance.GetAudioPath("play_amb_interact_sundial_deactivate");
					object obj;
					if (!audioPath.HasValue)
					{
						obj = null;
					}
					else
					{
						valueOrDefault = audioPath.GetValueOrDefault();
						obj = valueOrDefault.Path;
					}
					string text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						AudioController.Instance.PostEvent(text, SundialControlController.Instance.GetMainActor(), (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
					}
				}
			}
			else if (Rings[i].CurSocket == finalSocket[i])
			{
				Rings[i].IsShine = true;
				EventSystem.Instance.Emit(EEventName.OnSundialRingChangeShine, i, p2: true);
				Nullable audioPath = AudioConfig.Instance.GetAudioPath("play_amb_interact_sundial_activate");
				object obj2;
				if (!audioPath.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault = audioPath.GetValueOrDefault();
					obj2 = valueOrDefault.Path;
				}
				string text2 = (string)obj2;
				if (!string.IsNullOrEmpty(text2))
				{
					AudioController.Instance.PostEvent(text2, SundialControlController.Instance.GetMainActor(), (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
				}
			}
		}
	}

	private void CheckFinish()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Rings.Count; i++)
		{
			if (Rings[i].CurSocket != finalSocket[i])
			{
				return;
			}
		}
		Nullable audioPath = AudioConfig.Instance.GetAudioPath("play_amb_interact_sundial_finish");
		object obj;
		if (!audioPath.HasValue)
		{
			obj = null;
		}
		else
		{
			Audio valueOrDefault = audioPath.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			AudioController.Instance.PostEvent(text, SundialControlController.Instance.GetMainActor(), (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
		}
		SundialControlController.Instance.PlayFinishAnimation();
	}

	public void UpdateTips()
	{
		EventSystem.Instance.Emit(EEventName.OnNeedUpdateSundialTips, CurrentRingIndex, Rings[CurrentRingIndex].CurSocket);
	}

	public static SundialControlModel GetOrCreateInstance()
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
		_Instance = new SundialControlModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SundialControlModel()
	{
		finalSocket = new int[2] { 5, 2 };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
