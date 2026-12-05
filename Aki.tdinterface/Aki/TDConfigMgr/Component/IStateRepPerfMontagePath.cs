using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateRepPerfMontagePath : IStateRepPerfBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IStateRepPerfMontagePath? FbInstance;

	protected new IStateRepPerfMontagePath_SetValue? PocoInterface;

	public override EStateRepPerfType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EStateRepPerfType.SkillId;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string MontagePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontagePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MontagePath;
		}
		set
		{
			GetOrCreatePoco().MontagePath = value;
		}
	}

	public virtual string MontageName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MontageName;
		}
		set
		{
			GetOrCreatePoco().MontageName = value;
		}
	}

	private IStateRepPerfMontagePath_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateRepPerfMontagePath 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateRepPerfMontagePath_SetValue());
	}

	public static IStateRepPerfMontagePath Create(Aki.TDConfigMgr.Component.Fb.IStateRepPerfMontagePath? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateRepPerfMontagePath
		{
			FbInstance = instance
		};
	}

	public static IStateRepPerfMontagePath CreateFromSetValue(IStateRepPerfMontagePath_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateRepPerfMontagePath
		{
			PocoInterface = value
		};
	}

	public new IStateRepPerfMontagePath_SetValue ToSetValue()
	{
		return new IStateRepPerfMontagePath_SetValue
		{
			Type = Type,
			MontagePath = MontagePath,
			MontageName = MontageName
		};
	}
}
