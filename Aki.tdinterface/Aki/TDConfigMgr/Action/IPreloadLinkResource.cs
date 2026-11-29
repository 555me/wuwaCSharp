using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPreloadLinkResource : IPreloadCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPreloadLinkResource? FbInstance;

	protected new IPreloadLinkResource_SetValue? PocoInterface;

	public override EPreloadObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LinkResourceId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LinkResourceId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LinkResourceId;
		}
		set
		{
			GetOrCreatePoco().LinkResourceId = value;
		}
	}

	private IPreloadLinkResource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPreloadLinkResource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPreloadLinkResource_SetValue());
	}

	public static IPreloadLinkResource Create(Aki.TDConfigMgr.Action.Fb.IPreloadLinkResource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPreloadLinkResource
		{
			FbInstance = instance
		};
	}

	public static IPreloadLinkResource CreateFromSetValue(IPreloadLinkResource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPreloadLinkResource
		{
			PocoInterface = value
		};
	}

	public new IPreloadLinkResource_SetValue ToSetValue()
	{
		return new IPreloadLinkResource_SetValue
		{
			Type = Type,
			LinkResourceId = LinkResourceId
		};
	}
}
