using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenPresetInitData : ISubScreenInitData
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubScreenPresetInitData? FbInstance;

	protected new ISubScreenPresetInitData_SetValue? PocoInterface;

	public override ESubScreenInitDataType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubScreenInitDataType.Preset;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override string SubScreenKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SubScreenKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SubScreenKey;
		}
		set
		{
			GetOrCreatePoco().SubScreenKey = value;
		}
	}

	public virtual ESubScreenInitPreset AnchorType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AnchorType;
			}
			if (PocoInterface == null)
			{
				return ESubScreenInitPreset.Left;
			}
			return PocoInterface.AnchorType;
		}
		set
		{
			GetOrCreatePoco().AnchorType = value;
		}
	}

	private ISubScreenPresetInitData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISubScreenPresetInitData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenPresetInitData_SetValue());
	}

	public static ISubScreenPresetInitData Create(Aki.TDConfigMgr.Action.Fb.ISubScreenPresetInitData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenPresetInitData
		{
			FbInstance = instance
		};
	}

	public static ISubScreenPresetInitData CreateFromSetValue(ISubScreenPresetInitData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenPresetInitData
		{
			PocoInterface = value
		};
	}

	public new ISubScreenPresetInitData_SetValue ToSetValue()
	{
		return new ISubScreenPresetInitData_SetValue
		{
			Type = Type,
			SubScreenKey = SubScreenKey,
			AnchorType = AnchorType
		};
	}
}
