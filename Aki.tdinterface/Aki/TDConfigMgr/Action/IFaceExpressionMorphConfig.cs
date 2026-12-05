using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceExpressionMorphConfig : IFaceExpressionConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IFaceExpressionMorphConfig? FbInstance;

	protected new IFaceExpressionMorphConfig_SetValue? PocoInterface;

	public override EFaceExpressionConfigType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFaceExpressionConfigType.Morph;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string MorphData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MorphData;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.MorphData;
		}
		set
		{
			GetOrCreatePoco().MorphData = value;
		}
	}

	private IFaceExpressionMorphConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFaceExpressionMorphConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFaceExpressionMorphConfig_SetValue());
	}

	public static IFaceExpressionMorphConfig Create(Aki.TDConfigMgr.Action.Fb.IFaceExpressionMorphConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceExpressionMorphConfig
		{
			FbInstance = instance
		};
	}

	public static IFaceExpressionMorphConfig CreateFromSetValue(IFaceExpressionMorphConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceExpressionMorphConfig
		{
			PocoInterface = value
		};
	}

	public new IFaceExpressionMorphConfig_SetValue ToSetValue()
	{
		return new IFaceExpressionMorphConfig_SetValue
		{
			Type = Type,
			MorphData = MorphData
		};
	}
}
