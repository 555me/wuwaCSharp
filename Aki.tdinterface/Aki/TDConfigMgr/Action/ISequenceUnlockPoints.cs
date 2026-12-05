using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISequenceUnlockPoints : IInteractPointConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISequenceUnlockPoints? FbInstance;

	protected new ISequenceUnlockPoints_SetValue? PocoInterface;

	private List<ISequenceInteractStage> _StagesCache;

	private bool _StagesInited;

	public override EInteractUnlockType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractUnlockType.Sequence;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISequenceInteractStage> Stages
	{
		get
		{
			if (_StagesInited)
			{
				return _StagesCache;
			}
			_StagesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISequenceInteractStage> stages = FbInstance.Stages;
				if (stages != null)
				{
					_StagesCache = new List<ISequenceInteractStage>(stages.Count);
					for (int i = 0; i < stages.Count; i++)
					{
						_StagesCache.Add(ISequenceInteractStage.Create(stages[i]));
					}
				}
			}
			else
			{
				_StagesCache = PocoInterface?.Stages;
			}
			return _StagesCache;
		}
		set
		{
			GetOrCreatePoco().Stages = value;
			_StagesInited = false;
		}
	}

	private ISequenceUnlockPoints_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISequenceUnlockPoints 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISequenceUnlockPoints_SetValue());
	}

	public static ISequenceUnlockPoints Create(Aki.TDConfigMgr.Action.Fb.ISequenceUnlockPoints? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISequenceUnlockPoints
		{
			FbInstance = instance
		};
	}

	public static ISequenceUnlockPoints CreateFromSetValue(ISequenceUnlockPoints_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISequenceUnlockPoints
		{
			PocoInterface = value
		};
	}

	public new ISequenceUnlockPoints_SetValue ToSetValue()
	{
		return new ISequenceUnlockPoints_SetValue
		{
			Type = Type,
			Stages = Stages
		};
	}
}
