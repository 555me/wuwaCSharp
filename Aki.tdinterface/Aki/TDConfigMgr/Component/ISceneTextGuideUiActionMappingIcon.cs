using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextGuideUiActionMappingIcon
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiActionMappingIcon? FbInstance;

	protected ISceneTextGuideUiActionMappingIcon_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual string ActionName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActionName;
		}
		set
		{
			GetOrCreatePoco().ActionName = value;
		}
	}

	private ISceneTextGuideUiActionMappingIcon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneTextGuideUiActionMappingIcon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneTextGuideUiActionMappingIcon_SetValue());
	}

	public static ISceneTextGuideUiActionMappingIcon Create(Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiActionMappingIcon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneTextGuideUiActionMappingIcon
		{
			FbInstance = instance
		};
	}

	public static ISceneTextGuideUiActionMappingIcon CreateFromSetValue(ISceneTextGuideUiActionMappingIcon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneTextGuideUiActionMappingIcon
		{
			PocoInterface = value
		};
	}

	public ISceneTextGuideUiActionMappingIcon_SetValue ToSetValue()
	{
		return new ISceneTextGuideUiActionMappingIcon_SetValue
		{
			Id = Id,
			ActionName = ActionName
		};
	}
}
