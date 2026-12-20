using System;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public class ConsciousnessManifestBubbleColorUtils : Singleton
{
	internal readonly (ELevelEntityAbilityType Type, BPE_BubbleColor Color)[] UnlockAbilities = new (ELevelEntityAbilityType, BPE_BubbleColor)[6]
	{
		(ELevelEntityAbilityType.PlayerManifestBubbleColorGolden, BPE_BubbleColor.Golden),
		(ELevelEntityAbilityType.PlayerManifestBubbleColorBlue, BPE_BubbleColor.Blue),
		(ELevelEntityAbilityType.PlayerManifestBubbleColorGreen, BPE_BubbleColor.Green),
		(ELevelEntityAbilityType.PlayerManifestBubbleColorRed, BPE_BubbleColor.Red),
		(ELevelEntityAbilityType.PlayerManifestBubbleColorPurple, BPE_BubbleColor.Purple),
		(ELevelEntityAbilityType.PlayerManifestBubbleColorBlack, BPE_BubbleColor.Black)
	};

	private const float REFRESH_FALLBACK_INTERVAL_MILLISECONDS = 1000f;

	private static ConsciousnessManifestBubbleColorUtils? _instance;

	public static ConsciousnessManifestBubbleColorUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ConsciousnessManifestBubbleColorUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	internal void Refresh(Entity owner, ConsciousnessManifestContext context)
	{
		if (!context.IsActive)
		{
			return;
		}
		if (context.IsRefreshingBubbleColors)
		{
			context.BubbleColorRefreshRequested = true;
			return;
		}
		int sessionId = context.SessionId;
		context.IsRefreshingBubbleColors = true;
		context.BubbleColorRefreshRequested = false;
		try
		{
			EventSystem.Instance.EmitWithTarget(owner, EEventName.ConsciousnessManifestBubbleColorEvaluate);
			if (context.IsActive && context.SessionId == sessionId)
			{
				EventSystem.Instance.EmitWithTarget(owner, EEventName.ConsciousnessManifestBubbleColorWeight);
				if (context.IsActive && context.SessionId == sessionId)
				{
					EventSystem.Instance.EmitWithTarget(owner, EEventName.ConsciousnessManifestBubbleColorSelect);
				}
			}
		}
		finally
		{
			context.IsRefreshingBubbleColors = false;
			context.LastBubbleColorRefreshKey = ((context.IsActive && context.SessionId == sessionId && !context.BubbleColorRefreshRequested) ? new BubbleColorRefreshKey?(BuildRefreshKey(context)) : ((BubbleColorRefreshKey?)null));
			context.BubbleColorRefreshElapsedMilliseconds = 0f;
		}
	}

	internal void RefreshIfDirty(Entity owner, ConsciousnessManifestContext context, float deltaMilliseconds)
	{
		if (!context.IsActive || context.IsRefreshingBubbleColors)
		{
			return;
		}
		context.BubbleColorRefreshElapsedMilliseconds += Math.Max(deltaMilliseconds, 0f);
		BubbleColorRefreshKey? lastBubbleColorRefreshKey = context.LastBubbleColorRefreshKey;
		if (lastBubbleColorRefreshKey.HasValue)
		{
			BubbleColorRefreshKey valueOrDefault = lastBubbleColorRefreshKey.GetValueOrDefault();
			if (context.BubbleColorRefreshElapsedMilliseconds < 1000f && valueOrDefault == BuildRefreshKey(context))
			{
				return;
			}
		}
		Refresh(owner, context);
	}

	private static BubbleColorRefreshKey BuildRefreshKey(ConsciousnessManifestContext context)
	{
		return new BubbleColorRefreshKey(context.SessionId, context.Mode, context.RevealVersion, ConsciousnessManifestRegistry.Instance.BarrierStateVersion, context.BubbleColorTagVersion, context.PendingBubbleShots.Count, context.BubbleReloadRequested, context.ForcedBubbleColor, context.HasLoadedUniversalBubble, context.BubbleColor, context.UniversalBubbleColor, context.BlockBubbleColor, context.UniversalBubbleRemainingMilliseconds > 0f, context.BubbleConsecutiveSuccessCount, context.BubbleColorContributions.Count, context.UsableBubbleColors.Count);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ConsciousnessManifestBubbleColorUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ConsciousnessManifestBubbleColorUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
