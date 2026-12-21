using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessManifestContext : IClear
{
	public bool IsActive;

	public int SessionId;

	public EConsciousnessManifestMode Mode;

	public PDA_ConsciousnessManifestProfile_C? ActiveProfile;

	public PDA_ConsciousnessManifestProfileSet_C? ActiveProfileSet;

	public string ActiveProfilePath = "";

	public float ScanElapsedMilliseconds;

	public readonly Vector ScanCenter = Vector.Create();

	public float CurrentScanRadius;

	public readonly HashSet<string> RevealedTargetKeys = new HashSet<string>();

	public int RevealVersion;

	public readonly HashSet<string> ManifestStateTargetKeys = new HashSet<string>();

	public readonly Dictionary<int, BubbleShotPlan> PendingBubbleShots = new Dictionary<int, BubbleShotPlan>();

	public readonly Dictionary<int, TimerHandle> PendingBubbleShotTimers = new Dictionary<int, TimerHandle>();

	public BubbleShotPlan? CurrentBubbleShotPlan;

	public int NextBubbleShotPlanId;

	public readonly ConsciousnessAimResult AimResult = new ConsciousnessAimResult();

	public readonly ConsciousnessManifestStateTag ColorStateTag = new ConsciousnessManifestStateTag();

	public readonly ConsciousnessManifestStateTag AimStateTag = new ConsciousnessManifestStateTag();

	public BPE_BubbleColor BubbleColor;

	public int BubbleConsecutiveSuccessCount;

	public float UniversalBubbleRemainingMilliseconds;

	public bool HasLoadedUniversalBubble;

	public readonly Dictionary<ELevelEntityAbilityType, BPE_BubbleColor> BubbleColorContributions = new Dictionary<ELevelEntityAbilityType, BPE_BubbleColor>();

	public BPE_BubbleColor? UniversalBubbleColor;

	public BPE_BubbleColor? BlockBubbleColor;

	public BPE_BubbleColor? ForcedBubbleColor;

	public bool BubbleReloadRequested;

	public bool RestrictBubbleColorsToBarriers;

	public bool HasBubbleCoreTarget;

	public bool HasBubbleBarrierColors;

	internal bool IsRefreshingBubbleColors;

	public readonly List<BPE_BubbleColor> UsableBubbleColors = new List<BPE_BubbleColor>();

	public readonly Dictionary<BPE_BubbleColor, int> BubbleColorWeights = new Dictionary<BPE_BubbleColor, int>();

	public int BubbleColorTagVersion;

	internal BubbleColorRefreshKey? LastBubbleColorRefreshKey;

	internal bool BubbleColorRefreshRequested;

	internal float BubbleColorRefreshElapsedMilliseconds;

	public void Begin(PDA_ConsciousnessManifestProfile_C profile, PDA_ConsciousnessManifestProfileSet_C profileSet, string profilePath)
	{
		IsActive = true;
		SessionId++;
		ActiveProfile = profile;
		ActiveProfileSet = profileSet;
		ActiveProfilePath = profilePath;
		Mode = ConsciousnessManifestProfileUtils.GetMode(profile);
		ScanElapsedMilliseconds = 0f;
		CurrentScanRadius = profile.ScanStartRadius;
		RevealedTargetKeys.Clear();
		RevealVersion++;
		ManifestStateTargetKeys.Clear();
		PendingBubbleShots.Clear();
		PendingBubbleShotTimers.Clear();
		CurrentBubbleShotPlan = null;
		AimResult.Reset(Mode);
		ColorStateTag.Clear();
		AimStateTag.Clear();
		BubbleConsecutiveSuccessCount = 0;
		UniversalBubbleRemainingMilliseconds = 0f;
		HasLoadedUniversalBubble = false;
		ResetBubbleColorState();
		BubbleColorWeights.Clear();
		UsableBubbleColors.Clear();
	}

	public void Reset()
	{
		IsActive = false;
		Mode = EConsciousnessManifestMode.None;
		ActiveProfile = null;
		ActiveProfileSet = null;
		ActiveProfilePath = "";
		ScanElapsedMilliseconds = 0f;
		CurrentScanRadius = 0f;
		RevealedTargetKeys.Clear();
		RevealVersion++;
		ManifestStateTargetKeys.Clear();
		PendingBubbleShots.Clear();
		PendingBubbleShotTimers.Clear();
		CurrentBubbleShotPlan = null;
		AimResult.Reset(EConsciousnessManifestMode.None);
		ColorStateTag.Clear();
		AimStateTag.Clear();
		BubbleConsecutiveSuccessCount = 0;
		UniversalBubbleRemainingMilliseconds = 0f;
		HasLoadedUniversalBubble = false;
		ResetBubbleColorState();
		BubbleColorWeights.Clear();
		UsableBubbleColors.Clear();
	}

	public bool ClearObject()
	{
		Reset();
		SessionId = 0;
		ScanCenter.Reset();
		RevealVersion = 0;
		NextBubbleShotPlanId = 0;
		BubbleColor = BPE_BubbleColor.Golden;
		BubbleReloadRequested = false;
		BubbleColorTagVersion = 0;
		return true;
	}

	private void ResetBubbleColorState()
	{
		BubbleColorContributions.Clear();
		UniversalBubbleColor = null;
		BlockBubbleColor = null;
		ForcedBubbleColor = null;
		BubbleReloadRequested = true;
		RestrictBubbleColorsToBarriers = false;
		HasBubbleCoreTarget = false;
		HasBubbleBarrierColors = false;
		IsRefreshingBubbleColors = false;
		LastBubbleColorRefreshKey = null;
		BubbleColorRefreshRequested = false;
		BubbleColorRefreshElapsedMilliseconds = 0f;
	}
}
