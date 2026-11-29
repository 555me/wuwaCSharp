using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEavesdropGamePlayConfig : ISpecialGamePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEavesdropGamePlayConfig Instance;

	public override ESpecialGamePlayConfigType Type => (ESpecialGamePlayConfigType)Instance.Type;

	public virtual int EavesdropEntityId => Instance.EavesdropEntityId;

	public virtual int HintRangeEntityId => Instance.HintRangeEntityId;

	public virtual int ListenableRangeEntityId => Instance.ListenableRangeEntityId;

	public virtual int TooCloseRangeEntityId => Instance.TooCloseRangeEntityId;

	public virtual int HintTag => Instance.HintTag;

	public virtual int ListenableTag => Instance.ListenableTag;

	public virtual int TooCloseTag => Instance.TooCloseTag;

	public virtual int ListenedTag => Instance.ListenedTag;

	public virtual int? EavesdroppingTag
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EavesdroppingTag;
		}
	}

	public virtual bool? BlockInteractOnListen
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BlockInteractOnListen;
		}
	}

	public static IEavesdropGamePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEavesdropGamePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEavesdropGamePlayConfig
		{
			Instance = instance.Value
		};
	}
}
