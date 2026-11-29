using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupAiMonsterMember
{
	protected Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterMember? FbInstance;

	protected IGroupAiMonsterMember_SetValue? PocoInterface;

	private PosAndRot _RelativeTransformCache;

	private bool _RelativeTransformInited;

	private IGroupAiMonsterMemberActionTagAttach _ActionTagAttachCache;

	private bool _ActionTagAttachInited;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual PosAndRot RelativeTransform
	{
		get
		{
			if (_RelativeTransformInited)
			{
				return _RelativeTransformCache;
			}
			_RelativeTransformInited = true;
			if (FbInstance != null)
			{
				_RelativeTransformCache = PosAndRot.Create(FbInstance.RelativeTransform);
			}
			else
			{
				_RelativeTransformCache = PocoInterface?.RelativeTransform;
			}
			return _RelativeTransformCache;
		}
		set
		{
			GetOrCreatePoco().RelativeTransform = value;
			_RelativeTransformInited = false;
		}
	}

	public virtual IGroupAiMonsterMemberActionTagAttach? ActionTagAttach
	{
		get
		{
			if (_ActionTagAttachInited)
			{
				return _ActionTagAttachCache;
			}
			_ActionTagAttachInited = true;
			if (FbInstance != null)
			{
				_ActionTagAttachCache = IGroupAiMonsterMemberActionTagAttach.Create(FbInstance.ActionTagAttach);
			}
			else
			{
				_ActionTagAttachCache = PocoInterface?.ActionTagAttach;
			}
			return _ActionTagAttachCache;
		}
		set
		{
			GetOrCreatePoco().ActionTagAttach = value;
			_ActionTagAttachInited = false;
		}
	}

	private IGroupAiMonsterMember_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupAiMonsterMember 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupAiMonsterMember_SetValue());
	}

	public static IGroupAiMonsterMember Create(Aki.TDConfigMgr.Component.Fb.IGroupAiMonsterMember? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupAiMonsterMember
		{
			FbInstance = instance
		};
	}

	public static IGroupAiMonsterMember CreateFromSetValue(IGroupAiMonsterMember_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupAiMonsterMember
		{
			PocoInterface = value
		};
	}

	public IGroupAiMonsterMember_SetValue ToSetValue()
	{
		return new IGroupAiMonsterMember_SetValue
		{
			EntityId = EntityId,
			RelativeTransform = RelativeTransform,
			ActionTagAttach = ActionTagAttach
		};
	}
}
