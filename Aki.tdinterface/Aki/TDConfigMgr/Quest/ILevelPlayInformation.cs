using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ILevelPlayInformation
{
	protected Aki.TDConfigMgr.Quest.Fb.ILevelPlayInformation? FbInstance;

	protected ILevelPlayInformation_SetValue? PocoInterface;

	private List<IInformationSubTitle> _SubTitlesCache;

	private bool _SubTitlesInited;

	public virtual string TidMainTitle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidMainTitle;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidMainTitle;
		}
		set
		{
			GetOrCreatePoco().TidMainTitle = value;
		}
	}

	public virtual List<IInformationSubTitle> SubTitles
	{
		get
		{
			if (_SubTitlesInited)
			{
				return _SubTitlesCache;
			}
			_SubTitlesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IInformationSubTitle> subTitles = FbInstance.SubTitles;
				if (subTitles != null)
				{
					_SubTitlesCache = new List<IInformationSubTitle>(subTitles.Count);
					for (int i = 0; i < subTitles.Count; i++)
					{
						_SubTitlesCache.Add(IInformationSubTitle.Create(subTitles[i]));
					}
				}
			}
			else
			{
				_SubTitlesCache = PocoInterface?.SubTitles;
			}
			return _SubTitlesCache;
		}
		set
		{
			GetOrCreatePoco().SubTitles = value;
			_SubTitlesInited = false;
		}
	}

	public virtual string? EdTidMainTitle
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidMainTitle;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidMainTitle = value;
		}
	}

	private ILevelPlayInformation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPlayInformation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPlayInformation_SetValue());
	}

	public static ILevelPlayInformation Create(Aki.TDConfigMgr.Quest.Fb.ILevelPlayInformation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPlayInformation
		{
			FbInstance = instance
		};
	}

	public static ILevelPlayInformation CreateFromSetValue(ILevelPlayInformation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPlayInformation
		{
			PocoInterface = value
		};
	}

	public ILevelPlayInformation_SetValue ToSetValue()
	{
		return new ILevelPlayInformation_SetValue
		{
			TidMainTitle = TidMainTitle,
			SubTitles = SubTitles,
			EdTidMainTitle = EdTidMainTitle
		};
	}
}
