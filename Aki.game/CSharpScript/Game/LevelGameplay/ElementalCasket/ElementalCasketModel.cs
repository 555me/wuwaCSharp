using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

[Model(0)]
public class ElementalCasketModel : ModelBase
{
	public ElementalFieldCollision? Collision;

	public ElementalFieldReactionManager? ReactionManager;

	private HashSet<int>? InternalNeedPlayerDetectableSet;

	private Dictionary<int, MonsterElementalDetectable>? InternalMonsterDetectableMap;

	public Nullable PlayerFieldElementalType;

	public bool CoreOperating;

	public ElementalCoreData? PlayerElementalCoreData;

	private int InternalFireFieldBlockRequestCount;

	public readonly IElementalFieldBlockTarget FireElementalFieldBlockTarget = new ElementalFieldBlockTarget
	{
		IsBlockTarget = (UPrimitiveComponent? comp) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return comp != null && ((UnrealObject)comp).IsValid() && comp.GetCollisionObjectType() == TEnumAsByte<ECollisionChannel>.op_Implicit(KuroCollisionChannel.WorldStaticIgnoreBullet);
		},
		TargetChannel = KuroCollisionChannel.WorldStaticIgnoreBullet
	};

	private HashSet<int>? InternalPlayerElementalFieldBlockHolders;

	public TimerHandle? SceneItemFieldRenderMaskTimer;

	public readonly List<int> SceneItemFieldRenderMaskList = new List<int>();

	public readonly List<int?> SceneItemFieldRenderMaskSlots = new List<int?>();

	public HashSet<SceneItemElementalFieldActorController>? InternalElementalFieldActivatedControllers;

	public HashSet<SceneItemElementalFieldActorController>? InternalElementalFieldAllControllers;

	public ISceneItemElementalFieldSphereSnapshot? PlayerFieldSphere;

	private static ElementalCasketModel? _Instance;

	public HashSet<int> NeedPlayerDetectableSet
	{
		get
		{
			if (InternalNeedPlayerDetectableSet == null)
			{
				InternalNeedPlayerDetectableSet = new HashSet<int>();
			}
			return InternalNeedPlayerDetectableSet;
		}
	}

	public Dictionary<int, MonsterElementalDetectable> MonsterDetectableMap
	{
		get
		{
			if (InternalMonsterDetectableMap == null)
			{
				InternalMonsterDetectableMap = new Dictionary<int, MonsterElementalDetectable>();
			}
			return InternalMonsterDetectableMap;
		}
	}

	public HashSet<SceneItemElementalFieldActorController> ElementalFieldActivatedControllers
	{
		get
		{
			if (InternalElementalFieldActivatedControllers == null)
			{
				InternalElementalFieldActivatedControllers = new HashSet<SceneItemElementalFieldActorController>();
			}
			return InternalElementalFieldActivatedControllers;
		}
	}

	public HashSet<SceneItemElementalFieldActorController> ElementalFieldAllControllers
	{
		get
		{
			if (InternalElementalFieldAllControllers == null)
			{
				InternalElementalFieldAllControllers = new HashSet<SceneItemElementalFieldActorController>();
			}
			return InternalElementalFieldAllControllers;
		}
	}

	public int FireFieldBlockRequestCount => InternalFireFieldBlockRequestCount;

	public HashSet<int> PlayerElementalFieldBlockHolders
	{
		get
		{
			if (InternalPlayerElementalFieldBlockHolders == null)
			{
				InternalPlayerElementalFieldBlockHolders = new HashSet<int>();
			}
			return InternalPlayerElementalFieldBlockHolders;
		}
	}

	public static ElementalCasketModel Instance => _Instance;

	public bool AddPlayerElementalFieldBlockHolder(int entityId)
	{
		HashSet<int> playerElementalFieldBlockHolders = PlayerElementalFieldBlockHolders;
		bool result = playerElementalFieldBlockHolders.Count == 0;
		playerElementalFieldBlockHolders.Add(entityId);
		return result;
	}

	public bool RemovePlayerElementalFieldBlockHolder(int entityId)
	{
		HashSet<int> internalPlayerElementalFieldBlockHolders = InternalPlayerElementalFieldBlockHolders;
		if (internalPlayerElementalFieldBlockHolders == null || !internalPlayerElementalFieldBlockHolders.Remove(entityId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityId", entityId);
			buffer[1] = ("all", internalPlayerElementalFieldBlockHolders);
			instance.Error((ELogModule)107, (ELogAuthor)73, "RemovePlayerElementalFieldBlockHolder: not found", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return internalPlayerElementalFieldBlockHolders.Count == 0;
	}

	protected override bool OnClear()
	{
		ClearAll();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	public void RequestFireFieldBlock()
	{
		if (SundryModel.Instance.GetModuleDebugLevel("ElementalCasket") >= 4)
		{
			UKismetSystemLibrary.PrintString((UObject)(object)Global.BaseCharacter, $"RequestFireFieldBlock before: {InternalFireFieldBlockRequestCount}", true, true, (Nullable)null, 2f);
		}
		InternalFireFieldBlockRequestCount++;
	}

	public void ReleaseFireFieldBlock()
	{
		if (SundryModel.Instance.GetModuleDebugLevel("ElementalCasket") >= 4)
		{
			UKismetSystemLibrary.PrintString((UObject)(object)Global.BaseCharacter, $"RequestFireFieldBlock before: {InternalFireFieldBlockRequestCount}", true, true, (Nullable)null, 2f);
		}
		if (InternalFireFieldBlockRequestCount > 0)
		{
			InternalFireFieldBlockRequestCount--;
		}
		else
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)73, "ReleaseFireFieldBlock: FireFieldBlockRequestCount is 0, 有不成对的", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void ClearAll()
	{
		Collision?.Clear();
		Collision = null;
		ReactionManager?.Clear();
		ReactionManager = null;
		InternalFireFieldBlockRequestCount = 0;
		InternalNeedPlayerDetectableSet?.Clear();
		InternalNeedPlayerDetectableSet = null;
		PlayerElementalCoreData = null;
		CoreOperating = false;
		SceneItemFieldRenderMaskList.Clear();
		SceneItemFieldRenderMaskSlots.Clear();
		InternalElementalFieldActivatedControllers?.Clear();
		InternalElementalFieldActivatedControllers = null;
		InternalElementalFieldAllControllers?.Clear();
		InternalElementalFieldAllControllers = null;
		InternalPlayerElementalFieldBlockHolders?.Clear();
		InternalPlayerElementalFieldBlockHolders = null;
		PlayerFieldSphere = null;
		PlayerFieldElementalType = null;
	}

	public static ElementalCasketModel GetOrCreateInstance()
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
		_Instance = new ElementalCasketModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ElementalCasketModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ElementalCasketModel()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
	}
}
