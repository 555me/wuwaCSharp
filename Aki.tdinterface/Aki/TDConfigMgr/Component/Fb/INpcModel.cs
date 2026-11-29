using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcModel : IModelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcModel Instance;

	private Aki.TDConfigMgr.Component.INpcModelConfig _NpcModelCache;

	private bool _NpcModelInited;

	private List<string>? _BattleSocketsCache;

	private bool _BattleSocketsInited;

	private List<string>? _NormalSocketsCache;

	private bool _NormalSocketsInited;

	public override EModelType Type => (EModelType)Instance.Type;

	public virtual string BlueprintPath => Instance.BlueprintPath;

	public virtual Aki.TDConfigMgr.Component.INpcModelConfig NpcModel
	{
		get
		{
			if (_NpcModelInited)
			{
				return _NpcModelCache;
			}
			_NpcModelInited = true;
			_NpcModelCache = ComponentReadHelper.ReadINpcModel_NpcModel(Instance);
			return _NpcModelCache;
		}
	}

	public virtual string Abp => Instance.Abp;

	public virtual List<string>? BattleSockets
	{
		get
		{
			if (_BattleSocketsInited)
			{
				return _BattleSocketsCache;
			}
			_BattleSocketsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int battleSocketsLength = Instance.BattleSocketsLength;
			_BattleSocketsCache = new List<string>(battleSocketsLength);
			for (int i = 0; i < battleSocketsLength; i++)
			{
				_BattleSocketsCache.Add(Instance.BattleSockets(i));
			}
			return _BattleSocketsCache;
		}
	}

	public virtual List<string>? NormalSockets
	{
		get
		{
			if (_NormalSocketsInited)
			{
				return _NormalSocketsCache;
			}
			_NormalSocketsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int normalSocketsLength = Instance.NormalSocketsLength;
			_NormalSocketsCache = new List<string>(normalSocketsLength);
			for (int i = 0; i < normalSocketsLength; i++)
			{
				_NormalSocketsCache.Add(Instance.NormalSockets(i));
			}
			return _NormalSocketsCache;
		}
	}

	public virtual float? LookingUpAngle
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.LookingUpAngle;
		}
	}

	public virtual EBodyType? BodyType
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return (EBodyType)Instance.BodyType;
		}
	}

	public virtual float? NameZaxisOffset
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.NameZaxisOffset;
		}
	}

	public static INpcModel Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcModel? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcModel
		{
			Instance = instance.Value
		};
	}
}
