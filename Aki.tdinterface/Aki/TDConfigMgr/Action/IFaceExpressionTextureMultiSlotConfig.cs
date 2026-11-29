using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceExpressionTextureMultiSlotConfig : IFaceExpressionConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IFaceExpressionTextureMultiSlotConfig? FbInstance;

	protected new IFaceExpressionTextureMultiSlotConfig_SetValue? PocoInterface;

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

	public virtual int SlotIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SlotIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SlotIndex;
		}
		set
		{
			GetOrCreatePoco().SlotIndex = value;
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

	private IFaceExpressionTextureMultiSlotConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFaceExpressionTextureMultiSlotConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFaceExpressionTextureMultiSlotConfig_SetValue());
	}

	public static IFaceExpressionTextureMultiSlotConfig Create(Aki.TDConfigMgr.Action.Fb.IFaceExpressionTextureMultiSlotConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceExpressionTextureMultiSlotConfig
		{
			FbInstance = instance
		};
	}

	public static IFaceExpressionTextureMultiSlotConfig CreateFromSetValue(IFaceExpressionTextureMultiSlotConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceExpressionTextureMultiSlotConfig
		{
			PocoInterface = value
		};
	}

	public new IFaceExpressionTextureMultiSlotConfig_SetValue ToSetValue()
	{
		return new IFaceExpressionTextureMultiSlotConfig_SetValue
		{
			Type = Type,
			SlotIndex = SlotIndex,
			FaceIndex = FaceIndex
		};
	}
}
