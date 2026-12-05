using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoFilterItem : UiPanelBase
{
	private enum EChildType
	{
		Toggle,
		TextName,
		TextureIcon,
		TextFilterStrengthNum,
		ValueSlider,
		SpriteHandle,
		RedPoint,
		SpriteSelected,
		PanelFilterStrength,
		SpriteArrow
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayDisappearSequenceAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoFilterItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoFilterItem CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				if (CS_0024_003C_003E8__locals7.FilterItemLevelSequencePlayer != null)
				{
					UniTask val2 = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals7.FilterItemLevelSequencePlayer.PlaySequenceAsync("SwitchOut", new CustomPromise<bool>()), (Action)(() =>
					{
						CS_0024_003C_003E8__locals7.SetActive(CS_0024_003C_003E8__locals7.IsVisible);
						if (CS_0024_003C_003E8__locals7.IsVisible)
						{
							bool bSelected = !CS_0024_003C_003E8__locals7.IsUnSelected();
							CS_0024_003C_003E8__locals7.SetSelected(bSelected);
						}
					}));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDisappearSequenceAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				goto end_IL_000e;
				IL_009f:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int PhotoFilterId;

	private LevelSequencePlayer? FilterItemLevelSequencePlayer;

	private Action<PhotoFilterItem, bool>? OnSelected;

	private Action<PhotoFilterItem>? ScrollToSelectedItem;

	private Nullable PhotoFilterConfig;

	private bool IsVisible;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUISliderComponent)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClicked)) };
	}

	protected override void OnStart()
	{
		UUISliderComponent? slider = GetSlider(4);
		if (slider != null)
		{
			slider.OnValueChangeCb.Bind((Action<float>)OnValueChanged);
		}
		FilterItemLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		GetExtendToggle(0).OnPointEnterCallBack.Bind((Action<EToggleState>)PointEnterCallBack);
	}

	protected override void OnBeforeDestroy()
	{
		UUISliderComponent? slider = GetSlider(4);
		if (slider != null)
		{
			((FScriptDelegate)slider.OnValueChangeCb).Unbind();
		}
		FilterItemLevelSequencePlayer = null;
	}

	protected override void OnBeforeShow()
	{
		bool bSelected = !IsUnSelected();
		SetSelected(bSelected);
	}

	public void Refresh(int photoFilterId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (photoFilterId == 0)
		{
			return;
		}
		PhotoFilterId = photoFilterId;
		PhotoFilterConfig = PhotographConfig.Instance.GetPhotoFilterConfigById(photoFilterId);
		if (PhotoFilterConfig.HasValue)
		{
			PhotoFilter value = PhotoFilterConfig.Value;
			string name = value.Name;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
			value = PhotoFilterConfig.Value;
			string icon = value.Icon;
			SetTextureByPath(icon, GetTexture(2));
			UUISliderComponent? slider = GetSlider(4);
			if (slider != null)
			{
				slider.SetMinValue(0f, false, false);
			}
			if (slider != null)
			{
				slider.SetMaxValue(1f, false, false);
			}
			float filterStrengthByFilterId = PhotographModel.Instance.GetFilterStrengthByFilterId(PhotoFilterId);
			if (slider != null)
			{
				slider.SetValue(filterStrengthByFilterId, false);
			}
			int num = (int)Math.Floor(filterStrengthByFilterId * 100f);
			GetText(3).SetText(num.ToString(), true);
		}
	}

	private bool IsUnSelected()
	{
		return PhotographModel.Instance.GetPhotographFilter() != PhotoFilterId;
	}

	private void OnValueChanged(float value)
	{
		PhotographController.Instance.SetSingleFilterStrength(PhotoFilterId, value);
		int num = (int)Math.Floor(value * 100f);
		GetText(3).SetText(num.ToString(), true);
	}

	public void BindOnSelected(Action<PhotoFilterItem, bool> onSelected)
	{
		OnSelected = onSelected;
	}

	public void SetSelected(bool bSelected, bool bFireEvent = false)
	{
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(bSelected);
		}
		SetFilterStrengthVisible(bSelected, needAnim: false);
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, bFireEvent, false, false);
			PhotographModel.Instance.SetPhotographFilter(PhotoFilterId);
			PhotographController.Instance.InitPostProcessVolBlendWeight(PhotoFilterId);
		}
		else
		{
			extendToggle.SetToggleStateForce((EToggleState)0, bFireEvent, false, false);
		}
	}

	private void OnClicked(EToggleState state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (PhotographModel.Instance.GetPhotographFilter() == PhotoFilterId)
		{
			bool bShow = (int)state == 1;
			SetFilterStrengthVisible(bShow);
		}
		else if (OnSelected != null)
		{
			OnSelected(this, arg2: true);
		}
	}

	public void SetFilterStrengthVisible(bool bShow, bool needAnim = true)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		UUIItem panelFilterStrength = GetItem(8);
		if (PhotoFilterId == 1)
		{
			UUISprite? sprite = GetSprite(9);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUIItem val = panelFilterStrength;
			if (val != null)
			{
				val.SetUIActive(false);
			}
			return;
		}
		if (!needAnim)
		{
			UUIItem val2 = panelFilterStrength;
			if (val2 != null)
			{
				val2.SetUIActive(bShow);
			}
			return;
		}
		if (bShow)
		{
			UUIItem val3 = panelFilterStrength;
			if (val3 != null)
			{
				val3.SetUIActive(true);
			}
			if (ScrollToSelectedItem != null)
			{
				ScrollToSelectedItem(this);
			}
			FilterItemLevelSequencePlayer?.PlayLevelSequenceByName("Unfold");
			return;
		}
		LevelSequencePlayer? filterItemLevelSequencePlayer = FilterItemLevelSequencePlayer;
		if (filterItemLevelSequencePlayer == null)
		{
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(filterItemLevelSequencePlayer.PlaySequenceAsync("Collapse", new CustomPromise<bool>()), (Action)(() =>
		{
			UUIItem val4 = panelFilterStrength;
			if (val4 != null)
			{
				val4.SetUIActive(false);
			}
		})));
	}

	public void ShowFilterItem()
	{
		IsVisible = true;
		SetActive(visibility: true);
	}

	public int GetPhotoFilterId()
	{
		return PhotoFilterId;
	}

	public void PlayDisappearSequence(bool isByClickToggle)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IsVisible = false;
		if (isByClickToggle)
		{
			UniTaskExtensions.Forget(PlayDisappearSequenceAsync());
		}
		else
		{
			SetActive(visibility: false);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayDisappearSequenceAsync_003Ed__21))]
	public UniTask PlayDisappearSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDisappearSequenceAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDisappearSequenceAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BindScrollToSelectedItem(Action<PhotoFilterItem> scrollToSelectedItem)
	{
		ScrollToSelectedItem = scrollToSelectedItem;
	}

	private void PointEnterCallBack(EToggleState _)
	{
		if (!IsUnSelected() && Info.Instance.IsInGamepad() && ScrollToSelectedItem != null)
		{
			ScrollToSelectedItem(this);
		}
	}
}
