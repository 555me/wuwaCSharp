using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightGridTemplateData : MultiTemplateGridDataBase<MotorFightItemData, MotorFightGridItem>
{
	public Func<int, bool> IsSelected = (int id) => false;

	public Action<MotorFightItemData, int> OnClickCb;

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override MotorFightGridItem CreateProxy()
	{
		MotorFightGridItem proxy = new MotorFightGridItem();
		proxy.OnClickCb = (MotorFightItemData data) =>
		{
			OnClickCb(data, proxy.GridIndex);
		};
		proxy.IsSelected = IsSelected;
		return proxy;
	}
}
