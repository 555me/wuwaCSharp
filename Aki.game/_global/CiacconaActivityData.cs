using Aki.Protocol;
using CSharpScript.Game.Module.CiacconaGal;

public class CiacconaActivityData : ActivityBaseData
{
	protected override bool GetExDataFinishShowState()
	{
		return CiacconaGalModel.Instance.HasAllRewardReceived();
	}

	protected override void PhraseEx(ActivityData data)
	{
		CiacconaGalModel.Instance.UpdateByServerActivityData(data, Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		bool flag = CiacconaGalModel.Instance.HasAnyEndingReward();
		bool flag2 = CiacconaGalModel.Instance.HasAnyProgressReward();
		bool flag3 = CiacconaGalModel.Instance.HasAnySubEndingReward();
		return flag | flag2 | flag3;
	}
}
