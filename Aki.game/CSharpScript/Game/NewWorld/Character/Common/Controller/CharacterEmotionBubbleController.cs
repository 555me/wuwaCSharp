using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

[Controller(0)]
public class CharacterEmotionBubbleController : ControllerBase
{
	private readonly Dictionary<int, IEmotionConfigInfo> MonsterEmotionMap = new Dictionary<int, IEmotionConfigInfo>();

	private readonly Dictionary<string, Dictionary<string, Dictionary<string, IEmotionBubbleConfig>>> EmotionMontageMap = new Dictionary<string, Dictionary<string, Dictionary<string, IEmotionBubbleConfig>>>();

	private readonly Dictionary<string, string> EmotionEffectMap = new Dictionary<string, string>();

	private static CharacterEmotionBubbleController? _Instance;

	public static CharacterEmotionBubbleController Instance => _Instance;

	protected override bool OnInit()
	{
		InitEmotionConfig();
		InitAnimalConfig();
		return true;
	}

	public IEmotionConfigInfo? GetMonsterEmotionConfigById(int id)
	{
		if (!MonsterEmotionMap.ContainsKey(id))
		{
			InitMonsterConfig(id);
		}
		MonsterEmotionMap.TryGetValue(id, out IEmotionConfigInfo value);
		return value;
	}

	public IEmotionEffectInfo? GetMonsterEmotionInfo(int id)
	{
		IEmotionConfigInfo monsterEmotionConfigById = GetMonsterEmotionConfigById(id);
		if (monsterEmotionConfigById == null)
		{
			return null;
		}
		EmotionEffectMap.TryGetValue(monsterEmotionConfigById.EmotionName, out string value);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new IEmotionEffectInfo
		{
			Effect = value,
			Socket = monsterEmotionConfigById.Socket,
			Offset = monsterEmotionConfigById.Offset
		};
	}

	public IEmotionEffectInfo? GetAnimalEmotionInfo(string blueprintPath, string emotion, string montage)
	{
		EmotionEffectMap.TryGetValue(emotion, out string value);
		IEmotionBubbleConfig value2 = null;
		if (EmotionMontageMap.TryGetValue(blueprintPath, out Dictionary<string, Dictionary<string, IEmotionBubbleConfig>> value3) && value3.TryGetValue(emotion, out var value4))
		{
			value4.TryGetValue(montage, out value2);
		}
		if (value != null && value2 != null)
		{
			return new IEmotionEffectInfo
			{
				Effect = value,
				Socket = value2.Socket,
				Offset = value2.Offset
			};
		}
		return null;
	}

	private void InitEmotionConfig()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EmotionBubbleConfig> configList = ConfigEmotionBubbleConfigAll.GetConfigList(true);
		if (configList == null || configList.Count == 0)
		{
			return;
		}
		foreach (EmotionBubbleConfig item in configList)
		{
			EmotionBubbleConfig current = item;
			EmotionEffectMap[current.EmotionName] = current.EmotionPath;
		}
	}

	private void InitMonsterConfig(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEmotionBubbleMonsterConfigById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return;
		}
		List<int> list = new List<int>();
		EmotionBubbleMonsterConfig value = config.Value;
		if (value.StateTagList() != null)
		{
			value = config.Value;
			string[] array = value.StateTagList();
			foreach (string text in array)
			{
				Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(text);
				int? num = (gameplayTagByName.HasValue ? new int?(GameplayTagExtensions.TagId(gameplayTagByName.GetValueOrDefault())) : ((int?)null));
				if (!num.HasValue || num == 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Id", id);
					buffer[1] = ("Tag", text);
					instance.Warn((ELogModule)29, (ELogAuthor)43, "[Emotion] InitMonsterConfig 没找到对应Tag", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					list.Add(num.Value);
				}
			}
		}
		if (list.Count == 0)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)43, "[Emotion] InitMonsterConfig 配置无任何有效 Tag，跳过", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return;
		}
		Dictionary<int, IEmotionConfigInfo> monsterEmotionMap = MonsterEmotionMap;
		IEmotionConfigInfo emotionConfigInfo = new IEmotionConfigInfo();
		value = config.Value;
		emotionConfigInfo.EmotionName = value.EmotionName;
		emotionConfigInfo.TagList = list;
		value = config.Value;
		emotionConfigInfo.Socket = value.AttachPoint;
		value = config.Value;
		double num2 = value.Offset(0);
		value = config.Value;
		double num3 = value.Offset(1);
		value = config.Value;
		emotionConfigInfo.Offset = Vector.Create(num2, num3, (double)value.Offset(2));
		monsterEmotionMap[id] = emotionConfigInfo;
	}

	private void InitAnimalConfig()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EmotionBubbleAnimalConfig> configList = ConfigEmotionBubbleAnimalConfigAll.GetConfigList(true);
		if (configList == null || configList.Count == 0)
		{
			return;
		}
		foreach (EmotionBubbleAnimalConfig item in configList)
		{
			EmotionBubbleAnimalConfig current = item;
			string monsterBp = current.MonsterBp;
			if (!EmotionMontageMap.ContainsKey(monsterBp))
			{
				EmotionMontageMap[monsterBp] = new Dictionary<string, Dictionary<string, IEmotionBubbleConfig>>();
			}
			Dictionary<string, Dictionary<string, IEmotionBubbleConfig>> dictionary = EmotionMontageMap[monsterBp];
			string montagePath = current.MontagePath;
			if (montagePath.Length < 1)
			{
				Log.Instance.Warn((ELogModule)29, (ELogAuthor)43, "[Emotion] InitAnimalConfig MontagePath为空", new ReadOnlySpan<(string, object)>(("BlueprintPath", (object)monsterBp)));
				continue;
			}
			if (!dictionary.ContainsKey(current.EmotionName))
			{
				dictionary[current.EmotionName] = new Dictionary<string, IEmotionBubbleConfig>();
			}
			dictionary[current.EmotionName][montagePath] = new IEmotionBubbleConfig
			{
				Socket = current.AttachPoint,
				Offset = Vector.Create((double)current.Offset(0), (double)current.Offset(1), (double)current.Offset(2))
			};
		}
	}

	public static CharacterEmotionBubbleController GetOrCreateInstance()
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
		_Instance = new CharacterEmotionBubbleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterEmotionBubbleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
