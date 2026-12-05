using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class DecorationFollowerComponent : EntityComponent
{
	private const int CHAIR_BINDING_FAST_RETRY_INTERVAL_MS = 500;

	private const int CHAIR_BINDING_FAST_RETRY_MAX_COUNT = 20;

	private const int CHAIR_BINDING_SLOW_RETRY_INTERVAL_MS = 5000;

	private static readonly Dictionary<EFollowDecorationType, Func<IDecorationFollowerConfig>> DecorationConfigFactory;

	private int ChairBindingRetryCount;

	private TimerHandle? ChairBindingRetryTimer;

	private IDecorationFollowerConfig? TypeConfig;

	public Nullable Type { get; private set; }

	public bool IsChair
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Type == (Nullable)0;
		}
	}

	public ChairFollowerConfig? ChairConfig
	{
		get
		{
			if (!(TypeConfig is ChairFollowerConfig result))
			{
				return null;
			}
			return result;
		}
	}

	public bool NeedExternalPerformanceControl => TypeConfig?.NeedExternalPerformanceControl ?? false;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	static DecorationFollowerComponent()
	{
		DecorationConfigFactory = new Dictionary<EFollowDecorationType, Func<IDecorationFollowerConfig>> { 
		{
			(EFollowDecorationType)0,
			() => new ChairFollowerConfig()
		} };
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		object? param = args.GetP1<CreateEntityData>().GetParam<DecorationFollowerComponent>();
		object? obj = ((param is FollowDecorationComponent) ? param : null);
		IFollowDecorationChairConfig val = ((obj != null) ? ((FollowDecorationComponent)obj).DecorationConfig : null);
		Type = ((val != null) ? new Nullable(((IFollowDecorationConfig)val).Type) : ((Nullable)null));
		if (val == null)
		{
			return true;
		}
		TypeConfig = CreateTypeConfig(val);
		return true;
	}

	private IDecorationFollowerConfig? CreateTypeConfig(IFollowDecorationChairConfig decorationConfig)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!DecorationConfigFactory.TryGetValue(((IFollowDecorationConfig)decorationConfig).Type, out Func<IDecorationFollowerConfig> value))
		{
			return null;
		}
		IDecorationFollowerConfig decorationFollowerConfig = value();
		decorationFollowerConfig.ApplyRawConfig(decorationConfig);
		return decorationFollowerConfig;
	}

	protected override bool OnInit()
	{
		TypeConfig?.Load(() =>
		{
		});
		if (NeedExternalPerformanceControl)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null)
			{
				entity.GetComponent<SceneItemStateComponent>()?.SetPerformanceStateControlledExternally(controlled: true);
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if (!IsChair)
		{
			return true;
		}
		Entity chairEntity = ((EntityComponent)this).Entity;
		ChairBindingRetryTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			ChairBindingRetryTimer = null;
			if (((ObjectBase)chairEntity).Valid && ((EntityComponent)this).Entity == chairEntity && IsChair)
			{
				TryBindChairToOwnerHandler();
			}
		}), (Stat)null, (string)null);
		return true;
	}

	protected override bool OnClear()
	{
		ClearChairBindingRetry();
		return ((EntityComponent)this).OnClear();
	}

	private void TryBindChairToOwnerHandler()
	{
		Entity entity = ((EntityComponent)this).Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? entity.GetComponent<CreatureDataComponent>() : null);
		int num = creatureDataComponent?.GetSummonerPlayerId() ?? 0;
		int num2 = CreatureModel.Instance?.GetPlayerId() ?? 0;
		if (num2 <= 0)
		{
			ScheduleChairBindingRetry();
			return;
		}
		long num3 = creatureDataComponent?.SummonerPlayerEntityId ?? 0;
		if (num <= 0 && num3 > 0)
		{
			WorldEntity? worldEntity = CreatureModel.Instance?.GetEntity(num3)?.Entity;
			int? num4 = ((worldEntity == null) ? ((int?)null) : ((Entity)worldEntity).GetComponent<CreatureDataComponent>()?.GetPlayerId());
			if (num4.HasValue && num4.GetValueOrDefault() > 0)
			{
				num = num4.Value;
			}
		}
		if (num <= 0)
		{
			if (num3 <= 0)
			{
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 放弃: 椅子无召唤者归属信息(服务端未下发)", default(ReadOnlySpan<(string, object)>));
				ClearChairBindingRetry();
			}
			else
			{
				ScheduleChairBindingRetry();
			}
			return;
		}
		Entity entity2 = ((EntityComponent)this).Entity;
		if (entity2 == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 跳过: 椅子实体为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IPlayerFollowerChairHandler playerFollowHandler = FollowUtils.GetPlayerFollowHandler<IPlayerFollowerChairHandler>(num);
		if (playerFollowHandler != null)
		{
			ClearChairBindingRetry();
			if (num == num2)
			{
				playerFollowHandler.TryRebindLocalChairEntity(entity2);
			}
			else
			{
				playerFollowHandler.TryStartRemoteVisibilityByChairEntity(entity2);
			}
		}
		else
		{
			ScheduleChairBindingRetry();
		}
	}

	private void ScheduleChairBindingRetry()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		if (ChairBindingRetryTimer == null)
		{
			ChairBindingRetryTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ChairBindingRetryTimer = null;
				ChairBindingRetryCount++;
				TryBindChairToOwnerHandler();
			}), (float)((ChairBindingRetryCount < 20) ? 500 : 5000), (Stat)null, (string)null, true, 1f);
		}
	}

	private void ClearChairBindingRetry()
	{
		if (ChairBindingRetryTimer != null)
		{
			TimerSystem.Instance.Remove(ChairBindingRetryTimer);
			ChairBindingRetryTimer = null;
		}
		ChairBindingRetryCount = 0;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		DecorationFollowerComponent decorationFollowerComponent = (DecorationFollowerComponent)(object)componentTemplate;
		ChairBindingRetryCount = decorationFollowerComponent.ChairBindingRetryCount;
		if (decorationFollowerComponent.ChairBindingRetryTimer == null)
		{
			ChairBindingRetryTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChairBindingRetryTimer), "ChairBindingRetryTimer"))
		{
			return false;
		}
		if (decorationFollowerComponent.TypeConfig == null)
		{
			TypeConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TypeConfig), "TypeConfig"))
		{
			return false;
		}
		Type = decorationFollowerComponent.Type;
		return true;
	}
}
