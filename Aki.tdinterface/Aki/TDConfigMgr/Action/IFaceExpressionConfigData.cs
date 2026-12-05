using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceExpressionConfigData
{
	protected Aki.TDConfigMgr.Action.Fb.IFaceExpressionConfigData? FbInstance;

	protected IFaceExpressionConfigData_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual IFaceExpressionConfig FaceExpression
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpression;
			}
			return PocoInterface?.FaceExpression;
		}
		set
		{
			GetOrCreatePoco().FaceExpression = value;
		}
	}

	public virtual IFaceExpressionConfig? MaleVariant
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaleVariant;
			}
			return PocoInterface?.MaleVariant;
		}
		set
		{
			GetOrCreatePoco().MaleVariant = value;
		}
	}

	public virtual bool? CloseAutoBlink
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CloseAutoBlink;
			}
			return PocoInterface?.CloseAutoBlink;
		}
		set
		{
			GetOrCreatePoco().CloseAutoBlink = value;
		}
	}

	private IFaceExpressionConfigData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFaceExpressionConfigData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFaceExpressionConfigData_SetValue());
	}

	public static IFaceExpressionConfigData Create(Aki.TDConfigMgr.Action.Fb.IFaceExpressionConfigData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceExpressionConfigData
		{
			FbInstance = instance
		};
	}

	public static IFaceExpressionConfigData CreateFromSetValue(IFaceExpressionConfigData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFaceExpressionConfigData
		{
			PocoInterface = value
		};
	}

	public IFaceExpressionConfigData_SetValue ToSetValue()
	{
		return new IFaceExpressionConfigData_SetValue
		{
			Id = Id,
			FaceExpression = FaceExpression,
			MaleVariant = MaleVariant,
			CloseAutoBlink = CloseAutoBlink
		};
	}
}
