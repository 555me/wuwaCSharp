using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFanInteractByFKey : IFanInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFanInteractByFKey? FbInstance;

	protected new IFanInteractByFKey_SetValue? PocoInterface;

	public override EFanInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFanInteractType.Hit;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string TidInteractOptionText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidInteractOptionText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidInteractOptionText;
		}
		set
		{
			GetOrCreatePoco().TidInteractOptionText = value;
		}
	}

	public virtual string? EdTidInteractOptionText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidInteractOptionText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidInteractOptionText = value;
		}
	}

	private IFanInteractByFKey_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFanInteractByFKey 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFanInteractByFKey_SetValue());
	}

	public static IFanInteractByFKey Create(Aki.TDConfigMgr.Component.Fb.IFanInteractByFKey? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFanInteractByFKey
		{
			FbInstance = instance
		};
	}

	public static IFanInteractByFKey CreateFromSetValue(IFanInteractByFKey_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFanInteractByFKey
		{
			PocoInterface = value
		};
	}

	public new IFanInteractByFKey_SetValue ToSetValue()
	{
		return new IFanInteractByFKey_SetValue
		{
			Type = Type,
			TidInteractOptionText = TidInteractOptionText,
			EdTidInteractOptionText = EdTidInteractOptionText
		};
	}
}
