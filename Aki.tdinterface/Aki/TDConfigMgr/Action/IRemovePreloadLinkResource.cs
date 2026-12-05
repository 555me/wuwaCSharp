using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRemovePreloadLinkResource : IRemovePreloadResourceCharacterType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRemovePreloadLinkResource? FbInstance;

	protected new IRemovePreloadLinkResource_SetValue? PocoInterface;

	public override ERemovePreloadResourceObjectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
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

	private IRemovePreloadLinkResource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRemovePreloadLinkResource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRemovePreloadLinkResource_SetValue());
	}

	public static IRemovePreloadLinkResource Create(Aki.TDConfigMgr.Action.Fb.IRemovePreloadLinkResource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRemovePreloadLinkResource
		{
			FbInstance = instance
		};
	}

	public static IRemovePreloadLinkResource CreateFromSetValue(IRemovePreloadLinkResource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRemovePreloadLinkResource
		{
			PocoInterface = value
		};
	}

	public new IRemovePreloadLinkResource_SetValue ToSetValue()
	{
		return new IRemovePreloadLinkResource_SetValue
		{
			Type = Type,
			LinkResourceId = LinkResourceId
		};
	}
}
