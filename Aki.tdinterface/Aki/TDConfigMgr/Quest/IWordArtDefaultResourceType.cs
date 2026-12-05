using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IWordArtDefaultResourceType : IWordArtResourceType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IWordArtDefaultResourceType? FbInstance;

	protected new IWordArtDefaultResourceType_SetValue? PocoInterface;

	public override EWordArtResourceType Type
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

	public virtual float? Scale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Scale;
			}
			return PocoInterface?.Scale;
		}
		set
		{
			GetOrCreatePoco().Scale = value;
		}
	}

	private IWordArtDefaultResourceType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWordArtDefaultResourceType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWordArtDefaultResourceType_SetValue());
	}

	public static IWordArtDefaultResourceType Create(Aki.TDConfigMgr.Quest.Fb.IWordArtDefaultResourceType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWordArtDefaultResourceType
		{
			FbInstance = instance
		};
	}

	public static IWordArtDefaultResourceType CreateFromSetValue(IWordArtDefaultResourceType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWordArtDefaultResourceType
		{
			PocoInterface = value
		};
	}

	public new IWordArtDefaultResourceType_SetValue ToSetValue()
	{
		return new IWordArtDefaultResourceType_SetValue
		{
			Type = Type,
			Scale = Scale
		};
	}
}
