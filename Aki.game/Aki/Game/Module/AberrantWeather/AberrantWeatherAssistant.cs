using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;

namespace Aki.Game.Module.AberrantWeather;

internal sealed class AberrantWeatherAssistant
{
	private readonly struct SeasonTransition(int from, int to, UCurveFloat curve, float duration, float startValue, float endValue)
	{
		public readonly int From = from;

		public readonly int To = to;

		public readonly UCurveFloat Curve = curve;

		public readonly float Duration = duration;

		public readonly float StartValue = startValue;

		public readonly float EndValue = endValue;
	}

	private readonly Dictionary<(int From, int To), SeasonTransition> Transitions = new Dictionary<(int, int), SeasonTransition>();

	private readonly Dictionary<int, float> SeasonMpcValues = new Dictionary<int, float>();

	private readonly HashSet<int> LoadingResourceIds = new HashSet<int>();

	private int ResourceLoadVersion;

	private Nullable Parameter;

	private SeasonTransition? PlayingTransition;

	private double Elapsed;

	private int? StableSeasonId;

	private float? StableMpcValue;

	private float LastValue;

	private string? LastAudioState;

	public ESeasonPresentationPhase Phase { get; private set; }

	public bool HasSeasonMpcValue(int seasonId)
	{
		return SeasonMpcValues.ContainsKey(seasonId);
	}

	public bool IsSeasonApplied(int seasonId)
	{
		if (Phase == ESeasonPresentationPhase.Idle)
		{
			return StableSeasonId == seasonId;
		}
		return false;
	}

	public void StopTransition()
	{
		if (Phase == ESeasonPresentationPhase.Playing)
		{
			PlayingTransition = null;
			Phase = ESeasonPresentationPhase.Idle;
			StableSeasonId = null;
			StableMpcValue = null;
		}
	}

	public void PrepareResources(Action onPrepared)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		Phase = ESeasonPresentationPhase.Loading;
		int loadVersion = ++ResourceLoadVersion;
		IReadOnlyList<SeasonWeather> seasonConfigAll = AberrantWeatherConfig.Instance.GetSeasonConfigAll();
		if (seasonConfigAll == null || seasonConfigAll.Count < 2)
		{
			Transitions.Clear();
			SeasonMpcValues.Clear();
			Log instance = Log.Instance;
			(string, object) reference = ("configCount", seasonConfigAll?.Count);
			instance.Error((ELogModule)360, (ELogAuthor)101, "季节配置不足，无法确定表现端点", new ReadOnlySpan<(string, object)>(in reference));
			Phase = ESeasonPresentationPhase.Idle;
			onPrepared();
			return;
		}
		SeasonMpcValues.Clear();
		foreach (SeasonWeather item in seasonConfigAll)
		{
			SeasonWeather current = item;
			SeasonMpcValues.Add(current.Id, current.MpcValue);
		}
		Parameter = FNameUtil.GetDynamicFName("SeasonProgress_4.0");
		List<(int From, int To, string Path)> directions = new List<(int, int, string)>();
		foreach (SeasonWeather item2 in seasonConfigAll)
		{
			SeasonWeather current2 = item2;
			foreach (SeasonWeather item3 in seasonConfigAll)
			{
				SeasonWeather current3 = item3;
				if (current2.Id != current3.Id)
				{
					string transitionCurvePath = AberrantWeatherConfig.Instance.GetTransitionCurvePath(current2.Id, current3.Id);
					if (string.IsNullOrWhiteSpace(transitionCurvePath))
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("fromSeasonId", current2.Id);
						buffer[1] = ("toSeasonId", current3.Id);
						instance2.Error((ELogModule)360, (ELogAuthor)101, "缺少季节过渡曲线", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						directions.Add((current2.Id, current3.Id, transitionCurvePath));
					}
				}
			}
		}
		UCurveFloat?[] curves = new UCurveFloat[directions.Count];
		int remainingLoads = directions.Count;
		if (remainingLoads == 0)
		{
			FinishResourcePreparation(directions, curves, onPrepared);
			return;
		}
		for (int i = 0; i < directions.Count; i++)
		{
			int index = i;
			LoadResource<UCurveFloat>(directions[index].Path, loadVersion, (Action<UCurveFloat?>)((UCurveFloat? curve) =>
			{
				curves[index] = curve;
				int num = remainingLoads - 1;
				remainingLoads = num;
				if (remainingLoads == 0)
				{
					FinishResourcePreparation(directions, curves, onPrepared);
				}
			}));
		}
	}

	private void FinishResourcePreparation(List<(int From, int To, string Path)> directions, UCurveFloat?[] curves, Action onPrepared)
	{
		bool flag = false;
		try
		{
			Dictionary<(int, int), SeasonTransition> dictionary = new Dictionary<(int, int), SeasonTransition>();
			for (int i = 0; i < directions.Count; i++)
			{
				(int, int, string) tuple = directions[i];
				UCurveFloat val = curves[i];
				if (val == null || !((UnrealObject)val).IsValid())
				{
					continue;
				}
				if (!TryReadTransition(tuple.Item1, tuple.Item2, val, out SeasonTransition transition, out string error))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("fromSeasonId", tuple.Item1);
					buffer[1] = ("toSeasonId", tuple.Item2);
					buffer[2] = ("path", tuple.Item3);
					buffer[3] = ("error", error);
					instance.Error((ELogModule)360, (ELogAuthor)101, "季节过渡曲线校验失败", (ReadOnlySpan<(string, object)>)buffer);
					continue;
				}
				TryGetStableMpcValue(transition.StartValue, out var stableMpcValue);
				TryGetStableMpcValue(transition.EndValue, out var stableMpcValue2);
				if (!SeasonMpcValues.TryGetValue(tuple.Item1, out var value) || value != stableMpcValue || !SeasonMpcValues.TryGetValue(tuple.Item2, out var value2) || value2 != stableMpcValue2)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
					buffer2[0] = ("fromSeasonId", tuple.Item1);
					buffer2[1] = ("toSeasonId", tuple.Item2);
					buffer2[2] = ("path", tuple.Item3);
					buffer2[3] = ("startValue", transition.StartValue);
					buffer2[4] = ("endValue", transition.EndValue);
					instance2.Error((ELogModule)360, (ELogAuthor)101, "季节过渡曲线端点与 MpcValue 配置不一致，跳过该过渡", (ReadOnlySpan<(string, object)>)buffer2);
				}
				else
				{
					dictionary.Add((tuple.Item1, tuple.Item2), transition);
				}
			}
			Transitions.Clear();
			foreach (KeyValuePair<(int, int), SeasonTransition> item in dictionary)
			{
				Transitions.Add(item.Key, item.Value);
			}
			flag = true;
		}
		finally
		{
			Phase = ESeasonPresentationPhase.Idle;
			if (!flag)
			{
				Transitions.Clear();
			}
		}
		onPrepared();
	}

	public void ApplySeason(int seasonId)
	{
		PlayingTransition = null;
		if (Phase == ESeasonPresentationPhase.Playing)
		{
			Phase = ESeasonPresentationPhase.Idle;
		}
		if (!SeasonMpcValues.TryGetValue(seasonId, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("seasonId", seasonId);
			buffer[1] = ("lastValue", LastValue);
			instance.Error((ELogModule)360, (ELogAuthor)101, "季节没有可靠的表现端点，保留最后输出", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			StableSeasonId = seasonId;
			StableMpcValue = value;
			WriteMpc(value);
			WriteAudioState(seasonId);
		}
	}

	public bool TryStartTransition(int from, int to)
	{
		float? num = ReadMpc();
		if (num.HasValue && SeasonMpcValues.TryGetValue(to, out var value) && TryGetStableMpcValue(num.Value, out var stableMpcValue) && stableMpcValue == value)
		{
			return false;
		}
		if (!Transitions.TryGetValue((from, to), out var value2) || !((UnrealObject)value2.Curve).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("fromSeasonId", from);
			buffer[1] = ("toSeasonId", to);
			instance.Error((ELogModule)360, (ELogAuthor)101, "季节曲线不可用，跳过过渡", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!SeasonMpcValues.TryGetValue(from, out var value3) || StableSeasonId != from || StableMpcValue != value3)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("fromSeasonId", from);
			buffer2[1] = ("toSeasonId", to);
			buffer2[2] = ("stableSeasonId", StableSeasonId);
			buffer2[3] = ("stableMpcValue", StableMpcValue);
			instance2.Error((ELogModule)360, (ELogAuthor)101, "季节过渡来源与当前表现终态不一致，跳过过渡", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		PlayingTransition = value2;
		Elapsed = 0.0;
		Phase = ESeasonPresentationPhase.Playing;
		WriteMpc(value2.StartValue);
		WriteAudioState(to);
		return true;
	}

	public bool Tick(double seconds)
	{
		if (Phase != ESeasonPresentationPhase.Playing || !PlayingTransition.HasValue || !double.IsFinite(seconds) || seconds <= 0.0)
		{
			return false;
		}
		SeasonTransition value = PlayingTransition.Value;
		if (!((UnrealObject)value.Curve).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("fromSeasonId", value.From);
			buffer[1] = ("toSeasonId", value.To);
			instance.Error((ELogModule)360, (ELogAuthor)101, "正在播放的季节曲线已失效，直接落目标终态", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Elapsed = Math.Min(value.Duration, Elapsed + seconds);
			float num = ((Elapsed >= (double)value.Duration) ? value.EndValue : value.Curve.GetFloatValue((float)Elapsed));
			if (!float.IsFinite(num) || num < 0f || num > 3f)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("fromSeasonId", value.From);
				buffer2[1] = ("toSeasonId", value.To);
				buffer2[2] = ("elapsedSeconds", Elapsed);
				buffer2[3] = ("value", num);
				instance2.Error((ELogModule)360, (ELogAuthor)101, "季节曲线采样超出 [0,3]，直接落目标终态", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else if (Elapsed < (double)value.Duration)
			{
				WriteMpc(num);
				return false;
			}
		}
		WriteMpc(value.EndValue);
		TryGetStableMpcValue(value.EndValue, out var stableMpcValue);
		StableSeasonId = value.To;
		StableMpcValue = stableMpcValue;
		PlayingTransition = null;
		Phase = ESeasonPresentationPhase.Idle;
		return true;
	}

	public void Clear()
	{
		if (LoadingResourceIds.Count <= 0 && !StableSeasonId.HasValue)
		{
			_ = PlayingTransition.HasValue;
		}
		ResourceLoadVersion++;
		try
		{
			foreach (int loadingResourceId in LoadingResourceIds)
			{
				ResourceSystem.Instance.CancelAsyncLoad(loadingResourceId);
			}
		}
		finally
		{
			LoadingResourceIds.Clear();
			PlayingTransition = null;
			Phase = ESeasonPresentationPhase.Idle;
			StableSeasonId = null;
			StableMpcValue = null;
			LastAudioState = null;
			Parameter = null;
			Transitions.Clear();
			SeasonMpcValues.Clear();
		}
	}

	private void LoadResource<T>(string path, int loadVersion, Action<T?> onLoaded) where T : UObject, IUnrealUObject
	{
		if (loadVersion != ResourceLoadVersion)
		{
			return;
		}
		int loadId = -1;
		bool completed = false;
		Action<T, string> action = (T? asset, string _) =>
		{
			if (!completed && loadVersion == ResourceLoadVersion)
			{
				completed = true;
				LoadingResourceIds.Remove(loadId);
				object obj = asset;
				if (obj == null || !((UnrealObject)obj).IsValid())
				{
					Log.Instance.Error((ELogModule)360, (ELogAuthor)101, "季节资源加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				}
				onLoaded(asset);
			}
		};
		loadId = ResourceSystem.Instance.LoadAsync<T>(path, action, 100, "js_undefined");
		if (loadVersion != ResourceLoadVersion)
		{
			if (!completed && loadId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(loadId);
			}
		}
		else if (loadId == -1)
		{
			action(default, path);
		}
		else if (!completed)
		{
			LoadingResourceIds.Add(loadId);
		}
	}

	private static bool TryReadTransition(int from, int to, UCurveFloat curve, out SeasonTransition transition, out string error)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		transition = default;
		float num = 0f;
		float num2 = 0f;
		((UCurveBase)curve).GetTimeRange(ref num, ref num2);
		error = $"季节 {from}→{to} 曲线必须从 0 秒开始，末关键帧时间必须为正有限值：minTime={num}, maxTime={num2}。";
		if (!float.IsFinite(num) || !float.IsFinite(num2) || Math.Abs(num) >= 0.001f || num2 <= 0f)
		{
			return false;
		}
		Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(to);
		int? num3;
		if (!seasonConfig.HasValue)
		{
			num3 = null;
		}
		else
		{
			SeasonWeather valueOrDefault = seasonConfig.GetValueOrDefault();
			num3 = valueOrDefault.Duration;
		}
		int? value = num3;
		error = $"季节 {to} 的周期必须长于 {from}→{to} 的过渡时长，Duration 按秒解释：cycleDuration={value}, curveDuration={num2}。";
		if (!value.HasValue || value.Value <= 0 || num2 >= (float)value.Value)
		{
			return false;
		}
		float floatValue = curve.GetFloatValue(0f);
		float floatValue2 = curve.GetFloatValue(num2);
		error = $"季节 {from}→{to} 曲线必须使用 0、1、2、3 端点并沿相邻区间切换：startValue={floatValue}, endValue={floatValue2}。";
		if (!TryGetStableMpcValue(floatValue, out var stableMpcValue) || !TryGetStableMpcValue(floatValue2, out var stableMpcValue2) || stableMpcValue == stableMpcValue2 || Math.Abs(Math.Abs(floatValue2 - floatValue) - 1f) > 0.001f)
		{
			return false;
		}
		transition = new SeasonTransition(from, to, curve, num2, floatValue, floatValue2);
		return true;
	}

	private static bool TryGetStableMpcValue(float value, out float stableMpcValue)
	{
		stableMpcValue = 0f;
		if (!float.IsFinite(value) || value < 0f || value > 3f)
		{
			return false;
		}
		float num = MathF.Round(value);
		if (Math.Abs(value - num) > 0.001f)
		{
			return false;
		}
		stableMpcValue = num;
		if (stableMpcValue == 3f)
		{
			stableMpcValue = 0f;
		}
		return true;
	}

	private void WriteAudioState(int seasonId)
	{
		string seasonAudioState = AberrantWeatherDefine.GetSeasonAudioState(seasonId);
		if (!(LastAudioState == seasonAudioState))
		{
			AudioSystem.Instance.SetState("game_scene_4_0_weather", seasonAudioState, true);
			LastAudioState = seasonAudioState;
		}
	}

	private float? ReadMpc()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UMaterialParameterCollection sceneInteractionMaterialParameterCollection = RenderDataManager.Instance.GetSceneInteractionMaterialParameterCollection();
		UWorld world = GlobalData.World;
		if (sceneInteractionMaterialParameterCollection == null || !((UnrealObject)sceneInteractionMaterialParameterCollection).IsValid() || !Parameter.HasValue || world == null)
		{
			return null;
		}
		return UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)world, sceneInteractionMaterialParameterCollection, Parameter.Value);
	}

	private void WriteMpc(float value)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		LastValue = value;
		UMaterialParameterCollection sceneInteractionMaterialParameterCollection = RenderDataManager.Instance.GetSceneInteractionMaterialParameterCollection();
		UWorld world = GlobalData.World;
		if (sceneInteractionMaterialParameterCollection != null && ((UnrealObject)sceneInteractionMaterialParameterCollection).IsValid() && Parameter.HasValue && world != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)world, sceneInteractionMaterialParameterCollection, Parameter.Value, value);
		}
	}
}
