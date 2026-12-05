using System;
using CSharpScript.Game.Common.Event;

public abstract class Filter<T>
{
	protected virtual Func<T, bool> TargetCriteriaInternal { get; set; } = CriteriaDefine.AlwaysTrueCriteria;

	public abstract string DebugName { get; }

	public virtual EFilterType FilterType { get; set; } = EFilterType.Black;

	public Func<T, bool> Criteria
	{
		get
		{
			return TargetCriteriaInternal;
		}
		set
		{
			TargetCriteriaInternal = value;
			EventSystem.Instance.Emit(EEventName.FilterCriteriaChanged, (object)this);
		}
	}

	public virtual void Init()
	{
		FilterTypeHelper.TryCatchWrapper(OnInit, "[Filter] OnInit执行出错", GetType().Name);
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	public virtual void Cleanup()
	{
		FilterTypeHelper.TryCatchWrapper(OnCleanup, "[Filter] OnCleanup执行出错", GetType().Name);
	}

	protected virtual bool OnCleanup()
	{
		return true;
	}

	public bool ExecuteCriteria(T target)
	{
		try
		{
			return TargetCriteriaInternal(target);
		}
		catch (Exception ex)
		{
			if (ex != null)
			{
				Exception ex2 = ex;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("target", target);
				buffer[1] = ("error", ex2);
				instance.ErrorWithStack((ELogModule)254, (ELogAuthor)73, "业务层执行过滤器的判定标准的时候异常", ex2, (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				Log.Instance.Error((ELogModule)254, (ELogAuthor)73, "业务层执行过滤器的判定标准的时候异常, 并且捕获的不是Error", new ReadOnlySpan<(string, object)>(("target", (object)target)));
			}
		}
		return false;
	}
}
