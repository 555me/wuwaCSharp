using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class BvbPlayerOperationConstraint : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.BvbPlayerOperationConstraint? FbInstance;

	protected BvbPlayerOperationConstraint_SetValue? PocoInterface;

	public virtual IBvbPlayerOperationType EnableOperation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableOperation;
			}
			return PocoInterface?.EnableOperation;
		}
		set
		{
			GetOrCreatePoco().EnableOperation = value;
		}
	}

	public virtual bool? IsTheLast
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsTheLast;
			}
			return PocoInterface?.IsTheLast;
		}
		set
		{
			GetOrCreatePoco().IsTheLast = value;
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

	private BvbPlayerOperationConstraint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BvbPlayerOperationConstraint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BvbPlayerOperationConstraint_SetValue());
	}

	public static BvbPlayerOperationConstraint Create(Aki.TDConfigMgr.Action.Fb.BvbPlayerOperationConstraint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BvbPlayerOperationConstraint
		{
			FbInstance = instance
		};
	}

	public static BvbPlayerOperationConstraint CreateFromSetValue(BvbPlayerOperationConstraint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BvbPlayerOperationConstraint
		{
			PocoInterface = value
		};
	}

	public BvbPlayerOperationConstraint_SetValue ToSetValue()
	{
		return new BvbPlayerOperationConstraint_SetValue
		{
			EnableOperation = EnableOperation,
			IsTheLast = IsTheLast,
			TidPromptTxt = TidPromptTxt,
			EdTidPromptTxt = EdTidPromptTxt
		};
	}
}
