using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelActivityActionSolarSchool : IVisualNovelActivityActionConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelActivityActionSolarSchool? FbInstance;

	protected new IVisualNovelActivityActionSolarSchool_SetValue? PocoInterface;

	public override EVisualNovelSubType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SolarSchoolActionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SolarSchoolActionId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SolarSchoolActionId;
		}
		set
		{
			GetOrCreatePoco().SolarSchoolActionId = value;
		}
	}

	private IVisualNovelActivityActionSolarSchool_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelActivityActionSolarSchool 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelActivityActionSolarSchool_SetValue());
	}

	public static IVisualNovelActivityActionSolarSchool Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelActivityActionSolarSchool? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelActivityActionSolarSchool
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelActivityActionSolarSchool CreateFromSetValue(IVisualNovelActivityActionSolarSchool_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelActivityActionSolarSchool
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelActivityActionSolarSchool_SetValue ToSetValue()
	{
		return new IVisualNovelActivityActionSolarSchool_SetValue
		{
			Type = Type,
			SolarSchoolActionId = SolarSchoolActionId
		};
	}
}
