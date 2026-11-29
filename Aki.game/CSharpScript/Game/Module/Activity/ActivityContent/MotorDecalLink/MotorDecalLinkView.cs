using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorDecalLinkView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorDecalLinkView CS_0024_003C_003E8__locals14 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
				}
				int? num2 = ((CS_0024_003C_003E8__locals14.ActivityBaseData != null) ? new int?(CS_0024_003C_003E8__locals14.ActivityBaseData.Id) : ((int?)null));
				if (num2.HasValue)
				{
					List<UniTask> list = new List<UniTask> { MotorDecalLinkController.Instance.RequestRandomMotorIpAndRefreshView(num2.Value) };
					CS_0024_003C_003E8__locals14.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					CS_0024_003C_003E8__locals14.CommonInfoPanel.SetData(CS_0024_003C_003E8__locals14.ActivityBaseData);
					CS_0024_003C_003E8__locals14.CommonInfoPanel.SetClickFunc((ActivityBaseData? _) =>
					{
						CS_0024_003C_003E8__locals14.GotoRewardView();
					});
					list.Add(CS_0024_003C_003E8__locals14.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals14.GetItem(0)).GetOwner()));
					UUIHorizontalLayout horizontalLayout = CS_0024_003C_003E8__locals14.GetHorizontalLayout(9);
					if (horizontalLayout != null)
					{
						CS_0024_003C_003E8__locals14.DotLayout = new GenericLayout<MotorDecalLinkViewDotItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new MotorDecalLinkViewDotItem());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0146;
				}
				goto end_IL_000e;
				IL_0146:
				val.GetResult();
				CS_0024_003C_003E8__locals14.CommonInfoPanel.SetBtnText("MotorLinkage_ProceedBtn_Text");
				CS_0024_003C_003E8__locals14.StickerRootSeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals14.GetItem(12));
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

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private GenericLayout<MotorDecalLinkViewDotItem, bool>? DotLayout;

	private MotorDecalLinkMainViewModel? ViewModel;

	private List<bool> DotDataList = new List<bool>();

	private int RightDecalIndex;

	private int? CurrentIpId;

	private LevelSequencePlayer? StickerRootSeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, (Action)(() =>
			{
				OnClickMoveBtn(-1);
			})),
			(8, (Action)(() =>
			{
				OnClickMoveBtn(1);
			})),
			(1, (Action)(() =>
			{
				ShowStickerItemTips(0);
			})),
			(11, (Action)(() =>
			{
				ShowStickerItemTips(RightDecalIndex);
			}))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (ActivityBaseData is MotorDecalLinkData motorDecalLinkData)
		{
			MotorDecalLinkController.Instance.OnFirstRead(motorDecalLinkData.Id);
			OnRefreshView();
		}
	}

	protected override void OnRefreshView()
	{
		if (ActivityBaseData is MotorDecalLinkData { MainViewModel: not null } motorDecalLinkData)
		{
			ViewModel = motorDecalLinkData.MainViewModel;
			Refresh(motorDecalLinkData.MainViewModel);
		}
	}

	private void Refresh(MotorDecalLinkMainViewModel viewModel)
	{
		RefreshDotItem(viewModel);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(viewModel.ProgressText, true);
		}
		MotorDecalLinkIpViewModel currentIpViewModel = viewModel.GetCurrentIpViewModel();
		if (currentIpViewModel != null)
		{
			bool num = !CurrentIpId.HasValue || CurrentIpId != currentIpViewModel.IpId;
			CurrentIpId = currentIpViewModel.IpId;
			CommonInfoPanel?.SetFunctionRedDotVisible(viewModel.HasRewardCanReceive);
			RefreshDecal(currentIpViewModel);
			UUITexture texture = GetTexture(6);
			string nameLogoPath = currentIpViewModel.GetNameLogoPath();
			SetTextureByPath(nameLogoPath, texture);
			MotorDecalLinkUtil.Debug("LinkView Logo", ("nameLogoPath", (object)nameLogoPath));
			SetTextureByPath(uiTexture: GetTexture(5), path: currentIpViewModel.MainPicturePath);
			MotorDecalLinkUtil.Debug("LinkView MainPicture", ("mainPicturePath", (object)currentIpViewModel.MainPicturePath));
			if (num)
			{
				StickerRootSeqPlayer?.PlayLevelSequenceByName("Sle");
			}
		}
	}

	private void RefreshDecal(MotorDecalLinkIpViewModel ip)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		List<string> decalTexturePaths = ip.DecalTexturePaths;
		bool flag = decalTexturePaths.Count >= 2;
		string path = (flag ? decalTexturePaths[0] : "");
		string path2;
		if (flag)
		{
			path2 = decalTexturePaths[1];
		}
		else
		{
			path2 = ((decalTexturePaths.Count > 0) ? decalTexturePaths[0] : "");
		}
		RightDecalIndex = (flag ? 1 : 0);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(path, GetTexture(2));
		}
		SetTextureByPath(path2, GetTexture(3));
	}

	private void RefreshDotItem(MotorDecalLinkMainViewModel viewModel)
	{
		if (DotLayout == null)
		{
			return;
		}
		int count = viewModel.IpList.Count;
		if (DotDataList.Count != count)
		{
			DotDataList.Clear();
			for (int i = 0; i < count; i++)
			{
				DotDataList.Add(item: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			DotDataList[j] = j == viewModel.CurrentIpIndex;
		}
		DotLayout.RefreshByData(DotDataList);
	}

	private void GotoRewardView()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			MotorDecalLinkUtil.Debug("GotoRewardView", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.OpenView(EUiViewName.MotorDecalLinkRewardView, ViewModel);
		});
	}

	private void OnClickMoveBtn(int delta)
	{
		if (ViewModel != null)
		{
			ViewModel.MoveSelectIpIndex(delta);
			OnRefreshView();
		}
	}

	private void ShowStickerItemTips(int index)
	{
		MotorDecalLinkIpViewModel motorDecalLinkIpViewModel = ViewModel?.GetCurrentIpViewModel();
		if (motorDecalLinkIpViewModel != null && index >= 0 && index < motorDecalLinkIpViewModel.StickerList.Count)
		{
			int itemId = motorDecalLinkIpViewModel.StickerList[index];
			ItemController.Instance.OpenItemTipsByItemId(itemId, canSkip: false);
		}
	}
}
