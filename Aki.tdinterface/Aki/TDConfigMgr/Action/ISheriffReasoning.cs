using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISheriffReasoning : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ISheriffReasoning? FbInstance;

	protected new ISheriffReasoning_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private ISheriffReasoning_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISheriffReasoning 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISheriffReasoning_SetValue());
	}

	public static ISheriffReasoning Create(Aki.TDConfigMgr.Action.Fb.ISheriffReasoning? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISheriffReasoning
		{
			FbInstance = instance
		};
	}

	public static ISheriffReasoning CreateFromSetValue(ISheriffReasoning_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISheriffReasoning
		{
			PocoInterface = value
		};
	}

	public new ISheriffReasoning_SetValue ToSetValue()
	{
		return new ISheriffReasoning_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
