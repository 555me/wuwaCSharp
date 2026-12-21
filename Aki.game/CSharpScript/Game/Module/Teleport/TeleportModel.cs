using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SeamlessTravel;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

[Model(0)]
public class TeleportModel : ModelBase
{
	private readonly List<TeleportContext> TeleportContextQueue = new List<TeleportContext>();

	private readonly Dictionary<int, ITeleportTransitionType> Cache = new Dictionary<int, ITeleportTransitionType>();

	private string TeleportTransitionFbPath = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/UniverseEditorConfig/TeleportTransitions/";

	private const int TELEPORT_TRANSITION_FB_LRU_CAPACITY = 50;

	private CacheLru<int, ITeleportTransitionType>? TeleportTransitionFbLruInternal;

	private Vector? StartPositionInternal;

	private Rotator? StartRotationInternal;

	private Vector? StartGravityDirectInternal;

	private Vector? TargetPositionInternal;

	private Rotator? TargetRotationInternal;

	private Vector? TargetGravityDirectInternal;

	private Rotator? CameraStartRotationInternal;

	private bool IsSkillBlockedInternal;

	private bool AllowTeleportInternal = true;

	private static TeleportModel? _Instance;

	private CacheLru<int, ITeleportTransitionType> TeleportTransitionFbLru => TeleportTransitionFbLruInternal ?? (TeleportTransitionFbLruInternal = new CacheLru<int, ITeleportTransitionType>(50, (Func<int, ITeleportTransitionType>)LoadTeleportTransitionFromFb));

	public TeleportContext? TeleportContext
	{
		get
		{
			if (TeleportContextQueue.Count == 0)
			{
				return null;
			}
			return TeleportContextQueue[TeleportContextQueue.Count - 1];
		}
	}

	public bool IsTeleport => TeleportContextQueue.Count > 0;

	public bool HasPendingRollbackTeleport => TeleportContextQueue.Exists((TeleportContext context) =>
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		return (int)context.ServerReason.GetValueOrDefault() == 2;
	});

	public Vector? StartPosition => StartPositionInternal;

	public Rotator? StartRotation => StartRotationInternal;

	public Vector? StartGravityDirect => StartGravityDirectInternal;

	public Vector? TargetPosition => TargetPositionInternal;

	public Rotator? TargetRotation => TargetRotationInternal;

	public Vector? TargetGravityDirect => TargetGravityDirectInternal;

	public Rotator? CameraStartRotation => CameraStartRotationInternal;

	public bool IsSkillBlocked
	{
		get
		{
			return IsSkillBlockedInternal;
		}
		set
		{
			Log.Instance.Info((ELogModule)204, (ELogAuthor)80, "设置是否禁止释放技能", new ReadOnlySpan<(string, object)>(("IsSkillBlocked", (object)value)));
			bool isSkillBlockedInternal = IsSkillBlockedInternal;
			IsSkillBlockedInternal = value;
			if (isSkillBlockedInternal != IsSkillBlockedInternal)
			{
				EventSystem.Instance.Emit(EEventName.TeleportBlockSkillStateChange);
			}
		}
	}

	public bool AllowTeleportByUi => AllowTeleportInternal;

	public static TeleportModel Instance => _Instance;

	private ITeleportTransitionType? LoadTeleportTransitionFromFb(int id)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes($"{TeleportTransitionFbPath}{id}.bytes");
		if (val == null)
		{
			return null;
		}
		return ActionReadHelper.ReadTCsvTeleportTransitionData_Data(TCsvTeleportTransitionData.GetRootAsTCsvTeleportTransitionData(val));
	}

	public void SetAllowTeleportByUi(bool allowTeleport, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AllowTeleport", allowTeleport);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)204, (ELogAuthor)80, "传送: 设置是否允许UI发起传送", (ReadOnlySpan<(string, object)>)buffer);
		AllowTeleportInternal = allowTeleport;
	}

	protected override bool OnInit()
	{
		StartPositionInternal = Vector.Create();
		TargetPositionInternal = Vector.Create();
		StartRotationInternal = Rotator.Create();
		CameraStartRotationInternal = Rotator.Create();
		TargetRotationInternal = Rotator.Create();
		StartGravityDirectInternal = Vector.Create();
		TargetGravityDirectInternal = Vector.Create();
		return true;
	}

	protected override bool OnClear()
	{
		StartPositionInternal = null;
		TargetPositionInternal = null;
		StartRotationInternal = null;
		CameraStartRotationInternal = null;
		TargetRotationInternal = null;
		StartGravityDirectInternal = null;
		TargetGravityDirectInternal = null;
		Cache.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		SetAllowTeleportByUi(allowTeleport: true, "OnLeaveLevel");
		return true;
	}

	public bool GetIsKeepingCurrentMovementMode()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (TeleportContext != null && TeleportContext.IsInSeamlessTeleport)
		{
			SeamlessTravelKeepMovementMode? keepMovementMode = TeleportContext.KeepMovementMode;
			if (keepMovementMode != null && keepMovementMode.IsActive)
			{
				UCharacterMovementComponent? obj = Global.BaseCharacter?.CharacterActorComponent?.MoveComp?.CharacterMovement;
				Nullable val = ((obj != null) ? new Nullable(obj.MovementMode) : ((Nullable)null));
				byte? b = ((obj != null) ? new byte?(obj.CustomMovementMode) : ((byte?)null));
				if (!val.HasValue || !b.HasValue)
				{
					return false;
				}
				Nullable targetMovementMode = TeleportContext.KeepMovementMode.TargetMovementMode;
				Nullable val2 = (targetMovementMode.HasValue ? new Nullable(TEnumAsByte<EMovementMode>.op_Implicit(targetMovementMode.GetValueOrDefault())) : ((Nullable)null));
				Nullable val3 = val;
				if (val2.HasValue == val3.HasValue && (!val2.HasValue || val2.GetValueOrDefault() == val3.GetValueOrDefault()))
				{
					return TeleportContext.KeepMovementMode.TargetCustomMode == b;
				}
				return false;
			}
		}
		return false;
	}

	public TeleportContext CreateContext(ITeleportContext contextParams)
	{
		if (TeleportContextQueue.Count > 0)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)80, "传送: 尝试在传送过程中再次发起传送, 需要关注", default(ReadOnlySpan<(string, object)>));
		}
		TeleportContext teleportContext = CSharpScript.Game.Module.Teleport.TeleportContext.CreateContext(contextParams);
		TeleportContextQueue.Add(teleportContext);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TeleportContextId", teleportContext.TeleportContextId);
		buffer[1] = ("ClientReason", teleportContext.ClientReason);
		buffer[2] = ("ServerReason", teleportContext.ServerReason);
		instance.Info((ELogModule)204, (ELogAuthor)80, "创建上下文", (ReadOnlySpan<(string, object)>)buffer);
		return teleportContext;
	}

	public void RemoveContext(TeleportContext context)
	{
		Log.Instance.Info((ELogModule)204, (ELogAuthor)80, "移除上下文", new ReadOnlySpan<(string, object)>(("TeleportContextId", (object)context.TeleportContextId)));
		for (int i = 0; i < TeleportContextQueue.Count; i++)
		{
			if (TeleportContextQueue[i] == context)
			{
				TeleportContextQueue.RemoveAt(i);
				return;
			}
		}
		Log.Instance.Error((ELogModule)204, (ELogAuthor)80, "移除上下文失败", new ReadOnlySpan<(string, object)>(("TeleportContextId", (object)context.TeleportContextId)));
	}

	public ITeleportTransitionType? ParseTransitionConfig(int id)
	{
		if (Cache.TryGetValue(id, out ITeleportTransitionType value))
		{
			Log.Instance.Info((ELogModule)204, (ELogAuthor)80, "传送过渡配置缓存命中, 直接读取缓存结果", new ReadOnlySpan<(string, object)>(("ConfigId", (object)id)));
			return value;
		}
		ITeleportTransitionType val = TeleportTransitionFbLru.Get(id);
		if (val != null)
		{
			Cache[id] = val;
		}
		else
		{
			Log.Instance.Warn((ELogModule)204, (ELogAuthor)80, "传送过渡配置FB读取失败: 未找到或解析为空", new ReadOnlySpan<(string, object)>(("ConfigId", (object)id)));
		}
		return val;
	}

	public static TeleportModel GetOrCreateInstance()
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
		_Instance = new TeleportModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TeleportModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
