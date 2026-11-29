using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAddEntityDecoration : IEntityDecorationConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IAddEntityDecoration? FbInstance;

	protected new IAddEntityDecoration_SetValue? PocoInterface;

	public override EEntityDecorationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityDecorationType.Add;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string DecorationId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DecorationId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.DecorationId;
		}
		set
		{
			GetOrCreatePoco().DecorationId = value;
		}
	}

	private IAddEntityDecoration_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddEntityDecoration 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddEntityDecoration_SetValue());
	}

	public static IAddEntityDecoration Create(Aki.TDConfigMgr.Action.Fb.IAddEntityDecoration? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddEntityDecoration
		{
			FbInstance = instance
		};
	}

	public static IAddEntityDecoration CreateFromSetValue(IAddEntityDecoration_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddEntityDecoration
		{
			PocoInterface = value
		};
	}

	public new IAddEntityDecoration_SetValue ToSetValue()
	{
		return new IAddEntityDecoration_SetValue
		{
			Type = Type,
			DecorationId = DecorationId
		};
	}
}
