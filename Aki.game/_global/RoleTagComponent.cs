using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

public class RoleTagComponent : BaseTagComponent
{
	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoaded);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoaded);
		return true;
	}

	private void OnFormationLoaded()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		int playerId = component.GetPlayerId();
		List<SceneTeamItem> teamItemsByPlayer = SceneTeamModel.Instance.GetTeamItemsByPlayer(playerId);
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PlayerId", component?.GetPlayerId());
			buffer[1] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
			instance.Warn((ELogModule)35, (ELogAuthor)20, "RoleTagComponent初始化时找不到对应的PlayerTag组件", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		bool num = teamItemsByPlayer.Exists((SceneTeamItem formationIns) => (object)formationIns.EntityHandle?.Entity == ((EntityComponent)this).Entity) && baseTagComponent != null;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (num)
		{
			TagContainer tagContainer = TagContainer;
			TagContainer tagContainer2 = baseTagComponent.TagContainer;
			foreach (int allExactTag in TagContainer.GetAllExactTags())
			{
				dictionary[allExactTag] = tagContainer2.GetExactTagCount(allExactTag) - tagContainer.GetRawTagCount(ETagChannel.Player, allExactTag);
			}
			foreach (int allExactTag2 in baseTagComponent.TagContainer.GetAllExactTags())
			{
				if (!dictionary.ContainsKey(allExactTag2))
				{
					dictionary[allExactTag2] = tagContainer2.GetExactTagCount(allExactTag2) - tagContainer.GetRawTagCount(ETagChannel.Player, allExactTag2);
				}
			}
		}
		else
		{
			foreach (int allExactTag3 in TagContainer.GetAllExactTags())
			{
				dictionary[allExactTag3] = -TagContainer.GetRawTagCount(ETagChannel.Player, allExactTag3);
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			TagContainer.UpdateExactTag(ETagChannel.Player, item.Key, item.Value);
		}
	}

	protected override void OnAnyTagChanged(int tagId, int newCount, int oldCount, int exactTagId)
	{
		if (tagId != 0 && oldCount != newCount)
		{
			if ((tagId == GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"] || tagId == GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.后台"] || tagId == GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"] || tagId == GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"]) && ((newCount > 0 && oldCount <= 0) || (newCount <= 0 && oldCount > 0)))
			{
				GameplayTagPush val = GameplayTagPush.Create();
				val.TagId = tagId;
				val.TagCount = newCount;
				CombatNet.Instance.Send((EPushMessageId)22007, ((EntityComponent)this).Entity, (IMessage)(object)val);
			}
			base.OnAnyTagChanged(tagId, newCount, oldCount, exactTagId);
			int? num = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId();
			if (num.HasValue)
			{
				WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(num.Value);
				((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerBuffComponent>() : null)?.OnTagChanged(tagId);
			}
		}
	}
}
