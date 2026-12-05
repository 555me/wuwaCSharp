using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Scene.NewGacha.BP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerSettlementView : UiViewBase
{
	private class EComponents
	{
		public const int StarNumText = 0;

		public const int DifficultySprite = 1;

		public const int DifficultyText = 2;

		public const int DungeonNameText = 3;

		public const int DungeonSubTitleText = 4;

		public const int PassTimeText = 5;

		public const int NoneBuffItem = 6;

		public const int FirstBuffIconTexture = 7;

		public const int SecondBuffIconTexture = 8;

		public const int DeTermVerticalLayout = 9;

		public const int OddLineHorizontalLayout = 10;

		public const int EvenLineHorizontalLayout = 11;

		public const int DeTermItem = 12;

		public const int ShareItem = 13;

		public const int ShareButton = 14;

		public const int ShareText = 15;

		public const int RoleTeamVerticalLayout = 16;

		public const int ConfirmButton = 17;

		public const int ShareRewardTipItem = 18;

		public const int Buff1Btn = 19;

		public const int Buff2Btn = 20;

		public const int RankTipsItem = 21;

		public const int RankItem = 22;

		public const int BuffNumText = 23;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COpenShareView_003Eb__24_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerSettlementView _003C_003E4__this;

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
			BabelTowerSettlementView babelTowerSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = babelTowerSettlementView.OpenShareViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenShareView_003Eb__24_0_003Ed>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerSettlementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerSettlementView babelTowerSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f8;
				}
				babelTowerSettlementView.DeTermLayout = new GenericLayout<BabelTowerSettlementDeTermLayoutItem, int[]>((UUILayoutBase)(object)babelTowerSettlementView.GetVerticalLayout(9), babelTowerSettlementView.CreateDeTermLayoutItem);
				babelTowerSettlementView.RoleLayout = new GenericLayout<BabelTowerSettlementRoleItem, int>((UUILayoutBase)(object)babelTowerSettlementView.GetVerticalLayout(16), babelTowerSettlementView.CreateRoleItem);
				babelTowerSettlementView.Data = babelTowerSettlementView.OpenParam as IBabelTowerSettlementViewData;
				UniTask val4;
				if (babelTowerSettlementView.Data != null)
				{
					UUIHorizontalLayout horizontalLayout = babelTowerSettlementView.GetHorizontalLayout(10);
					UUIHorizontalLayout horizontalLayout2 = babelTowerSettlementView.GetHorizontalLayout(11);
					babelTowerSettlementView.OddLinePadding = horizontalLayout.GetPadding();
					babelTowerSettlementView.EvenLinePadding = horizontalLayout2.GetPadding();
					UUIItem val2 = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
					if (val2 != null)
					{
						val2.SetUIActive(false);
					}
					UUIItem val3 = ((ULGUIBehaviour)horizontalLayout2).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
					babelTowerSettlementView.GetItem(12).SetUIActive(false);
					babelTowerSettlementView.SequenceRoleId = RoleConfig.Instance.GetBaseRoleId(babelTowerSettlementView.Data.TeamRoleIdList[0]);
					val4 = babelTowerSettlementView.GachaSequence.PreLoadLevelSequence(babelTowerSettlementView.SequenceRoleId);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0199;
				}
				Log.Instance.Error((ELogModule)40, (ELogAuthor)44, "Data为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01f8:
				val.GetResult();
				goto end_IL_000e;
				IL_0199:
				val.GetResult();
				val4 = babelTowerSettlementView.RefreshAsync();
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_01f8;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenShareViewAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerSettlementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UTexture2D> _003C_003Eu__2;

		private Awaiter<int?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerSettlementView babelTowerSettlementView = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					babelTowerSettlementView.SetShareState(showShareBtn: false);
					EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: false);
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
						UniTask val4 = babelTowerSettlementView.WaitFrame();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenShareViewAsync_003Ed__26>(ref val3, ref this);
							return;
						}
						goto IL_0098;
					}
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0098;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fa;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00fa:
						result = val2.GetResult();
						param = new PhotoSaveViewParam
						{
							ScreenShot = false,
							IsHiddenBattleView = false,
							HandBookPhotoData = null,
							BabelTowerSettlementViewData = null,
							PrepareFullScreenShot = true,
							GachaData = null,
							FragmentMemory = null,
							RoleSkinData = null,
							ExternalTexture = result,
							DateText = TimeUtil.Instance.DateFormat2(DateTimeOffset.FromUnixTimeMilliseconds(babelTowerSettlementView.Data.PassDate).DateTime),
							ShareId = babelTowerSettlementView.ShareId,
							LogoConfigName = "BabelTowerLogo"
						};
						val = UiManager.Instance.OpenViewAsync(EUiViewName.PhotoSaveView, param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenShareViewAsync_003Ed__26>(ref val, ref this);
							return;
						}
						break;
						IL_0098:
						val3.GetResult();
						val2 = ScreenShotManager.TakeFullScreenShotToTextureAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture2D>, _003COpenShareViewAsync_003Ed__26>(ref val2, ref this);
							return;
						}
						goto IL_00fa;
					}
					val.GetResult();
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)17, (ELogAuthor)44, "打开分享界面异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnPreparePhotoScreenShot, p1: true);
						babelTowerSettlementView.SetShareState(showShareBtn: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerSettlementView _003C_003E4__this;

		private IBabelTowerSettlementViewData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_0487: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			//IL_0469: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerSettlementView babelTowerSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val4;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_049e;
					}
					_003Cdata_003E5__2 = babelTowerSettlementView.Data;
					BabelTowerLevel value = ConfigBabelTowerLevelById.GetConfig(_003Cdata_003E5__2.LevelId, true).Value;
					int activityId = value.ActivityId;
					int starNum = _003Cdata_003E5__2.StarNum;
					babelTowerSettlementView.GetArtText(0).SetText(starNum.ToString());
					BabelTowerDifficulty value2 = BabelTowerModel.Instance.CalculateDifficultyConfigByStarNum(activityId, starNum).Value;
					UUIText text = babelTowerSettlementView.GetText(2);
					LguiUtil.Instance.SetLocalTextNew(text, value2.DifficultyTextKey);
					FColor color = FColor.FromHex(value2.TextBgColor);
					((UUIItem)babelTowerSettlementView.GetSprite(1)).SetColor(color);
					BabelTowerData babelTowerData = BabelTowerController.Instance.GetBabelTowerData();
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text2 = babelTowerSettlementView.GetText(3);
					Activity value3 = babelTowerData.LocalConfig.Value;
					instance.SetLocalTextNew(text2, value3.Name);
					LguiUtil.Instance.SetLocalTextNew(babelTowerSettlementView.GetText(4), value.NameText);
					babelTowerSettlementView.GetArtText(5).SetText(TimeUtil.Instance.GetTimeString(_003Cdata_003E5__2.PassTime));
					bool flag = ChannelController.Instance.CouldShare();
					babelTowerSettlementView.GetItem(13).SetUIActive(flag);
					if (flag)
					{
						BabelTowerActivity value4 = ConfigBabelTowerActivityByActivityId.GetConfig(activityId, true).Value;
						int shareId = value4.ShareId;
						babelTowerSettlementView.ShareId = shareId;
						babelTowerSettlementView.RefreshShareRewardTip();
					}
					List<int> buffIdList = _003Cdata_003E5__2.BuffIdList;
					int num2 = buffIdList?.Count ?? 0;
					babelTowerSettlementView.GetItem(6).SetUIActive(num2 == 0);
					UUITexture texture = babelTowerSettlementView.GetTexture(7);
					UUITexture texture2 = babelTowerSettlementView.GetTexture(8);
					((UUIItem)texture).SetUIActive(num2 >= 1);
					((UUIItem)texture2).SetUIActive(num2 >= 2);
					if (num2 >= 1)
					{
						BabelTowerBuff value5 = ConfigBabelTowerBuffById.GetConfig(buffIdList[0], true).Value;
						babelTowerSettlementView.SetTextureByPath(value5.Texture, texture);
					}
					if (num2 >= 2)
					{
						BabelTowerBuff value6 = ConfigBabelTowerBuffById.GetConfig(buffIdList[1], true).Value;
						babelTowerSettlementView.SetTextureByPath(value6.Texture, texture2);
					}
					List<int> deTermIdList = _003Cdata_003E5__2.DeTermIdList;
					int num3 = deTermIdList?.Count ?? 0;
					LguiUtil.Instance.SetLocalTextNew(babelTowerSettlementView.GetText(23), "Babel_fuhe_jiesuan", new _003C_003Ez__ReadOnlySingleElementList<object>(num3));
					if (deTermIdList == null || num3 == 0)
					{
						UUIItem val2 = ((ULGUIBehaviour)babelTowerSettlementView.GetVerticalLayout(9)).RootUIComp.Get();
						if (val2 != null)
						{
							val2.SetUIActive(false);
						}
						goto IL_0428;
					}
					UUIItem val3 = ((ULGUIBehaviour)babelTowerSettlementView.GetVerticalLayout(9)).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(true);
					}
					int num4 = BabelTowerDefine.BABEL_TOWER_SETTLEMENT_DETERM_LINE_COUNT ?? 4;
					int num5 = num3 / num4;
					if (num3 % num4 > 0)
					{
						num5++;
					}
					List<int[]> list = new List<int[]>(num5);
					for (int i = 0; i < num5; i++)
					{
						List<int> list2 = new List<int>();
						for (int j = 0; j < num4; j++)
						{
							int num6 = i * num4 + j;
							if (num6 >= num3)
							{
								break;
							}
							list2.Add(deTermIdList[num6]);
						}
						list.Add(list2.ToArray());
					}
					val4 = babelTowerSettlementView.DeTermLayout.RefreshByDataAsync(list);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__31>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				List<BabelTowerSettlementDeTermLayoutItem> layoutItemList = babelTowerSettlementView.DeTermLayout.GetLayoutItemList();
				for (int k = 0; k < layoutItemList.Count; k++)
				{
					FMargin layoutPadding = ((k % 2 == 0) ? babelTowerSettlementView.OddLinePadding.Value : babelTowerSettlementView.EvenLinePadding.Value);
					layoutItemList[k].SetLayoutPadding(layoutPadding);
				}
				goto IL_0428;
				IL_0428:
				val4 = babelTowerSettlementView.RoleLayout.RefreshByDataAsync(_003Cdata_003E5__2.TeamRoleIdList);
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__31>(ref val, ref this);
					return;
				}
				goto IL_049e;
				IL_049e:
				val.GetResult();
				bool uIActive = IsRankImproved(_003Cdata_003E5__2.OldLevelRank, _003Cdata_003E5__2.NewLevelRank) || IsRankImproved(_003Cdata_003E5__2.OldTotalRank, _003Cdata_003E5__2.NewTotalRank);
				UUIItem? item = babelTowerSettlementView.GetItem(22);
				if (item != null)
				{
					item.SetUIActive(uIActive);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CWaitFrame_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
					{
						tcs.TrySetResult();
					}), (Stat)null, (string)null);
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFrame_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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

	private IBabelTowerSettlementViewData? Data;

	private GenericLayout<BabelTowerSettlementDeTermLayoutItem, int[]>? DeTermLayout;

	private GenericLayout<BabelTowerSettlementRoleItem, int>? RoleLayout;

	private UiBehaviorGachaSequence GachaSequence;

	private AActor? SceneSequenceCamera;

	private BP_UpdateInteract_C? UpdateInteractBp;

	private bool IsPlayingRoleSequence;

	private Nullable OddLinePadding;

	private Nullable EvenLinePadding;

	private int SequenceRoleId;

	private int ShareId;

	public BabelTowerSettlementView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 24;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIArtText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnShareButtonClick));
		num++;
		span2[num] = (17, new Action(OnConfirmButtonClick));
		num++;
		span2[num] = (19, new Action(OnBuff1ButtonClick));
		num++;
		span2[num] = (20, new Action(OnBuff2ButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		GachaSequence = new UiBehaviorGachaSequence();
		AddUiBehavior(GachaSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleLoadScene()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SceneSequenceCamera = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("SceneCamera1").Value, (ECollectActorType)0);
		GachaSequence.BindSceneSequenceCamera(SceneSequenceCamera);
		UpdateInteractBp = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("UpdateInteractBP").Value, (ECollectActorType)0) as BP_UpdateInteract_C;
		if (UpdateInteractBp != null)
		{
			((AActor)UpdateInteractBp).SetTickableWhenPaused(true);
		}
		GachaSequence.BindUpdateInteractBp(UpdateInteractBp);
	}

	protected override void OnBeforeShow()
	{
		TryPlayRoleSequence();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFirstShare, (Action)OnRewardShare);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFirstShare, (Action)OnRewardShare);
	}

	private static bool IsRankImproved(int oldRank, int newRank)
	{
		if (newRank <= 0)
		{
			return false;
		}
		if (oldRank > 0)
		{
			return newRank < oldRank;
		}
		return true;
	}

	private BabelTowerSettlementDeTermLayoutItem CreateDeTermLayoutItem()
	{
		BabelTowerSettlementDeTermLayoutItem babelTowerSettlementDeTermLayoutItem = new BabelTowerSettlementDeTermLayoutItem();
		AActor owner = ((UActorComponent)GetItem(12)).GetOwner();
		babelTowerSettlementDeTermLayoutItem.TemplateActor = (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		return babelTowerSettlementDeTermLayoutItem;
	}

	private BabelTowerSettlementRoleItem CreateRoleItem()
	{
		return new BabelTowerSettlementRoleItem();
	}

	private void OnShareButtonClick()
	{
		OpenShareView();
	}

	private void OpenShareView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("OpenShareView", [AsyncStateMachine(typeof(_003C_003COpenShareView_003Eb__24_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenShareView_003Eb__24_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenShareView_003Eb__24_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CWaitFrame_003Ed__25))]
	private UniTask WaitFrame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFrame_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFrame_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenShareViewAsync_003Ed__26))]
	private UniTask OpenShareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenShareViewAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenShareViewAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnConfirmButtonClick()
	{
		BabelTowerHardLevelChoseViewData param = new BabelTowerHardLevelChoseViewData
		{
			IfReturnToBabelTowerMainView = true,
			IfLeaveInstanceDungeonWhenMainViewClose = true
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerHardLevelChoseView, param);
		CloseMe();
	}

	private void OnBuff1ButtonClick()
	{
		BabelTowerItemInfoViewInfo babelTowerItemInfoViewInfo = new BabelTowerItemInfoViewInfo
		{
			IsDeTerm = false
		};
		IBabelTowerSettlementViewData? data = Data;
		int? num;
		if (data == null)
		{
			num = null;
		}
		else
		{
			List<int>? buffIdList = data.BuffIdList;
			num = ((buffIdList != null) ? ListExtensions.GetValueOrNull<int>((IReadOnlyList<int>)buffIdList, 0) : ((int?)null));
		}
		int? num2 = num;
		babelTowerItemInfoViewInfo.ConfigId = num2.GetValueOrDefault();
		babelTowerItemInfoViewInfo.ShowWays = false;
		BabelTowerItemInfoViewInfo param = babelTowerItemInfoViewInfo;
		UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
	}

	private void OnBuff2ButtonClick()
	{
		BabelTowerItemInfoViewInfo babelTowerItemInfoViewInfo = new BabelTowerItemInfoViewInfo
		{
			IsDeTerm = false
		};
		IBabelTowerSettlementViewData? data = Data;
		int? num;
		if (data == null)
		{
			num = null;
		}
		else
		{
			List<int>? buffIdList = data.BuffIdList;
			num = ((buffIdList != null) ? ListExtensions.GetValueOrNull<int>((IReadOnlyList<int>)buffIdList, 1) : ((int?)null));
		}
		int? num2 = num;
		babelTowerItemInfoViewInfo.ConfigId = num2.GetValueOrDefault();
		babelTowerItemInfoViewInfo.ShowWays = false;
		BabelTowerItemInfoViewInfo param = babelTowerItemInfoViewInfo;
		UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
	}

	private void OnRewardShare()
	{
		RefreshShareRewardTip();
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__31))]
	public UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshShareRewardTip()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (ShareId <= 0)
		{
			return;
		}
		bool flag = ChannelModel.Instance.CouldGetShareReward((EShareActionId)ShareId);
		GetItem(18).SetUIActive(flag);
		if (!flag)
		{
			return;
		}
		Nullable config = ConfigShareRewardById.GetConfig(ShareId, true);
		if (!config.HasValue)
		{
			return;
		}
		int itemConfigId = 0;
		int num = 0;
		ShareReward value = config.Value;
		if (value.RewardLength > 0)
		{
			value = config.Value;
			Nullable val = value.Reward(0);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				itemConfigId = value2.Key;
				value2 = val.Value;
				num = value2.Value;
			}
		}
		ItemInfo value3 = ItemConfig.Instance.GetConfig(itemConfigId).Value;
		string iconSmall = value3.IconSmall;
		LguiUtil.Instance.SetLocalTextNew(GetText(15), "BabelTowerResultShare_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { iconSmall, num }));
	}

	public void SetShareState(bool showShareBtn)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(17);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(showShareBtn);
			}
		}
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(showShareBtn);
		}
	}

	protected void TryPlayRoleSequence()
	{
		if (!IsPlayingRoleSequence)
		{
			IsPlayingRoleSequence = true;
			GachaSequence.PlayRoleSequence(SequenceRoleId);
		}
	}
}
