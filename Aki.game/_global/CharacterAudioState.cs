using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Audio;
using UnrealEngine;

internal sealed class CharacterAudioState : IStaticVariableResetter
{
	private static Dictionary<E_FootstepVariant, string> FootstepVariantMap;

	private static Dictionary<E_FoleyVariant, string> FoleyVariantMap;

	public string CurrentFootstepTexture { get; set; } = "DirtSurface";

	public string CurrentFootstepVariant { get; private set; } = "walk";

	public string CurrentFoleyVariant { get; private set; } = "weak";

	public string CurrentWaterType { get; set; } = "default";

	public EAudioMoveState LastMoveState { get; private set; } = EAudioMoveState.None;

	public bool IsInAudioShrubOverride { get; private set; }

	public Nullable AudioShrubTagNameOverride { get; private set; }

	public bool TrySetFootstepVariant(E_FootstepVariant variant)
	{
		if (!FootstepVariantMap.TryGetValue(variant, out string value))
		{
			return false;
		}
		CurrentFootstepVariant = value;
		return true;
	}

	public bool TrySetFoleyVariant(E_FoleyVariant variant)
	{
		if (!FoleyVariantMap.TryGetValue(variant, out string value))
		{
			return false;
		}
		CurrentFoleyVariant = value;
		return true;
	}

	public bool SetMoveState(EAudioMoveState value)
	{
		if (LastMoveState == value)
		{
			return false;
		}
		LastMoveState = value;
		return true;
	}

	public void SetShrubOverride(bool isInShrub, FName tag)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		IsInAudioShrubOverride = isInShrub;
		AudioShrubTagNameOverride = tag;
	}

	static CharacterAudioState()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FootstepVariantMap = new Dictionary<E_FootstepVariant, string>
		{
			{
				E_FootstepVariant.land,
				"land"
			},
			{
				E_FootstepVariant.run,
				"run"
			},
			{
				E_FootstepVariant.runstop,
				"runstop"
			},
			{
				E_FootstepVariant.sprint,
				"sprint"
			},
			{
				E_FootstepVariant.sprintstop,
				"sprintstop"
			},
			{
				E_FootstepVariant.walk,
				"walk"
			},
			{
				E_FootstepVariant.walkstop,
				"walkstop"
			},
			{
				E_FootstepVariant.turnback,
				"turnback"
			}
		};
		FoleyVariantMap = new Dictionary<E_FoleyVariant, string>
		{
			{
				E_FoleyVariant.bodyfall,
				"bodyfall"
			},
			{
				E_FoleyVariant.fly,
				"fly"
			},
			{
				E_FoleyVariant.run,
				"run"
			},
			{
				E_FoleyVariant.sprint,
				"sprint"
			},
			{
				E_FoleyVariant.hard,
				"hard"
			},
			{
				E_FoleyVariant.hardfast,
				"hardfast"
			},
			{
				E_FoleyVariant.weak,
				"weak"
			},
			{
				E_FoleyVariant.weakfast,
				"weakfast"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		FootstepVariantMap = null;
		FoleyVariantMap = null;
	}
}
