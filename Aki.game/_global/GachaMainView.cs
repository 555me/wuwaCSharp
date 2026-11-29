using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EOperationType
	{
		RefreshGachaTag,
		RefreshGachaInfo,
		SelectGachaTagByIndex
	}

	private class OperationParam
	{
		public EOperationType OperationType;

		public object? Param;

		public OperationParam(EOperationType operationType, object? param = null)
		{
			OperationType = operationType;
			Param = param;
		}
	}

	private enum EGachaMainCom
	{
		CaptionItem,
		ShopBtn,
		PreviewBtn,
		HelpBtn,
		RecordBtn,
		GachaBtnItem1,
		GachaBtnItem10,
		GachaPoolParentItem,
		GachaPoolScrollView,
		TypeText,
		TitleText,
		DateItem,
		DateText,
		DetailText,
		TimesTextLayout,
		UpItemRootItem,
		UpItemTipText,
		UpItemLayout,
		ChangeBtn,
		BgTexture,
		ThemeTextMaskTexture,
		RoleBgTexture,
		SelectTipsItem,
		SelectPoolButton,
		TxtTips,
		GuaranteedItem,
		GuaranteedNumText,
		GuaranteedText,
		GachaComplianceText,
		TextScroller,
		LayoutTurnAniController,
		GachaAccumulateTipsItem,
		DiscountList,
		DiscountTemplate,
		SelectBtnTagRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureDiscountItems_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		public int count;

		private List<GachaDiscountTimesItem> _003Cpending_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				UUIItem item = gachaMainView.GetItem(33);
				UUIItem item2 = gachaMainView.GetItem(32);
				if (item != null && item2 != null)
				{
					_003Cpending_003E5__2 = new List<GachaDiscountTimesItem>();
					List<UniTask> list = new List<UniTask>();
					for (int i = gachaMainView.DiscountItems.Count; i < count; i++)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2);
						val2.SetUIActive(true);
						GachaDiscountTimesItem gachaDiscountTimesItem = new GachaDiscountTimesItem();
						_003Cpending_003E5__2.Add(gachaDiscountTimesItem);
						list.Add(gachaDiscountTimesItem.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
					}
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureDiscountItems_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_00ff;
				}
				goto end_IL_000e;
				IL_00ff:
				val.GetResult();
				List<GachaDiscountTimesItem>.Enumerator enumerator = _003Cpending_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						GachaDiscountTimesItem current = enumerator.Current;
						gachaMainView.AddChild(current);
						gachaMainView.DiscountItems.Add(current);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpending_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpending_003E5__2 = null;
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
	private struct _003CGetActorByPoolType_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GachaPoolItem> _003C_003Et__builder;

		public GachaDefine.EGachaViewType type;

		public UUIItem parent;

		private GachaPoolItem _003CgachaPoolItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaPoolItem result;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CgachaPoolItem_003E5__2 = null;
					switch (type)
					{
					case GachaDefine.EGachaViewType.NewPlayer:
						break;
					case GachaDefine.EGachaViewType.RoleCommon:
						goto IL_00fa;
					case GachaDefine.EGachaViewType.RoleUp:
					case GachaDefine.EGachaViewType.AnniversaryRole:
					case GachaDefine.EGachaViewType.CarnivalRole:
					case GachaDefine.EGachaViewType.CyberRole:
					case GachaDefine.EGachaViewType.OldCarnivalRole:
						goto IL_0180;
					case GachaDefine.EGachaViewType.WeaponUp:
					case GachaDefine.EGachaViewType.WeaponCommon:
					case GachaDefine.EGachaViewType.AnniversaryWeapon:
					case GachaDefine.EGachaViewType.CarnivalWeapon:
					case GachaDefine.EGachaViewType.CyberWeapon:
					case GachaDefine.EGachaViewType.OldCarnivalWeapon:
						goto IL_0206;
					case GachaDefine.EGachaViewType.NewPlayerCustom:
						goto IL_0289;
					default:
						goto end_IL_0008;
					}
					_003CgachaPoolItem_003E5__2 = new CommonRoleGachaPoolItem(type);
					val2 = _003CgachaPoolItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_NewPlayerGachaPool", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetActorByPoolType_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00ee;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fa;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0280;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0300;
					}
					IL_0289:
					_003CgachaPoolItem_003E5__2 = new UpRoleGachaPoolItem(type);
					val2 = _003CgachaPoolItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_LuckdrawPixF", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetActorByPoolType_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0300;
					IL_0174:
					val.GetResult();
					break;
					IL_0300:
					val.GetResult();
					break;
					IL_0206:
					_003CgachaPoolItem_003E5__2 = new UpWeaponGachaPoolItem(type);
					val2 = _003CgachaPoolItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_WeaponGachaPool", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetActorByPoolType_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0280;
					IL_00fa:
					_003CgachaPoolItem_003E5__2 = new CommonRoleGachaPoolItem(type);
					val2 = _003CgachaPoolItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_BaseGachaPool", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetActorByPoolType_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0174;
					IL_0280:
					val.GetResult();
					break;
					IL_0180:
					_003CgachaPoolItem_003E5__2 = new UpRoleGachaPoolItem(type);
					val2 = _003CgachaPoolItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_RoleUpGachaPool", parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetActorByPoolType_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_01fa;
					IL_00ee:
					val.GetResult();
					break;
					IL_01fa:
					val.GetResult();
					break;
					end_IL_0008:
					break;
				}
				result = _003CgachaPoolItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgachaPoolItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgachaPoolItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CGetSpineActorByResourceId_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GachaPoolItem> _003C_003Et__builder;

		public GachaDefine.EGachaViewType type;

		public string resourceId;

		public UUIItem parent;

		private SpineRoleGachaPoolItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaPoolItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpineRoleGachaPoolItem(type);
					UniTask val = _003Citem_003E5__2.CreateThenShowByResourceIdAsync(resourceId, parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetSpineActorByResourceId_003Ed__5>(ref val2, ref this);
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
				result = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CInitBackGroundItem_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		private GachaDefine.EGachaViewType _003Ctype_003E5__2;

		private Awaiter<GachaPoolItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				GachaPoolItem value;
				Awaiter<GachaPoolItem> val;
				if (num != 0)
				{
					_003Ctype_003E5__2 = GachaConfig.Instance.GetGachaViewType(gachaMainView.CurShowPoolId).Value;
					if (gachaMainView.GachaPoolItemMap.TryGetValue(_003Ctype_003E5__2, out value))
					{
						goto IL_00d1;
					}
					val = gachaMainView.GetActorByPoolType(gachaMainView.GetItem(7), _003Ctype_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GachaPoolItem>, _003CInitBackGroundItem_003Ed__77>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				value = val.GetResult();
				if (value != null)
				{
					gachaMainView.GachaPoolItemMap.Add(_003Ctype_003E5__2, value);
					goto IL_00d1;
				}
				goto end_IL_000e;
				IL_00d1:
				if (gachaMainView.CurPoolItem == value)
				{
					value.Update(gachaMainView.CurGachaPoolData);
				}
				else
				{
					gachaMainView.CurPoolItem?.SetActive(visibility: false);
					gachaMainView.CurPoolItem = value;
					value.SetActive(visibility: true);
					value.Update(gachaMainView.CurGachaPoolData);
				}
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
	private struct _003CInitSpineBackgroundItem_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		public string resourceId;

		private Awaiter<GachaPoolItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				GachaPoolItem value2;
				Awaiter<GachaPoolItem> val;
				if (num != 0)
				{
					GachaDefine.EGachaViewType value = GachaConfig.Instance.GetGachaViewType(gachaMainView.CurShowPoolId).Value;
					if (gachaMainView.SpineGachaPoolItemMap.TryGetValue(gachaMainView.CurShowPoolId, out value2))
					{
						goto IL_00cb;
					}
					val = gachaMainView.GetSpineActorByResourceId(gachaMainView.GetItem(7), resourceId, value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GachaPoolItem>, _003CInitSpineBackgroundItem_003Ed__78>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				value2 = val.GetResult();
				if (value2 != null)
				{
					gachaMainView.SpineGachaPoolItemMap.Add(gachaMainView.CurShowPoolId, value2);
					goto IL_00cb;
				}
				goto end_IL_000e;
				IL_00cb:
				if (gachaMainView.CurPoolItem == value2)
				{
					value2.Update(gachaMainView.CurGachaPoolData);
				}
				else
				{
					gachaMainView.CurPoolItem?.SetActive(visibility: false);
					gachaMainView.CurPoolItem = value2;
					value2.SetActive(visibility: true);
					value2.Update(gachaMainView.CurGachaPoolData);
				}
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
	private struct _003COnBeforeStartAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		private UUIItem _003CtagRoot_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					gachaMainView.IsViewFirstShow = true;
					gachaMainView.UpItemLayout = new GenericLayout<GachaSmallItemGrid, int>((UUILayoutBase)(object)gachaMainView.GetHorizontalLayout(17), gachaMainView.InitUpItem);
					gachaMainView.GachaBtn1 = new GachaButton(1);
					gachaMainView.GachaBtn10 = new GachaButton(10);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						gachaMainView.GachaBtn1.CreateThenShowByActorAsync(((UActorComponent)gachaMainView.GetItem(5)).GetOwner()),
						gachaMainView.GachaBtn10.CreateThenShowByActorAsync(((UActorComponent)gachaMainView.GetItem(6)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_00fe;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01eb;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01eb:
					val.GetResult();
					gachaMainView.SelectBtnTagItemA.SetUiActive(visibility: false);
					gachaMainView.SelectBtnTagItemB.SetUiActive(visibility: false);
					_003CtagRoot_003E5__2.SetUIActive(false);
					gachaMainView.TimesTextLayout = new GenericLayout<CommonTextItem, TableTextArgNew>((UUILayoutBase)(object)gachaMainView.GetVerticalLayout(14), gachaMainView.InitTimesTextItem);
					gachaMainView.CaptionItem = new PopupCaptionItem(gachaMainView.GetItem(0));
					gachaMainView.CaptionItem.SetCloseCallBack(gachaMainView.OnBackBtnClick);
					gachaMainView.GachaTagScrollView = new GenericScrollViewNew<GachaTagItem, GachaPoolData>(gachaMainView.GetScrollViewWithScrollbar(8), gachaMainView.CreateGachaTagItem);
					val2 = gachaMainView.RefreshGachaTagAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__57>(ref val, ref this);
						return;
					}
					break;
					IL_00fe:
					val.GetResult();
					gachaMainView.SelectPoolButton = new ButtonItem(gachaMainView.GetItem(23));
					gachaMainView.SelectPoolButton.SetFunction(gachaMainView.OnClickSelectPoolButton);
					_003CtagRoot_003E5__2 = gachaMainView.GetItem(34);
					gachaMainView.SelectBtnTagItemA = new GachaDiscountTagItem();
					gachaMainView.SelectBtnTagItemB = new GachaDiscountTagItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						gachaMainView.SelectBtnTagItemA.CreateThenShowByResourceIdAsync("UiItem_LuckdrawTagA", _003CtagRoot_003E5__2),
						gachaMainView.SelectBtnTagItemB.CreateThenShowByResourceIdAsync("UiItem_LuckdrawTagB", _003CtagRoot_003E5__2)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_01eb;
				}
				val.GetResult();
				gachaMainView.LastRefreshTime = Time.Instance.ServerTimeStamp;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtagRoot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtagRoot_003E5__2 = null;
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
	private struct _003CRefreshCurrency_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				if (gachaMainView.CurGachaInfo != null)
				{
					UniTask val2 = gachaMainView.CaptionItem.SetCurrencyItemList(new int[3]
					{
						GachaConfig.Instance.PrimaryCurrency().Value,
						GachaConfig.Instance.SecondCurrency().Value,
						gachaMainView.CurGachaInfo.ItemId
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurrency_003Ed__70>(ref val, ref this);
						return;
					}
					goto IL_00bc;
				}
				goto end_IL_000e;
				IL_00bc:
				val.GetResult();
				List<CommonCurrencyItem> currencyItemList = gachaMainView.CaptionItem.GetCurrencyItemList();
				if (currencyItemList != null)
				{
					currencyItemList[0]?.SetButtonFunction(gachaMainView.OnPrimaryCurrencyClick);
					currencyItemList[1]?.SetButtonFunction(gachaMainView.OpenExChangeSecondCurrencyView);
					CommonCurrencyItem commonCurrencyItem = currencyItemList[2];
					commonCurrencyItem.SetButtonFunction(gachaMainView.OpenExChangeTokenView);
					commonCurrencyItem.SetButtonActive(bActive: true);
				}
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
	private struct _003CRefreshDiscountList_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		private GachaDiscountInfo[] _003Clist_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
				}
				UUIItem item = gachaMainView.GetItem(32);
				if (item != null)
				{
					_003Clist_003E5__2 = gachaMainView.CurGachaInfo?.GachaDiscountInfos ?? Array.Empty<GachaDiscountInfo>();
					bool flag = gachaMainView.CurGachaInfo?.IsShowProgress ?? false;
					bool flag2 = (_003Clist_003E5__2.Length != 0) & flag;
					item.SetUIActive(flag2);
					if (flag2)
					{
						UniTask val2 = gachaMainView.EnsureDiscountItems(_003Clist_003E5__2.Length);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDiscountList_003Ed__73>(ref val, ref this);
							return;
						}
						goto IL_0119;
					}
					List<GachaDiscountTimesItem>.Enumerator enumerator = gachaMainView.DiscountItems.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.GetRootItem().SetUIActive(false);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				goto end_IL_000e;
				IL_0119:
				val.GetResult();
				for (int i = 0; i < gachaMainView.DiscountItems.Count; i++)
				{
					GachaDiscountTimesItem gachaDiscountTimesItem = gachaMainView.DiscountItems[i];
					if (i < _003Clist_003E5__2.Length)
					{
						gachaDiscountTimesItem.GetRootItem().SetUIActive(true);
						gachaDiscountTimesItem.Refresh(_003Clist_003E5__2[i]);
					}
					else
					{
						gachaDiscountTimesItem.GetRootItem().SetUIActive(false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Clist_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Clist_003E5__2 = null;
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
	private struct _003CRefreshGachaAccumulateBtn_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		public bool needAnimate;

		private int _003CaccumulateId_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0153;
				}
				UUIItem item = gachaMainView.GetItem(31);
				UniTask val2;
				if (item != null)
				{
					if (gachaMainView.GachaAccumulateTipsItem != null)
					{
						gachaMainView.GachaAccumulateTipsItem.SetActive(visibility: false);
					}
					ProtoGachaInfo curGachaInfo = gachaMainView.CurGachaInfo;
					if (curGachaInfo != null)
					{
						_003CaccumulateId_003E5__2 = curGachaInfo.GachaAccumulateId;
						if (_003CaccumulateId_003E5__2 != 0)
						{
							if (gachaMainView.GachaAccumulateTipsItem == null)
							{
								gachaMainView.GachaAccumulateTipsItem = new GachaAccumulateTipsItem();
								val2 = gachaMainView.GachaAccumulateTipsItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaAccumulateBtn_003Ed__66>(ref val, ref this);
									return;
								}
								goto IL_00e3;
							}
							goto IL_00ea;
						}
					}
				}
				goto end_IL_000e;
				IL_00e3:
				val.GetResult();
				goto IL_00ea;
				IL_0153:
				val.GetResult();
				gachaMainView.GachaAccumulateTipsItem.SetActive(visibility: true);
				goto end_IL_000e;
				IL_00ea:
				val2 = gachaMainView.GachaAccumulateTipsItem.RefreshView(_003CaccumulateId_003E5__2, needAnimate);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaAccumulateBtn_003Ed__66>(ref val, ref this);
					return;
				}
				goto IL_0153;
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
	private struct _003CRefreshGachaInfoAsync_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		public bool gachaAccumulateAnimate;

		private Nullable _003CgachaViewInfoConfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				GachaViewInfo value;
				switch (num)
				{
				default:
					UiLayer.Instance.SetShowMaskLayer("GachaMainViewRefresh", show: true);
					val2 = gachaMainView.RefreshCurrency();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaInfoAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_008f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017b;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f4;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0268;
					}
					IL_017b:
					val.GetResult();
					value = _003CgachaViewInfoConfig_003E5__2.Value;
					if (StringUtils.IsBlank(value.SpinePrefabResource))
					{
						val2 = gachaMainView.InitBackGroundItem();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaInfoAsync_003Ed__64>(ref val, ref this);
							return;
						}
						goto IL_01f4;
					}
					value = _003CgachaViewInfoConfig_003E5__2.Value;
					val2 = gachaMainView.InitSpineBackgroundItem(value.SpinePrefabResource);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaInfoAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_0268;
					IL_008f:
					val.GetResult();
					val2 = gachaMainView.RefreshGachaAccumulateBtn(gachaAccumulateAnimate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaInfoAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_00f3;
					IL_01f4:
					val.GetResult();
					break;
					IL_00f3:
					val.GetResult();
					_003CgachaViewInfoConfig_003E5__2 = GachaConfig.Instance.GetGachaViewInfo(gachaMainView.CurShowPoolId);
					value = _003CgachaViewInfoConfig_003E5__2.Value;
					val2 = gachaMainView.RefreshShopIconAsync(value.ShopPrefabPath);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaInfoAsync_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_017b;
					IL_0268:
					val.GetResult();
					break;
				}
				gachaMainView.RefreshGachaBtn();
				gachaMainView.RefreshDetail();
				gachaMainView.RefreshTimesText();
				gachaMainView.AutoOpenGachaAccumulateTips();
				UiLayer.Instance.SetShowMaskLayer("GachaMainViewRefresh", show: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgachaViewInfoConfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgachaViewInfoConfig_003E5__2 = null;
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
	private struct _003CRefreshGachaTagAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		private int _003CselectedIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018d;
				}
				_003CselectedIndex_003E5__2 = 0;
				int lastId = 0;
				GachaPoolData curGachaPoolData = gachaMainView.CurGachaPoolData;
				if (curGachaPoolData != null)
				{
					lastId = curGachaPoolData.GachaInfo.Id;
				}
				else if (gachaMainView.IsViewFirstShow)
				{
					lastId = gachaMainView.OpenParam.GetValueOrDefault();
				}
				gachaMainView.TagDataList = GachaModel.Instance.GetValidGachaList();
				UniTask val2;
				if (gachaMainView.TagDataList != null && gachaMainView.TagDataList.Length != 0)
				{
					int num2 = Array.FindIndex(gachaMainView.TagDataList, (GachaPoolData a) => a.GachaInfo.Id == lastId);
					if (num2 >= 0 && num2 < gachaMainView.TagDataList.Length)
					{
						_003CselectedIndex_003E5__2 = num2;
					}
					val2 = gachaMainView.GachaTagScrollView.RefreshByDataAsync(gachaMainView.TagDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaTagAsync_003Ed__82>(ref val, ref this);
						return;
					}
					goto IL_0128;
				}
				goto end_IL_000e;
				IL_0128:
				val.GetResult();
				val2 = gachaMainView.SelectGachaTagByIndexAsync(_003CselectedIndex_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshGachaTagAsync_003Ed__82>(ref val, ref this);
					return;
				}
				goto IL_018d;
				IL_018d:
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
	private struct _003CRefreshShopIconAsync_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		public string path;

		private UiPanelBase _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00b9;
				}
				gachaMainView.CurrentShopPrefabPath = path;
				Dictionary<string, UiPanelBase>.Enumerator enumerator = gachaMainView.ShopIconItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, UiPanelBase> current = enumerator.Current;
						current.Value.SetUiActive(current.Key == path);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (!StringUtils.IsBlank(path) && !gachaMainView.ShopIconItems.ContainsKey(path))
				{
					_003Citem_003E5__2 = new UiPanelBase();
					gachaMainView.ShopIconItems.Add(path, _003Citem_003E5__2);
					goto IL_00b9;
				}
				goto end_IL_000e;
				IL_00b9:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003Citem_003E5__2.CreateThenShowByPathAsync(path, ((ULGUIBehaviour)gachaMainView.GetButton(1)).RootUIComp.Get());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshShopIconAsync_003Ed__65>(ref val2, ref this);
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
				catch
				{
					gachaMainView.ShopIconItems.Remove(path);
					_003Citem_003E5__2.Destroy();
					throw;
				}
				if (gachaMainView.IsDestroyOrDestroying)
				{
					_003Citem_003E5__2.Destroy();
				}
				else
				{
					_003Citem_003E5__2.SetUiActive(path == gachaMainView.CurrentShopPrefabPath);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CSelectGachaTagByIndexAsync_003Ed__87 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaMainView _003C_003E4__this;

		public int gridIndex;

		private int _003ClastGridIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaMainView gachaMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003ClastGridIndex_003E5__2 = gachaMainView.GachaTagScrollView.GetGenericLayout().GetSelectedGridIndex();
					gachaMainView.GachaTagScrollView.GetGenericLayout().SelectGridProxy(gridIndex);
					if (GachaModel.Instance.RecordGachaInfo(gachaMainView.CurGachaInfo))
					{
						gachaMainView.GachaTagScrollView.GetScrollItemByIndex(gridIndex)?.RefreshRedDot();
					}
					UniTask val = gachaMainView.RefreshGachaInfoAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectGachaTagByIndexAsync_003Ed__87>(ref val2, ref this);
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
				if (_003ClastGridIndex_003E5__2 >= 0)
				{
					gachaMainView.PlaySwitchAnim();
				}
				GachaTagItem gachaTagItem = gachaMainView.GachaTagScrollView?.GetScrollItemByIndex(gridIndex);
				if (gachaTagItem != null)
				{
					gachaMainView.GachaTagScrollView.LateScrollTo(gachaTagItem.GetRootItem());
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

	private GachaAccumulateTipsItem? GachaAccumulateTipsItem;

	private readonly Dictionary<GachaDefine.EGachaViewType, GachaPoolItem> GachaPoolItemMap = new Dictionary<GachaDefine.EGachaViewType, GachaPoolItem>();

	private readonly Dictionary<int, GachaPoolItem> SpineGachaPoolItemMap = new Dictionary<int, GachaPoolItem>();

	private readonly Dictionary<string, UiPanelBase> ShopIconItems = new Dictionary<string, UiPanelBase>();

	private string? CurrentShopPrefabPath;

	private GenericScrollViewNew<GachaTagItem, GachaPoolData>? GachaTagScrollView;

	private GachaPoolData[]? TagDataList;

	private GenericLayout<CommonTextItem, TableTextArgNew>? TimesTextLayout;

	private GenericLayout<GachaSmallItemGrid, int>? UpItemLayout;

	private PopupCaptionItem? CaptionItem;

	private GachaButton? GachaBtn1;

	private GachaButton? GachaBtn10;

	private ButtonItem? SelectPoolButton;

	private GachaDiscountTagItem? SelectBtnTagItemA;

	private GachaDiscountTagItem? SelectBtnTagItemB;

	private readonly List<GachaDiscountTimesItem> DiscountItems = new List<GachaDiscountTimesItem>();

	private GachaPoolItem? CurPoolItem;

	private bool IsViewFirstShow;

	private double LastRefreshTime;

	private TimerHandle? TimerHandle;

	private TimerHandle? CountDownTimerHandle;

	private readonly Queue<OperationParam> GachaOperationQueue = new Queue<OperationParam>(4);

	private bool Operating;

	private new int? OpenParam => base.OpenParam as int?;

	private ProtoGachaInfo CurGachaInfo => CurGachaPoolData.GachaInfo;

	private int CurShowPoolId => CurGachaPoolData.PoolInfo.Id;

	private ProtoGachaPoolInfo CurShowPoolInfo => CurGachaPoolData.PoolInfo;

	private GachaPoolData? CurGachaPoolData
	{
		get
		{
			int selectedGridIndex = GachaTagScrollView.GetGenericLayout().GetSelectedGridIndex();
			if (TagDataList == null || selectedGridIndex < 0 || selectedGridIndex >= TagDataList.Length)
			{
				return null;
			}
			return TagDataList[selectedGridIndex];
		}
	}

	private bool IsLock => Operating;

	[AsyncStateMachine(typeof(_003CGetActorByPoolType_003Ed__4))]
	private UniTask<GachaPoolItem?> GetActorByPoolType(UUIItem parent, GachaDefine.EGachaViewType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGetActorByPoolType_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<GachaPoolItem>.Create();
		obj.parent = parent;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetActorByPoolType_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetSpineActorByResourceId_003Ed__5))]
	private UniTask<GachaPoolItem?> GetSpineActorByResourceId(UUIItem parent, string resourceId, GachaDefine.EGachaViewType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetSpineActorByResourceId_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<GachaPoolItem>.Create();
		obj.parent = parent;
		obj.resourceId = resourceId;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetSpineActorByResourceId_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Lock()
	{
		Operating = true;
	}

	private void Unlock()
	{
		Operating = false;
		if (GachaOperationQueue.Size == 0)
		{
			return;
		}
		OperationParam operationParam = GachaOperationQueue.Pop();
		if (operationParam != null)
		{
			switch (operationParam.OperationType)
			{
			case EOperationType.RefreshGachaTag:
				RefreshGachaTag();
				break;
			case EOperationType.RefreshGachaInfo:
				RefreshGachaInfo();
				break;
			case EOperationType.SelectGachaTagByIndex:
				SelectGachaTagByIndex((int)operationParam?.Param);
				break;
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.ItemExChangeResponse, OnItemExChangeResponse);
		EventSystem.Instance.Add(EEventName.RefreshGachaMainView, (Action)RefreshGachaMainView);
		EventSystem.Instance.Add<int, int>(EEventName.GachaPoolSelectResponse, OnGachaPoolSelectResponse);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
		EventSystem.Instance.Add(EEventName.GachaNewNotify, (Action)OnCrossDay);
		EventSystem.Instance.Add<string>(EEventName.PlaySequenceEventByStringParam, OnPlaySequenceEventByStringParam);
		EventSystem.Instance.Add<int>(EEventName.GachaAccumulateRewardClaimed, OnGachaAccumulateRewardClaimed);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ItemExChangeResponse, (Delegate)new Action<int, int>(OnItemExChangeResponse));
		EventSystem.Instance.Remove(EEventName.RefreshGachaMainView, (Action)RefreshGachaMainView);
		EventSystem.Instance.Remove(EEventName.GachaPoolSelectResponse, (Delegate)new Action<int, int>(OnGachaPoolSelectResponse));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
		EventSystem.Instance.Remove(EEventName.GachaNewNotify, (Action)OnCrossDay);
		EventSystem.Instance.Remove(EEventName.PlaySequenceEventByStringParam, (Delegate)new Action<string>(OnPlaySequenceEventByStringParam));
		EventSystem.Instance.Remove(EEventName.GachaAccumulateRewardClaimed, (Delegate)new Action<int>(OnGachaAccumulateRewardClaimed));
	}

	protected override void OnRegisterComponent()
	{
		int num = 35;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIText));
		num2++;
		span[num2] = (27, typeof(UUIText));
		num2++;
		span[num2] = (28, typeof(UUIText));
		num2++;
		span[num2] = (29, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (30, typeof(UUIInturnAnimController));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnHelpBtnClick));
		num++;
		span2[num] = (1, new Action(OnShopBtnClick));
		num++;
		span2[num] = (4, new Action(OnRecordBtnClick));
		num++;
		span2[num] = (2, new Action(OnPreviewBtnClick));
		num++;
		span2[num] = (18, new Action(OnChangeBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CountDownTimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnCountDown, 1000f, 1f, (Stat)null, (string)null, true);
		UUIItem? item = GetItem(33);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnCountDown(float delta)
	{
		ProtoGachaInfo curGachaInfo = CurGachaInfo;
		if (curGachaInfo != null)
		{
			double poolEndTimeByPoolInfo = curGachaInfo.GetPoolEndTimeByPoolInfo(CurShowPoolInfo);
			if (poolEndTimeByPoolInfo != 0.0)
			{
				double serverTime = TimeUtil.Instance.GetServerTime();
				double remainTime = poolEndTimeByPoolInfo - serverTime;
				ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat9(remainTime);
				LguiUtil.Instance.SetLocalTextNew(GetText(12), "Text_GachaRemainingTime_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
			}
		}
	}

	private void OnPlaySequenceEventByStringParam(string name)
	{
		if (!(name != "ListAni"))
		{
			GetUiInturnAnimController(30).Play("", -1, false);
		}
	}

	private void OnCrossDay()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GachaRefresh);
		confirmBoxDataNew.FunctionMap.Add(0, () =>
		{
			GachaController.Instance.GachaInfoRequest(openView: false);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnHelpBtnClick()
	{
		if (CurGachaInfo == null)
		{
			Log.Instance.Error((ELogModule)160, (ELogAuthor)35, "OnHelpBtnClick CurGachaInfo is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CurGachaInfo.UsePoolId == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SelfGacha_NoDetail_Tips");
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.GachaPoolDetailView, CurGachaInfo.GetPoolInfo(CurGachaInfo.UsePoolId));
		OnClickGachaOperationLogEvent onClickGachaOperationLogEvent = new OnClickGachaOperationLogEvent();
		onClickGachaOperationLogEvent.i_gacha_id = CurGachaInfo.Id;
		onClickGachaOperationLogEvent.i_operation_type = 3;
		LogReportController.Instance.LogReport(onClickGachaOperationLogEvent);
	}

	private void OnShopBtnClick()
	{
		int gachaJumpShopTabId = CommonConfig.Instance.GetGachaJumpShopTabId();
		PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.ExchangeEntry, gachaJumpShopTabId);
		OnClickGachaOperationLogEvent onClickGachaOperationLogEvent = new OnClickGachaOperationLogEvent();
		onClickGachaOperationLogEvent.i_gacha_id = CurGachaInfo.Id;
		onClickGachaOperationLogEvent.i_operation_type = 1;
		LogReportController.Instance.LogReport(onClickGachaOperationLogEvent);
	}

	private void OnRecordBtnClick()
	{
		GachaRecordClickLogEvent logData = new GachaRecordClickLogEvent();
		LogReportController.Instance.LogReport(logData);
		ProtoGachaInfo curGachaInfo = CurGachaInfo;
		if (curGachaInfo != null)
		{
			int groupId = CurGachaInfo.GroupId;
			string gachaRecordUrlPrefix = GachaModel.Instance.GetGachaRecordUrlPrefix();
			string serverArea = GachaModel.Instance.GetServerArea();
			string platformStr = KuroSdkModel.Instance.GetPlatformStr();
			string urlPattern = "{0}/aki/gacha/index.html#/record?" + $"svr_id={{1}}&player_id={PlayerInfoModel.Instance.GetId()?.ToString()}&lang={LanguageSystem.Instance.PackageLanguage}&gacha_id={CurGachaInfo?.Id}&gacha_type={groupId.ToString()}&svr_area={serverArea}&record_id={GachaModel.Instance.RecordId}" + "&resources_id=" + CurGachaInfo?.ResourcesId + "&platform=" + platformStr;
			string url = CdnServerDebugConfig.Instance.TryGetGachaRecordDebugUrl(urlPattern, gachaRecordUrlPrefix, LoginModel.Instance.GetServerId());
			if (KuroSdkController.Instance.CanUseSdk())
			{
				KuroSdkController.Instance.OpenWebView("", url, isLandscape: true, WebViewOpenSource.GachaRecord);
			}
			else
			{
				MailModel.Instance.OpenWebBrowser(url);
			}
			OnClickGachaOperationLogEvent onClickGachaOperationLogEvent = new OnClickGachaOperationLogEvent();
			onClickGachaOperationLogEvent.i_gacha_id = curGachaInfo.Id;
			onClickGachaOperationLogEvent.i_operation_type = 4;
			LogReportController.Instance.LogReport(onClickGachaOperationLogEvent);
		}
	}

	private void OnBackBtnClick()
	{
		CloseMe();
	}

	private void OnPreviewBtnClick()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(CurShowPoolId);
		if (!gachaViewInfo.HasValue)
		{
			return;
		}
		GachaViewInfo value = gachaViewInfo.Value;
		int type = value.Type;
		int[] previewIdList = CurShowPoolInfo.PreviewIdList;
		IReadOnlyList<int> gachaRolePreviewTypeList = GachaConfig.Instance.GetGachaRolePreviewTypeList();
		bool flag = false;
		for (int i = 0; i < gachaRolePreviewTypeList.Count; i++)
		{
			if (gachaRolePreviewTypeList[i] == type)
			{
				flag = true;
				break;
			}
		}
		IReadOnlyList<int> gachaWeaponPreviewTypeList = GachaConfig.Instance.GetGachaWeaponPreviewTypeList();
		bool flag2 = false;
		for (int j = 0; j < gachaWeaponPreviewTypeList.Count; j++)
		{
			if (gachaWeaponPreviewTypeList[j] == type)
			{
				flag2 = true;
				break;
			}
		}
		GachaTextureInfo value2;
		if (flag)
		{
			List<int> list = new List<int>();
			int[] array = previewIdList;
			foreach (int itemId in array)
			{
				Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(itemId);
				value2 = gachaTextureInfo.Value;
				list.Add(value2.TrialId);
			}
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
		}
		else if (flag2)
		{
			List<WeaponTrialData> list2 = new List<WeaponTrialData>();
			int[] array = previewIdList;
			foreach (int itemId2 in array)
			{
				Nullable gachaTextureInfo2 = GachaConfig.Instance.GetGachaTextureInfo(itemId2);
				WeaponTrialData weaponTrialData = new WeaponTrialData();
				value2 = gachaTextureInfo2.Value;
				weaponTrialData.SetTrialId(value2.TrialId);
				list2.Add(weaponTrialData);
			}
			WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
			WeaponDataBase[] weaponDataList = list2.ToArray();
			weaponPreviewViewParam.WeaponDataList = weaponDataList;
			weaponPreviewViewParam.SelectedIndex = 0;
			WeaponPreviewViewParam param = weaponPreviewViewParam;
			UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
		}
		OnClickGachaOperationLogEvent onClickGachaOperationLogEvent = new OnClickGachaOperationLogEvent();
		onClickGachaOperationLogEvent.i_gacha_id = CurGachaInfo.Id;
		onClickGachaOperationLogEvent.i_operation_type = 2;
		LogReportController.Instance.LogReport(onClickGachaOperationLogEvent);
	}

	private void OnClickSelectPoolButton(int _)
	{
		OnChangeBtnClick();
	}

	private void OnChangeBtnClick()
	{
		ProtoGachaInfo curGachaInfo = CurGachaInfo;
		if (curGachaInfo != null)
		{
			GachaController.Instance.OpenGachaSelectionView(curGachaInfo);
			AfterOpenCommonWeaponSelectView();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__57))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (!IsViewFirstShow)
		{
			GachaController.Instance.GachaInfoRequest(openView: false);
		}
		IsViewFirstShow = false;
		GachaModel instance = GachaModel.Instance;
		if (instance != null && instance.IsCacheShowNewNotify)
		{
			GachaModel.Instance.IsCacheShowNewNotify = false;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GachaRefresh);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		CurPoolItem?.PlayStartSeq();
	}

	protected override void OnTick(float delta)
	{
		if (Time.Instance.ServerTimeStamp - LastRefreshTime >= 300000.0)
		{
			LastRefreshTime = Time.Instance.ServerTimeStamp;
			GachaController.Instance.GachaInfoRequest(openView: false);
		}
	}

	public void RefreshLeftTime()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		ProtoGachaInfo curGachaInfo = CurGachaInfo;
		if (curGachaInfo == null)
		{
			return;
		}
		double poolEndTimeByPoolInfo = curGachaInfo.GetPoolEndTimeByPoolInfo(CurShowPoolInfo);
		if (poolEndTimeByPoolInfo == 0.0)
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = poolEndTimeByPoolInfo - serverTime;
		if (num <= 0.0)
		{
			GachaController.Instance.GachaInfoRequest(openView: false);
			return;
		}
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat9(num);
		LguiUtil.Instance.SetLocalTextNew(GetText(12), "Text_GachaRemainingTime_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText));
		double remainingTime = remainTimeDataFormat.RemainingTime;
		if (remainingTime > 0.0)
		{
			double num2 = remainingTime;
			TimerHandle = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
			{
				RefreshLeftTime();
			}), (float)(num2 * 1000.0), (Stat)null, "GachaMainView.RefreshLeftTime", false, 1f);
		}
	}

	private void RefreshGachaMainView()
	{
		RefreshGachaTag();
		RefreshGachaBtn();
	}

	private void OnItemExChangeResponse(int i, int i1)
	{
		RefreshGachaInfo();
	}

	private void RefreshGachaInfo()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(EOperationType.RefreshGachaInfo);
			GachaOperationQueue.Push(operationParam);
		}
		else
		{
			Lock();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RefreshGachaInfoAsync(gachaAccumulateAnimate: false), (Action)Unlock));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshGachaInfoAsync_003Ed__64))]
	private UniTask RefreshGachaInfoAsync(bool gachaAccumulateAnimate = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGachaInfoAsync_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gachaAccumulateAnimate = gachaAccumulateAnimate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGachaInfoAsync_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshShopIconAsync_003Ed__65))]
	private UniTask RefreshShopIconAsync(string? path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshShopIconAsync_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshShopIconAsync_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshGachaAccumulateBtn_003Ed__66))]
	private UniTask RefreshGachaAccumulateBtn(bool needAnimate = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGachaAccumulateBtn_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.needAnimate = needAnimate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGachaAccumulateBtn_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AutoOpenGachaAccumulateTips()
	{
		int gachaAccumulateId = CurGachaInfo.GachaAccumulateId;
		if (gachaAccumulateId != 0)
		{
			if (GachaAccumulateModel.Instance.IfGachaAccumulateNeedAutoOpenTips(gachaAccumulateId))
			{
				UiManager.Instance.OpenView(EUiViewName.GachaAccumulateBonusView, gachaAccumulateId);
				GachaAccumulateModel.Instance.SaveGachaAccumulateAutoOpenTips(gachaAccumulateId);
			}
			else if (GachaAccumulateModel.Instance.IfGachaAccumulateNeedAutoOpenTipsByReward(gachaAccumulateId))
			{
				UiManager.Instance.OpenView(EUiViewName.GachaAccumulateBonusView, gachaAccumulateId);
			}
		}
	}

	private void OnGachaAccumulateRewardClaimed(int accumulateId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshGachaAccumulateBtn(needAnimate: false));
		GachaTagScrollView.GetGenericLayout().GetSelectedGridIndex();
		List<GachaTagItem> list = GachaTagScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (GachaTagItem item in list)
		{
			item.RefreshRedDot();
		}
	}

	private void OnGachaPoolSelectResponse(int _1, int _2)
	{
		int selectedGridIndex = GachaTagScrollView.GetGenericLayout().GetSelectedGridIndex();
		if (TagDataList == null || selectedGridIndex < 0 || selectedGridIndex >= TagDataList.Length)
		{
			return;
		}
		GachaPoolData gachaPoolData = TagDataList[selectedGridIndex];
		GachaTagItem gachaTagItem = GachaTagScrollView?.GetScrollItemByIndex(selectedGridIndex);
		if (gachaPoolData != null && gachaTagItem != null)
		{
			ProtoGachaInfo gachaInfo = gachaPoolData.GachaInfo;
			int usePoolId = gachaInfo.UsePoolId;
			ProtoGachaPoolInfo poolInfo = gachaInfo.GetPoolInfo(usePoolId);
			if (poolInfo != null)
			{
				gachaPoolData.PoolInfo = poolInfo;
				gachaTagItem.Refresh(gachaPoolData, isSelected: true, selectedGridIndex);
				RefreshGachaInfo();
				PlaySwitchAnim();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshCurrency_003Ed__70))]
	private UniTask RefreshCurrency()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurrency_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurrency_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshGachaBtn()
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		if (CurGachaPoolData == null)
		{
			return;
		}
		EffectiveGachaButtonInfo[] effectiveGachaButtons = GachaModel.Instance.GetEffectiveGachaButtons(CurGachaInfo);
		EffectiveGachaButtonInfo effectiveGachaButtonInfo = Array.Find(effectiveGachaButtons, (EffectiveGachaButtonInfo button) => button.Times == GachaBtn1.Times);
		EffectiveGachaButtonInfo effectiveGachaButtonInfo2 = Array.Find(effectiveGachaButtons, (EffectiveGachaButtonInfo button) => button.Times == GachaBtn10.Times);
		bool flag = CurGachaInfo.UsePoolId != 0;
		GachaBtn1.GetRootItem().SetUIActive((effectiveGachaButtonInfo != null) & flag);
		GachaBtn10.GetRootItem().SetUIActive((effectiveGachaButtonInfo2 != null) & flag);
		if (effectiveGachaButtonInfo != null)
		{
			GachaBtn1.Refresh(CurGachaPoolData, effectiveGachaButtonInfo);
		}
		if (effectiveGachaButtonInfo2 != null)
		{
			GachaBtn10.Refresh(CurGachaPoolData, effectiveGachaButtonInfo2);
		}
		ProtoGachaInfo curGachaInfo = CurGachaInfo;
		bool flag2 = curGachaInfo != null && curGachaInfo.UsePoolId == 0;
		SelectPoolButton?.SetActive(flag2);
		RefreshSelectBtnTag(flag2);
		ProtoGachaPoolInfo curShowPoolInfo = CurShowPoolInfo;
		bool flag3 = curShowPoolInfo != null && curShowPoolInfo.UiType == 5 && !LocalStorage.GetPlayer(ELocalStoragePlayerKey.FirstOpenCommonWeaponSelect, defaultValue: false);
		SelectPoolButton?.SetRedDotVisible(flag2 & flag3);
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(CurShowPoolId);
		if (!gachaViewInfo.HasValue)
		{
			return;
		}
		GachaViewInfo value = gachaViewInfo.Value;
		int type = value.Type;
		Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig(type);
		if (gachaViewTypeConfig.HasValue)
		{
			GachaViewTypeInfo value2 = gachaViewTypeConfig.Value;
			string gachaButtonTip = value2.GachaButtonTip;
			bool flag4 = StringUtils.IsBlank(gachaButtonTip);
			((UUIItem)GetText(24)).SetUIActive(!flag4);
			if (!flag4)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(24), gachaButtonTip);
			}
			UniTaskExtensions.Forget(RefreshDiscountList());
		}
	}

	private void RefreshSelectBtnTag(bool isShowSelectPoolButton)
	{
		UUIItem item = GetItem(34);
		GachaTagInfo gachaTagInfo = (isShowSelectPoolButton ? GachaModel.Instance.GetSelectPoolButtonTag(CurGachaInfo) : null);
		if (gachaTagInfo == null)
		{
			SelectBtnTagItemA.SetUiActive(visibility: false);
			SelectBtnTagItemB.SetUiActive(visibility: false);
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		if (gachaTagInfo.Kind == EGachaTagKind.Custom)
		{
			SelectBtnTagItemA.SetUiActive(visibility: false);
			SelectBtnTagItemB.SetUiActive(visibility: true);
			SelectBtnTagItemB.SetContent(gachaTagInfo.Text);
			return;
		}
		SelectBtnTagItemB.SetUiActive(visibility: false);
		SelectBtnTagItemA.SetUiActive(visibility: true);
		if (gachaTagInfo.Kind == EGachaTagKind.Free)
		{
			SelectBtnTagItemA.SetLocalText("SaleTag_1");
			return;
		}
		SelectBtnTagItemA.SetLocalText("SaleTag_2", gachaTagInfo.DiscountPct.Value);
	}

	[AsyncStateMachine(typeof(_003CRefreshDiscountList_003Ed__73))]
	private UniTask RefreshDiscountList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDiscountList_003Ed__73 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDiscountList_003Ed__73>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureDiscountItems_003Ed__74))]
	private UniTask EnsureDiscountItems(int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureDiscountItems_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureDiscountItems_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTimesText()
	{
		List<TableTextArgNew> list = new List<TableTextArgNew>();
		int todayResultCount = GachaModel.Instance.TodayResultCount;
		if (todayResultCount >= 0)
		{
			int? intConfig = ConfigCommonParamById.GetIntConfig("gacha_daily_total_limit_times");
			TableTextArgNew item = new TableTextArgNew("GachaTotalRestCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { todayResultCount, intConfig }));
			list.Add(item);
		}
		if (CurGachaInfo.DailyLimitTimes > 0)
		{
			int dailyLimitTimes = CurGachaInfo.DailyLimitTimes;
			int todayTimes = CurGachaInfo.TodayTimes;
			TableTextArgNew item2 = new TableTextArgNew("GachaPoolTodayRestCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				dailyLimitTimes - todayTimes,
				dailyLimitTimes
			}));
			list.Add(item2);
		}
		if (CurGachaInfo.TotalLimitTimes > 0)
		{
			int totalLimitTimes = CurGachaInfo.TotalLimitTimes;
			int totalTimes = CurGachaInfo.TotalTimes;
			TableTextArgNew item3 = new TableTextArgNew("GachaPoolTotalRestCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				totalLimitTimes - totalTimes,
				totalLimitTimes
			}));
			list.Add(item3);
		}
		TimesTextLayout.RefreshByData(list);
	}

	private void AfterOpenCommonWeaponSelectView()
	{
		ProtoGachaPoolInfo curShowPoolInfo = CurShowPoolInfo;
		if (curShowPoolInfo != null && curShowPoolInfo.UiType == 5 && !LocalStorage.GetPlayer(ELocalStoragePlayerKey.FirstOpenCommonWeaponSelect, defaultValue: false))
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FirstOpenCommonWeaponSelect, value: true);
			EventSystem.Instance.Emit(EEventName.OnOpenCommonWeaponSelect);
			RefreshGachaBtn();
			int selectedGridIndex = GachaTagScrollView.GetGenericLayout().GetSelectedGridIndex();
			(GachaTagScrollView?.GetScrollItemByIndex(selectedGridIndex))?.RefreshRedDot();
		}
	}

	[AsyncStateMachine(typeof(_003CInitBackGroundItem_003Ed__77))]
	private UniTask InitBackGroundItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBackGroundItem_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBackGroundItem_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSpineBackgroundItem_003Ed__78))]
	private UniTask InitSpineBackgroundItem(string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSpineBackgroundItem_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSpineBackgroundItem_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySwitchAnim()
	{
		CurPoolItem?.SetActive(visibility: true);
		if (UiViewSequence.HasSequenceNameInPlaying("Switch"))
		{
			UiViewSequence.ReplaySequence("Switch");
		}
		else
		{
			UiViewSequence.PlaySequence("Switch");
		}
		CurPoolItem?.PlaySwitchSeq();
	}

	private void RefreshDetail()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		ProtoGachaInfo curGachaInfo = CurGachaInfo;
		if (curGachaInfo == null || CurShowPoolInfo == null)
		{
			return;
		}
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(CurShowPoolId);
		if (!gachaViewInfo.HasValue)
		{
			return;
		}
		int uiType = CurShowPoolInfo.UiType;
		Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig(uiType);
		if (!gachaViewTypeConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(9);
		GachaViewTypeInfo value = gachaViewTypeConfig.Value;
		instance.SetLocalTextNew(text, value.TypeText);
		double poolEndTimeByPoolInfo = curGachaInfo.GetPoolEndTimeByPoolInfo(CurShowPoolInfo);
		GetItem(11).SetUIActive(poolEndTimeByPoolInfo > 0.0);
		if (poolEndTimeByPoolInfo > 0.0)
		{
			RefreshLeftTime();
		}
		else if (TimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		int[] upList = CurShowPoolInfo.UpList;
		bool flag = GachaModel.Instance.IsRolePool((GachaDefine.EGachaViewType)uiType);
		if (upList != null && upList.Length != 0)
		{
			UUIItem? item = GetItem(15);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UpItemLayout?.RefreshByData(upList);
			string textStringId = (flag ? "Text_GachaUpList1_Text" : "Text_GachaUpList2_Text");
			LguiUtil.Instance.SetLocalTextNew(GetText(16), textStringId);
		}
		else
		{
			UUIItem? item2 = GetItem(15);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		ProtoGachaPoolInfo[] validPoolList = curGachaInfo.GetValidPoolList();
		if (validPoolList != null && validPoolList.Length > 1 && curGachaInfo.UsePoolId != 0)
		{
			UUIButtonComponent? button = GetButton(18);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
		}
		else
		{
			UUIButtonComponent? button2 = GetButton(18);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
		GachaViewInfo value2 = gachaViewInfo.Value;
		SetTextureByPath(value2.UnderBgTexturePath, GetTexture(19));
		FColor color = FColor.FromHex(CurShowPoolInfo.ThemeColor);
		UUITexture? texture = GetTexture(20);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
		UUITexture texture2 = GetTexture(21);
		((UUIItem)texture2).SetUIActive(flag);
		if (flag)
		{
			((UUIItem)texture2).SetColor(color);
		}
		GetText(10).SetText(CurShowPoolInfo.Title, true);
		GetText(13).SetText(CurShowPoolInfo.Description, true);
		GetText(28).SetText(CurShowPoolInfo.ComplianceDetail, true);
		((UUIItem)GetText(28)).SetUIActive(!StringUtils.IsEmpty(CurShowPoolInfo.ComplianceDetail));
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(29);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
		}
	}

	private void RefreshGachaTag()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(EOperationType.RefreshGachaTag);
			GachaOperationQueue.Push(operationParam);
		}
		else
		{
			Lock();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RefreshGachaTagAsync(), (Action)Unlock));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshGachaTagAsync_003Ed__82))]
	private UniTask RefreshGachaTagAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshGachaTagAsync_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshGachaTagAsync_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private GachaTagItem CreateGachaTagItem()
	{
		return new GachaTagItem
		{
			SelectCallback = SelectGachaTagByIndex,
			CanExecuteChange = CanToggleChange
		};
	}

	private CommonTextItem InitTimesTextItem()
	{
		return new CommonTextItem();
	}

	private GachaSmallItemGrid InitUpItem()
	{
		return new GachaSmallItemGrid();
	}

	private void SelectGachaTagByIndex(int gridIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(EOperationType.SelectGachaTagByIndex, gridIndex);
			GachaOperationQueue.Push(operationParam);
		}
		else
		{
			Lock();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SelectGachaTagByIndexAsync(gridIndex), (Action)Unlock));
		}
	}

	[AsyncStateMachine(typeof(_003CSelectGachaTagByIndexAsync_003Ed__87))]
	private UniTask SelectGachaTagByIndexAsync(int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectGachaTagByIndexAsync_003Ed__87 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectGachaTagByIndexAsync_003Ed__87>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanToggleChange(int gridIndex)
	{
		return gridIndex != GachaTagScrollView?.GetGenericLayout()?.GetSelectedGridIndex();
	}

	private void OpenExChangeTokenView(int _)
	{
		int? num = CurGachaInfo?.ItemId;
		if (num.HasValue && !(num <= 0))
		{
			int shopIdByGachaItemId = GachaConfig.Instance.GetShopIdByGachaItemId(num.Value);
			if (shopIdByGachaItemId > 0)
			{
				PayShopController.Instance.OpenExchangePopView(shopIdByGachaItemId);
			}
		}
	}

	private void OnPrimaryCurrencyClick(int _)
	{
		PayShopController.Instance.OpenPayShopViewToRecharge();
	}

	private void OpenExChangeSecondCurrencyView(int _)
	{
		int? num = GachaConfig.Instance.SecondCurrency();
		CommonExchangeData exchangeData = new CommonExchangeData();
		exchangeData.InitByItemId(num.Value);
		exchangeData.ConfirmNoClose = true;
		exchangeData.ConfirmCallBack = (int itemId, int exChangeTime) =>
		{
			ExchangeSimulation exchangeSimulation = ItemExchangeModel.Instance.CalculateConsume(itemId, 0, exChangeTime);
			if (exchangeSimulation == null || exChangeTime == 0)
			{
				UiManager.Instance.CloseView(EUiViewName.CommonExchangeView);
			}
			else
			{
				int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(exchangeData.GetSrcItemId());
				int num2 = exchangeSimulation.ConsumeCount - itemCountByConfigId;
				if (num2 <= 0)
				{
					ItemExchangeController.Instance.ItemExchangeRequest(itemId, exChangeTime);
					UiManager.Instance.CloseView(EUiViewName.CommonExchangeView);
				}
				else
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ExchangeNoEnough);
					confirmBoxDataNew.SetTextArgs(num2.ToString(), exchangeData.GetSrcName());
					confirmBoxDataNew.FunctionMap.Add(2, () =>
					{
						UiManager.Instance.CloseView(EUiViewName.CommonExchangeView);
						PayShopController.Instance.OpenPayShopViewToRecharge();
					});
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				}
			}
		};
		ItemExchangeController.Instance.OpenExchangeViewByData(exchangeData);
	}

	protected override void OnAfterHide()
	{
		if (TimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		CurrentShopPrefabPath = null;
		foreach (UiPanelBase value in ShopIconItems.Values)
		{
			value.Destroy();
		}
		ShopIconItems.Clear();
		if (CountDownTimerHandle != null)
		{
			TimerSystem.Instance.Remove(CountDownTimerHandle);
			CountDownTimerHandle = null;
		}
		CaptionItem?.Destroy();
	}

	public bool SelectGachaTagById(int gachaId)
	{
		int num = Array.FindIndex(TagDataList, (GachaPoolData data) => data.GachaInfo.Id == gachaId);
		if (num >= 0 && num < TagDataList.Length)
		{
			SelectGachaTagByIndex(num);
			return true;
		}
		return false;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		int num = int.Parse(configParams[0]);
		if (num != 0 && SelectGachaTagById(num) && GachaBtn1 != null)
		{
			UUIItem rootItem = GachaBtn1.GetRootItem();
			return new UUIItem[2] { rootItem, rootItem };
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
