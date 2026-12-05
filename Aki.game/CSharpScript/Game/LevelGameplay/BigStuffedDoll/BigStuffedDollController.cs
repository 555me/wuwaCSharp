using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

[Controller(0)]
public class BigStuffedDollController : ControllerBase
{
	private static BigStuffedDollController? _Instance;

	public static BigStuffedDollController Instance => _Instance;

	public void Open(int id, int treeConfigId, Action finishCallback)
	{
		BigStuffedDollModel instance = BigStuffedDollModel.Instance;
		instance.GameplayStart(id, treeConfigId);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(instance.BrokenRockEntityPbDataId);
		if (entityByPbDataId != null)
		{
			instance.BrokenRockEntityCreatureDataId = entityByPbDataId.CreatureDataId;
		}
		UiManager.Instance.OpenView(EUiViewName.BigStuffedDollView, null, (bool success, int viewId) =>
		{
			finishCallback();
		});
	}

	public void SetBooleanValueThenSendEvent(int entityId, string key, bool value)
	{
		BlackboardModel.Instance.SetBooleanValueByEntity(entityId, key, value);
		SendGameplayEvent(entityId);
	}

	public void SetIntValueThenSendEvent(int entityId, string key, int value)
	{
		BlackboardModel.Instance.SetIntValueByEntity(entityId, key, value);
		SendGameplayEvent(entityId);
	}

	private void SendGameplayEvent(int entityId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		CharacterAbilityComponent component = val.GetComponent<CharacterAbilityComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["关卡.大个布偶.坚固岩石玩法事件"]);
			if (gameplayTagById.HasValue)
			{
				component.SendGameplayEventToActor(gameplayTagById.Value);
			}
		}
	}

	public static BigStuffedDollController GetOrCreateInstance()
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
		_Instance = new BigStuffedDollController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BigStuffedDollController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
