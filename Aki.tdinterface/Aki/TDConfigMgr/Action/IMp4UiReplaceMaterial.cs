using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMp4UiReplaceMaterial : IProgramSpecialConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IMp4UiReplaceMaterial? FbInstance;

	protected new IMp4UiReplaceMaterial_SetValue? PocoInterface;

	public override EPlayMovieProgramSpecialConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Mp4UiReplaceMaterial
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mp4UiReplaceMaterial;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mp4UiReplaceMaterial;
		}
		set
		{
			GetOrCreatePoco().Mp4UiReplaceMaterial = value;
		}
	}

	private IMp4UiReplaceMaterial_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMp4UiReplaceMaterial 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMp4UiReplaceMaterial_SetValue());
	}

	public static IMp4UiReplaceMaterial Create(Aki.TDConfigMgr.Action.Fb.IMp4UiReplaceMaterial? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMp4UiReplaceMaterial
		{
			FbInstance = instance
		};
	}

	public static IMp4UiReplaceMaterial CreateFromSetValue(IMp4UiReplaceMaterial_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMp4UiReplaceMaterial
		{
			PocoInterface = value
		};
	}

	public new IMp4UiReplaceMaterial_SetValue ToSetValue()
	{
		return new IMp4UiReplaceMaterial_SetValue
		{
			Type = Type,
			Mp4UiReplaceMaterial = Mp4UiReplaceMaterial
		};
	}
}
