public class RegressGradeUiItem
{
	private ERegressGrade GradeInternal = ERegressGrade.Normal;

	public ERegressGrade Grade
	{
		get
		{
			return GradeInternal;
		}
		set
		{
			GradeInternal = value;
			Update();
		}
	}

	private void Update()
	{
		switch (Grade)
		{
		case ERegressGrade.Normal:
			OnSetToNormal();
			break;
		case ERegressGrade.Hyper:
			OnSetToHyper();
			break;
		}
	}

	protected virtual void OnSetToNormal()
	{
	}

	protected virtual void OnSetToHyper()
	{
	}

	public virtual void BindRedDot(ERedDotName dotName)
	{
	}
}
