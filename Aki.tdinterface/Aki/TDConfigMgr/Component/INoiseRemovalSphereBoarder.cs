using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INoiseRemovalSphereBoarder : INoiseRemovalBoarderBase
{
	protected new Aki.TDConfigMgr.Component.Fb.INoiseRemovalSphereBoarder? FbInstance;

	protected new INoiseRemovalSphereBoarder_SetValue? PocoInterface;

	public override ENoiseRemovalBoarderShape Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENoiseRemovalBoarderShape.Box;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	private INoiseRemovalSphereBoarder_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INoiseRemovalSphereBoarder 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INoiseRemovalSphereBoarder_SetValue());
	}

	public static INoiseRemovalSphereBoarder Create(Aki.TDConfigMgr.Component.Fb.INoiseRemovalSphereBoarder? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INoiseRemovalSphereBoarder
		{
			FbInstance = instance
		};
	}

	public static INoiseRemovalSphereBoarder CreateFromSetValue(INoiseRemovalSphereBoarder_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INoiseRemovalSphereBoarder
		{
			PocoInterface = value
		};
	}

	public new INoiseRemovalSphereBoarder_SetValue ToSetValue()
	{
		return new INoiseRemovalSphereBoarder_SetValue
		{
			Type = Type,
			Radius = Radius
		};
	}
}
