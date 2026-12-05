using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhoneMessage;

[Model(0)]
public class InfoDisplayModel : ModelBase
{
	private int CurrentOpenId;

	public EAttachmentType CurrentShowAttachmentType;

	private string CurrentDetailTexture = "";

	public string AnimName = "";

	public string CurrentSpineAtlasPath = "";

	public string CurrentSpineDataPath = "";

	private List<int> GroupInfoIds = new List<int>();

	private int GroupPageIndex = -1;

	private string ExtraTopDesc = "";

	private static InfoDisplayModel? _Instance;

	public static InfoDisplayModel Instance => _Instance;

	public void SetGroupInfo(List<int> infoIds)
	{
		GroupInfoIds = infoIds;
		GroupPageIndex = 0;
	}

	public void ClearGroupInfo()
	{
		GroupInfoIds = new List<int>();
		GroupPageIndex = -1;
	}

	public bool IsInGroupMode()
	{
		return GroupInfoIds.Count > 0;
	}

	public int GetGroupPageCount()
	{
		return GroupInfoIds.Count;
	}

	public int GetGroupPageIndex()
	{
		return GroupPageIndex;
	}

	public int? GetGroupInfoIdByIndex(int index)
	{
		if (index < 0 || index >= GroupInfoIds.Count)
		{
			return null;
		}
		return GroupInfoIds[index];
	}

	public bool SetGroupPageIndex(int index)
	{
		if (index < 0 || index >= GroupInfoIds.Count)
		{
			return false;
		}
		GroupPageIndex = index;
		CurrentOpenId = GroupInfoIds[index];
		return true;
	}

	public EAttachmentType GetCurrentShowAttachmentType()
	{
		return CurrentShowAttachmentType;
	}

	public void SetCurrentShowAttachmentType(EAttachmentType value)
	{
		CurrentShowAttachmentType = value;
	}

	public int CurrentInformationId()
	{
		return CurrentOpenId;
	}

	public void SetCurrentOpenInformationId(int id)
	{
		CurrentOpenId = id;
	}

	public string GetExtraTopDesc()
	{
		return ExtraTopDesc;
	}

	public void SetExtraTopDesc(string? value)
	{
		ExtraTopDesc = value ?? "";
	}

	public string CurrentCurrentInformationTexture()
	{
		return CurrentDetailTexture;
	}

	public void SetCurrentOpenInformationTexture(string path)
	{
		CurrentDetailTexture = path;
	}

	public void SetAnimName(string value)
	{
		AnimName = value;
	}

	public string GetAnimName()
	{
		return AnimName;
	}

	public string GetCurrentShowSpineAtlasPath()
	{
		return CurrentSpineAtlasPath;
	}

	public void SetCurrentShowSpineAtlasPath(string value)
	{
		CurrentSpineAtlasPath = value;
	}

	public string GetCurrentShowSpineDataPath()
	{
		return CurrentSpineDataPath;
	}

	public void SetCurrentShowSpineDataPath(string value)
	{
		CurrentSpineDataPath = value;
	}

	public string ConvertToHourMinuteString(float second)
	{
		int num = (int)Math.Floor(second / 60f);
		int num2 = (int)Math.Floor(second - (float)(num * 60));
		string text = "0" + num;
		string text2 = "0" + num2;
		return text.Substring(text.Length - 2) + ":" + text2.Substring(text2.Length - 2);
	}

	public static InfoDisplayModel GetOrCreateInstance()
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
		_Instance = new InfoDisplayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfoDisplayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
