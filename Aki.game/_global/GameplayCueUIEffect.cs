using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;

public class GameplayCueUIEffect : GameplayCueBase
{
	protected override void OnCreate()
	{
		SendGameplayCueUIEvent(isAdd: true);
	}

	protected override void OnDestroy()
	{
		SendGameplayCueUIEvent(isAdd: false);
	}

	private void SendGameplayCueUIEvent(bool isAdd)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		if (CueConfig.CueType == 38)
		{
			bool flag = HasEntityBuffAuthority();
			if (!flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer = default;
				buffer[0] = ("isAdd(添加/移除)", isAdd);
				buffer[1] = ("CueId", CueConfig.Id);
				buffer[2] = ("CueType", CueConfig.CueType);
				buffer[3] = ("BuffId", BuffId);
				buffer[4] = ("BuffHandleId", BuffHandleId);
				buffer[5] = ("EntityId", EntityHandle.Id);
				buffer[6] = ("HasBuffAuthority", flag);
				instance.Info((ELogModule)35, (ELogAuthor)103, "[BossBuffNum] 非本端主控实体，拦截UI事件收发", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
		}
		EEventName? eventName = GetEventName((ECueType)CueConfig.CueType);
		if (eventName.HasValue)
		{
			EventSystem.Instance.Emit<int, GameplayCue, bool, int>(eventName.Value, EntityHandle.Id, CueConfig, isAdd, BuffHandleId);
		}
	}

	private bool HasEntityBuffAuthority()
	{
		WorldEntity? entity = EntityHandle.Entity;
		return ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null)?.HasBuffAuthority() ?? false;
	}

	private EEventName? GetEventName(ECueType type)
	{
		switch (type)
		{
		case ECueType.UITexture:
		case ECueType.StateUITexture:
		case ECueType.RoleUITexture:
		case ECueType.CustomStyleUITexture:
		case ECueType.BossBuffNum:
			return EEventName.CharOnBuffAddUITexture;
		case ECueType.RoverlikeQSkill:
			return EEventName.OnRoverlikeQSkillBuff;
		case ECueType.UIPrefab:
			return EEventName.CharOnBuffAddUIPrefab;
		case ECueType.UIDamage:
			return EEventName.CharOnBuffAddUIDamage;
		case ECueType.RoleSideEnergyBar:
			return EEventName.CharOnBuffAddRoleSideEnergyBar;
		case ECueType.MoraleBuffTips:
			return EEventName.CharOnBuffAddShowMoraleBuffTips;
		default:
			return null;
		}
	}

	public new static bool IsSingleInstance()
	{
		return false;
	}
}
