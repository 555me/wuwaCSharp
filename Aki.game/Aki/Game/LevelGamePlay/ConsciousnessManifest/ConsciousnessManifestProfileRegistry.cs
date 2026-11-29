using System;
using System.Collections.Generic;
using System.Text;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessManifestProfileRegistry : Singleton
{
	private PDA_ConsciousnessManifestProfileSet_C? _profileSet;

	private readonly HashSet<PDA_ConsciousnessManifestProfileSet_C> _rootedProfileSets = new HashSet<PDA_ConsciousnessManifestProfileSet_C>();

	private readonly HashSet<PDA_ConsciousnessManifestProfileSet_C> _pendingReleaseProfileSets = new HashSet<PDA_ConsciousnessManifestProfileSet_C>();

	private readonly Dictionary<PDA_ConsciousnessManifestProfileSet_C, int> _activeProfileSetRefCounts = new Dictionary<PDA_ConsciousnessManifestProfileSet_C, int>();

	private readonly Dictionary<PDA_ConsciousnessManifestProfile_C, int> _rootedProfileRefCounts = new Dictionary<PDA_ConsciousnessManifestProfile_C, int>();

	private static ConsciousnessManifestProfileRegistry? _instance;

	public static ConsciousnessManifestProfileRegistry Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ConsciousnessManifestProfileRegistry();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public event Action? ProfileSetChanged;

	public bool SetProfileSet(PDA_ConsciousnessManifestProfileSet_C? profileSet)
	{
		if (profileSet == null || !((UnrealObject)profileSet).IsValid() || !IsValidProfileSetIndex(profileSet))
		{
			if (_profileSet == profileSet)
			{
				ProfileSetChanged?.Invoke();
			}
			return false;
		}
		if (_profileSet == profileSet)
		{
			ProfileSetChanged?.Invoke();
			return true;
		}
		ReleaseOrDeferProfileSet(_profileSet);
		_profileSet = profileSet;
		if (_rootedProfileSets.Add(profileSet))
		{
			UKuroStaticLibrary.AddToRoot((UObject)(object)profileSet);
		}
		_pendingReleaseProfileSets.Remove(profileSet);
		ProfileSetChanged?.Invoke();
		return true;
	}

	public void ClearProfileSet()
	{
		if (_profileSet != null)
		{
			ReleaseOrDeferProfileSet(_profileSet);
			_profileSet = null;
			ProfileSetChanged?.Invoke();
		}
	}

	public bool TryGetMatchedProfilePath(Entity entity, out PDA_ConsciousnessManifestProfileSet_C? profileSet, out string profilePath, bool logModeTags = false)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		profileSet = _profileSet;
		profilePath = "";
		PDA_ConsciousnessManifestProfileSet_C? obj = profileSet;
		if (obj == null || !((UnrealObject)obj).IsValid())
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 未配置有效的 ProfileSet Data Asset", new ReadOnlySpan<(string, object)>(("entity", (object)((ObjectBase)entity).Id)));
			return false;
		}
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		FGameplayTag val = default;
		int num = 0;
		StringBuilder stringBuilder = (logModeTags ? new StringBuilder() : null);
		Enumerator<FGameplayTag, TSoftObjectPtr<PDA_ConsciousnessManifestProfile_C>> enumerator = profileSet.Profiles.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val4, val5) = enumerator.Current;
				int num2 = GameplayTagExtensions.TagId(val4);
				bool flag = num2 != 0 && (component?.HasTag(num2) ?? false);
				if (stringBuilder != null)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 4, stringBuilder2);
					handler.AppendLiteral("[");
					handler.AppendFormatted<FName>(val4.TagName);
					handler.AppendLiteral("(");
					handler.AppendFormatted(num2);
					handler.AppendLiteral(") => ");
					handler.AppendFormatted(((FSoftObjectPtr)val5).ToAssetPathName());
					handler.AppendLiteral(" : ");
					handler.AppendFormatted(flag ? "命中" : "未命中");
					handler.AppendLiteral("]");
					stringBuilder2.Append(ref handler);
				}
				if (flag)
				{
					num++;
					val = val4;
					profilePath = ((FSoftObjectPtr)val5).ToAssetPathName();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (stringBuilder != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("entity", ((ObjectBase)entity).Id);
			buffer[1] = ("hasTagComponent", component != null);
			buffer[2] = ("profileCount", profileSet.Profiles.Num());
			buffer[3] = ("matchCount", num);
			buffer[4] = ("modeTags", stringBuilder.ToString());
			instance.Info((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 进入玩法时机甲上的 ModeTag 匹配情况", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (num == 1 && !string.IsNullOrEmpty(profilePath))
		{
			return true;
		}
		Log instance2 = Log.Instance;
		string text = ((num == 0) ? "[ConsciousnessManifest] 机甲实体没有匹配的 ModeTag" : "[ConsciousnessManifest] 机甲实体匹配到多个 ModeTag");
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("entity", ((ObjectBase)entity).Id);
		buffer2[1] = ("matchCount", num);
		buffer2[2] = ("matchedTag", ((object)val.TagName/*cast due to constrained. prefix*/).ToString());
		instance2.Error((ELogModule)109, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer2);
		profilePath = "";
		return false;
	}

	public ConsciousnessManifestProfileLoadRequest LoadProfileAsync(string profilePath)
	{
		ConsciousnessManifestProfileLoadRequest consciousnessManifestProfileLoadRequest = new ConsciousnessManifestProfileLoadRequest();
		consciousnessManifestProfileLoadRequest.Start(profilePath);
		return consciousnessManifestProfileLoadRequest;
	}

	public bool IsValidLoadedProfile(PDA_ConsciousnessManifestProfile_C? profile, string profilePath)
	{
		if (profile != null && ((UnrealObject)profile).IsValid() && IsValidProfile(profile))
		{
			return true;
		}
		Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[ConsciousnessManifest] 异步加载的 Profile 无效", new ReadOnlySpan<(string, object)>(("profilePath", (object)profilePath)));
		return false;
	}

	public void AcquireActiveResources(PDA_ConsciousnessManifestProfileSet_C? profileSet, PDA_ConsciousnessManifestProfile_C? profile)
	{
		if (profileSet != null)
		{
			_activeProfileSetRefCounts[profileSet] = _activeProfileSetRefCounts.GetValueOrDefault(profileSet, 0) + 1;
		}
		if (profile != null)
		{
			AddProfileRoot(profile);
		}
	}

	public void ReleaseActiveResources(PDA_ConsciousnessManifestProfileSet_C? profileSet, PDA_ConsciousnessManifestProfile_C? profile)
	{
		if (profile != null)
		{
			ReleaseProfileRoot(profile);
		}
		if (profileSet == null || !_activeProfileSetRefCounts.TryGetValue(profileSet, out var value))
		{
			return;
		}
		if (value > 1)
		{
			_activeProfileSetRefCounts[profileSet] = value - 1;
			return;
		}
		_activeProfileSetRefCounts.Remove(profileSet);
		if (_profileSet != profileSet && _pendingReleaseProfileSets.Remove(profileSet))
		{
			ReleaseRoot(profileSet);
		}
	}

	public bool IsCurrentMatch(Entity entity, PDA_ConsciousnessManifestProfileSet_C profileSet, string profilePath)
	{
		if (_profileSet == profileSet && ((UnrealObject)profileSet).IsValid() && IsValidProfileSetIndex(profileSet) && TryGetMatchedProfilePath(entity, out PDA_ConsciousnessManifestProfileSet_C profileSet2, out string profilePath2) && profileSet2 == profileSet)
		{
			return profilePath2 == profilePath;
		}
		return false;
	}

	private static bool IsValidProfileSetIndex(PDA_ConsciousnessManifestProfileSet_C profileSet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (profileSet.Profiles.Num() == 0)
		{
			return false;
		}
		Enumerator<FGameplayTag, TSoftObjectPtr<PDA_ConsciousnessManifestProfile_C>> enumerator = profileSet.Profiles.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, val4) = enumerator.Current;
				if (GameplayTagExtensions.TagId(val3) == 0 || string.IsNullOrEmpty(((FSoftObjectPtr)val4).ToAssetPathName()))
				{
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return true;
	}

	private static bool IsValidProfile(PDA_ConsciousnessManifestProfile_C profile)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		FName val;
		if (ConsciousnessManifestProfileUtils.GetMode(profile) != EConsciousnessManifestMode.None && profile.SpecificScanType > 0 && !(profile.ScanStartRadius < 0f) && !(profile.ScanMaxRadius < profile.ScanStartRadius) && !(profile.ScanExpandDuration <= 0f))
		{
			val = profile.NiagaraRadiusParameter;
			if (!val.IsNone())
			{
				if (profile.ScanPostProcessModel != null)
				{
					val = profile.PostProcessRadiusParameter;
					if (!val.IsNone())
					{
						val = profile.PostProcessPercentParameter;
						if (!val.IsNone() && !(profile.PostProcessMaxRadius <= 0f))
						{
							goto IL_0082;
						}
					}
					return false;
				}
				goto IL_0082;
			}
		}
		return false;
		IL_0082:
		int num = GameplayTagExtensions.TagId(profile.InRangeStateTag);
		int num2 = GameplayTagExtensions.TagId(profile.OutOfRangeStateTag);
		if (num == 0 || num2 == 0 || num == num2 || GameplayTagUtils.IsChildTag(num, num2) || GameplayTagUtils.IsChildTag(num2, num))
		{
			return false;
		}
		if (!(profile is PDA_ConsciousnessManifestBubbleProfile_C pDA_ConsciousnessManifestBubbleProfile_C))
		{
			if (profile is PDA_ConsciousnessManifestFishProfile_C pDA_ConsciousnessManifestFishProfile_C && (!float.IsFinite(pDA_ConsciousnessManifestFishProfile_C.FishScanRadiusScale) || pDA_ConsciousnessManifestFishProfile_C.FishScanRadiusScale < 0f || !float.IsFinite(pDA_ConsciousnessManifestFishProfile_C.FishScanRadiusPadding) || pDA_ConsciousnessManifestFishProfile_C.FishScanRadiusPadding < 0f || pDA_ConsciousnessManifestFishProfile_C.MaxAimDistance <= 0f || !float.IsFinite(pDA_ConsciousnessManifestFishProfile_C.AimHalfAngleDegrees) || pDA_ConsciousnessManifestFishProfile_C.AimHalfAngleDegrees <= 0f || pDA_ConsciousnessManifestFishProfile_C.AimHalfAngleDegrees > 90f || TEnumAsByte<ETraceTypeQuery>.op_Implicit(pDA_ConsciousnessManifestFishProfile_C.WorldTraceChannel) >= 32 || GameplayTagExtensions.TagId(pDA_ConsciousnessManifestFishProfile_C.AimTargetTag) == 0))
			{
				goto IL_023f;
			}
		}
		else if (!float.IsFinite(pDA_ConsciousnessManifestBubbleProfile_C.BubbleScanRadiusScale) || pDA_ConsciousnessManifestBubbleProfile_C.BubbleScanRadiusScale < 0f || !float.IsFinite(pDA_ConsciousnessManifestBubbleProfile_C.BubbleScanRadiusPadding) || pDA_ConsciousnessManifestBubbleProfile_C.BubbleScanRadiusPadding < 0f || pDA_ConsciousnessManifestBubbleProfile_C.MaxAimDistance <= 0f || TEnumAsByte<ETraceTypeQuery>.op_Implicit(pDA_ConsciousnessManifestBubbleProfile_C.WorldTraceChannel) >= 32 || !IsValidBubbleTags(pDA_ConsciousnessManifestBubbleProfile_C) || (profile is PDA_ConsciousnessManifestBubbleEnergyProfile_C pDA_ConsciousnessManifestBubbleEnergyProfile_C && (pDA_ConsciousnessManifestBubbleEnergyProfile_C.RequiredConsecutiveSuccesses <= 0 || pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleMinEliminateCount <= 0 || !float.IsFinite(pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleDurationSeconds) || pDA_ConsciousnessManifestBubbleEnergyProfile_C.UniversalBubbleDurationSeconds <= 0f)))
		{
			goto IL_023f;
		}
		if (profile is PDA_ConsciousnessManifestJellyfishProfile_C pDA_ConsciousnessManifestJellyfishProfile_C)
		{
			val = pDA_ConsciousnessManifestJellyfishProfile_C.MpcRadiusParameter;
			return !val.IsNone();
		}
		return true;
		IL_023f:
		return false;
	}

	private static bool IsValidBubbleTags(PDA_ConsciousnessManifestBubbleProfile_C profile)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		Enumerator<TEnumAsByte<BPE_BubbleColor>, FGameplayTag> enumerator = profile.BubbleColorTags.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out var _, out var value);
				int num = GameplayTagExtensions.TagId(value);
				if (num == 0 || !hashSet.Add(num))
				{
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (profile.BubbleColorTags.ContainsKey(TEnumAsByte<BPE_BubbleColor>.op_Implicit(BPE_BubbleColor.Red)) && profile.BubbleColorTags.ContainsKey(TEnumAsByte<BPE_BubbleColor>.op_Implicit(BPE_BubbleColor.Blue)) && profile.BubbleColorTags.ContainsKey(TEnumAsByte<BPE_BubbleColor>.op_Implicit(BPE_BubbleColor.Green)) && profile.BubbleColorTags.ContainsKey(TEnumAsByte<BPE_BubbleColor>.op_Implicit(BPE_BubbleColor.Purple)))
		{
			return profile.BubbleColorTags.ContainsKey(TEnumAsByte<BPE_BubbleColor>.op_Implicit(BPE_BubbleColor.Golden));
		}
		return false;
	}

	private void ReleaseOrDeferProfileSet(PDA_ConsciousnessManifestProfileSet_C? profileSet)
	{
		if (profileSet != null)
		{
			if (_activeProfileSetRefCounts.GetValueOrDefault(profileSet, 0) > 0)
			{
				_pendingReleaseProfileSets.Add(profileSet);
			}
			else
			{
				ReleaseRoot(profileSet);
			}
		}
	}

	private void ReleaseRoot(PDA_ConsciousnessManifestProfileSet_C profileSet)
	{
		_pendingReleaseProfileSets.Remove(profileSet);
		if (_rootedProfileSets.Remove(profileSet) && ((UnrealObject)profileSet).IsValid())
		{
			UKuroStaticLibrary.RemoveFromRoot((UObject)(object)profileSet);
		}
	}

	private void AddProfileRoot(PDA_ConsciousnessManifestProfile_C profile)
	{
		int valueOrDefault = _rootedProfileRefCounts.GetValueOrDefault(profile, 0);
		if (valueOrDefault == 0)
		{
			UKuroStaticLibrary.AddToRoot((UObject)(object)profile);
		}
		_rootedProfileRefCounts[profile] = valueOrDefault + 1;
	}

	private void ReleaseProfileRoot(PDA_ConsciousnessManifestProfile_C profile)
	{
		if (!_rootedProfileRefCounts.TryGetValue(profile, out var value))
		{
			return;
		}
		if (value > 1)
		{
			_rootedProfileRefCounts[profile] = value - 1;
			return;
		}
		_rootedProfileRefCounts.Remove(profile);
		if (((UnrealObject)profile).IsValid())
		{
			UKuroStaticLibrary.RemoveFromRoot((UObject)(object)profile);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ConsciousnessManifestProfileRegistry? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ConsciousnessManifestProfileRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
