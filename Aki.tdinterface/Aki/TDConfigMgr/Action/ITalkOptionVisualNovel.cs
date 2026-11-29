using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionVisualNovel : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionVisualNovel? FbInstance;

	protected new ITalkOptionVisualNovel_SetValue? PocoInterface;

	private ITalkOptionVisualNovelDoubleConfirm _DoubleConfirmCache;

	private bool _DoubleConfirmInited;

	public override ETalkOptionParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? PlotOptionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlotOptionId;
			}
			return PocoInterface?.PlotOptionId;
		}
		set
		{
			GetOrCreatePoco().PlotOptionId = value;
		}
	}

	public virtual List<IVisualNovelPerformanceBase>? OptionPerformances
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OptionPerformances;
			}
			return PocoInterface?.OptionPerformances;
		}
		set
		{
			GetOrCreatePoco().OptionPerformances = value;
		}
	}

	public virtual ITalkOptionVisualNovelDoubleConfirm? DoubleConfirm
	{
		get
		{
			if (_DoubleConfirmInited)
			{
				return _DoubleConfirmCache;
			}
			_DoubleConfirmInited = true;
			if (FbInstance != null)
			{
				_DoubleConfirmCache = ITalkOptionVisualNovelDoubleConfirm.Create(FbInstance.DoubleConfirm);
			}
			else
			{
				_DoubleConfirmCache = PocoInterface?.DoubleConfirm;
			}
			return _DoubleConfirmCache;
		}
		set
		{
			GetOrCreatePoco().DoubleConfirm = value;
			_DoubleConfirmInited = false;
		}
	}

	private ITalkOptionVisualNovel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionVisualNovel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionVisualNovel_SetValue());
	}

	public static ITalkOptionVisualNovel Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionVisualNovel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionVisualNovel
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionVisualNovel CreateFromSetValue(ITalkOptionVisualNovel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionVisualNovel
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionVisualNovel_SetValue ToSetValue()
	{
		return new ITalkOptionVisualNovel_SetValue
		{
			Type = Type,
			PlotOptionId = PlotOptionId,
			OptionPerformances = OptionPerformances,
			DoubleConfirm = DoubleConfirm
		};
	}
}
