using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWordArtResourceType
{
	protected Aki.TDConfigMgr.Quest.Fb.IWordArtResourceType? FbInstance;

	protected IWordArtResourceType_SetValue? PocoInterface;

	public virtual EWordArtResourceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWordArtResourceType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWordArtResourceType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWordArtResourceType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWordArtResourceType_SetValue());
	}

	public static IWordArtResourceType Create(Aki.TDConfigMgr.Quest.Fb.IWordArtResourceType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWordArtResourceType
		{
			FbInstance = instance
		};
	}

	public static IWordArtResourceType CreateFromSetValue(IWordArtResourceType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWordArtResourceType
		{
			PocoInterface = value
		};
	}

	public IWordArtResourceType_SetValue ToSetValue()
	{
		return new IWordArtResourceType_SetValue
		{
			Type = Type
		};
	}
}
