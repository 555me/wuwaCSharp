using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;

public class RecordAndReplayExitSkillEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private int ReplayCount = 1;

	private int TriggerMode;

	private string TriggerTagName = "";

	private int TriggerTagId;

	private readonly List<EntityHandle> RecordedExitRoleHandles = new List<EntityHandle>();

	private ITagTask? TagTask;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		ReplayCount = Math.Max(1, (extraEffectParameters_ == null || extraEffectParameters_.Length == 0) ? 1 : int.Parse(extraEffectParameters_[0]));
		TriggerMode = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 1) ? int.Parse(extraEffectParameters_[1]) : 0);
		TriggerTagName = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 2) ? extraEffectParameters_[2] : "");
		TriggerTagId = ((!string.IsNullOrEmpty(TriggerTagName)) ? GameplayTagUtils.GetTagIdByName(TriggerTagName) : 0);
	}

	public override void OnCreated()
	{
		if (CheckAuthority())
		{
			RecordedExitRoleHandles.Clear();
			EventSystem.Instance.AddWithTarget<int, int, bool>(SceneTeam.Local, EEventName.CharUseSkill, OnTeamUseSkill);
			if (TriggerMode == 1)
			{
				Entity? exactOwnerEntity = ExactOwnerEntity;
				TagTask = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseTagComponent>() : null)?.ListenForTagAddOrRemove(TriggerTagId, OnTriggerTagChanged);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		if (CheckAuthority())
		{
			EventSystem.Instance.RemoveWithTarget<int, int, bool>(SceneTeam.Local, EEventName.CharUseSkill, OnTeamUseSkill);
			if (TriggerMode == 1 && TagTask != null)
			{
				TagTask.EndTask();
				TagTask = null;
			}
			if (TriggerMode == 0)
			{
				ReplayRecordedExitSkills();
			}
			RecordedExitRoleHandles.Clear();
		}
	}

	private void OnTeamUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		IActiveBuff? buff = Buff;
		if (buff == null || !buff.IsActive())
		{
			return;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityById(entityId);
		WorldEntity worldEntity = entityHandle?.Entity;
		if (entityHandle == null || worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return;
		}
		BaseSkillComponent component = ((Entity)worldEntity).GetComponent<BaseSkillComponent>();
		bool? flag;
		if (component != null)
		{
			BaseSkillComponent baseSkillComponent = component;
			flag = NoLinq.Contains<ESkillGenre>((IEnumerable<ESkillGenre>)baseSkillComponent.GetSkillGenres(skillId), ESkillGenre.退场技12);
		}
		else
		{
			flag = null;
		}
		bool? flag2 = flag;
		if (flag2 == true)
		{
			int num = RecordedExitRoleHandles.IndexOf(entityHandle);
			if (num >= 0)
			{
				RecordedExitRoleHandles.RemoveAt(num);
			}
			RecordedExitRoleHandles.Add(entityHandle);
		}
	}

	private void OnTriggerTagChanged(int tagId, bool tagExist)
	{
		if (tagExist && CheckAuthority())
		{
			ReplayRecordedExitSkills();
			RecordedExitRoleHandles.Clear();
		}
	}

	private void ReplayRecordedExitSkills()
	{
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		EntityHandle myHandle = ((entityHandle != null && entityHandle.Valid) ? entityHandle : null);
		List<EntityHandle> list = NoLinq.WhereToList<EntityHandle>((IEnumerable<EntityHandle>)RecordedExitRoleHandles, (Func<EntityHandle, bool>)((EntityHandle handle) => handle.Id != myHandle?.Id));
		List<EntityHandle> list2 = NoLinq.SkipToList<EntityHandle>((IEnumerable<EntityHandle>)list, Math.Max(0, list.Count - ReplayCount));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("BuffId", BuffId);
		buffer[1] = ("记录数", RecordedExitRoleHandles.Count);
		buffer[2] = ("候选数", list.Count);
		buffer[3] = ("实际重放数", list2.Count);
		buffer[4] = ("当前主控Entity", myHandle?.Id);
		ref(string, object) reference = ref buffer[5];
		EntityHandle entityHandle2 = myHandle;
		int num;
		if (entityHandle2 == null)
		{
			num = 0;
		}
		else
		{
			WorldEntity? entity = entityHandle2.Entity;
			num = ((((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true) ? 1 : 0);
		}
		reference = ("当前主控Valid", (byte)num != 0);
		instance.Info((ELogModule)113, (ELogAuthor)103, "延奏重放：开始重放", (ReadOnlySpan<(string, object)>)buffer);
		EntityHandle entityHandle3 = myHandle;
		if (entityHandle3 != null)
		{
			WorldEntity? entity2 = entityHandle3.Entity;
			if (((entity2 != null) ? new bool?(((ObjectBase)entity2).Valid) : ((bool?)null)) == true)
			{
				{
					foreach (EntityHandle item in list2)
					{
						TryReplayOne(myHandle, item);
					}
					return;
				}
			}
		}
		Log.Instance.Info((ELogModule)113, (ELogAuthor)103, "延奏重放：无有效当前主控，整体跳过", new ReadOnlySpan<(string, object)>(("BuffId", (object)BuffId)));
	}

	private void TryReplayOne(EntityHandle myHandle, EntityHandle friendHandle)
	{
		WorldEntity entity = friendHandle.Entity;
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			BaseDeathComponent component = ((Entity)entity).GetComponent<BaseDeathComponent>();
			if (component == null || !component.IsDead())
			{
				((Entity)entity).GetComponent<RoleTeamComponent>()?.ReplayExitSkillGoDown(myHandle);
			}
		}
	}

	public override string GetDebugEffectString()
	{
		string value = ((!string.IsNullOrEmpty(TriggerTagName)) ? (", Tag[" + TriggerTagName + "]触发") : "");
		string value2 = ((TriggerMode == 0) ? "移除时触发" : "Tag触发");
		if (RecordedExitRoleHandles.Count != 0)
		{
			string value3 = string.Join("; ", NoLinq.Select<EntityHandle, string>((IEnumerable<EntityHandle>)RecordedExitRoleHandles, (Func<EntityHandle, string>)((EntityHandle handle) => $"角色{handle.Id}")));
			return $"记录本地编队角色释放的延奏技能(退场技)释放者并{value2}重放，重放数量{ReplayCount}{value}，当前记录{RecordedExitRoleHandles.Count}个[{value3}]";
		}
		return $"记录本地编队角色释放的延奏技能(退场技)释放者并{value2}重放，重放数量{ReplayCount}{value}，当前无记录";
	}
}
