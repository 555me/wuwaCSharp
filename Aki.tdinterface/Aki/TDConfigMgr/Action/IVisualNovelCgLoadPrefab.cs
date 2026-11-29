using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelCgLoadPrefab : IVisualNovelCgBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelCgLoadPrefab? FbInstance;

	protected new IVisualNovelCgLoadPrefab_SetValue? PocoInterface;

	public override EVisualNovelCgType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelCgType.LoadPrefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int PrefabId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PrefabId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PrefabId;
		}
		set
		{
			GetOrCreatePoco().PrefabId = value;
		}
	}

	public virtual string AnimationName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnimationName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AnimationName;
		}
		set
		{
			GetOrCreatePoco().AnimationName = value;
		}
	}

	private IVisualNovelCgLoadPrefab_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelCgLoadPrefab 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelCgLoadPrefab_SetValue());
	}

	public static IVisualNovelCgLoadPrefab Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelCgLoadPrefab? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelCgLoadPrefab
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelCgLoadPrefab CreateFromSetValue(IVisualNovelCgLoadPrefab_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelCgLoadPrefab
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelCgLoadPrefab_SetValue ToSetValue()
	{
		return new IVisualNovelCgLoadPrefab_SetValue
		{
			Type = Type,
			PrefabId = PrefabId,
			AnimationName = AnimationName
		};
	}
}
