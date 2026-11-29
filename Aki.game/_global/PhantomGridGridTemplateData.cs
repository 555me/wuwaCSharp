using System;

public class PhantomGridGridTemplateData : MultiTemplateGridDataBase<PhantomInteractEditGridViewModel, PhantomGridItem>
{
	public Action<IPhantomInteractGridViewModel, int> OnClickCb;

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override PhantomGridItem CreateProxy()
	{
		return new PhantomGridItem
		{
			OnClickCb = (IPhantomInteractGridViewModel data, int gridIndex) =>
			{
				OnClickCb(data, gridIndex);
			}
		};
	}
}
