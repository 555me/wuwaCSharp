using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerVisionDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int BtnCloseMask = 0;

		public const int PnlTopVision = 1;

		public const int PnlVisionList = 2;

		public const int UiItemItemTips = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailView roleTowerVisionDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e2;
					}
					roleTowerVisionDetailView.CurVisionId = roleTowerVisionDetailView.OpenParam?.SelectVisionId ?? 0;
					val2 = roleTowerVisionDetailView.RefreshVision();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__15>(ref val, ref this);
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
				val2 = roleTowerVisionDetailView.RefreshTipsAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_00e2;
				IL_00e2:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailView roleTowerVisionDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				}
				UUIItem item = roleTowerVisionDetailView.GetItem(3);
				if (item != null)
				{
					roleTowerVisionDetailView.DetailPanel = new RoleTowerVisionDetailInfoPanel(item);
					UniTask val2 = roleTowerVisionDetailView.DetailPanel.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0082;
				}
				goto end_IL_000e;
				IL_0082:
				val.GetResult();
				roleTowerVisionDetailView.DetailPanelReady = true;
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
	private struct _003CRefreshMainVision_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailView _003C_003E4__this;

		public RoleDataBase roleData;

		public PhantomDataBase mainData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailView roleTowerVisionDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				UUIItem item = roleTowerVisionDetailView.GetItem(1);
				if (item != null)
				{
					if (roleTowerVisionDetailView.MainVisionItem == null)
					{
						roleTowerVisionDetailView.MainVisionItem = new RoleTowerVisionHeadItem(item, "UiItem_VisionITogItem", EPhantomItemIndex.MainIndex, roleData);
						roleTowerVisionDetailView.MainVisionItem.SetClickCallback(roleTowerVisionDetailView.OnClickVision);
						roleTowerVisionDetailView.MainVisionItem.SetKeepChecked(keepChecked: true);
						UniTask val2 = roleTowerVisionDetailView.MainVisionItem.InitByResource();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMainVision_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00c7;
					}
					goto IL_00ce;
				}
				goto end_IL_000e;
				IL_00ce:
				UUIItem? rootItem = roleTowerVisionDetailView.MainVisionItem.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(mainData != null);
				}
				if (mainData != null)
				{
					roleTowerVisionDetailView.MainVisionItem.UpdateItem(mainData, roleData);
				}
				goto end_IL_000e;
				IL_00c7:
				val.GetResult();
				goto IL_00ce;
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
	private struct _003CRefreshSubVisions_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailView _003C_003E4__this;

		public RoleDataBase roleData;

		public List<PhantomDataBase> subDatas;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailView roleTowerVisionDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				UUIVerticalLayout? verticalLayout = roleTowerVisionDetailView.GetVerticalLayout(2);
				UUIItem val2 = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				if (val2 != null)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = roleTowerVisionDetailView.SubVisionItems.Count; i < subDatas.Count; i++)
					{
						RoleTowerVisionHeadItem roleTowerVisionHeadItem = new RoleTowerVisionHeadItem(val2, "UiItem_VisionITogItemS", (EPhantomItemIndex)(1 + i), roleData);
						roleTowerVisionHeadItem.SetClickCallback(roleTowerVisionDetailView.OnClickVision);
						roleTowerVisionHeadItem.SetKeepChecked(keepChecked: true);
						roleTowerVisionDetailView.SubVisionItems.Add(roleTowerVisionHeadItem);
						list.Add(roleTowerVisionHeadItem.InitByResource());
					}
					if (list.Count > 0)
					{
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubVisions_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_0113;
					}
					goto IL_011a;
				}
				goto end_IL_000e;
				IL_011a:
				for (int j = 0; j < roleTowerVisionDetailView.SubVisionItems.Count; j++)
				{
					RoleTowerVisionHeadItem roleTowerVisionHeadItem2 = roleTowerVisionDetailView.SubVisionItems[j];
					bool flag = j < subDatas.Count;
					UUIItem? rootItem = roleTowerVisionHeadItem2.GetRootItem();
					if (rootItem != null)
					{
						rootItem.SetUIActive(flag);
					}
					if (flag)
					{
						roleTowerVisionHeadItem2.UpdateItem(subDatas[j], roleData);
					}
				}
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				goto IL_011a;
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
	private struct _003CRefreshTipsAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailView roleTowerVisionDetailView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				if (roleTowerVisionDetailView.DetailPanelReady && roleTowerVisionDetailView.DetailPanel != null)
				{
					if (roleTowerVisionDetailView.IsCurRoleTrial())
					{
						roleTowerVisionDetailView.DetailPanel.SetActive(active: false);
					}
					else
					{
						int roleId = roleTowerVisionDetailView.OpenParam?.RoleId ?? 0;
						PhantomBattleData phantomBattleData = roleTowerVisionDetailView.FindPhantomByConfigId(roleId, roleTowerVisionDetailView.CurVisionId);
						if (phantomBattleData != null)
						{
							roleTowerVisionDetailView.DetailPanel.SetActive(active: true);
							UniTask val2 = roleTowerVisionDetailView.DetailPanel.RefreshAsync(phantomBattleData, roleId);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTipsAsync_003Ed__22>(ref val, ref this);
								return;
							}
							goto IL_00e2;
						}
						roleTowerVisionDetailView.DetailPanel.SetActive(active: false);
					}
				}
				goto end_IL_000e;
				IL_00e2:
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
	private struct _003CRefreshVision_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionDetailView _003C_003E4__this;

		private RoleDataBase _003CroleData_003E5__2;

		private List<PhantomDataBase> _003CsubDatas_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionDetailView roleTowerVisionDetailView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0027;
				}
				if (!roleTowerVisionDetailView.VisionRefreshing)
				{
					roleTowerVisionDetailView.VisionRefreshing = true;
					goto IL_0027;
				}
				goto end_IL_000e;
				IL_0027:
				try
				{
					Awaiter val;
					UniTask val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01bb;
						}
						int roleId = roleTowerVisionDetailView.OpenParam?.RoleId ?? 0;
						_003CroleData_003E5__2 = RoleTowerModel.Instance.GetRoleData(roleId);
						Dictionary<int, PhantomDataBase> dictionary = _003CroleData_003E5__2?.GetPhantomData()?.GetDataMap();
						PhantomDataBase mainData = null;
						_003CsubDatas_003E5__3 = new List<PhantomDataBase>();
						if (dictionary != null)
						{
							List<int> list = new List<int>(dictionary.Keys);
							list.Sort();
							List<int>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									PhantomDataBase phantomDataBase = dictionary[current];
									if (phantomDataBase != null)
									{
										if (current == 0)
										{
											mainData = phantomDataBase;
										}
										else
										{
											_003CsubDatas_003E5__3.Add(phantomDataBase);
										}
									}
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
						val2 = roleTowerVisionDetailView.RefreshMainVision(_003CroleData_003E5__2, mainData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshVision_003Ed__16>(ref val, ref this);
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
					val2 = roleTowerVisionDetailView.RefreshSubVisions(_003CroleData_003E5__2, _003CsubDatas_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshVision_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_01bb;
					IL_01bb:
					val.GetResult();
					roleTowerVisionDetailView.SyncVisionSelection();
					_003CroleData_003E5__2 = null;
					_003CsubDatas_003E5__3 = null;
				}
				finally
				{
					if (num < 0)
					{
						roleTowerVisionDetailView.VisionRefreshing = false;
					}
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

	private const string MainVisionResourceId = "UiItem_VisionITogItem";

	private const string SubVisionResourceId = "UiItem_VisionITogItemS";

	private RoleTowerVisionHeadItem? MainVisionItem;

	private readonly List<RoleTowerVisionHeadItem> SubVisionItems = new List<RoleTowerVisionHeadItem>();

	private bool VisionRefreshing;

	private int CurVisionId;

	private RoleTowerVisionDetailInfoPanel? DetailPanel;

	private bool DetailPanelReady;

	private new RoleTowerVisionDetailViewParams? OpenParam => base.OpenParam as RoleTowerVisionDetailViewParams;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickCloseMask)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CurVisionId = OpenParam?.SelectVisionId ?? 0;
		UniTaskExtensions.Forget(RefreshVision());
		RefreshTips();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__15))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshVision_003Ed__16))]
	private UniTask RefreshVision()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshVision_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshVision_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SyncVisionSelection()
	{
		MainVisionItem?.SetChecked(IsItemSelected(MainVisionItem));
		foreach (RoleTowerVisionHeadItem subVisionItem in SubVisionItems)
		{
			subVisionItem.SetChecked(IsItemSelected(subVisionItem));
		}
	}

	private bool IsItemSelected(RoleTowerVisionHeadItem item)
	{
		PhantomDataBase currentData = item.GetCurrentData();
		if (currentData != null && CurVisionId != 0)
		{
			return currentData.GetConfigId() == CurVisionId;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CRefreshMainVision_003Ed__19))]
	private UniTask RefreshMainVision(RoleDataBase? roleData, PhantomDataBase? mainData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMainVision_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleData = roleData;
		obj.mainData = mainData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMainVision_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSubVisions_003Ed__20))]
	private UniTask RefreshSubVisions(RoleDataBase? roleData, List<PhantomDataBase> subDatas)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubVisions_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleData = roleData;
		obj.subDatas = subDatas;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubVisions_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTips()
	{
		if (!DetailPanelReady || DetailPanel == null)
		{
			return;
		}
		if (IsCurRoleTrial())
		{
			DetailPanel.SetActive(active: false);
			return;
		}
		int roleId = OpenParam?.RoleId ?? 0;
		PhantomBattleData phantomBattleData = FindPhantomByConfigId(roleId, CurVisionId);
		if (phantomBattleData == null)
		{
			DetailPanel.SetActive(active: false);
			return;
		}
		DetailPanel.SetActive(active: true);
		DetailPanel.Refresh(phantomBattleData, roleId);
	}

	[AsyncStateMachine(typeof(_003CRefreshTipsAsync_003Ed__22))]
	private UniTask RefreshTipsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTipsAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTipsAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool IsCurRoleTrial()
	{
		return RoleTowerModel.Instance.GetRoleData(OpenParam?.RoleId ?? 0)?.IsTrialRole() ?? false;
	}

	private PhantomBattleData? FindPhantomByConfigId(int roleId, int visionId)
	{
		Dictionary<int, PhantomDataBase> dictionary = RoleTowerModel.Instance.GetRoleData(roleId)?.GetPhantomData()?.GetDataMap();
		if (dictionary == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, PhantomDataBase> item in dictionary)
		{
			PhantomDataBase value = item.Value;
			if (value != null && value.GetConfigId() == visionId)
			{
				return value as PhantomBattleData;
			}
		}
		return null;
	}

	private void OnClickVision(int visionId)
	{
		if (IsCurRoleTrial())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerTrialRoleVisionLock");
			SyncVisionSelection();
			return;
		}
		bool flag = CurVisionId != visionId;
		CurVisionId = visionId;
		SyncVisionSelection();
		RefreshTips();
		if (flag)
		{
			PlaySequence("Switch");
		}
	}

	private void OnClickCloseMask()
	{
		CloseMe();
	}
}
