using System;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.PathEffect;

public class PathEffectAbility : LevelEntityAbilityBase
{
	private IPathEffectLogic? _logic;

	public bool IsStarted => _logic != null;

	public bool IsConnected
	{
		get
		{
			if (_logic is IPathEffectConnectionState pathEffectConnectionState)
			{
				return pathEffectConnectionState.IsConnected;
			}
			return false;
		}
	}

	public override bool NeedTickInternal => true;

	public PathEffectAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		IPathEffectLogicConfigBase pathEffectLogicConfigBase = entity.GetComponent<PathEffectComponent>()?.PathEffectConfig;
		if (pathEffectLogicConfigBase == null)
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[PathEffectAbility] PathEffectComponent 未设置配置，无法开启路径效果", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
			return;
		}
		IPathEffectLogic pathEffectLogic = PathEffectLogicFactory.CreateLogic(pathEffectLogicConfigBase.LogicType);
		if (pathEffectLogic != null)
		{
			if (!pathEffectLogic.Start(entity, pathEffectLogicConfigBase))
			{
				Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[PathEffectAbility] 路径效果逻辑启动失败", new ReadOnlySpan<(string, object)>(("LogicType", (object)pathEffectLogicConfigBase.LogicType)));
			}
			else
			{
				_logic = pathEffectLogic;
			}
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		_logic?.Tick(entity, deltaMilliseconds);
	}

	public override void OnDeactivated(Entity entity)
	{
		_logic?.Stop(entity);
		_logic = null;
	}
}
