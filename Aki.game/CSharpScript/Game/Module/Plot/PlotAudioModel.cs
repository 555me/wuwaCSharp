using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Aki.Config;

namespace CSharpScript.Game.Module.Plot;

public class PlotAudioModel : ModelBase
{
	private const string GLOBAL = "gl";

	private static PlotAudioModel? _Instance;

	public static PlotAudioModel Instance => _Instance;

	public string GetExternalSourcesMediaName(PlotAudio config)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string value = "";
		string value2 = UpdateVarExtension(config.VarParams, config.FileName);
		switch (LanguageSystem.Instance.PackageAudio)
		{
		case "zh":
			flag = config.CheckGenderZh;
			break;
		case "en":
			flag = config.CheckGenderEn;
			break;
		case "ja":
			flag = config.CheckGenderJa;
			break;
		case "ko":
			flag = config.CheckGenderKo;
			break;
		}
		string value3 = LanguageSystem.Instance.PackageAudio;
		if (config.GlobalLanguage)
		{
			value3 = "gl";
		}
		if (flag)
		{
			value = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "_F" : "_M");
		}
		stringBuilder.Append(value3).Append("_").Append(value2)
			.Append(value)
			.Append(".wem");
		return stringBuilder.ToString();
	}

	public string GetAudioMouthAnimName(PlotAudio config)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string value = "";
		string value2 = UpdateVarExtension(config.VarParams, config.FileName);
		switch (LanguageSystem.Instance.PackageAudio)
		{
		case "zh":
			flag = config.CheckGenderZh;
			break;
		case "en":
			flag = config.CheckGenderEn;
			break;
		case "ja":
			flag = config.CheckGenderJa;
			break;
		case "ko":
			flag = config.CheckGenderKo;
			break;
		}
		string value3 = LanguageSystem.Instance.PackageAudio;
		if (config.GlobalLanguage)
		{
			value3 = "gl";
		}
		if (flag)
		{
			value = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "_F" : "_M");
		}
		stringBuilder.Append(value3).Append("_").Append(value2)
			.Append(value);
		string value4 = stringBuilder.ToString();
		stringBuilder.Clear();
		stringBuilder.Append("/Game/Aki/Sequence/SequenceAnim/VoiceMouth/").Append(LanguageSystem.Instance.PackageAudio).Append("/")
			.Append(value4)
			.Append(".")
			.Append(value4);
		return stringBuilder.ToString();
	}

	public string GetExternalSourcesMediaNameForEditor(PlotAudio config, bool isFemale)
	{
		bool flag = false;
		string value = "";
		string value2 = UpdateVarExtension(config.VarParams, config.FileName);
		switch (LanguageSystem.Instance.PackageAudio)
		{
		case "zh":
			flag = config.CheckGenderZh;
			break;
		case "en":
			flag = config.CheckGenderEn;
			break;
		case "ja":
			flag = config.CheckGenderJa;
			break;
		case "ko":
			flag = config.CheckGenderKo;
			break;
		}
		if (flag)
		{
			value = (isFemale ? "_F" : "_M");
		}
		return new StringBuilder(LanguageSystem.Instance.PackageAudio).Append("_").Append(value2).Append(value)
			.Append(".wem")
			.ToString();
	}

	private Dictionary<string, string> ParseParamString(string paramString)
	{
		string[] array = paramString.Split(' ');
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split('=');
			if (array3.Length == 2)
			{
				dictionary[array3[0]] = array3[1];
			}
		}
		return dictionary;
	}

	private string UpdateVarExtension(string info, string name)
	{
		string text = "";
		if (StringUtils.IsBlank(info))
		{
			return name;
		}
		Dictionary<string, string> dictionary = ParseParamString(info);
		if (dictionary.TryGetValue("VarType", out var value) && value == "Global" && dictionary.TryGetValue("Key", out var value2))
		{
			text = WorldModel.Instance.GetWorldStateString(value2) ?? "";
		}
		if (StringUtils.IsBlank(text))
		{
			return name;
		}
		return new Regex("\\{VarParams\\}").Replace(name, text);
	}

	public static PlotAudioModel GetOrCreateInstance()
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
		_Instance = new PlotAudioModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlotAudioModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
