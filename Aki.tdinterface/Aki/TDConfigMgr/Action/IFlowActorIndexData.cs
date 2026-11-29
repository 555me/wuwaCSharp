using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowActorIndexData
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowActorIndexData? FbInstance;

	protected IFlowActorIndexData_SetValue? PocoInterface;

	private PosAndRot _OffsetCache;

	private bool _OffsetInited;

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	public virtual PosAndRot? Offset
	{
		get
		{
			if (_OffsetInited)
			{
				return _OffsetCache;
			}
			_OffsetInited = true;
			if (FbInstance != null)
			{
				_OffsetCache = PosAndRot.Create(FbInstance.Offset);
			}
			else
			{
				_OffsetCache = PocoInterface?.Offset;
			}
			return _OffsetCache;
		}
		set
		{
			GetOrCreatePoco().Offset = value;
			_OffsetInited = false;
		}
	}

	public virtual bool? IsUseFixedPosition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsUseFixedPosition;
			}
			return PocoInterface?.IsUseFixedPosition;
		}
		set
		{
			GetOrCreatePoco().IsUseFixedPosition = value;
		}
	}

	private IFlowActorIndexData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowActorIndexData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowActorIndexData_SetValue());
	}

	public static IFlowActorIndexData Create(Aki.TDConfigMgr.Action.Fb.IFlowActorIndexData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowActorIndexData
		{
			FbInstance = instance
		};
	}

	public static IFlowActorIndexData CreateFromSetValue(IFlowActorIndexData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowActorIndexData
		{
			PocoInterface = value
		};
	}

	public IFlowActorIndexData_SetValue ToSetValue()
	{
		return new IFlowActorIndexData_SetValue
		{
			Index = Index,
			Offset = Offset,
			IsUseFixedPosition = IsUseFixedPosition
		};
	}
}
