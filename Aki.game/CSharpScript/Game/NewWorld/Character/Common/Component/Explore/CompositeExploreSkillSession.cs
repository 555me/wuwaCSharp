using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class CompositeExploreSkillSession : IStaticVariableResetter
{
	private const int COMPOSITE_SESSION_TIMEOUT_MS = 5000;

	public static Dictionary<int, ICompositeExploreSkillConfig>? CompositeExploreSkillConfigs;

	public ICompositeSkillSession? ActiveCompositeSession;

	static CompositeExploreSkillSession()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CompositeExploreSkillConfigs = new Dictionary<int, ICompositeExploreSkillConfig> { 
		{
			10001035,
			new CompositeExploreSkillConfig
			{
				Name = "MotorcycleKiteHook",
				EntrySkillId = 10001035,
				ExitSkillId = 210130
			}
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		CompositeExploreSkillConfigs = null;
	}

	public bool IsCompositeSessionExpired()
	{
		if (ActiveCompositeSession == null)
		{
			return false;
		}
		return Time.Instance.Now - ActiveCompositeSession.CreatedTime >= 5000.0;
	}

	public bool TryCleanStaleCompositeSession(int skillId, ELogModule logModule, string reason)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		ICompositeSkillSession activeCompositeSession = ActiveCompositeSession;
		if (activeCompositeSession == null)
		{
			return false;
		}
		bool flag = IsCompositeSessionExpired();
		bool flag2 = skillId != activeCompositeSession.Config.EntrySkillId && skillId != activeCompositeSession.Config.ExitSkillId;
		if (flag | flag2)
		{
			Log instance = Log.Instance;
			string text = "复合探索技能会话被容错清除: " + reason;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("SkillId", skillId);
			buffer[1] = ("CompositeName", activeCompositeSession.Config.Name);
			buffer[2] = ("Expired", flag);
			buffer[3] = ("UnrelatedSkill", flag2);
			buffer[4] = ("SessionAge", Time.Instance.Now - activeCompositeSession.CreatedTime);
			instance.Warn(logModule, (ELogAuthor)80, text, (ReadOnlySpan<(string, object)>)buffer);
			ActiveCompositeSession = null;
			return true;
		}
		return false;
	}
}
