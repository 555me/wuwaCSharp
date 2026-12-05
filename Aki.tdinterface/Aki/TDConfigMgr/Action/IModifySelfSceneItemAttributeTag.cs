using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IModifySelfSceneItemAttributeTag : ModifySceneItemAttributeTag
{
	protected new Aki.TDConfigMgr.Action.Fb.IModifySelfSceneItemAttributeTag? FbInstance;

	protected new IModifySelfSceneItemAttributeTag_SetValue? PocoInterface;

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

	private IModifySelfSceneItemAttributeTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IModifySelfSceneItemAttributeTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IModifySelfSceneItemAttributeTag_SetValue());
	}

	public static IModifySelfSceneItemAttributeTag Create(Aki.TDConfigMgr.Action.Fb.IModifySelfSceneItemAttributeTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IModifySelfSceneItemAttributeTag
		{
			FbInstance = instance
		};
	}

	public static IModifySelfSceneItemAttributeTag CreateFromSetValue(IModifySelfSceneItemAttributeTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IModifySelfSceneItemAttributeTag
		{
			PocoInterface = value
		};
	}

	public new IModifySelfSceneItemAttributeTag_SetValue ToSetValue()
	{
		return new IModifySelfSceneItemAttributeTag_SetValue
		{
			Type = Type,
			IsAddTag = IsAddTag,
			PerformanceTag = PerformanceTag
		};
	}
}
