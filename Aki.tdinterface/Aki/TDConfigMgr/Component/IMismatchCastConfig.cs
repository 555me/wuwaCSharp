using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMismatchCastConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMismatchCastConfig? FbInstance;

	protected IMismatchCastConfig_SetValue? PocoInterface;

	private List<IMismatchSequence>? _MismatchSequenceCache;

	private bool _MismatchSequenceInited;

	public virtual List<IMismatchSequence>? MismatchSequence
	{
		get
		{
			if (_MismatchSequenceInited)
			{
				return _MismatchSequenceCache;
			}
			_MismatchSequenceInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IMismatchSequence> mismatchSequence = FbInstance.MismatchSequence;
				if (mismatchSequence != null)
				{
					_MismatchSequenceCache = new List<IMismatchSequence>(mismatchSequence.Count);
					for (int i = 0; i < mismatchSequence.Count; i++)
					{
						_MismatchSequenceCache.Add(IMismatchSequence.Create(mismatchSequence[i]));
					}
				}
			}
			else
			{
				_MismatchSequenceCache = PocoInterface?.MismatchSequence;
			}
			return _MismatchSequenceCache;
		}
		set
		{
			GetOrCreatePoco().MismatchSequence = value;
			_MismatchSequenceInited = false;
		}
	}

	private IMismatchCastConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMismatchCastConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMismatchCastConfig_SetValue());
	}

	public static IMismatchCastConfig Create(Aki.TDConfigMgr.Component.Fb.IMismatchCastConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMismatchCastConfig
		{
			FbInstance = instance
		};
	}

	public static IMismatchCastConfig CreateFromSetValue(IMismatchCastConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMismatchCastConfig
		{
			PocoInterface = value
		};
	}

	public IMismatchCastConfig_SetValue ToSetValue()
	{
		return new IMismatchCastConfig_SetValue
		{
			MismatchSequence = MismatchSequence
		};
	}
}
