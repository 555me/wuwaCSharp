using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightItemTypeTemplateData : MultiTemplateGridDataBase<MotorFightItemType, MotorFightItemTypeItem>
{
	public Func<int, Tuple<int, int>> GetUnlockNum = (int type) => new Tuple<int, int>(0, 0);

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override MotorFightItemTypeItem CreateProxy()
	{
		return new MotorFightItemTypeItem
		{
			GetUnlockNum = GetUnlockNum
		};
	}
}
