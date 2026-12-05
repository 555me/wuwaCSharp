using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Portal;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class PortalModel : ModelBase
{
	private Dictionary<long, BP_Portal_C>? PortalCache;

	private BP_Portal_C? PortalInternal;

	private static PortalModel? _Instance;

	public static PortalModel Instance => _Instance;

	protected override bool OnInit()
	{
		PortalCache = new Dictionary<long, BP_Portal_C>();
		return true;
	}

	public void AddPortalPair(long portalId, BP_Portal_C portal)
	{
		if (!PortalCache.ContainsKey(portalId))
		{
			PortalCache[portalId] = portal;
		}
	}

	public void RemovePortalPair(long portalFixId)
	{
		PortalCache.Remove(portalFixId);
	}

	public BP_Portal_C? GetPortal(long portalId)
	{
		if (PortalCache.TryGetValue(portalId, out BP_Portal_C value))
		{
			return value;
		}
		return null;
	}

	public IReadOnlyDictionary<long, BP_Portal_C> GetPortals()
	{
		return PortalCache;
	}

	protected override bool OnClear()
	{
		PortalCache = null;
		if (PortalInternal != null)
		{
			ActorSystem.Instance.Put("PortalModel.OnClear", (AActor)(object)PortalInternal, (TClearFunction)null);
			PortalInternal = null;
		}
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		if (PortalInternal != null)
		{
			ActorSystem.Instance.Put("PortalModel.OnLeaveLevel", (AActor)(object)PortalInternal, (TClearFunction)null);
			PortalInternal = null;
		}
		return true;
	}

	public BP_Portal_C GetBpPortalActor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (PortalInternal == null)
		{
			PortalInternal = ActorSystem.Instance.Spawn(BP_Portal_C.StaticClass(), new FTransformDouble(), (AActor)null) as BP_Portal_C;
		}
		return PortalInternal;
	}

	public static PortalModel GetOrCreateInstance()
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
		_Instance = new PortalModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PortalModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
