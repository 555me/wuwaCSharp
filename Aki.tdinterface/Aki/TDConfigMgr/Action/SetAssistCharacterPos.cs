using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetAssistCharacterPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetAssistCharacterPos? FbInstance;

	protected SetAssistCharacterPos_SetValue? PocoInterface;

	private PosA _PosCache;

	private bool _PosInited;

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

	public virtual PosA Pos
	{
		get
		{
			if (_PosInited)
			{
				return _PosCache;
			}
			_PosInited = true;
			if (FbInstance != null)
			{
				_PosCache = PosA.Create(FbInstance.Pos);
			}
			else
			{
				_PosCache = PocoInterface?.Pos;
			}
			return _PosCache;
		}
		set
		{
			GetOrCreatePoco().Pos = value;
			_PosInited = false;
		}
	}

	private SetAssistCharacterPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetAssistCharacterPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetAssistCharacterPos_SetValue());
	}

	public static SetAssistCharacterPos Create(Aki.TDConfigMgr.Action.Fb.SetAssistCharacterPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetAssistCharacterPos
		{
			FbInstance = instance
		};
	}

	public static SetAssistCharacterPos CreateFromSetValue(SetAssistCharacterPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetAssistCharacterPos
		{
			PocoInterface = value
		};
	}

	public SetAssistCharacterPos_SetValue ToSetValue()
	{
		return new SetAssistCharacterPos_SetValue
		{
			Id = Id,
			Pos = Pos
		};
	}
}
