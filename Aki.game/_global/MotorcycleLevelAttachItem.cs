using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class MotorcycleLevelAttachItem : AutoAttachItem<IMotorLevelAttachData>
{
	private class EMotorLevelAttachItemComponent
	{
		public const int TogLevel = 0;

		public const int ArtLevel = 1;

		public const int SprProgress = 2;

		public const int CurLevelItem = 3;

		public const int PassLevelItem = 4;

		public const int ArrowItem = 5;

		public const int ScaleItem = 6;
	}

	public Action<MotorcycleLevelAttachItem>? OnClickAttachItem;

	public Action<MotorcycleLevelAttachItem>? OnSelectAttachItem;

	public Func<IMotorLevelAttachData, bool>? CheckToggleCanClick;

	public Func<bool>? GetSelectAnimEnable;

	private IMotorLevelAttachData? Data;

	private LevelSequencePlayer? SeqPlayer;

	private bool CurrentSelectState;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickAttachItem?.Invoke(this);
	}

	private bool CheckCanClick()
	{
		if (Data == null)
		{
			return false;
		}
		if (CheckToggleCanClick != null)
		{
			return CheckToggleCanClick(Data);
		}
		return true;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CheckCanClick);
	}

	protected override void OnRefreshItem(IMotorLevelAttachData? data)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			Data = data;
			TryInitLevelSequencePlayer();
			int curLevel = MotorcycleDevelopModel.Instance.GetCurLevel();
			int curExp = MotorcycleDevelopModel.Instance.GetCurExp();
			int count = MotorConfig.Instance.GetAllMotorLevelList().Count;
			bool flag = curLevel == count;
			bool flag2 = data.Level == curLevel;
			bool flag3 = data.Level < curLevel;
			bool flag4 = flag | flag3;
			float num = 0f;
			UUIArtText? artText = GetArtText(1);
			artText.SetText(data.Level.ToString());
			((UUIItem)artText).SetColor(flag4 ? FColor.FromHex("9E8257") : FColor.FromHex("E1DACE"));
			GetItem(5).SetUIActive(flag2);
			GetItem(3).SetUIActive(!flag4);
			GetItem(4).SetUIActive(flag4);
			double num2 = 0.12;
			double num3 = 0.88;
			double num4 = num3 - num2;
			if (!flag2 || flag)
			{
				num = (flag4 ? ((float)num3) : ((float)num2));
			}
			else
			{
				num = (float)(num2 + (double)((float)curExp / (float)data.Exp) * num4);
			}
			((UUIItem)GetSprite(2)).SetUIActive(flag2);
			GetSprite(2).SetFillAmount(num);
		}
	}

	public override void OnSelect()
	{
		if (GetSelectAnimEnable == null || GetSelectAnimEnable())
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
			SeqPlayer?.StopCurrentSequence();
			SeqPlayer?.PlaySequencePurely("Select");
		}
		CurrentSelectState = true;
		OnSelectAttachItem?.Invoke(this);
	}

	public void PlaySelectTween()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		SeqPlayer?.StopCurrentSequence();
		SeqPlayer?.PlaySequencePurely("Select");
	}

	protected override void OnUnSelect()
	{
		if (CurrentSelectState)
		{
			SeqPlayer?.StopCurrentSequence();
			SeqPlayer?.PlaySequencePurely("Unselect");
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentSelectState = false;
	}

	protected override void OnMoveItem()
	{
		if (CurrentSelectState)
		{
			SeqPlayer?.StopCurrentSequence();
			SeqPlayer?.PlaySequencePurely("Unselect");
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentSelectState = false;
	}

	private void TryInitLevelSequencePlayer()
	{
		if (SeqPlayer == null)
		{
			SeqPlayer = new LevelSequencePlayer(RootItem);
			SeqPlayer?.StopCurrentSequence();
			SeqPlayer?.PlaySequencePurely("Unselect", blockClick: true);
		}
	}

	public MotorcycleLevelAttachItem()
		: base((AActor?)null)
	{
	}
}
