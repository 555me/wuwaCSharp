using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceExpressionAnimSequenceConfig : IFaceExpressionConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IFaceExpressionAnimSequenceConfig? FbInstance;

	protected new IFaceExpressionAnimSequenceConfig_SetValue? PocoInterface;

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

	public virtual string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	private IFaceExpressionAnimSequenceConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFaceExpressionAnimSequenceConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFaceExpressionAnimSequenceConfig_SetValue());
	}

	public static IFaceExpressionAnimSequenceConfig Create(Aki.TDConfigMgr.Action.Fb.IFaceExpressionAnimSequenceConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceExpressionAnimSequenceConfig
		{
			FbInstance = instance
		};
	}

	public static IFaceExpressionAnimSequenceConfig CreateFromSetValue(IFaceExpressionAnimSequenceConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceExpressionAnimSequenceConfig
		{
			PocoInterface = value
		};
	}

	public new IFaceExpressionAnimSequenceConfig_SetValue ToSetValue()
	{
		return new IFaceExpressionAnimSequenceConfig_SetValue
		{
			Type = Type,
			Path = Path
		};
	}
}
