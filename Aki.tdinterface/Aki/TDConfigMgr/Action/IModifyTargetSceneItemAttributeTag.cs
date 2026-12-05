using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifyTargetSceneItemAttributeTag : ModifySceneItemAttributeTag
{
	protected new Aki.TDConfigMgr.Action.Fb.IModifyTargetSceneItemAttributeTag? FbInstance;

	protected new IModifyTargetSceneItemAttributeTag_SetValue? PocoInterface;

	public override EChangeEntityPrefabPerformanceType Type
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

	public override bool IsAddTag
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

	public override List<int> PerformanceTag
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

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IModifyTargetSceneItemAttributeTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifyTargetSceneItemAttributeTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifyTargetSceneItemAttributeTag_SetValue());
	}

	public static IModifyTargetSceneItemAttributeTag Create(Aki.TDConfigMgr.Action.Fb.IModifyTargetSceneItemAttributeTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifyTargetSceneItemAttributeTag
		{
			FbInstance = instance
		};
	}

	public static IModifyTargetSceneItemAttributeTag CreateFromSetValue(IModifyTargetSceneItemAttributeTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifyTargetSceneItemAttributeTag
		{
			PocoInterface = value
		};
	}

	public new IModifyTargetSceneItemAttributeTag_SetValue ToSetValue()
	{
		return new IModifyTargetSceneItemAttributeTag_SetValue
		{
			Type = Type,
			IsAddTag = IsAddTag,
			PerformanceTag = PerformanceTag,
			EntityIds = EntityIds
		};
	}
}
