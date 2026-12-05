using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;

public class CharacterSpecialTagComponent : EntityComponent
{
	private int ConfigHandleCount;

	private Dictionary<int, SpecialTagConfig> TagListenerConfig = new Dictionary<int, SpecialTagConfig>();

	private BaseTagComponent? TagComp;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (TagListenerConfig.Count <= 0)
		{
			return;
		}
		foreach (SpecialTagConfig value in TagListenerConfig.Values)
		{
			value.UpdateCondition(delta);
		}
	}

	protected override bool OnEnd()
	{
		foreach (KeyValuePair<int, SpecialTagConfig> item in TagListenerConfig)
		{
			item.Value.Clear();
		}
		return true;
	}

	public int InitTagListenerConfig(string daPath, Func<double, bool> condition)
	{
		int handle = ConfigHandleCount++;
		ResourceSystem.Instance.LoadTypeAsync("BP_SpecialTagConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_SpecialTagConfig_C>(daPath, (Action<BP_SpecialTagConfig_C, string>)((BP_SpecialTagConfig_C? asset, string _) =>
			{
				if (asset != null && TagComp != null)
				{
					SpecialTagConfig specialTagConfig = new SpecialTagConfig();
					specialTagConfig.Init(TagComp, asset, condition);
					TagListenerConfig[handle] = specialTagConfig;
				}
			}), 100, "js_undefined");
		}), "js_undefined");
		return handle;
	}

	public void RemoveTagListenerConfig(int handle)
	{
		if (TagListenerConfig.TryGetValue(handle, out SpecialTagConfig value))
		{
			value.Clear();
			TagListenerConfig.Remove(handle);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSpecialTagComponent characterSpecialTagComponent = (CharacterSpecialTagComponent)(object)componentTemplate;
		ConfigHandleCount = characterSpecialTagComponent.ConfigHandleCount;
		if (characterSpecialTagComponent.TagListenerConfig == null)
		{
			TagListenerConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagListenerConfig), "TagListenerConfig"))
		{
			return false;
		}
		if (characterSpecialTagComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		return true;
	}
}
