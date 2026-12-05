using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssRankItem : GridProxyAbstract<DangoRankItemData>
{
	private class EComponent
	{
		public const int RankBg = 0;

		public const int RankNum = 1;

		public const int NoneRankItem = 2;

		public const int Name = 3;

		public const int OnlineNameLayout = 4;

		public const int OnlineNameItem = 5;

		public const int ScoreText = 6;

		public const int RankGridLayout = 7;

		public const int RankGridItem = 8;

		public const int NoneScoreText = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshPlayerName_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRankItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRankItem dangoAbyssRankItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				}
				bool flag = !dangoAbyssRankItem.RankItemData.AbyssChallengeInfo.GetIsSingle();
				UUIText text = dangoAbyssRankItem.GetText(3);
				((UUIItem)text).SetUIActive(!flag);
				UUIItem? rootUiItem = dangoAbyssRankItem.OnlineNameLayout.GetRootUiItem();
				if (rootUiItem != null)
				{
					rootUiItem.SetUIActive(flag);
				}
				if (flag)
				{
					Dictionary<int, string> playerNameMap = dangoAbyssRankItem.RankItemData.AbyssChallengeInfo.GetPlayerNameMap();
					List<OnlineData> list = new List<OnlineData>();
					Dictionary<int, string>.Enumerator enumerator = playerNameMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, string> current = enumerator.Current;
							list.Add(new OnlineData
							{
								PlayerId = current.Key,
								PlayerName = current.Value
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = dangoAbyssRankItem.OnlineNameLayout.RefreshByDataAsync(list.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPlayerName_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_013b;
				}
				if (dangoAbyssRankItem.RankItemData.AbyssChallengeInfo.IsSelf && dangoAbyssRankItem.IsShowInBottom)
				{
					string text2 = PlayerInfoModel.Instance.GetAccountName() ?? "";
					text.SetText(text2, true);
				}
				else
				{
					string text3 = "";
					Dictionary<int, string>.Enumerator enumerator = dangoAbyssRankItem.RankItemData.AbyssChallengeInfo.GetPlayerNameMap().GetEnumerator();
					try
					{
						if (enumerator.MoveNext())
						{
							text3 = enumerator.Current.Value;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (StringUtils.IsBlank(text3))
					{
						LguiUtil.Instance.SetLocalTextNew(text, "OnlineGymnasium_AnonymityName");
					}
					else
					{
						text.SetText(text3, true);
					}
				}
				goto end_IL_000e;
				IL_013b:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRankGrid_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRankItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRankItem dangoAbyssRankItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoAbyssRankItem.GetItem(9).SetUIActive(false);
					UUIItem? rootUiItem = dangoAbyssRankItem.RankGridLayout.GetRootUiItem();
					if (rootUiItem != null)
					{
						rootUiItem.SetUIActive(true);
					}
					DangoAbyssRankRoleData[] dangoAbyssRankRoleData = dangoAbyssRankItem.RankItemData.AbyssChallengeInfo.GetDangoAbyssRankRoleData();
					UniTask val = dangoAbyssRankItem.RankGridLayout.RefreshByDataAsync(dangoAbyssRankRoleData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRankGrid_003Ed__18>(ref val2, ref this);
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

	private readonly bool IsShowInBottom;

	private bool IfRankData;

	private DangoRankItemData RankItemData;

	private GenericLayout<OnlineItem, OnlineData> OnlineNameLayout;

	private GenericLayout<RankRoleGridItem, DangoAbyssRankRoleData> RankGridLayout;

	public DangoAbyssRankItem(bool isShowInBottom)
	{
		IsShowInBottom = isShowInBottom;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUILayoutBase));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitOnlineNameLayout();
		InitRankGridLayout();
	}

	private void InitOnlineNameLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(4);
		Func<OnlineItem> gridProxyCreateFunction = InitOnlineItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		OnlineNameLayout = new GenericLayout<OnlineItem, OnlineData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void InitRankGridLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(7);
		Func<RankRoleGridItem> gridProxyCreateFunction = InitRankGridItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		RankGridLayout = new GenericLayout<RankRoleGridItem, DangoAbyssRankRoleData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private OnlineItem InitOnlineItem()
	{
		return new OnlineItem(IsShowInBottom);
	}

	private RankRoleGridItem InitRankGridItem()
	{
		return new RankRoleGridItem();
	}

	private void RefreshEmpty()
	{
		((UUIItem)GetText(1)).SetUIActive(false);
		GetItem(2).SetUIActive(true);
		UUIItem? rootUiItem = OnlineNameLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetUIActive(false);
		}
		string text = PlayerInfoModel.Instance.GetAccountName() ?? "";
		GetText(3).SetText(text, true);
		((UUIItem)GetText(3)).SetUIActive(true);
		((UUIItem)GetText(6)).SetUIActive(false);
		UUIItem? rootUiItem2 = RankGridLayout.GetRootUiItem();
		if (rootUiItem2 != null)
		{
			rootUiItem2.SetUIActive(false);
		}
		GetItem(9).SetUIActive(true);
		RefreshRankBg();
	}

	private void RefreshRankBg()
	{
		((UUIItem)GetTexture(0)).SetUIActive(true);
		string resourceId = (IfRankData ? RankItemData.AbyssChallengeInfo.RankBg : "T_AnniversaryCelebrationRankOwnBg");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(0));
	}

	private void RefreshRankNum()
	{
		UUIText? text = GetText(1);
		((UUIItem)text).SetUIActive(true);
		GetItem(2).SetUIActive(!RankItemData.AbyssChallengeInfo.IsInRank);
		text.SetText(RankItemData.AbyssChallengeInfo.Rank.ToString(), true);
	}

	private void RefreshTimeScore()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(6)).SetUIActive(true);
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(RankItemData.AbyssChallengeInfo.GetChallengeId()).Value;
		if (value.IsEndless)
		{
			int progress = RankItemData.AbyssChallengeInfo.GetProgress();
			if (progress == 100)
			{
				string timeDataFormat = TimeUtil.Instance.GetTimeDataFormat(RankItemData.AbyssChallengeInfo.GetPassTime());
				GetText(6).SetText(timeDataFormat, true);
				return;
			}
			string text = $"{progress}%";
			GetText(6).SetText(text, true);
		}
		else
		{
			string timeDataFormat2 = TimeUtil.Instance.GetTimeDataFormat(RankItemData.AbyssChallengeInfo.GetPassTime());
			GetText(6).SetText(timeDataFormat2, true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerName_003Ed__17))]
	public UniTask RefreshPlayerName()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPlayerName_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPlayerName_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRankGrid_003Ed__18))]
	private UniTask RefreshRankGrid()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRankGrid_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRankGrid_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(DangoRankItemData data, bool isSelected = false, int gridIndex = 0)
	{
		Refresh(data, isSelected, gridIndex, ifRankData: true);
	}

	public void Refresh(DangoRankItemData data, bool isSelected, int gridIndex, bool ifRankData)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IfRankData = ifRankData;
		RankItemData = data;
		if (data.AbyssChallengeInfo.IsEmpty)
		{
			RefreshEmpty();
			return;
		}
		RefreshRankBg();
		RefreshRankNum();
		RefreshPlayerName();
		RefreshTimeScore();
		RefreshRankGrid();
	}

	public bool IsSelfItem()
	{
		return RankItemData.AbyssChallengeInfo.IsSelfInData;
	}
}
