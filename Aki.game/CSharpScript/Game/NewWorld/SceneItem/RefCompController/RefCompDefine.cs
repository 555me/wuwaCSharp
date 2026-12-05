using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public class RefCompDefine
{
	public enum ERefCompControllerType
	{
		LevelSequence,
		AirWall,
		ModifyActorMaterial,
		ModifyActorMedia
	}

	public class TransitStruct(ELevelSequenceTransition transitType = (ELevelSequenceTransition)0, float? duration = null, float? transitFadeIn = null, float? transitFadeOut = null, bool? bIsValid = false, Nullable mask = null)
	{
		public ELevelSequenceTransition TransitType = transitType;

		public float? Duration = duration;

		public float? TransitFadeIn = transitFadeIn;

		public float? TransitFadeOut = transitFadeOut;

		public bool? IsValid = bIsValid;

		public Nullable Mask = mask;
	}

	public class PlayRateStruct(float? playRateAbs = 1f, EKuroEasingFuncType easeType = (EKuroEasingFuncType)0, float? easeDuration = 0f, float? easeExponent = 0f)
	{
		public float? PlayRateAbs = playRateAbs;

		public EKuroEasingFuncType EaseType = easeType;

		public float? EaseDuration = easeDuration;

		public float? EaseExponent = easeExponent;
	}

	public class PrePhysicsSequenceConfig : IStaticVariableResetter
	{
		private static HashSet<string> Paths;

		private static bool IsInit;

		static PrePhysicsSequenceConfig()
		{
			StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		}

		public static void CreateStaticDefaultValue()
		{
			Paths = new HashSet<string>();
			IsInit = false;
		}

		public static void ResetStaticDefaultValue()
		{
			Paths = null;
			IsInit = false;
		}

		public static bool Check(string? path = null)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			if (!IsInit)
			{
				IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("UpdateAnimRefLevelSequencePaths");
				if (stringArrayConfig != null)
				{
					foreach (string item in stringArrayConfig)
					{
						Paths.Add(item);
					}
				}
				IsInit = true;
			}
			return Paths.Contains(path);
		}
	}
}
