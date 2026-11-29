using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaPoolDetailView : UiViewBase
{
	private enum EGachaPoolDetailViewDefine
	{
		TxtDetail,
		GridContent,
		GridItem,
		TxtTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaPoolDetailView _003C_003E4__this;

		private ProtoGachaPoolInfo _003CgachaPoolInfo_003E5__2;

		private Awaiter<GachaPoolDetailResponse> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0474: Unknown result type (might be due to invalid IL or missing references)
			//IL_0479: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_0439: Unknown result type (might be due to invalid IL or missing references)
			//IL_043e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0447: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0426: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaPoolDetailView gachaPoolDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<GachaPoolDetailResponse> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0490;
					}
					_003CgachaPoolInfo_003E5__2 = gachaPoolDetailView.OpenParam as ProtoGachaPoolInfo;
					val2 = GachaController.Instance.GachaPoolDetailRequestAsync(_003CgachaPoolInfo_003E5__2.Id).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GachaPoolDetailResponse>, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GachaPoolDetailResponse result = val2.GetResult();
				gachaPoolDetailView.GetText(0).SetText(result.Detail.Detail, true);
				LguiUtil.Instance.SetLocalTextNew(gachaPoolDetailView.GetText(3), "GachaPoolDetailTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(_003CgachaPoolInfo_003E5__2.Title));
				List<UniTask> list = new List<UniTask>();
				GachaPoolDetail detail = result.Detail;
				if (((detail != null) ? detail.FiveStarRoleList : null) != null)
				{
					GachaPoolDetail detail2 = result.Detail;
					if (detail2 != null && detail2.FiveStarRoleList.Count > 0)
					{
						GachaPoolDetailData data = new GachaPoolDetailData
						{
							TitleTextKey = result.Detail.FiveStarTitle,
							TitleDescKey = result.Detail.FiveStarDetail,
							ItemList = _003COnBeforeStartAsync_003Eg__SortByUpPriority_007C3_0((IEnumerable<GachaPoolDrop>)result.Detail.FiveStarRoleList)
						};
						GachaPoolDetailGrid gachaPoolDetailGrid = new GachaPoolDetailGrid
						{
							Data = data
						};
						UUIItem val3 = LguiUtil.Instance.CopyItem(gachaPoolDetailView.GetItem(2), (USceneComponent?)(object)gachaPoolDetailView.GetItem(1));
						list.Add(gachaPoolDetailGrid.CreateByActorAsync(((UActorComponent)val3).GetOwner()));
						gachaPoolDetailView.AddChild(gachaPoolDetailGrid);
					}
				}
				GachaPoolDetail detail3 = result.Detail;
				if (((detail3 != null) ? detail3.FiveStarWeaponList : null) != null)
				{
					GachaPoolDetail detail4 = result.Detail;
					if (detail4 != null && detail4.FiveStarWeaponList.Count > 0)
					{
						GachaPoolDetailData data2 = new GachaPoolDetailData
						{
							TitleTextKey = result.Detail.FiveStarTitle,
							TitleDescKey = result.Detail.FiveStarDetail,
							ItemList = _003COnBeforeStartAsync_003Eg__SortByUpPriority_007C3_0((IEnumerable<GachaPoolDrop>)result.Detail.FiveStarWeaponList)
						};
						GachaPoolDetailGrid gachaPoolDetailGrid2 = new GachaPoolDetailGrid
						{
							Data = data2
						};
						UUIItem val4 = LguiUtil.Instance.CopyItem(gachaPoolDetailView.GetItem(2), (USceneComponent?)(object)gachaPoolDetailView.GetItem(1));
						list.Add(gachaPoolDetailGrid2.CreateByActorAsync(((UActorComponent)val4).GetOwner()));
						gachaPoolDetailView.AddChild(gachaPoolDetailGrid2);
					}
				}
				List<GachaPoolDrop> list2 = new List<GachaPoolDrop>();
				GachaPoolDetail detail5 = result.Detail;
				if (((detail5 != null) ? detail5.FourStarRoleList : null) != null)
				{
					GachaPoolDetail detail6 = result.Detail;
					if (detail6 != null && detail6.FourStarRoleList.Count > 0)
					{
						list2.AddRange((IEnumerable<GachaPoolDrop>)result.Detail.FourStarRoleList);
					}
				}
				GachaPoolDetail detail7 = result.Detail;
				if (((detail7 != null) ? detail7.FourStarWeaponList : null) != null)
				{
					GachaPoolDetail detail8 = result.Detail;
					if (detail8 != null && detail8.FourStarWeaponList.Count > 0)
					{
						list2.AddRange((IEnumerable<GachaPoolDrop>)result.Detail.FourStarWeaponList);
					}
				}
				if (list2.Count > 0)
				{
					GachaPoolDetailData data3 = new GachaPoolDetailData
					{
						TitleTextKey = result.Detail.FourStarTitle,
						TitleDescKey = result.Detail.FourStarDetail,
						ItemList = _003COnBeforeStartAsync_003Eg__SortByUpPriority_007C3_0(list2)
					};
					GachaPoolDetailGrid gachaPoolDetailGrid3 = new GachaPoolDetailGrid
					{
						Data = data3
					};
					UUIItem val5 = LguiUtil.Instance.CopyItem(gachaPoolDetailView.GetItem(2), (USceneComponent?)(object)gachaPoolDetailView.GetItem(1));
					list.Add(gachaPoolDetailGrid3.CreateByActorAsync(((UActorComponent)val5).GetOwner()));
					gachaPoolDetailView.AddChild(gachaPoolDetailGrid3);
				}
				GachaPoolDetail detail9 = result.Detail;
				if (((detail9 != null) ? detail9.ThreeStarWeaponList : null) != null)
				{
					GachaPoolDetail detail10 = result.Detail;
					if (detail10 != null && detail10.ThreeStarWeaponList.Count > 0)
					{
						GachaPoolDetailData data4 = new GachaPoolDetailData
						{
							TitleTextKey = result.Detail.ThreeStarTitle,
							TitleDescKey = result.Detail.ThreeStarDetail,
							ItemList = _003COnBeforeStartAsync_003Eg__SortByUpPriority_007C3_0((IEnumerable<GachaPoolDrop>)result.Detail.ThreeStarWeaponList)
						};
						GachaPoolDetailGrid gachaPoolDetailGrid4 = new GachaPoolDetailGrid
						{
							Data = data4
						};
						UUIItem val6 = LguiUtil.Instance.CopyItem(gachaPoolDetailView.GetItem(2), (USceneComponent?)(object)gachaPoolDetailView.GetItem(1));
						list.Add(gachaPoolDetailGrid4.CreateByActorAsync(((UActorComponent)val6).GetOwner()));
						gachaPoolDetailView.AddChild(gachaPoolDetailGrid4);
					}
				}
				UniTask val7 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val7.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
					return;
				}
				goto IL_0490;
				IL_0490:
				val.GetResult();
				gachaPoolDetailView.GetItem(2).SetUIActive(false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgachaPoolInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgachaPoolInfo_003E5__2 = null;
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

	public GachaPoolDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[CompilerGenerated]
	internal static List<GachaPoolDrop> _003COnBeforeStartAsync_003Eg__SortByUpPriority_007C3_0(IEnumerable<GachaPoolDrop> source)
	{
		List<GachaPoolDrop> list = new List<GachaPoolDrop>();
		foreach (GachaPoolDrop item in source)
		{
			if (item.IsUp)
			{
				list.Add(item);
			}
		}
		foreach (GachaPoolDrop item2 in source)
		{
			if (!item2.IsUp)
			{
				list.Add(item2);
			}
		}
		return list;
	}
}
