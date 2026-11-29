using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMoraleAreaTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMoraleAreaTip? FbInstance;

	protected new IMoraleAreaTip_SetValue? PocoInterface;

	public override ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TidAreaNameText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidAreaNameText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidAreaNameText;
		}
		set
		{
			GetOrCreatePoco().TidAreaNameText = value;
		}
	}

	public virtual string TidRecommendText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidRecommendText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidRecommendText;
		}
		set
		{
			GetOrCreatePoco().TidRecommendText = value;
		}
	}

	public virtual EMoraleAreaType AreaType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaType;
			}
			if (PocoInterface == null)
			{
				return EMoraleAreaType.MoraleArea1;
			}
			return PocoInterface.AreaType;
		}
		set
		{
			GetOrCreatePoco().AreaType = value;
		}
	}

	public virtual EMoraleUiType? UiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiType;
			}
			return PocoInterface?.UiType;
		}
		set
		{
			GetOrCreatePoco().UiType = value;
		}
	}

	public virtual string? EdTidAreaNameText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidAreaNameText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidAreaNameText = value;
		}
	}

	public virtual string? EdTidRecommendText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidRecommendText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidRecommendText = value;
		}
	}

	private IMoraleAreaTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMoraleAreaTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMoraleAreaTip_SetValue());
	}

	public static IMoraleAreaTip Create(Aki.TDConfigMgr.Action.Fb.IMoraleAreaTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMoraleAreaTip
		{
			FbInstance = instance
		};
	}

	public static IMoraleAreaTip CreateFromSetValue(IMoraleAreaTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMoraleAreaTip
		{
			PocoInterface = value
		};
	}

	public new IMoraleAreaTip_SetValue ToSetValue()
	{
		return new IMoraleAreaTip_SetValue
		{
			Type = Type,
			TidAreaNameText = TidAreaNameText,
			TidRecommendText = TidRecommendText,
			AreaType = AreaType,
			UiType = UiType,
			EdTidAreaNameText = EdTidAreaNameText,
			EdTidRecommendText = EdTidRecommendText
		};
	}
}
