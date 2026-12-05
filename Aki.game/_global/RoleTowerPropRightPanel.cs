using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerPropRightPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TxtRoleName = 0;

		public const int PnlPropertyItem = 1;

		public const int PnlAtriItem = 2;

		public const int BtnMore = 3;

		public const int PnlVision = 4;

		public const int PnlTopVision = 5;

		public const int PnlVisionList = 6;

		public const int TxtRoleLevel = 7;

		public const int SprElement = 8;

		public const int TxtType = 9;

		public const int PnlContent = 10;

		public const int PnlEmpty = 11;

		public const int TextDes = 12;
	}

	private struct EchoAttrEntry
	{
		public int PropId;

		public double Value;

		public bool IsRatio;

		public int Priority;

		public bool Boosted;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPropRightPanel _003C_003E4__this;

		public ERoleTowerStarEchoTab tab;

		public int roleId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPropRightPanel roleTowerPropRightPanel = _003C_003E4__this;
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
						goto IL_0104;
					}
					roleTowerPropRightPanel.RefreshCommon(tab, roleId);
					if (roleTowerPropRightPanel.AttrLayout == null)
					{
						goto IL_00a6;
					}
					val2 = roleTowerPropRightPanel.AttrLayout.RefreshByDataAsync(roleTowerPropRightPanel.BuildAttrList());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__12>(ref val, ref this);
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
				goto IL_00a6;
				IL_0104:
				val.GetResult();
				goto end_IL_000e;
				IL_00a6:
				if (tab == ERoleTowerStarEchoTab.Echo)
				{
					val2 = roleTowerPropRightPanel.RefreshVision();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0104;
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
	private struct _003CRefreshMainVision_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPropRightPanel _003C_003E4__this;

		public RoleDataBase roleData;

		public PhantomDataBase mainData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPropRightPanel roleTowerPropRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				UUIItem item = roleTowerPropRightPanel.GetItem(5);
				if (item != null)
				{
					if (roleTowerPropRightPanel.MainVisionItem == null)
					{
						roleTowerPropRightPanel.MainVisionItem = new RoleTowerVisionHeadItem(item, "UiItem_VisionITogItem", EPhantomItemIndex.MainIndex, roleData);
						roleTowerPropRightPanel.MainVisionItem.SetClickCallback(roleTowerPropRightPanel.OnClickVisionHead);
						UniTask val2 = roleTowerPropRightPanel.MainVisionItem.InitByResource();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMainVision_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
					goto IL_00c2;
				}
				goto end_IL_000e;
				IL_00c2:
				UUIItem? rootItem = roleTowerPropRightPanel.MainVisionItem.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
				}
				roleTowerPropRightPanel.MainVisionItem.SetSlot(0);
				roleTowerPropRightPanel.MainVisionItem.UpdateItem(mainData, roleData);
				goto end_IL_000e;
				IL_00bb:
				val.GetResult();
				goto IL_00c2;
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
	private struct _003CRefreshSubVisions_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPropRightPanel _003C_003E4__this;

		public RoleDataBase roleData;

		public List<(int Slot, PhantomDataBase Data)> subDatas;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPropRightPanel roleTowerPropRightPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				UUIVerticalLayout? verticalLayout = roleTowerPropRightPanel.GetVerticalLayout(6);
				UUIItem val2 = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				if (val2 != null)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = roleTowerPropRightPanel.SubVisionItems.Count; i < subDatas.Count; i++)
					{
						RoleTowerVisionHeadItem roleTowerVisionHeadItem = new RoleTowerVisionHeadItem(val2, "UiItem_VisionITogItemS", (EPhantomItemIndex)(1 + i), roleData);
						roleTowerVisionHeadItem.SetClickCallback(roleTowerPropRightPanel.OnClickVisionHead);
						roleTowerPropRightPanel.SubVisionItems.Add(roleTowerVisionHeadItem);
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubVisions_003Ed__23>(ref val, ref this);
							return;
						}
						goto IL_010b;
					}
					goto IL_0112;
				}
				goto end_IL_000e;
				IL_0112:
				for (int j = 0; j < roleTowerPropRightPanel.SubVisionItems.Count; j++)
				{
					RoleTowerVisionHeadItem roleTowerVisionHeadItem2 = roleTowerPropRightPanel.SubVisionItems[j];
					bool flag = j < subDatas.Count;
					UUIItem? rootItem = roleTowerVisionHeadItem2.GetRootItem();
					if (rootItem != null)
					{
						rootItem.SetUIActive(flag);
					}
					if (flag)
					{
						roleTowerVisionHeadItem2.SetSlot(subDatas[j].Slot);
						roleTowerVisionHeadItem2.UpdateItem(subDatas[j].Data, roleData);
					}
				}
				goto end_IL_000e;
				IL_010b:
				val.GetResult();
				goto IL_0112;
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
	private struct _003CRefreshVision_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPropRightPanel _003C_003E4__this;

		private int _003CroleId_003E5__2;

		private RoleDataBase _003CroleData_003E5__3;

		private List<(int Slot, PhantomDataBase Data)> _003CsubDatas_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPropRightPanel roleTowerPropRightPanel = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0027;
				}
				if (!roleTowerPropRightPanel.VisionRefreshing)
				{
					roleTowerPropRightPanel.VisionRefreshing = true;
					goto IL_0027;
				}
				goto end_IL_000e;
				IL_0027:
				try
				{
					UniTask val2;
					Awaiter val;
					switch (num)
					{
					default:
					{
						_003CroleId_003E5__2 = roleTowerPropRightPanel.CurRoleId;
						_003CroleData_003E5__3 = RoleTowerModel.Instance.GetRoleData(_003CroleId_003E5__2);
						Dictionary<int, PhantomDataBase> dictionary = _003CroleData_003E5__3?.GetPhantomData()?.GetDataMap();
						PhantomDataBase mainData = null;
						_003CsubDatas_003E5__4 = new List<(int, PhantomDataBase)>();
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
											_003CsubDatas_003E5__4.Add((current, phantomDataBase));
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
						val2 = roleTowerPropRightPanel.RefreshMainVision(_003CroleData_003E5__3, mainData);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshVision_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_0157;
					}
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0157;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c5;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0239;
						}
						IL_01c5:
						val.GetResult();
						if (roleTowerPropRightPanel.CurRoleId != _003CroleId_003E5__2)
						{
							roleTowerPropRightPanel.VisionRefreshing = false;
							val2 = roleTowerPropRightPanel.RefreshVision();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshVision_003Ed__21>(ref val, ref this);
								return;
							}
							goto IL_0239;
						}
						_003CroleData_003E5__3 = null;
						_003CsubDatas_003E5__4 = null;
						break;
						IL_0239:
						val.GetResult();
						break;
						IL_0157:
						val.GetResult();
						val2 = roleTowerPropRightPanel.RefreshSubVisions(_003CroleData_003E5__3, _003CsubDatas_003E5__4);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshVision_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_01c5;
					}
				}
				finally
				{
					if (num < 0)
					{
						roleTowerPropRightPanel.VisionRefreshing = false;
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

	private GenericLayout<RoleTowerPropAttrItem, RoleTowerPropAttrData>? AttrLayout;

	private const string MainVisionResourceId = "UiItem_VisionITogItem";

	private const string SubVisionResourceId = "UiItem_VisionITogItemS";

	private RoleTowerVisionHeadItem? MainVisionItem;

	private readonly List<RoleTowerVisionHeadItem> SubVisionItems = new List<RoleTowerVisionHeadItem>();

	private bool VisionRefreshing;

	private ERoleTowerStarEchoTab CurTab;

	private int CurRoleId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIVerticalLayout)),
			(7, typeof(UUIText)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickMore)) };
	}

	protected override void OnStart()
	{
		AttrLayout = new GenericLayout<RoleTowerPropAttrItem, RoleTowerPropAttrData>((UUILayoutBase)(object)GetVerticalLayout(1), () => new RoleTowerPropAttrItem(), null, isRefreshAsync: false, isGridShowWhenCreate: false);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void Refresh(ERoleTowerStarEchoTab tab, int roleId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RefreshCommon(tab, roleId);
		RefreshAttrList();
		if (tab == ERoleTowerStarEchoTab.Echo)
		{
			UniTaskExtensions.Forget(RefreshVision());
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "RoleTowerPropertyPreview_02");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "RoleTowerPropertyPreview_01");
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__12))]
	public UniTask RefreshAsync(ERoleTowerStarEchoTab tab, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tab = tab;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCommon(ERoleTowerStarEchoTab tab, int roleId)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		CurTab = tab;
		CurRoleId = roleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RefreshRoleLevelAndElement(roleConfig);
		bool flag = tab == ERoleTowerStarEchoTab.Echo;
		bool flag2 = RoleTowerModel.Instance.GetRoleVisionList(roleId).Count > 0;
		bool flag3 = flag && !flag2;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag3);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag3);
			}
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (roleConfig.HasValue)
		{
			UUIText text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil instance = LguiUtil.Instance;
			RoleInfo value = roleConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
		bool uIActive = !flag | flag2;
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshRoleLevelAndElement(Nullable role)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		int value = RoleTowerModel.Instance.GetRoleData(CurRoleId)?.GetLevelData().GetLevel() ?? 0;
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText($"Lv.{value}", true);
		}
		UUISprite sprite = GetSprite(8);
		UUIText text2 = GetText(9);
		Nullable val;
		if (!role.HasValue)
		{
			val = null;
		}
		else
		{
			ElementInfoConfig instance = ElementInfoConfig.Instance;
			RoleInfo value2 = role.Value;
			val = instance.GetElementInfo(value2.ElementId);
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			return;
		}
		ElementInfo value3;
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
			ElementInfoConfig instance2 = ElementInfoConfig.Instance;
			value3 = val2.Value;
			text2.SetText(instance2.GetElementInfoLocalName(value3.Name), true);
			value3 = val2.Value;
			((UUIItem)text2).SetColor(FColor.FromHex(value3.ElementColor));
		}
		if (sprite != null)
		{
			value3 = val2.Value;
			string spriteIcon = value3.SpriteIcon1;
			if (string.IsNullOrEmpty(spriteIcon))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(spriteIcon, sprite, setSize: false);
			value3 = val2.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value3.ElementColor));
		}
	}

	private void RefreshAttrList()
	{
		AttrLayout?.RefreshByData(BuildAttrList());
	}

	private List<RoleTowerPropAttrData> BuildAttrList()
	{
		if (CurTab == ERoleTowerStarEchoTab.Echo)
		{
			return BuildEchoAttrList();
		}
		return BuildRoleAttrList();
	}

	private List<RoleTowerPropAttrData> BuildRoleAttrList()
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		List<RoleTowerPropAttrData> list = new List<RoleTowerPropAttrData>();
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		RoleDataBase roleData = RoleTowerModel.Instance.GetRoleData(CurRoleId);
		RolePropInfo queryRoleProp = RoleTowerModel.Instance.GetQueryRoleProp(CurRoleId);
		Dictionary<int, int> dictionary = null;
		if (queryRoleProp != null)
		{
			dictionary = new Dictionary<int, int>();
			foreach (ArrayIntInt item in queryRoleProp.BaseProp)
			{
				dictionary[item.Key] = (dictionary.TryGetValue(item.Key, out var value) ? (value + item.Value) : item.Value);
			}
			foreach (ArrayIntInt item2 in queryRoleProp.AddProp)
			{
				dictionary[item2.Key] = (dictionary.TryGetValue(item2.Key, out var value2) ? (value2 + item2.Value) : item2.Value);
			}
		}
		if (intArrayConfig != null && roleData != null)
		{
			foreach (int item3 in intArrayConfig)
			{
				Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item3);
				if (propertyIndexInfo.HasValue)
				{
					double value3 = ((dictionary != null) ? ((float)(dictionary.TryGetValue(item3, out var value4) ? value4 : 0)) : roleData.GetShowAttributeValueById(item3));
					RoleTowerPropAttrData roleTowerPropAttrData = new RoleTowerPropAttrData();
					PropertyIndex value5 = propertyIndexInfo.Value;
					roleTowerPropAttrData.AttrName = value5.Name;
					roleTowerPropAttrData.AttrValue = AttributeModel.Instance.GetFormatAttributeValueString(item3, value3);
					value5 = propertyIndexInfo.Value;
					roleTowerPropAttrData.IconPath = value5.Icon;
					roleTowerPropAttrData.IsHighlight = false;
					list.Add(roleTowerPropAttrData);
				}
			}
		}
		return list;
	}

	private List<RoleTowerPropAttrData> BuildEchoAttrList()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<RoleTowerPropAttrData> list = new List<RoleTowerPropAttrData>();
		foreach (EchoAttrEntry item in BuildEchoAttrEntries())
		{
			PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item.PropId).Value;
			list.Add(new RoleTowerPropAttrData
			{
				AttrName = value.Name,
				AttrValue = AttributeModel.Instance.GetFormatAttributeValueString(item.PropId, item.Value, item.IsRatio),
				IconPath = value.Icon,
				IsHighlight = false
			});
		}
		return list;
	}

	private List<EchoAttrEntry> BuildEchoAttrEntries(bool isDetail = false)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		List<EchoAttrEntry> list = new List<EchoAttrEntry>();
		Dictionary<int, int> dictionary = RoleTowerModel.Instance.GetQueryPhantomTotalAttrs(CurRoleId) ?? new Dictionary<int, int>();
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig(isDetail ? "VisionMainViewExtraAttribute" : "VisionMainViewShowAttribute");
		if (intArrayConfig == null)
		{
			return list;
		}
		foreach (int item2 in intArrayConfig)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item2);
			if (propertyIndexInfo.HasValue)
			{
				bool boosted = dictionary.TryGetValue(item2, out var value) && value != 0;
				EchoAttrEntry item = new EchoAttrEntry
				{
					PropId = item2,
					Value = value,
					IsRatio = false
				};
				PropertyIndex value2 = propertyIndexInfo.Value;
				item.Priority = value2.Priority;
				item.Boosted = boosted;
				list.Add(item);
			}
		}
		if (isDetail)
		{
			list.Sort((EchoAttrEntry a, EchoAttrEntry b) =>
			{
				bool flag = a.Priority != 0;
				bool flag2 = b.Priority != 0;
				if (flag != flag2)
				{
					if (!flag)
					{
						return 1;
					}
					return -1;
				}
				return (a.Priority == b.Priority) ? a.PropId.CompareTo(b.PropId) : a.Priority.CompareTo(b.Priority);
			});
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CRefreshVision_003Ed__21))]
	private UniTask RefreshVision()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshVision_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshVision_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshMainVision_003Ed__22))]
	private UniTask RefreshMainVision(RoleDataBase? roleData, PhantomDataBase? mainData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMainVision_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleData = roleData;
		obj.mainData = mainData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMainVision_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSubVisions_003Ed__23))]
	private UniTask RefreshSubVisions(RoleDataBase? roleData, List<(int Slot, PhantomDataBase Data)> subDatas)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubVisions_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleData = roleData;
		obj.subDatas = subDatas;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubVisions_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickVisionHead(int slot)
	{
		RoleDataBase roleData = RoleTowerModel.Instance.GetRoleData(CurRoleId);
		if (roleData != null && roleData.IsTrialRole())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_RolePhantomTrialTips_Text");
			return;
		}
		Dictionary<int, PhantomDataBase> dictionary = roleData?.GetPhantomData()?.GetDataMap();
		if (dictionary == null)
		{
			return;
		}
		if (!dictionary.TryGetValue(slot, out var value) || value == null)
		{
			int num = -1;
			foreach (KeyValuePair<int, PhantomDataBase> item in dictionary)
			{
				if (item.Value != null && (num < 0 || item.Key < num))
				{
					num = item.Key;
				}
			}
			if (num < 0)
			{
				return;
			}
			slot = num;
		}
		RoleTowerModel.Instance.OpenVisionDetailView(CurRoleId, slot);
	}

	private void OnClickMore()
	{
		if (CurTab == ERoleTowerStarEchoTab.Echo)
		{
			OpenEchoAttributeDetailView();
		}
		else
		{
			RoleTowerModel.Instance.OpenRoleAttributeDetailView(CurRoleId);
		}
	}

	private void OpenEchoAttributeDetailView()
	{
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		foreach (EchoAttrEntry item in BuildEchoAttrEntries(isDetail: true))
		{
			list.Add(new RoleAttrListScrollData(item.PropId, item.Value, 0.0, item.Priority, item.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
		}
		UiManager.Instance.OpenView(EUiViewName.RoleTowerAttributeDetailView, list);
	}
}
