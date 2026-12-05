using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractPlayerDiractionToLeisure : IInteractPlayerDiractionType
{
	protected new Aki.TDConfigMgr.Component.Fb.IInteractPlayerDiractionToLeisure? FbInstance;

	protected new IInteractPlayerDiractionToLeisure_SetValue? PocoInterface;

	public override EInteractPlayerDiractionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractPlayerDiractionType.Npc;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Begin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Begin;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Begin;
		}
		set
		{
			GetOrCreatePoco().Begin = value;
		}
	}

	public virtual int End
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.End;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.End;
		}
		set
		{
			GetOrCreatePoco().End = value;
		}
	}

	private IInteractPlayerDiractionToLeisure_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractPlayerDiractionToLeisure 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractPlayerDiractionToLeisure_SetValue());
	}

	public static IInteractPlayerDiractionToLeisure Create(Aki.TDConfigMgr.Component.Fb.IInteractPlayerDiractionToLeisure? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractPlayerDiractionToLeisure
		{
			FbInstance = instance
		};
	}

	public static IInteractPlayerDiractionToLeisure CreateFromSetValue(IInteractPlayerDiractionToLeisure_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractPlayerDiractionToLeisure
		{
			PocoInterface = value
		};
	}

	public new IInteractPlayerDiractionToLeisure_SetValue ToSetValue()
	{
		return new IInteractPlayerDiractionToLeisure_SetValue
		{
			Type = Type,
			Begin = Begin,
			End = End
		};
	}
}
