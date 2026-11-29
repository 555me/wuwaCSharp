using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ModifySceneItemAttributeTag : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ModifySceneItemAttributeTag? FbInstance;

	protected ModifySceneItemAttributeTag_SetValue? PocoInterface;

	public virtual EChangeEntityPrefabPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeEntityPrefabPerformanceType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool IsAddTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAddTag;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsAddTag;
		}
		set
		{
			GetOrCreatePoco().IsAddTag = value;
		}
	}

	public virtual List<int> PerformanceTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformanceTag;
			}
			return PocoInterface?.PerformanceTag;
		}
		set
		{
			GetOrCreatePoco().PerformanceTag = value;
		}
	}

	private ModifySceneItemAttributeTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ModifySceneItemAttributeTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ModifySceneItemAttributeTag_SetValue());
	}

	public static ModifySceneItemAttributeTag Create(Aki.TDConfigMgr.Action.Fb.ModifySceneItemAttributeTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ModifySceneItemAttributeTag
		{
			FbInstance = instance
		};
	}

	public static ModifySceneItemAttributeTag CreateFromSetValue(ModifySceneItemAttributeTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ModifySceneItemAttributeTag
		{
			PocoInterface = value
		};
	}

	public ModifySceneItemAttributeTag_SetValue ToSetValue()
	{
		return new ModifySceneItemAttributeTag_SetValue
		{
			Type = Type,
			IsAddTag = IsAddTag,
			PerformanceTag = PerformanceTag
		};
	}
}
