using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOptionLockTip
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOptionLockTip Instance;

	public virtual string? TidAppendText => Instance.TidAppendText;

	public virtual string? TidHintText => Instance.TidHintText;

	public virtual int? AppendTextId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.AppendTextId;
		}
	}

	public virtual int? HintTextId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.HintTextId;
		}
	}

	public virtual string? EdTidAppendText => null;

	public virtual string? EdTidHintText => null;

	public static IOptionLockTip Create(Aki.UniverseEditor.Interface.Fbs.Action.IOptionLockTip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOptionLockTip
		{
			Instance = instance.Value
		};
	}
}
