using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerResultView : UiViewBase
{
	private static class EChildType
	{
		public const int TxtRoleName = 0;

		public const int PnlNewRecord = 1;

		public const int TxtWave = 2;

		public const int TxtTime = 3;

		public const int TxtAllTime = 4;

		public const int PnlRank = 5;

		public const int TxtRankNum = 6;

		public const int PnlRankOpen = 7;

		public const int TxtRankOpenTime = 8;

		public const int PnlHor = 9;

		public const int UiItemStar = 10;

		public const int TxtLevel = 11;

		public const int BtnBattleDetail = 12;

		public const int PnlHide = 13;

		public const int BtnReBattle = 14;

		public const int BtnShare = 15;

		public const int BtnContinue = 16;

		public const int TexBgRole = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnClickShare_003Eb__14_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerResultView roleTowerResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleTowerResultView.OpenShareViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickShare_003Eb__14_0_003Ed>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenShareViewAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerResultView roleTowerResultView = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					roleTowerResultView.SetShareState(isShow: false);
				}
				try
				{
					Awaiter val3;
					Awaiter<UTexture2D> val2;
					Awaiter<int?> val;
					UTexture2D result;
					PhotoSaveViewParam param;
					switch (num)
					{
					default:
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
						UniTask val4 = GameUtils.WaitFrame();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShareViewAsync_003Ed__16>(ref val3, ref this);
							return;
						}
						goto IL_0097;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0097;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f9;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00f9:
						result = val2.GetResult();
						param = new PhotoSaveViewParam
						{
							ScreenShot = false,
							PrepareFullScreenShot = true,
							IsHiddenBattleView = false,
							HandBookPhotoData = null,
							GachaData = null,
							FragmentMemory = null,
							RoleSkinData = null,
							ExternalTexture = result,
							ShareId = 13
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhotoSaveView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShareViewAsync_003Ed__16>(ref val, ref this);
							return;
						}
						break;
						IL_0097:
						val3.GetResult();
						val2 = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003COpenShareViewAsync_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_00f9;
					}
					val.GetResult();
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)4, (ELogAuthor)5, "RoleTower.Result 分享异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
						roleTowerResultView.SetShareState(isShow: true);
					}
				}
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

	private GenericLayout<RoleTowerPauseStarItem, bool>? StarLayout;

	public RoleTowerResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(12, new Action(OnClickBattleDetail)),
			(14, new Action(OnClickReBattle)),
			(15, new Action(OnClickShare)),
			(16, new Action(OnClickContinue))
		};
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<RoleTowerPauseStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(9), () => new RoleTowerPauseStarItem());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerRankUpdate, (Action)OnRankUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerRankUpdate, (Action)OnRankUpdate);
	}

	private void OnRankUpdate()
	{
		if (!RoleTowerModel.Instance.IsTeachLevel(RoleTowerModel.Instance.CurSelectLevel))
		{
			RefreshRank();
		}
	}

	private void RefreshRank()
	{
		RoleTowerRankData selfRank = RoleTowerModel.Instance.GetSelfRank(RoleTowerModel.Instance.CurSelectLevel);
		RoleTowerRankItem.SetSelfServerRankText(GetText(6), selfRank);
	}

	protected override void OnBeforeShow()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerSettleData lastSettle = RoleTowerModel.Instance.GetLastSettle();
		if (lastSettle == null)
		{
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.Result 结算数据未下发(待协议)", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(lastSettle.MainRoleId);
		if (roleConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			RoleInfo value = roleConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
		RefreshRoleShareTexture(lastSettle.MainRoleId);
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(lastSettle.PassWave.ToString(), true);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(RoleTowerTimeUtil.Format(lastSettle.RemainTime), true);
		}
		UUIText? text4 = GetText(4);
		if (text4 != null)
		{
			text4.SetText(RoleTowerTimeUtil.Format(lastSettle.TotalCostTime), true);
		}
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(lastSettle.IsNewRecord);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		bool flag = RoleTowerModel.Instance.IsTeachLevel(RoleTowerModel.Instance.CurSelectLevel);
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		if (!flag)
		{
			RefreshRank();
			UniTaskExtensions.Forget(RoleTowerController.Instance.RankRequest(RoleTowerModel.Instance.ActivityId));
		}
		RefreshStar();
		UUIText? text5 = GetText(11);
		if (text5 != null)
		{
			text5.SetText($"Lv.{RoleTowerModel.Instance.GetCurEchoLevel()}", true);
		}
		UUIItem? item4 = GetItem(13);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
	}

	private void RefreshRoleShareTexture(int mainRoleId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(17);
		if (texture == null)
		{
			Log.Instance.Warn((ELogModule)4, (ELogAuthor)5, "RoleTower.Result TexBgRole 未绑定(检查预制体 Components 索引17)", new ReadOnlySpan<(string, object)>(("mainRoleId", (object)mainRoleId)));
			return;
		}
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(mainRoleId);
		Nullable config = ConfigGaChaShareById.GetConfig(baseRoleId, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			GaChaShare valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.SharePic;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("mainRoleId", mainRoleId);
			buffer[1] = ("roleId", baseRoleId);
			instance.Warn((ELogModule)4, (ELogAuthor)5, "RoleTower.Result GaChaShare.SharePic 缺失", (ReadOnlySpan<(string, object)>)buffer);
			((UUIItem)texture).SetUIActive(false);
		}
		else
		{
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(text, texture);
		}
	}

	private void RefreshStar()
	{
		int curTeamStar = RoleTowerModel.Instance.GetCurTeamStar();
		IReadOnlyList<RoleTowerStar> starCfgListByRole = RoleTowerModel.Instance.GetStarCfgListByRole();
		List<bool> list = new List<bool>();
		for (int i = 0; i < starCfgListByRole.Count; i++)
		{
			list.Add(i < curTeamStar);
		}
		StarLayout?.RefreshByData(list);
	}

	private void OnClickBattleDetail()
	{
		RoleTowerModel.Instance.OpenRecordView(RoleTowerModel.Instance.CurSelectLevel, isCurrentRecord: true);
	}

	private void OnClickReBattle()
	{
		CloseMe();
		RoleTowerModel.Instance.RestartChallengeFromResult();
	}

	private void OnClickShare()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("RoleTowerResultShare", [AsyncStateMachine(typeof(_003C_003COnClickShare_003Eb__14_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickShare_003Eb__14_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickShare_003Eb__14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	private void SetShareState(bool isShow)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
		UUIButtonComponent? button = GetButton(14);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isShow);
			}
		}
		UUIButtonComponent? button2 = GetButton(15);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(isShow);
			}
		}
		UUIButtonComponent? button3 = GetButton(16);
		if (button3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(isShow);
			}
		}
	}

	[AsyncStateMachine(typeof(_003COpenShareViewAsync_003Ed__16))]
	private UniTask OpenShareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShareViewAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShareViewAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickContinue()
	{
		CloseMe();
		RoleTowerModel.Instance.OpenActivityMainView();
	}
}
