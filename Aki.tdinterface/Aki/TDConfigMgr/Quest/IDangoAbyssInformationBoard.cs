using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDangoAbyssInformationBoard : IInformationBoardType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDangoAbyssInformationBoard? FbInstance;

	protected new IDangoAbyssInformationBoard_SetValue? PocoInterface;

	public override EInformationBoardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInformationBoardType.DangoAbyss;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDangoAbyssInformationBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDangoAbyssInformationBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDangoAbyssInformationBoard_SetValue());
	}

	public static IDangoAbyssInformationBoard Create(Aki.TDConfigMgr.Quest.Fb.IDangoAbyssInformationBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDangoAbyssInformationBoard
		{
			FbInstance = instance
		};
	}

	public static IDangoAbyssInformationBoard CreateFromSetValue(IDangoAbyssInformationBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDangoAbyssInformationBoard
		{
			PocoInterface = value
		};
	}

	public new IDangoAbyssInformationBoard_SetValue ToSetValue()
	{
		return new IDangoAbyssInformationBoard_SetValue
		{
			Type = Type
		};
	}
}
