using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

internal class MotorcycleAlbumItemGrid : AutoAttachItem<IAlbumUiData>, IStaticVariableResetter
{
	private class EAlbumComponents
	{
		public const int TogAlbum = 0;

		public const int PanelLike = 1;

		public const int TxtAlbumName = 2;

		public const int TxtDiscNum = 3;

		public const int BtnPlay = 4;

		public const int PanelPlaying = 5;

		public const int TexMaskL = 6;

		public const int TexMaskR = 7;

		public const int TexIcon = 8;

		public const int PanelOffset = 9;

		public const int ItemNew = 10;

		public const int PanelPause = 11;

		public const int PnlTimeLimit = 12;

		public const int UITextActor = 13;
	}

	public Action<int>? OnSelectAlbumItem;

	public Action<MotorcycleAlbumItemGrid, int>? OnClickAlbumItem;

	public Action<MotorcycleAlbumItemGrid, int>? OnClickBtnPlay;

	private IAlbumUiData? AlbumData;

	protected Vector TmpVector = Vector.Create(0.0, 0.0, 0.0);

	protected Rotator TmpRotate = Rotator.Create(0f, 0f, 0f);

	public static UCurveFloat? RotateCurve;

	public static UCurveFloat? ScaleCurve;

	public static UCurveFloat? AlphaCurve;

	static MotorcycleAlbumItemGrid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RotateCurve = null;
		ScaleCurve = null;
		AlphaCurve = null;
	}

	public static void ResetStaticDefaultValue()
	{
		RotateCurve = null;
		ScaleCurve = null;
		AlphaCurve = null;
	}

	public MotorcycleAlbumItemGrid(AActor actor)
		: base(actor)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnExtendTogglePanelLike)),
			(4, new Action(OnClickPanelPlaying))
		};
	}

	public IAlbumUiData? GetAlbumData()
	{
		return AlbumData;
	}

	private void OnExtendTogglePanelLike(EToggleState state)
	{
		if (AlbumData != null)
		{
			OnClickAlbumItem?.Invoke(this, AlbumData.Id);
		}
	}

	private void OnClickPanelPlaying()
	{
		if (AlbumData != null)
		{
			OnClickBtnPlay?.Invoke(this, AlbumData.Id);
		}
	}

	private int GetAlbumUnlockMusicNum()
	{
		if (AlbumData == null)
		{
			return 0;
		}
		if (AlbumData.Id == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			return MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList().Count;
		}
		return AlbumData.UnlockMusicNum;
	}

	private void RefreshState()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (AlbumData == null)
		{
			return;
		}
		bool flag = GetAlbumUnlockMusicNum() > 0;
		bool flag2 = flag && MotorcycleMusicPlayerModel.Instance.GetCurPlayAlbum() == AlbumData.Id;
		bool isPause = MotorcycleMusicPlayerModel.Instance.GetIsPause();
		GetItem(5).SetUIActive(flag2 && !isPause);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(flag && !flag2 && SelectState);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag2 & isPause);
		}
		bool flag3 = MotorcycleMusicPlayerModel.Instance.IsTimeLimitAlbum(AlbumData.Id);
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(flag3);
		}
		if (flag3)
		{
			string albumTimeLimitRemainText = MotorcycleMusicPlayerModel.Instance.GetAlbumTimeLimitRemainText(AlbumData.Id);
			UUIText? text = GetText(13);
			if (text != null)
			{
				text.SetText(albumTimeLimitRemainText, true);
			}
		}
	}

	protected override void OnRefreshItem(IAlbumUiData? data)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		AlbumData = data;
		PhonographAlbum config = data.Config;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew(config.Title);
		}
		if (data.Id == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId())
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(MotorcycleMusicPlayerModel.Instance.GetFavoriteMusicList().Count.ToString(), true);
			}
		}
		else
		{
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				text3.SetText($"{data.UnlockMusicNum}/{data.AllMusicNum}", true);
			}
		}
		bool uIActive = MotorcycleMusicPlayerModel.Instance.CheckAlbumHasNewMusic(data.Id);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		SetTextureByPath(config.Cover, GetTexture(8));
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(data.Id == MotorcycleMusicPlayerConfig.Instance.GetFavoriteAlbumId());
		}
		GetExtendToggle(0).SetToggleStateForce((EToggleState)((data.IsSelected == true) ? 1 : 0), false, false, false);
		RefreshState();
	}

	public override void OnSelect()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
		if (AlbumData != null)
		{
			OnSelectAlbumItem?.Invoke(AlbumData.Id);
		}
	}

	protected override void OnUnSelect()
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	protected override void OnMoveItem()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		float currentMovePercentage = GetCurrentMovePercentage();
		float num = MathUtils.Instance.RangeClamp(Math.Abs(RootItem.GetAnchorOffsetX()), 276f, 552f, 0f, 117f);
		if (currentMovePercentage > 0.5f)
		{
			num = 0f - num;
		}
		float num2 = 0f;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetAnchorOffsetX(num);
		}
		float num3 = RootItem.GetAnchorOffsetX() + num;
		TmpRotate.Pitch = RotateCurve.GetFloatValue(num3);
		float floatValue = AlphaCurve.GetFloatValue(num3);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(floatValue);
		}
		num2 = ScaleCurve.GetFloatValue(num3);
		UUIItem? item2 = GetItem(9);
		FRotator val = TmpRotate.ToUeRotator();
		item2.SetUIRelativeRotation(ref val);
		TmpVector.Set((double)num2, (double)num2, (double)num2);
		GetItem(9).SetUIItemScale(TmpVector.ToUeVectorOld());
		if (num3 > 70f)
		{
			UUIItem? item3 = GetItem(6);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(6);
			if (item4 != null)
			{
				item4.SetAlpha(MathUtils.Instance.RangeClamp(num3, 70f, 170f, 0f, 1f));
			}
		}
		else
		{
			UUIItem? item5 = GetItem(6);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
		}
		if (num3 < -70f)
		{
			UUIItem? item6 = GetItem(7);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			UUIItem? item7 = GetItem(7);
			if (item7 != null)
			{
				item7.SetAlpha(MathUtils.Instance.RangeClamp(num3, -70f, -170f, 0f, 1f));
			}
		}
		else
		{
			UUIItem? item8 = GetItem(7);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
		}
	}
}
