using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Framework;

namespace CSharpScript.Game.World.Controller;

[TickController(0)]
public class ComponentForceTickController : ControllerBase
{
	private List<EComponent> ApproveRegisterTickComponents = new List<EComponent>();

	private List<EComponent> ApproveRegisterAfterTickComponents = new List<EComponent>();

	private List<EComponent> ApproveRegisterPreTickComponents = new List<EComponent>();

	private readonly Dictionary<string, Stat> PreTickStatMap = new Dictionary<string, Stat>();

	private readonly Dictionary<string, Stat> TickStatMap = new Dictionary<string, Stat>();

	private readonly Dictionary<string, Stat> AfterTickStatMap = new Dictionary<string, Stat>();

	private float TimeDilationInternal = 1f;

	private readonly Dictionary<EntityComponent, Action<float>> PreMoveTickFunctions = new Dictionary<EntityComponent, Action<float>>();

	private readonly Dictionary<EntityComponent, Action<float>> TickFunctions = new Dictionary<EntityComponent, Action<float>>();

	private readonly Dictionary<EntityComponent, Action<float>> AfterTickFunctions = new Dictionary<EntityComponent, Action<float>>();

	private static ComponentForceTickController? _Instance;

	public static ComponentForceTickController Instance => _Instance;

	protected override bool OnInit()
	{
		int num = 4;
		List<EComponent> list = new List<EComponent>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<EComponent> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = EComponent.GamePlayElevatorComponent;
		num2++;
		span[num2] = EComponent.RoadNetworkNavigationComponent;
		num2++;
		span[num2] = EComponent.PathDrivenActorSpawnerComponent;
		num2++;
		span[num2] = EComponent.SceneItemReferenceComponent;
		ApproveRegisterPreTickComponents = list;
		num2 = 11;
		List<EComponent> list2 = new List<EComponent>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = EComponent.CharacterCombatMessageComponent;
		num++;
		span[num] = EComponent.CharacterMovementSyncComponent;
		num++;
		span[num] = EComponent.GamePlayElevatorComponent;
		num++;
		span[num] = EComponent.PostProcessBridgeComponent;
		num++;
		span[num] = EComponent.SceneItemManipulatableComponent;
		num++;
		span[num] = EComponent.SceneItemMovementSyncComponent;
		num++;
		span[num] = EComponent.SceneItemDropItemComponent;
		num++;
		span[num] = EComponent.SceneItemConveyorBeltComponent;
		num++;
		span[num] = EComponent.SceneItemFanComponent;
		num++;
		span[num] = EComponent.SceneItemMultiInteractionActorComponent;
		num++;
		span[num] = EComponent.SceneItemCameraAlertComponent;
		ApproveRegisterTickComponents = list2;
		num = 3;
		List<EComponent> list3 = new List<EComponent>(num);
		CollectionsMarshal.SetCount(list3, num);
		span = CollectionsMarshal.AsSpan(list3);
		num2 = 0;
		span[num2] = EComponent.CharacterLogicStateSyncComponent;
		num2++;
		span[num2] = EComponent.CharacterMovementSyncComponent;
		num2++;
		span[num2] = EComponent.SceneItemMovementSyncComponent;
		ApproveRegisterAfterTickComponents = list3;
		return true;
	}

	public void RegisterPreMoveTick(EntityComponent comp, Action<float> func)
	{
		if (!IsTypeApproveRegisterPreTick(comp))
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)36, "[ComponentForceTickController.RegisterPreMoveTick] 当前Comp不允许注册到ForceTickController", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else if (PreMoveTickFunctions.ContainsKey(comp))
		{
			Log.Instance.Warn((ELogModule)220, (ELogAuthor)36, "[ComponentForceTickController.RegisterPreMoveTick] 当前Comp已经注册过ForceTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			PreMoveTickFunctions[comp] = func;
		}
	}

	public void RegisterPreTick(EntityComponent comp, Action<float> func)
	{
		if (!IsTypeApproveRegisterPreTick(comp))
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.RegisterTick] 当前Comp不允许注册到ForceTickController", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			Core.Instance.RegisterPreTick(func);
		}
	}

	public void UnregisterPreTick(Action<float> func)
	{
		Core.Instance.UnRegisterPreTick(func);
	}

	public void RegisterTick(EntityComponent comp, Action<float> func)
	{
		if (!IsTypeApproveRegisterTick(comp))
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.RegisterTick] 当前Comp不允许注册到ForceTickController", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else if (TickFunctions.ContainsKey(comp))
		{
			Log.Instance.Warn((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.RegisterTick] 当前Comp已经注册过ForceTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			TickFunctions[comp] = func;
		}
	}

	public void RegisterAfterTick(EntityComponent comp, Action<float> func)
	{
		if (!IsTypeApproveRegisterAfterTick(comp))
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.RegisterAfterTick] 当前Comp不允许注册到ForceTickController", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else if (AfterTickFunctions.ContainsKey(comp))
		{
			Log.Instance.Warn((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.RegisterAfterTick] 当前Comp已经注册过ForceAfterTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			AfterTickFunctions[comp] = func;
		}
	}

	public void UnregisterPreMoveTick(EntityComponent comp)
	{
		if (!PreMoveTickFunctions.ContainsKey(comp))
		{
			Log.Instance.Warn((ELogModule)220, (ELogAuthor)36, "[ComponentForceTickController.UnregisterPreTick] 当前Comp未注册过", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			PreMoveTickFunctions.Remove(comp);
		}
	}

	public void UnregisterTick(EntityComponent comp)
	{
		if (!TickFunctions.ContainsKey(comp))
		{
			Log.Instance.Warn((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.UnregisterTick] 当前Comp未注册过ForceTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			TickFunctions.Remove(comp);
		}
	}

	public void UnregisterAfterTick(EntityComponent comp)
	{
		if (!AfterTickFunctions.ContainsKey(comp))
		{
			Log.Instance.Warn((ELogModule)220, (ELogAuthor)32, "[ComponentForceTickController.UnregisterAfterTick] 当前Comp未注册过ForceAfterTick", new ReadOnlySpan<(string, object)>(("Comp", (object)((object)comp).ToString())));
		}
		else
		{
			AfterTickFunctions.Remove(comp);
		}
	}

	public void MoveTickPriority1(float delta)
	{
		foreach (var (val2, action2) in PreMoveTickFunctions)
		{
			if (val2.Active)
			{
				try
				{
					CreateStat(PreTickStatMap, ((object)val2).GetType().Name, "ComponentForceTickController.PreMoveTick");
					action2(delta * TimeDilationInternal);
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("comp", ((object)val2).ToString());
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)220, (ELogAuthor)36, "处理方法执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	protected override void OnTick(float delta)
	{
		foreach (var (val2, action2) in TickFunctions)
		{
			if (val2.Active)
			{
				try
				{
					CreateStat(TickStatMap, ((object)val2).GetType().Name, "ComponentForceTickController.OnTick.");
					action2(delta * TimeDilationInternal);
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("comp", ((object)val2).ToString());
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)220, (ELogAuthor)32, "处理方法执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	protected override void OnAfterTick(float delta)
	{
		foreach (var (val2, action2) in AfterTickFunctions)
		{
			try
			{
				if (val2.Active)
				{
					CreateStat(AfterTickStatMap, ((object)val2).GetType().Name, "ComponentForceTickController.OnAfterTick.");
					action2(delta * TimeDilationInternal);
				}
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("comp", ((object)val2).ToString());
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)220, (ELogAuthor)32, "处理方法执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private bool IsTypeApproveRegisterPreTick(EntityComponent comp)
	{
		foreach (EComponent approveRegisterPreTickComponent in ApproveRegisterPreTickComponents)
		{
			if (IsComponentInstance(comp, approveRegisterPreTickComponent))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsTypeApproveRegisterTick(EntityComponent comp)
	{
		foreach (EComponent approveRegisterTickComponent in ApproveRegisterTickComponents)
		{
			if (IsComponentInstance(comp, approveRegisterTickComponent))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsTypeApproveRegisterAfterTick(EntityComponent comp)
	{
		foreach (EComponent approveRegisterAfterTickComponent in ApproveRegisterAfterTickComponents)
		{
			if (IsComponentInstance(comp, approveRegisterAfterTickComponent))
			{
				return true;
			}
		}
		return false;
	}

	private Stat? CreateStat(Dictionary<string, Stat> map, string type, string prefix)
	{
		return null;
	}

	public void SetTimeDilation(float timeDilation)
	{
		TimeDilationInternal = timeDilation;
	}

	private bool IsComponentInstance(EntityComponent comp, EComponent compId)
	{
		Type type = ((object)comp).GetType();
		while (type != null && type != typeof(EntityComponent))
		{
			if (EntityComponentConstant.GetComponentIndex(type) == (int)compId)
			{
				return true;
			}
			type = type.BaseType;
		}
		return false;
	}

	public static ComponentForceTickController GetOrCreateInstance()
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
		_Instance = new ComponentForceTickController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComponentForceTickController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
