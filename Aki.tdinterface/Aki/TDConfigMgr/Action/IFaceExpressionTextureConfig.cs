using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceExpressionTextureConfig : IFaceExpressionConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IFaceExpressionTextureConfig? FbInstance;

	protected new IFaceExpressionTextureConfig_SetValue? PocoInterface;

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

	public virtual int FaceIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FaceIndex;
		}
		set
		{
			GetOrCreatePoco().FaceIndex = value;
		}
	}

	private IFaceExpressionTextureConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFaceExpressionTextureConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFaceExpressionTextureConfig_SetValue());
	}

	public static IFaceExpressionTextureConfig Create(Aki.TDConfigMgr.Action.Fb.IFaceExpressionTextureConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceExpressionTextureConfig
		{
			FbInstance = instance
		};
	}

	public static IFaceExpressionTextureConfig CreateFromSetValue(IFaceExpressionTextureConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceExpressionTextureConfig
		{
			PocoInterface = value
		};
	}

	public new IFaceExpressionTextureConfig_SetValue ToSetValue()
	{
		return new IFaceExpressionTextureConfig_SetValue
		{
			Type = Type,
			FaceIndex = FaceIndex
		};
	}
}
