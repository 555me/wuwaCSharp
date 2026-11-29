using System;
using CSharpScript.Game.NewWorld.Pawn.Component;

[Controller(0)]
public class BattleQteController : ControllerBase
{
	private static BattleQteController? _Instance;

	public static BattleQteController Instance => _Instance;

	public BattleQteContext? StartBattleQte(int battleQteId, long messageId, EntityHandle entityHandle, EBattleQteSource source)
	{
		string text = null;
		if (CommonQteController.Instance.IsInQte())
		{
			text = "当前存在执行中的Qte, 无法开始新的Qte";
		}
		else if (CommonQteController.Instance.IsPreloading())
		{
			text = "Qte预加载中, 无法开始新的Qte";
		}
		else
		{
			GameModeModel instance = GameModeModel.Instance;
			if (instance != null && instance.IsMulti)
			{
				text = "联机状态下不能触发战斗Qte";
			}
			else if (Time.Instance.FlowTimeDilation == 0f)
			{
				text = "副本时停中, 不能触发战斗Qte";
			}
			else
			{
				SceneTeamItem sceneTeamItem = SceneTeamModel.Instance?.GetCurrentTeamItem;
				EntityHandle entityHandle2 = sceneTeamItem?.EntityHandle;
				WorldEntity worldEntity = entityHandle2?.Entity;
				if (entityHandle2 == null || !entityHandle2.Valid || worldEntity == null)
				{
					text = "当前角色实体无效, 不能触发战斗Qte";
				}
				else if (sceneTeamItem != null && sceneTeamItem.IsDead())
				{
					text = "当前角色已死亡, 不能触发战斗Qte";
				}
				else
				{
					PawnTimeScaleComponent component = ((Entity)worldEntity).GetComponent<PawnTimeScaleComponent>();
					if (component != null && component.HasPauseLock())
					{
						text = "当前角色大招时停中, 不能触发战斗Qte";
					}
				}
			}
		}
		if (text != null)
		{
			return null;
		}
		BattleQteContext context = BattleQteModel.Instance?.CreateBattleQteContext(battleQteId, messageId, entityHandle, source);
		if (context == null)
		{
			return null;
		}
		CommonQteContextBase commonQteContextBase = CommonQteController.Instance.StartQte(context.CommonQteId, (CommonQteContextBase? _) =>
		{
			context.QteSuccess();
		}, (CommonQteContextBase? _) =>
		{
			context.QteFail();
		});
		if (commonQteContextBase != null)
		{
			context.CommonQteHandleId = commonQteContextBase.HandleId;
			BattleQteModel.Instance?.SetCurrentBattleQte(context);
			return context;
		}
		return null;
	}

	public static BattleQteController GetOrCreateInstance()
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
		_Instance = new BattleQteController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleQteController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
