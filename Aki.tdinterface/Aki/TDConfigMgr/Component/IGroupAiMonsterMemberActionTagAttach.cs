using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiMonsterMemberActionTagAttach
{
	protected Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterMemberActionTagAttach? FbInstance;

	protected IGroupAiMonsterMemberActionTagAttach_SetValue? PocoInterface;

	public virtual string ActionTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActionTag;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActionTag;
		}
		set
		{
			GetOrCreatePoco().ActionTag = value;
		}
	}

	public virtual int? AttachEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AttachEntityId;
			}
			return PocoInterface?.AttachEntityId;
		}
		set
		{
			GetOrCreatePoco().AttachEntityId = value;
		}
	}

	private IGroupAiMonsterMemberActionTagAttach_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiMonsterMemberActionTagAttach 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiMonsterMemberActionTagAttach_SetValue());
	}

	public static IGroupAiMonsterMemberActionTagAttach Create(Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterMemberActionTagAttach? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiMonsterMemberActionTagAttach
		{
			FbInstance = instance
		};
	}

	public static IGroupAiMonsterMemberActionTagAttach CreateFromSetValue(IGroupAiMonsterMemberActionTagAttach_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiMonsterMemberActionTagAttach
		{
			PocoInterface = value
		};
	}

	public IGroupAiMonsterMemberActionTagAttach_SetValue ToSetValue()
	{
		return new IGroupAiMonsterMemberActionTagAttach_SetValue
		{
			ActionTag = ActionTag,
			AttachEntityId = AttachEntityId
		};
	}
}
