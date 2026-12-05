using System;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

public class RedDotBattleViewGachaButton : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		bool flag = GachaModel.Instance.CheckNewGachaPool();
		bool flag2 = CheckNeedShowWeaponSelectRedDot();
		bool flag3 = CheckGachaAccumulateRedDot();
		return flag | flag2 | flag3;
	}

	private bool CheckNeedShowWeaponSelectRedDot()
	{
		ProtoGachaInfo[] gachaInfoArray = GachaModel.Instance.GachaInfoArray;
		if (gachaInfoArray == null)
		{
			return false;
		}
		ProtoGachaInfo[] array = gachaInfoArray;
		foreach (ProtoGachaInfo protoGachaInfo in array)
		{
			ProtoGachaPoolInfo? firstValidPool = protoGachaInfo.GetFirstValidPool();
			if (firstValidPool != null && firstValidPool.UiType == 5)
			{
				bool flag = protoGachaInfo.UsePoolId == 0;
				bool player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.FirstOpenCommonWeaponSelect, defaultValue: false);
				if (flag && !player)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckGachaAccumulateRedDot()
	{
		ProtoGachaInfo[] gachaInfoArray = GachaModel.Instance.GachaInfoArray;
		if (gachaInfoArray == null)
		{
			return false;
		}
		ProtoGachaInfo[] array = gachaInfoArray;
		foreach (ProtoGachaInfo protoGachaInfo in array)
		{
			if (protoGachaInfo.GachaAccumulateId > 0)
			{
				GachaAccumulateData accumulateData = GachaAccumulateModel.Instance.GetAccumulateData(protoGachaInfo.GachaAccumulateId);
				if (accumulateData != null && accumulateData.GetUnTakeRewardNum() > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnOpenGachaChanged, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnOpenCommonWeaponSelect, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.GachaAccumulateRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnOpenGachaChanged, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnOpenCommonWeaponSelect, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.GachaAccumulateRedDot, (Action)EventCheck);
	}
}
