using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateRepPerfSkillId : IStateRepPerfBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IStateRepPerfSkillId? FbInstance;

	protected new IStateRepPerfSkillId_SetValue? PocoInterface;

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

	public virtual long SkillId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.SkillId;
		}
		set
		{
			GetOrCreatePoco().SkillId = value;
		}
	}

	private IStateRepPerfSkillId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateRepPerfSkillId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateRepPerfSkillId_SetValue());
	}

	public static IStateRepPerfSkillId Create(Aki.TDConfigMgr.Component.Fb.IStateRepPerfSkillId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateRepPerfSkillId
		{
			FbInstance = instance
		};
	}

	public static IStateRepPerfSkillId CreateFromSetValue(IStateRepPerfSkillId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateRepPerfSkillId
		{
			PocoInterface = value
		};
	}

	public new IStateRepPerfSkillId_SetValue ToSetValue()
	{
		return new IStateRepPerfSkillId_SetValue
		{
			Type = Type,
			SkillId = SkillId
		};
	}
}
