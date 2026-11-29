using System;
using System.Collections.Generic;

public class NewbieCourseV2Define : IStaticVariableResetter
{
	public const float RewardListContentTopPadding = 16f;

	public static Dictionary<ENewbieCourseV2ItemState, string> LevelPrefixSpriteIds;

	public static Dictionary<ENewbieCourseV2ItemState, string> BackgroundTextureIds;

	public static Dictionary<ENewbieCourseV2ItemState, string> BackgroundHoldTextureIds;

	public static Dictionary<ENewbieCourseV2ItemState, string> LeftDigitMaterialIds;

	public static Dictionary<ENewbieCourseV2ItemState, string> RightDigitMaterialIds;

	static NewbieCourseV2Define()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LevelPrefixSpriteIds = new Dictionary<ENewbieCourseV2ItemState, string>
		{
			{
				ENewbieCourseV2ItemState.Unaccomplished,
				"SP_SynesthesiaLvBlue"
			},
			{
				ENewbieCourseV2ItemState.CanReceive,
				"SP_SynesthesiaLvGold"
			},
			{
				ENewbieCourseV2ItemState.HasReceived,
				"SP_SynesthesiaLvPurple"
			}
		};
		BackgroundTextureIds = new Dictionary<ENewbieCourseV2ItemState, string>
		{
			{
				ENewbieCourseV2ItemState.Unaccomplished,
				"T_TogSynesthesiaANor"
			},
			{
				ENewbieCourseV2ItemState.CanReceive,
				"T_TogSynesthesiaCNor"
			},
			{
				ENewbieCourseV2ItemState.HasReceived,
				"T_TogSynesthesiaBNor"
			}
		};
		BackgroundHoldTextureIds = new Dictionary<ENewbieCourseV2ItemState, string>
		{
			{
				ENewbieCourseV2ItemState.Unaccomplished,
				"T_TogSynesthesiaAHold"
			},
			{
				ENewbieCourseV2ItemState.CanReceive,
				"T_TogSynesthesiaCHold"
			},
			{
				ENewbieCourseV2ItemState.HasReceived,
				"T_TogSynesthesiaBHold"
			}
		};
		LeftDigitMaterialIds = new Dictionary<ENewbieCourseV2ItemState, string>
		{
			{
				ENewbieCourseV2ItemState.Unaccomplished,
				"MI_TextureClipAlphaLockL"
			},
			{
				ENewbieCourseV2ItemState.CanReceive,
				"MI_TextureClipAlphaRewardL"
			},
			{
				ENewbieCourseV2ItemState.HasReceived,
				"MI_TextureClipAlphaDoneL"
			}
		};
		RightDigitMaterialIds = new Dictionary<ENewbieCourseV2ItemState, string>
		{
			{
				ENewbieCourseV2ItemState.Unaccomplished,
				"MI_TextureClipAlphaLockR"
			},
			{
				ENewbieCourseV2ItemState.CanReceive,
				"MI_TextureClipAlphaRewardR"
			},
			{
				ENewbieCourseV2ItemState.HasReceived,
				"MI_TextureClipAlphaDoneR"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		LevelPrefixSpriteIds = null;
		BackgroundTextureIds = null;
		BackgroundHoldTextureIds = null;
		LeftDigitMaterialIds = null;
		RightDigitMaterialIds = null;
	}
}
