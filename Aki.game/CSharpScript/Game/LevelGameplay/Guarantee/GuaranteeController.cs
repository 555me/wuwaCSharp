using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

[Controller(0)]
public class GuaranteeController : ControllerBase
{
	private static GuaranteeController? _Instance;

	public static GuaranteeController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, AddGuaranteeAction);
		EventSystem.Instance.Add<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, RemGuaranteeAction);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)ExecSceneGuaranteeActions);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.AddGuaranteeAction, (Delegate)new _003C_003Ef__AnonymousDelegate1<string, GeneralContext, GuaranteeActionInfo, bool?>(AddGuaranteeAction));
		EventSystem.Instance.Remove(EEventName.RemGuaranteeAction, (Delegate)new _003C_003Ef__AnonymousDelegate1<string, GeneralContext, GuaranteeActionInfo, bool?>(RemGuaranteeAction));
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)ExecSceneGuaranteeActions);
		Dictionary<EntityHandle, List<GuaranteeActionInfo>> dictionary = LevelGeneralModel.Instance?.GetEntityGuaranteeActionInfos();
		if (dictionary != null)
		{
			foreach (EntityHandle key in dictionary.Keys)
			{
				if (key != null && key.Valid && EventSystem.Instance.HasWithTarget((object)key, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions)))
				{
					EventSystem.Instance.RemoveWithTarget((object)key, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions));
				}
			}
			LevelGeneralModel.Instance?.ClearEntityGuaranteeActionInfos();
		}
		return true;
	}

	public void ExecSceneGuaranteeActions()
	{
		List<GuaranteeActionInfo> list = LevelGeneralModel.Instance?.RemoveSceneGuaranteeActionInfos();
		if (list != null && list.Count > 0)
		{
			list.Reverse();
			List<GuaranteeActionInfo> list2 = list;
			ExecuteActions(list2, GuaranteeContext.Create());
			Log.Instance.Info((ELogModule)119, (ELogAuthor)40, "场景保底行为已全部完成", new ReadOnlySpan<(string, object)>(("保底行为列表", (object)list2)));
		}
	}

	public void ExecEntityGuaranteeActions(ERemoveEntityType removeType, EntityHandle handle)
	{
		List<GuaranteeActionInfo> list = LevelGeneralModel.Instance?.RemoveEntityGuaranteeActionInfos(handle);
		if (handle != null && handle.Valid && EventSystem.Instance.HasWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions)))
		{
			EventSystem.Instance.RemoveWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions));
		}
		if (list != null && list.Count > 0)
		{
			list.Reverse();
			List<GuaranteeActionInfo> actionInfos = list;
			ExecuteActions(actionInfos, GuaranteeContext.Create());
		}
	}

	private void AddGuaranteeAction(string instigatorName, GeneralContext? instigatorContext, GuaranteeActionInfo guaranteeActionInfo, bool? bNeedGuaranteeInQuest = false)
	{
		UpdateGuaranteeActions(instigatorName, instigatorContext, isAdd: true, guaranteeActionInfo, bNeedGuaranteeInQuest == true);
	}

	private void RemGuaranteeAction(string instigatorName, GeneralContext? instigatorContext, GuaranteeActionInfo guaranteeActionInfo, bool? bNeedGuaranteeInQuest = false)
	{
		UpdateGuaranteeActions(instigatorName, instigatorContext, isAdd: false, guaranteeActionInfo, bNeedGuaranteeInQuest == true);
	}

	private void UpdateGuaranteeActions(string instigatorName, GeneralContext? instigatorContext, bool isAdd, GuaranteeActionInfo guaranteeActionInfo, bool bNeedGuaranteeInQuest)
	{
		if (instigatorContext == null || instigatorContext.Type == EGeneralContextType.Guarantee || guaranteeActionInfo == null)
		{
			return;
		}
		_ = guaranteeActionInfo.Name;
		EntityContext entityContext = GeneralContext.ExtractContext<EntityContext>(instigatorContext, EGeneralContextType.Entity);
		if (entityContext != null)
		{
			if (!entityContext.EntityId.HasValue)
			{
				return;
			}
			EActionFilterMode actionFilterMode = GuaranteeActionCenter.Instance.GetActionFilterMode(guaranteeActionInfo.Name);
			LevelGeneralModel instance = LevelGeneralModel.Instance;
			if (isAdd)
			{
				if (!instance.HasEntityGuaranteeActionInfo(entityContext.EntityId, guaranteeActionInfo, actionFilterMode))
				{
					instance.AddEntityGuaranteeActionInfo(entityContext.EntityId, guaranteeActionInfo);
					EntityHandle handle = CharacterModel.Instance.GetHandle(entityContext.EntityId.GetValueOrDefault());
					if (handle != null && handle.Valid && !EventSystem.Instance.HasWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions)))
					{
						EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, ExecEntityGuaranteeActions);
					}
				}
			}
			else
			{
				instance.PopEntityGuaranteeActionInfo(entityContext.EntityId, guaranteeActionInfo);
				EntityHandle handle2 = CharacterModel.Instance.GetHandle(entityContext.EntityId.GetValueOrDefault());
				if (handle2 != null && handle2.Valid && !instance.GetEntityGuaranteeActionInfos().ContainsKey(handle2) && EventSystem.Instance.HasWithTarget((object)handle2, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions)))
				{
					EventSystem.Instance.RemoveWithTarget((object)handle2, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(ExecEntityGuaranteeActions));
				}
			}
			return;
		}
		EActionFilterMode actionFilterMode2 = GuaranteeActionCenter.Instance.GetActionFilterMode(guaranteeActionInfo.Name);
		LevelGeneralModel instance2 = LevelGeneralModel.Instance;
		if (isAdd)
		{
			if (!instance2.HasSceneGuaranteeActionInfo(guaranteeActionInfo, actionFilterMode2))
			{
				instance2.AddSceneGuaranteeActionInfo(guaranteeActionInfo);
				Log instance3 = Log.Instance;
				string text = $"添加场景保底行为：{guaranteeActionInfo.Name}";
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("触发行为", instigatorName);
				buffer[1] = ("ActionInfo", guaranteeActionInfo);
				instance3.Info((ELogModule)119, (ELogAuthor)40, text, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			instance2.PopSceneGuaranteeActionInfo(guaranteeActionInfo);
			Log instance4 = Log.Instance;
			string text2 = $"移除场景保底行为：{guaranteeActionInfo.Name}";
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("触发行为", instigatorName);
			buffer2[1] = ("ActionInfo", guaranteeActionInfo);
			instance4.Info((ELogModule)119, (ELogAuthor)40, text2, (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void ExecuteActions(List<GuaranteeActionInfo> actionInfos, GuaranteeContext context)
	{
		if (context == null)
		{
			return;
		}
		foreach (GuaranteeActionInfo actionInfo in actionInfos)
		{
			EGuaranteeAction name = actionInfo.Name;
			GuaranteeActionBase guaranteeAction = GuaranteeActionCenter.Instance.GetGuaranteeAction(name);
			if (guaranteeAction != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("actionName", name);
				buffer[1] = ("ActionInfo", actionInfo);
				instance.Info((ELogModule)119, (ELogAuthor)40, "执行保底行为：", (ReadOnlySpan<(string, object)>)buffer);
				guaranteeAction.Execute(actionInfo, context);
			}
		}
	}

	public static GuaranteeController GetOrCreateInstance()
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
		_Instance = new GuaranteeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuaranteeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
