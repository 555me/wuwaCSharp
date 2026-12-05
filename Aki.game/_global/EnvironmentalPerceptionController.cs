using System;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.UnopenedArea;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

[TickController(0)]
public class EnvironmentalPerceptionController : ControllerBase
{
	private const int TICK_INTERNVAL = 8000;

	private const int TICK_DAMPING_RATIO = 80;

	private const int TICK_DAMPING_RATIO_INFIGHT = 16;

	private const int FORCE_UPDATE_SPEED = 850;

	private const int PERCEPTION_EVENT_POOL_CAPACITY = 32;

	private int TickRemain = 8000;

	private CharacterMoveComponent? MoveComp;

	private BaseTagComponent? TagComp;

	private Stat? CheckIsPlayerInMapPolygonStat;

	private bool IsPlayerInFight;

	private readonly Pool<PlayerPerceptionEvent> PerceptionEventPool = new Pool<PlayerPerceptionEvent>(32, (Func<PlayerPerceptionEvent>)PerceptionEventCreator, (Action<PlayerPerceptionEvent>)null);

	private readonly Pool<PerceptionRange> PerceptionRangePool = new Pool<PerceptionRange>(32, (Func<PerceptionRange>)PerceptionRangeCreator, (Action<PerceptionRange>)null);

	private static EnvironmentalPerceptionController? _Instance;

	public static EnvironmentalPerceptionController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		CheckIsPlayerInMapPolygonStat = Stat.Create("CheckIsPlayerInMapPolygon", "", "");
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		if (TagComp != null)
		{
			TagComp.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnPlayerEnterFight);
		}
		TagComp = null;
		MoveComp = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (TagComp != null)
		{
			TagComp.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnPlayerEnterFight);
		}
		MoveComp = EntitySystem.Instance.GetComponent<CharacterMoveComponent>(newEntity.Id);
		TagComp = EntitySystem.Instance.GetComponent<BaseTagComponent>(newEntity.Id);
		TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"], OnPlayerEnterFight);
	}

	private void OnPlayerEnterFight(int tagId, bool tagExist)
	{
		IsPlayerInFight = tagExist;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		TickRemain -= (int)(deltaTime * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		if (Global.BaseCharacter == null || MoveComp == null || MoveComp.CharacterMovement == null)
		{
			return;
		}
		if (MoveComp.IsMoving)
		{
			if (IsPlayerInFight)
			{
				TickRemain -= (int)(deltaTime * 16f);
			}
			else
			{
				TickRemain -= (int)(deltaTime * 80f);
			}
		}
		FVector lastUpdateVelocity = MoveComp.GetLastUpdateVelocity();
		if (lastUpdateVelocity.Size() > 850f)
		{
			TickRemain = -1;
		}
		if (TickRemain < 0)
		{
			TickRemain = 8000;
			SimpleNpcController.Instance.UpdateDistanceLogic();
			CheckIsPlayerInMapPolygon();
		}
	}

	private void CheckIsPlayerInMapPolygon()
	{
		if (PlotModel.Instance.IsInPlot)
		{
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		CharacterActorComponent characterActorComponent = baseCharacter.CharacterActorComponent;
		if (characterActorComponent != null)
		{
			if (!MapModel.Instance.IsInMapPolygon(characterActorComponent.ActorLocationProxy))
			{
				UnopenedAreaController.Instance.OnEnterUnopenedArea();
			}
			else
			{
				UnopenedAreaController.Instance.OnExitUnopenedArea();
			}
		}
	}

	public void InitializeEnvironment()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ushort num = 3000;
		ushort num2 = 3000;
		TMap<FName, uint> val = new TMap<FName, uint>();
		for (int i = 0; i < CreatureModel.globalEntityTypePerceptionType.Length; i++)
		{
			val.Add(EntityHelperConstants.GlobalEntityTypeQueryName[i], (uint)CreatureModel.globalEntityTypePerceptionType[i]);
		}
		val.Add(new FName("CustomStabilizeLow"), 2u);
		val.Add(new FName("AlwaysTickHotFix"), 7u);
		UKuroPerceptionInterface.InitializeEnvironment(num, num2, ref val, true, true);
	}

	private static PlayerPerceptionEvent PerceptionEventCreator()
	{
		return new PlayerPerceptionEvent();
	}

	public PlayerPerceptionEvent CreatePlayerPerceptionEvent()
	{
		PlayerPerceptionEvent playerPerceptionEvent = PerceptionEventPool.Get();
		if (playerPerceptionEvent == null)
		{
			return PerceptionEventPool.Create();
		}
		return playerPerceptionEvent;
	}

	public void DestroyPlayerPerceptionEvent(PlayerPerceptionEvent? @event)
	{
		if (@event != null)
		{
			@event.Clear();
			PerceptionEventPool.Put(@event);
		}
	}

	private static PerceptionRange PerceptionRangeCreator()
	{
		return new PerceptionRange();
	}

	public PerceptionRange CreatePerceptionRange()
	{
		PerceptionRange perceptionRange = PerceptionRangePool.Get();
		if (perceptionRange == null)
		{
			return PerceptionRangePool.Create();
		}
		return perceptionRange;
	}

	public void DestroyPerceptionRange(PerceptionRange? range)
	{
		if (range != null)
		{
			range.Clear();
			PerceptionRangePool.Put(range);
		}
	}

	public static EnvironmentalPerceptionController GetOrCreateInstance()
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
		_Instance = new EnvironmentalPerceptionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EnvironmentalPerceptionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
