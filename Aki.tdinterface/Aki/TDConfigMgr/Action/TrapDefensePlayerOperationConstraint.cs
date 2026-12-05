using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TrapDefensePlayerOperationConstraint : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TrapDefensePlayerOperationConstraint? FbInstance;

	protected TrapDefensePlayerOperationConstraint_SetValue? PocoInterface;

	public virtual ITrapDefensePlayerOperationType DisableOperation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableOperation;
			}
			return PocoInterface?.DisableOperation;
		}
		set
		{
			GetOrCreatePoco().DisableOperation = value;
		}
	}

	public virtual bool IsConstrained
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsConstrained;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsConstrained;
		}
		set
		{
			GetOrCreatePoco().IsConstrained = value;
		}
	}

	public virtual string TidPromptTxt
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidPromptTxt;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidPromptTxt;
		}
		set
		{
			GetOrCreatePoco().TidPromptTxt = value;
		}
	}

	public virtual string? EdTidPromptTxt
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidPromptTxt;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidPromptTxt = value;
		}
	}

	private TrapDefensePlayerOperationConstraint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TrapDefensePlayerOperationConstraint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TrapDefensePlayerOperationConstraint_SetValue());
	}

	public static TrapDefensePlayerOperationConstraint Create(Aki.TDConfigMgr.Action.Fb.TrapDefensePlayerOperationConstraint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TrapDefensePlayerOperationConstraint
		{
			FbInstance = instance
		};
	}

	public static TrapDefensePlayerOperationConstraint CreateFromSetValue(TrapDefensePlayerOperationConstraint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TrapDefensePlayerOperationConstraint
		{
			PocoInterface = value
		};
	}

	public TrapDefensePlayerOperationConstraint_SetValue ToSetValue()
	{
		return new TrapDefensePlayerOperationConstraint_SetValue
		{
			DisableOperation = DisableOperation,
			IsConstrained = IsConstrained,
			TidPromptTxt = TidPromptTxt,
			EdTidPromptTxt = EdTidPromptTxt
		};
	}
}
