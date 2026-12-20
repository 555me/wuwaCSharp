using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

[Model(0)]
public class ExploreSkillFlagModel : ModelBase
{
	private readonly Dictionary<EExploreSkillType, bool> SkillFlags = new Dictionary<EExploreSkillType, bool>();

	private static ExploreSkillFlagModel? _Instance;

	public static ExploreSkillFlagModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EExploreSkillType, bool> item in ExploreSkillFlagDefine.levelExploreSkillFlagDefaultVal)
		{
			SkillFlags.Add(item.Key, item.Value);
		}
		return true;
	}

	protected override bool OnClear()
	{
		SkillFlags.Clear();
		return true;
	}

	public bool GetExploreSkillFlagEnable(EExploreSkillType skillType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (SkillFlags.TryGetValue(skillType, out var value))
		{
			return value;
		}
		return true;
	}

	public void SetExploreSkillFlagEnable(EExploreSkillType skillType, bool enable)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SkillFlags.TryGetValue(skillType, out var value);
		if (value != enable)
		{
			SkillFlags[skillType] = enable;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillType", skillType);
			buffer[1] = ("enable", enable);
			instance.Info((ELogModule)50, (ELogAuthor)32, "探索技能标记更新", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void DisableAllExploreSkillFlag()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EExploreSkillType, bool> skillFlag in SkillFlags)
		{
			SetExploreSkillFlagEnable(skillFlag.Key, enable: false);
		}
	}

	public void EnableAllExploreSkillFlag()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EExploreSkillType, bool> skillFlag in SkillFlags)
		{
			SetExploreSkillFlagEnable(skillFlag.Key, enable: true);
		}
	}

	public static ExploreSkillFlagModel GetOrCreateInstance()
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
		_Instance = new ExploreSkillFlagModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreSkillFlagModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
