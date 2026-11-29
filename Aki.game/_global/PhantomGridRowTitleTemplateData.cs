using System;

public class PhantomGridRowTitleTemplateData : MultiTemplateGridDataBase<int, PhantomGridRowTitleItem>
{
	public Action? ClickRecommendBtnCb;

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override PhantomGridRowTitleItem CreateProxy()
	{
		return new PhantomGridRowTitleItem
		{
			ClickRecommendBtnCb = () =>
			{
				ClickRecommendBtnCb?.Invoke();
			}
		};
	}
}
